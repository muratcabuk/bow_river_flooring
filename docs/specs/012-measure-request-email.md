# 012 — Email sending for the measure request form (SMTP)

Status: Implemented (2026-12-15). The password sign-in is replaced by OAuth 2.0 in [spec 014](014-smtp-oauth.md); the password steps below no longer apply.

Related: [decision 0004](../decisions/0004-measure-request-form.md), [spec 008](008-measure-request-form.md).

## Context

The "Book a free measure" form ([spec 008](008-measure-request-form.md)) showed "sent" but delivered nothing: `NotConfiguredMeasureRequestSender` only logged a warning. On 2026-12-15 the company's email moved to Microsoft 365, and the `info@bowriverflooringdecor.ca` mailbox exists.

## Owner decisions (2026-12-15)

- **Plain SMTP with the `info@` mailbox's password**, stored as a Container App secret. Reason: the company may leave Microsoft 365 later, and SMTP works with any provider by changing settings only.
- The agent presented the alternatives first: Microsoft Graph with a managed identity (no secret) or with an app registration and a client secret, scoped to the one mailbox with Exchange RBAC for Applications. The owner chose SMTP.
- One pull request together with [spec 013](013-google-analytics.md).

### Risks the owner accepted

- **Microsoft turns off SMTP AUTH with passwords (basic authentication) by default at the end of December 2026**, and removes it completely in the second half of 2027 (date to be announced). Existing tenants can turn it back on until then. After the final removal, this sender needs OAuth (SMTP XOAUTH2 or Graph), or another provider.
- Basic SMTP authentication does not work while Entra ID **security defaults** (or a Conditional Access policy that blocks legacy authentication) apply to the mailbox. See the owner steps.
- A mailbox password in the Container App can send mail as `info@` from anywhere. Use a long, unique password used for nothing else.

## Scope

- `Requests/SmtpOptions.cs`: `Smtp` settings section: host, port (587, STARTTLS required), username, password, from, to, timeout. The password comes only from the environment variable `Smtp__Password`.
- `Requests/MeasureRequestEmail.cs`: builds the message. From "Bow River Flooring & Decor website" `<info@…>`, to `Smtp:To`. Reply-To is the visitor when they gave an email address, so "Reply" in Outlook goes to them. A plain text body lists every answer and the request time in the showroom's time zone (`Company:TimeZone`), with UTC next to it. Line breaks in visitor input never reach a header.
- `Requests/MeasureRequestSender.cs`: `SmtpMeasureRequestSender` (MailKit). One short connection per request.
- `Infrastructure/SiteServices.cs`: SMTP is used when `Smtp:Password` is set; otherwise `NotConfiguredMeasureRequestSender` stays in place (local runs, tests).
- `Pages/BookAMeasure`: when sending fails, the page no longer claims "sent". It shows an alert asking the visitor to call, keeps every answer, and sets the title to start with "Error:". The page logs a short warning; the sender logs the cause. Neither log contains visitor details.
- `appsettings.json`: `smtp.office365.com:587`, username, from and to `info@bowriverflooringdecor.ca`. No password.
- Privacy notice: the form details go to the company mailbox by email.

### Not done, on purpose

- **No readiness check for the mail server.** `AGENTS.md` puts external dependency checks under `/healthz/ready`. But with one replica, a failed readiness check takes the whole site out of service, and an email outage must not hide every page. The form reports the failure to the visitor instead.
- No queue or retry: a failed request is reported to the visitor at once (no background jobs, `AGENTS.md`).

## Dependency

[MailKit](https://github.com/jstedfast/mailkit) 5.1.0 (MIT, latest stable, actively maintained). .NET's own `System.Net.Mail.SmtpClient` is marked by Microsoft as not recommended for new development, and Microsoft points to MailKit instead.

## Owner steps

1. **Allow SMTP AUTH for the mailbox.** Microsoft 365 admin center → Users → Active users → `info@bowriverflooringdecor.ca` → Mail → Manage email apps → tick **Authenticated SMTP** → Save. If SMTP AUTH is turned off for the whole organization (Exchange admin center → Settings → Mail flow), the mailbox setting above overrides it for this one mailbox.
2. **Security defaults.** If Microsoft Entra ID → Overview → Properties → **Manage security defaults** is on, basic SMTP sign-in is blocked. Switching security defaults off weakens the whole tenant (MFA). The safer route, if the licence includes Conditional Access, is to keep MFA policies for people and exclude only `info@` from the legacy-authentication block. Ask before changing it if unsure.
3. **End of December 2026.** When Microsoft turns basic SMTP AUTH off by default, turn it back on for the tenant (Exchange admin center or `Set-TransportConfig`, per Microsoft's announcement at that time) until the final removal in 2027. A session reminder tracks this.
4. **Store the password as a Container App secret** (Azure portal):
   1. Container App → Settings → **Secrets** → Add: name `smtp-password`, type Container Apps secret, value: the mailbox password → Add.
   2. Application → **Containers** → Edit and deploy → select the container → **Environment variables** → Add: name `Smtp__Password` (two underscores), source **Reference a secret**, value `smtp-password` → Save → Create. This starts a new revision.
5. **Test.** Send a request from `https://bowriverflooringdecor.ca/en-ca/book-a-measure` and check the `info@` inbox. In Log Analytics, the line "Measure request sent by email." confirms it. On failure, the line "Measure request could not be sent by email." includes the SMTP error, for example `535 5.7.139 Authentication unsuccessful` when SMTP AUTH or security defaults block the sign-in.

Merging before step 4 is safe: without the password, the form behaves as before.

## Verification

### Claude

Done on 2026-12-15.

- Unit tests: the message (sender, recipient, Reply-To with and without a visitor email, every answer, the Calgary time from the tz database and UTC, no header injection through line breaks), `IsConfigured` and settings validation.
- Integration tests: SMTP is chosen only when the password is set; a failing sender shows the alert, keeps the answers, sets the "Error:" title and never shows the thank-you message.
- A local run with an unreachable mail server showed the alert at 390 px in both themes; the log named the connection error and contained no visitor details.
- Local results (full suites, together with spec 013): unit 147/147, integration 101/101, UI 78/78.
- Not tested: a real delivery through Microsoft 365, which needs the password (owner step 5).

First production test (2026-12-16): the request reached Microsoft's SMTP server over STARTTLS, but sign-in failed with `535 5.7.139 Authentication unsuccessful, SmtpClientAuthentication is disabled for the Tenant`. The form showed the "didn't go through" alert, as designed. The owner turned on Authenticated SMTP for the mailbox and will test again once the change has taken effect.

Second production test (2026-12-16, 02:03 UTC): with Authenticated SMTP on for the mailbox, sign-in failed with `535 5.7.139 Authentication unsuccessful, user is locked by your organization's security defaults policy`. The owner chose OAuth 2.0 over turning security defaults off: see [spec 014](014-smtp-oauth.md).

## Change history

- 2026-12-16: The SMTP sign-in moved from the mailbox password to OAuth 2.0 client credentials ([spec 014](014-smtp-oauth.md)). `Smtp:Password` is replaced by `Smtp:TenantId`, `Smtp:ClientId` and `Smtp:ClientSecret`. Owner steps 2 and 4 are superseded by spec 014's owner steps.

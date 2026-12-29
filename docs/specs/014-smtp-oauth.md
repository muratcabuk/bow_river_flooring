# 014 — SMTP sign-in with OAuth 2.0 for measure request emails

Status: Done (2026-12-16). A real request was delivered to `info@` through Microsoft 365.

Related: successor to the sign-in part of [spec 012](012-measure-request-email.md); [decision 0004](../decisions/0004-measure-request-form.md), [spec 008](008-measure-request-form.md).

## Context

Spec 012 sends measure requests through `smtp.office365.com` with the `info@` mailbox's password (basic authentication). The production tests on 2026-12-16 failed at sign-in:

1. 00:07–00:19 UTC: `535 5.7.139 Authentication unsuccessful, SmtpClientAuthentication is disabled for the Tenant`. The owner then turned on Authenticated SMTP for `info@bowriverflooringdecor.ca`.
2. 02:03 UTC: `535 5.7.139 Authentication unsuccessful, user is locked by your organization's security defaults policy`.

Entra ID security defaults block every basic-authentication sign-in. Microsoft also turns basic SMTP AUTH off by default at the end of December 2026 and removes it in the second half of 2027. SMTP itself stays available with OAuth 2.0 (SMTP XOAUTH2).

## Options considered (2026-12-16)

1. Turn security defaults off and keep the password: removes MFA protection for every user in the tenant, and basic SMTP AUTH goes away anyway. Rejected.
2. Conditional Access exclusion for `info@` only: needs Entra ID P1, which Exchange Online (Plan 1) does not include. Rejected.
3. **SMTP with OAuth 2.0, client credentials (app-only)**: security defaults stay on, because they block only legacy authentication and MFA does not apply to an app's own sign-in. Works after the 2027 removal. Keeps the SMTP sender of spec 012. **Chosen by the owner.**
4. Microsoft Graph `sendMail`: about the same setup; the owner chose SMTP earlier (spec 012), and option 3 keeps it.

A suggestion from another assistant said OAuth also needs security defaults turned off. It does not: security defaults do not block modern authentication.

## Scope

- `Requests/SmtpOptions.cs`: replace `Password` with `TenantId`, `ClientId` and `ClientSecret` (Microsoft Entra app registration in the Microsoft 365 tenant that holds the mailbox). The secret comes only from the environment variable `Smtp__ClientSecret` (a Container App secret). `IsConfigured` is true when the secret is set; then the tenant and client IDs are required (startup validation fails otherwise).
- `Requests/SmtpAccessTokenProvider.cs`: `ISmtpAccessTokenProvider` and an MSAL implementation (`ConfidentialClientApplication`, `AcquireTokenForClient` with the scope `https://outlook.office365.com/.default`). One instance for the app's lifetime, so MSAL's in-memory token cache reuses a token until shortly before it expires.
- `Requests/MeasureRequestSender.cs`: `SmtpMeasureRequestSender` signs in with `SaslMechanismOAuth2(Username, accessToken)`. Everything else (STARTTLS, one connection per request, logging without visitor details, failure alert on the page) stays as in spec 012.
- `Infrastructure/SiteServices.cs`: register the token provider; choose SMTP when the client secret is set.
- `appsettings.json`: `TenantId` and `ClientId` of the app registration `Bow River website mail` (identifiers, not secrets; added 2026-12-16).
- Tests: options (configured only with a secret; IDs required with a secret), sender selection in the integration tests.

### Runtime notes

- The app runs in a Linux container with an ephemeral file system. MSAL keeps the app token cache in memory only; nothing is written to disk. A restart only means one extra token request.
- A client secret is used rather than a certificate: a certificate would also have to come from a Container App secret (there is no Windows certificate store in the container), which adds steps without real gain for this site. Revisit if the company wants certificate credentials.
- A client secret expires (at most 24 months in the Entra portal). A session reminder tracks the expiry date.

## Dependency

[Microsoft.Identity.Client](https://www.nuget.org/packages/Microsoft.Identity.Client) (MSAL.NET) 4.93.0, latest stable, MIT, maintained by Microsoft. .NET has no built-in client for the Microsoft identity platform, and MailKit's own Exchange OAuth guide uses MSAL. It handles the token request, caching and renewal, which would otherwise be hand-written.

## Owner steps

Steps 1–5 are in the **Microsoft 365 tenant** that holds `info@bowriverflooringdecor.ca`: tenant ID `1636735e-2d2d-4670-89eb-9ff7d00ca9e5` (from the domain's OpenID configuration, 2026-12-16). This is **not** the tenant of the Azure subscription that runs the Container App (`5f25de21-…`). Sign in to the Entra admin center (`https://entra.microsoft.com`) with a Microsoft 365 Global Administrator of that tenant, not with the Azure account. Step 6 is in the Azure portal with the Azure account. A cross-tenant setup works: the app only uses the client ID, tenant ID and secret. Security defaults stay on.

1. **App registration.** Microsoft Entra admin center → Identity → Applications → App registrations → New registration. Name: `Bow River website mail`; supported account types: this organizational directory only; no redirect URI → Register. Note the **Application (client) ID** and the **Directory (tenant) ID**.
2. **Permission.** The app → API permissions → Add a permission → APIs my organization uses → `Office 365 Exchange Online` → Application permissions → `SMTP.SendAsApp` → Add. Then **Grant admin consent** for the organization.
3. **Client secret.** The app → Certificates & secrets → New client secret, 24 months → copy the **Value** (shown once). Note the expiry date.
4. **Register the app in Exchange and give it the one mailbox.** Exchange Online PowerShell (`pwsh` with the `ExchangeOnlineManagement` module, or Azure Cloud Shell signed in to the Microsoft 365 tenant):
   ```powershell
   Connect-ExchangeOnline
   # ObjectId is the Enterprise application's object ID (Entra → Enterprise applications → the app),
   # not the App registration's object ID.
   New-ServicePrincipal -AppId <APPLICATION_ID> -ObjectId <ENTERPRISE_APP_OBJECT_ID> -DisplayName "Bow River website mail"
   Add-MailboxPermission -Identity "info@bowriverflooringdecor.ca" -User <ENTERPRISE_APP_OBJECT_ID> -AccessRights FullAccess
   ```
   The app can then sign in to this mailbox only. Sign in from a local `pwsh` (for example `dotnet tool install --global PowerShell`, then `Install-Module ExchangeOnlineManagement -Scope CurrentUser`) with `Connect-ExchangeOnline -UserPrincipalName <admin>`, which opens the browser. Do not use `-Device`: security defaults block the device code sign-in (error 530035).
5. **Keep Authenticated SMTP on for `info@`** (done on 2026-12-16); SMTP XOAUTH2 also needs it per mailbox.
6. **Container App** (Azure portal). Only after the client ID is in `appsettings.json` and deployed: with a secret but no client ID, startup validation stops the new revision.
   1. Secrets → add `smtp-client-secret` with the secret value.
   2. Containers → Edit and deploy → Environment variables: add `Smtp__ClientSecret` referencing `smtp-client-secret`. Remove `Smtp__Password`, then remove the `smtp-password` secret. Save → Create.
   3. The mailbox password is no longer used by the site.
7. **Test.** Send a request from `https://bowriverflooringdecor.ca/en-ca/book-a-measure`, check the `info@` inbox and the log line "Measure request sent by email."

## Verification

### Claude

Done on 2026-12-16.

- Unit tests: SMTP counts as configured only with a client secret; with a secret, the tenant and client IDs must be GUIDs; without one they are not required.
- Integration tests: the SMTP sender is chosen only when the client secret is set; a secret without the IDs stops the app at startup (`OptionsValidationException`). The existing failure tests (alert, answers kept, "Error:" title) still cover a sign-in or token failure.
- Local results (full suites): unit 150/150, integration 102/102, UI 78/78.

### Owner setup (2026-12-16)

- App registration `Bow River website mail` created with `SMTP.SendAsApp` and admin consent; client secret created.
- `Connect-ExchangeOnline -Device` failed with sign-in error 530035 (security defaults treat the device code flow as unsafe). The interactive browser sign-in from a local `pwsh` worked: use that, not `-Device`.
- `New-ServicePrincipal` first failed with `AADServicePrincipalNotFound` because the App registration's object ID was used; with the Enterprise application's object ID it worked, and `Add-MailboxPermission` gave the app FullAccess to `info@` only.
- The Container App secret is named `email-password` (not `smtp-client-secret`); `Smtp__ClientSecret` references it. `Smtp__Password` is removed.
- First tests after the deployment (04:30 and 04:35 UTC) failed with `535 5.7.3 Authentication unsuccessful`. The token was issued, but its `roles` claim held `Mail.Send` instead of `SMTP.SendAsApp`: the wrong Exchange application permission had been added. The owner added `SMTP.SendAsApp` with admin consent; the agent restarted the revision so MSAL's cached token was dropped.
- Removing a permission from the App registration does not revoke consent already granted: revoke it under Enterprise applications → the app → Security → Permissions.

### Production result (2026-12-16)

- 04:49 UTC: "Measure request sent by email."; the owner confirmed the email arrived in `info@bowriverflooringdecor.ca`.
- Token claims checked by the agent: `aud` `https://outlook.office365.com`, `tid` `1636735e-…`, `appid` `59a2e4e3-…`, `oid` (enterprise application) `b8ef401a-1ae0-4cb4-9cc5-76e0fc901993`.
- The client secret expires around 2028-12-16 (24 months); a session reminder tracks the renewal.
- The token still carries `Mail.Send` (application), which lets the app send as any mailbox in the tenant. Risk accepted (owner, 2026-12-29): the permission stays. If the client secret leaks, revoke `Mail.Send` as well as replacing the secret.

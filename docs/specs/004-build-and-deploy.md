# 004 — Build and deploy workflow

Status: Done (2026-12-10). The first deployment succeeded.

## Context

[Spec 003](003-production-site.md) produced the application and its Docker image (`src/Dockerfile`). `AGENTS.md` requires the following:

- GitHub Actions only builds the image, pushes it to GHCR and deploys it to Azure Container Apps (Canada Central). CI never runs tests; tests run locally before a push.
- The Container App pulls the image with a read-only token stored as a Container App secret.
- `minReplicas: 1`, `maxReplicas: 1`.
- `/healthz/live` serves the liveness and startup probes, and `/healthz/ready` serves the readiness probe.

The owner set up the Azure side by hand:

- the Container App;
- its GHCR registry credentials;
- a user-assigned managed identity with a federated credential for GitHub.

On GitHub, the owner created the `prod` environment with these variables (not secrets): `AZURE_CONTAINER_APP`, `AZURE_MANAGED_IDENTITY_CLIENT_ID`, `AZURE_RESOURCE_GROUP`, `AZURE_SUBSCRIPTION_ID` and `AZURE_TENANT_ID`.

State observed on 2026-12-09 (read-only, through `gh api`):

- the repository is public and its default branch is `main`;
- the `prod` environment has no protection rules and no branch policy;
- there is no `.github/` folder yet.

## Scope

- One workflow, `.github/workflows/deploy.yml`. The deploy logic is in `src/deploy/deploy-containerapp.sh`, because `AGENTS.md` keeps deployment scripts under `src/`.
- The image is `ghcr.io/muratcabuk/bow-river-flooring-web`, tagged with the commit SHA. Deployment uses the image digest, so it is immutable.
- The build runs from `src/` with the existing multi-stage Dockerfile. Docker layers are cached in GitHub Actions.
- Azure login uses OIDC through `azure/login` with the managed identity's client ID. No secrets are stored in GitHub.
- The deploy step runs `az containerapp update --image ...@sha256:...`.
- After deploying, the workflow checks `https://<app FQDN>/healthz/ready` and fails if the new revision does not answer.
- Actions are pinned to full commit SHAs with the version in a comment, and every job gets least-privilege `permissions`.
- A `concurrency` group ensures that deployments to `prod` never overlap and are never cancelled midway.

Out of scope:

- Infrastructure as code. The owner configures Azure by hand ([decision 0003](../decisions/0003-no-infrastructure-as-code.md)).
- Tests in CI, which `AGENTS.md` forbids.

## Open points for the owner

1. **Trigger.** The request was to deploy when a pull request is opened. Deploying to production from an open pull request has these risks:
   - unreviewed code goes live;
   - two open pull requests overwrite each other's deployment;
   - the repository is public, so pull requests from forks also start the workflow.

   The usual pattern is two steps:
   - on a pull request: build the image to prove it builds, without pushing or deploying;
   - on merge to `main`: build, push and deploy.

   The owner chooses.
2. **Federated credential subject.** The repository uses GitHub's immutable OIDC subject format (`use_immutable_subject: true`). The deploy job reads the `prod` environment variables, so it must run in that environment, and its token subject is then:

   `repo:muratcabuk@10380206/bow_river_flooring@1487973098:environment:prod`

   On 2026-12-10, the credential still had `...:ref:refs/heads/main`, which an environment job does not match. The owner changes it to the value above.
   - A subject with an environment no longer restricts the branch, so a deployment branch policy on `prod` (only `main`) would restore that restriction.
   - The owner declined the policy on 2026-12-10, because the owner is the only person working on the repository.
   - The workflow itself deploys only from `main`.
3. **Infrastructure as code.** `AGENTS.md` says that infrastructure is managed with OpenTofu in `src/infra`, but the Azure resources were created by hand. One option is a decision record that accepts manual setup for now. The other is a later spec that imports the resources into OpenTofu.
4. **Container App settings to confirm.** These are not visible from here:
   - target port 8080;
   - ingress external with HTTPS only;
   - liveness and startup probes on `/healthz/live`, readiness probe on `/healthz/ready`;
   - minimum and maximum replicas of 1;
   - the GHCR token is read-only (`read:packages`) and stored as a Container App secret.
5. **GHCR package visibility.** The first push creates the package `bow-river-flooring-web`. It is private unless changed. That is fine, because the Container App already has registry credentials.

## Owner decisions (2026-12-09)

- **Trigger:** a pull request to `main` builds the image only. A push to `main` (a merged pull request) or a manual run on `main` builds, pushes and deploys.
- **Infrastructure:** OpenTofu will not be used in this project. This is recorded in [decision 0003](../decisions/0003-no-infrastructure-as-code.md), and `AGENTS.md` was updated to match.

## Implementation

`.github/workflows/deploy.yml`:

| Event | Build job | Deploy job |
|---|---|---|
| `pull_request` to `main` (changes under `src/` or the workflow) | Builds the image, does not push | Skipped |
| `push` to `main` (same paths) | Builds and pushes `ghcr.io/muratcabuk/bow-river-flooring-web:<full sha>` | Deploys that image by digest |
| `workflow_dispatch` on `main` | Builds and pushes | Deploys |

- Changes to documentation alone start no workflow run.
- **Permissions:** the workflow default is `{}`. The build job gets `contents: read` and `packages: write`, using `GITHUB_TOKEN` for GHCR. The deploy job gets `contents: read` and `id-token: write`, for OIDC.
- **Pull requests from forks:** they build with a read-only token and never reach the deploy job.
- **Concurrency:** a newer push to the same pull request cancels the older build. Deployments share the group `deploy-prod` and are never cancelled.
- **Build cache:** Docker layers are cached in the GitHub Actions cache (`type=gha`).
- **Deploy script:** `src/deploy/deploy-containerapp.sh` runs these steps:
  1. installs the `containerapp` CLI extension;
  2. runs `az containerapp update --image <image>@<digest>`;
  3. waits up to 300 s until the new revision is the latest ready revision, and fails early if the revision is `Failed` or `Degraded`;
  4. calls `https://<fqdn>/healthz/ready` with retries;
  5. publishes the URL as the `prod` environment URL.

  The script also works by hand after `az login`.
- **Docker build context:** `src/.dockerignore` excludes `deploy/`.

## Verification (2026-12-09)

- `actionlint` (with ShellCheck) and `shellcheck` report no problems.
- The Docker image was already built and run locally in spec 003, from the same `src/Dockerfile` and context.
- The workflow itself can only run on GitHub:
  - the pull request for this change runs the build job;
  - the first deployment runs after merge.

  Record the result here.
- **First run (2026-12-10, run 48487263388, merge of PR #3):**
  - Failed at the GHCR push with `denied: permission_denied: read_package`.
  - The package `bow-river-flooring-web` was created by hand at 01:59 with a `latest` tag, before the workflow existed. It is not linked to any repository, so the repository's `GITHUB_TOKEN` has no write access.
  - Fix: in the package settings, Manage Actions access → `bow_river_flooring` → Write. Then rerun the failed job.
  - The deploy job was skipped, so Azure was not touched.
  - The owner stopped the Container App overnight.
- **Rerun (2026-12-10, run 48487263388 attempt 2):**
  - The owner granted the repository Write access in the package's Manage Actions access. The build job pushed the image (`sha256:c6559c9e...`).
  - Azure OIDC login succeeded, but `az containerapp update` failed with `The containerapp 'bow-river-flooring-web' does not exist` (resource group `rg-bow-river-flooring`).
  - Cause: the `AZURE_CONTAINER_APP` variable held the wrong name. The owner corrected it to `ca-bowriverflooring-web`.
- **Rerun (2026-12-10, attempt 3):**
  - `az containerapp update` succeeded, but revision `ca-bowriverflooring-web--0000004` went to `Failed`.
  - The same image digest, pulled from GHCR and run locally, is `linux/amd64`, runs as a non-root user, listens on 8080 and answers 200 on `/healthz/live` and `/healthz/ready`. The image itself is healthy; the cause is in the Container App configuration (registry credentials, target port or probes). The owner checks the revision's system logs.
  - Diagnosis (read-only, Azure CLI): the image was pulled and started, then the liveness probe failed 11 times and the container was killed (`ProbeFailure`). The liveness probe path is `" /healthz/live"` with a leading space. Revision `--0000001` (`:latest`) still serves traffic.
  - Also found: `minReplicas` is 0, but `AGENTS.md` requires 1. Ingress (external, port 8080, HTTPS only), the readiness and startup probes, `maxReplicas: 1`, single revision mode and the GHCR registry secret match the checklist.
  - The owner fixed the liveness probe path and set `minReplicas` to 1 in the portal.
- **Rerun (2026-12-10, attempt 4): succeeded.**
  - Revision `ca-bowriverflooring-web--0000008` runs the image by digest (`sha256:c6559c9e...`) and takes 100% of the traffic. The post-deploy check on `/healthz/ready` passed.
  - Smoke test on `https://ca-bowriverflooring-web.wonderfulmushroom-5bf588d5.canadacentral.azurecontainerapps.io`: `/` → 302 to `/en-ca/`, `/en-ca/` → 200, HTTP → 301 to HTTPS.
  - The Container App settings checklist (open point 4) is confirmed by reading the live configuration.

## Acceptance criteria

- A pull request runs the build part of the workflow, according to the chosen trigger.
- A deployment pushes `ghcr.io/muratcabuk/bow-river-flooring-web:<sha>` and updates the Container App to that digest.
- The post-deploy check on `/healthz/ready` passes on the public URL.
- No secret values are in the repository or in the workflow logs.

## Status

Done (2026-12-10). The first deployment succeeded and the Container App settings checklist is confirmed. All acceptance criteria are met.

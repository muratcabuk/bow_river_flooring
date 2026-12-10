# 0003 — Azure resources are configured by hand, without OpenTofu

Date: 2026-12-09 · Status: Accepted (owner)

## Context

`AGENTS.md` listed OpenTofu in `src/infra` as the infrastructure-as-code tool. The owner then created the Azure resources by hand in the portal:

- the Container App in Canada Central;
- the GHCR registry credentials on the Container App;
- a managed identity with a federated credential for GitHub Actions.

The owner also set the deployment variables on the GitHub `prod` environment. When [spec 004](../specs/004-build-and-deploy.md) was planned, the owner decided that OpenTofu will not be used in this project.

## Options

1. Import the existing resources into OpenTofu and manage them as code.
2. Keep configuring the resources by hand and drop OpenTofu.

## Decision

Option 2. Azure resources are configured by hand. The project has no OpenTofu code and no `src/infra` folder.

## Consequences

- The deployment workflow assumes the resources already exist. It only updates the Container App's image.
- The settings `AGENTS.md` requires are kept by hand in the portal:
  - region Canada Central;
  - one replica minimum and maximum;
  - target port 8080;
  - `/healthz/live` for the liveness and startup probes and `/healthz/ready` for the readiness probe;
  - a read-only GHCR token stored as a Container App secret.

  Spec 004 lists them as a checklist.
- Recreating the environment is a manual job. If the site ever needs a second environment or a rebuild, revisit this decision with a new record.

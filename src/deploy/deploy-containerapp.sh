#!/usr/bin/env bash
# Deploys an image to the Azure Container App and waits until the new revision is healthy.
# Used by .github/workflows/deploy.yml after `azure/login`; it can also be run by hand with the Azure CLI.
#
# Required environment:
#   CONTAINER_APP   Container App name
#   RESOURCE_GROUP  its resource group
#   IMAGE_REF       image to deploy, preferably by digest: ghcr.io/owner/name@sha256:...
# Optional:
#   TIMEOUT_SECONDS how long to wait for the new revision (default 300)
#
# Writes url=<https://fqdn> to $GITHUB_OUTPUT when it runs in GitHub Actions.
set -euo pipefail

: "${CONTAINER_APP:?CONTAINER_APP is required}"
: "${RESOURCE_GROUP:?RESOURCE_GROUP is required}"
: "${IMAGE_REF:?IMAGE_REF is required}"
TIMEOUT_SECONDS="${TIMEOUT_SECONDS:-300}"

az extension add --name containerapp --upgrade --only-show-errors

app() { az containerapp show --name "$CONTAINER_APP" --resource-group "$RESOURCE_GROUP" --query "$1" --output tsv; }

echo "Deploying $IMAGE_REF to $CONTAINER_APP"
az containerapp update \
  --name "$CONTAINER_APP" \
  --resource-group "$RESOURCE_GROUP" \
  --image "$IMAGE_REF" \
  --output none

revision="$(app properties.latestRevisionName)"
fqdn="$(app properties.configuration.ingress.fqdn)"
if [[ -z "$fqdn" ]]; then
  echo "::error::The Container App has no ingress FQDN; enable external ingress on port 8080."
  exit 1
fi
url="https://$fqdn"
if [[ -n "${GITHUB_OUTPUT:-}" ]]; then
  echo "url=$url" >> "$GITHUB_OUTPUT"
fi

# Wait until the revision created by this update is the latest ready one, so the health check below
# cannot be answered by the previous revision.
echo "Waiting for revision $revision to become ready"
deadline=$((SECONDS + TIMEOUT_SECONDS))
until [[ "$(app properties.latestReadyRevisionName)" == "$revision" ]]; do
  state="$(az containerapp revision show --name "$CONTAINER_APP" --resource-group "$RESOURCE_GROUP" \
    --revision "$revision" --query "properties.runningState" --output tsv 2>/dev/null || true)"
  if [[ "$state" == "Failed" || "$state" == "Degraded" ]]; then
    echo "::error::Revision $revision is $state. Check the Container App logs in Log Analytics."
    exit 1
  fi
  if (( SECONDS >= deadline )); then
    echo "::error::Revision $revision was not ready within ${TIMEOUT_SECONDS}s (last state: ${state:-unknown})."
    exit 1
  fi
  sleep 10
done

echo "Checking $url/healthz/ready"
for attempt in 1 2 3 4 5 6; do
  if curl --fail --silent --show-error --max-time 10 "$url/healthz/ready" > /dev/null; then
    echo "Deployed revision $revision is healthy: $url"
    exit 0
  fi
  echo "Health check attempt $attempt failed; retrying"
  sleep 10
done
echo "::error::$url/healthz/ready did not respond with success."
exit 1

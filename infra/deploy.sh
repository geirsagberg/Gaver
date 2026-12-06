#!/bin/sh
# Applies infra/main.bicep to the gaver resource group through the gaver-web deployment stack.
# Needs an az login that can write to the resource group.
# Extra arguments go to az, such as `--parameters linkMailDomain=true`.
set -eu

cd "$(dirname "$0")"

az stack group create \
  --name gaver-web \
  --resource-group gaver \
  --template-file main.bicep \
  --action-on-unmanage detachAll \
  --deny-settings-mode none \
  --yes \
  "$@"

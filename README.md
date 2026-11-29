# Gaver

Wish list app using ASP.NET Core, React/Overmind and SignalR

## Getting started

Requires `yarn` (or use `npm install`), and [.NET Core SDK](https://dot.net).

    yarn
    npm start

## Infrastructure

The app runs on Azure App Service (Linux). [`infra/main.bicep`](infra/main.bicep) defines the plan, the app, its `staging` slot and the TLS certificate. The database and Key Vault are managed outside it.

Secrets live in the `gaver` Key Vault. The app reads them through Key Vault references, so the template only holds secret names. A secret named `mail--SmtpPassword` becomes the setting `mail:SmtpPassword`.

Apply changes with a deployment stack:

    az stack group create --name gaver-web --resource-group gaver \
      --template-file infra/main.bicep \
      --action-on-unmanage detachAll --deny-settings-mode none --yes

CI deploys each push to `develop` to the `staging` slot, then swaps it into production after approval.

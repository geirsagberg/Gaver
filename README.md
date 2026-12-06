# Gaver

Wish list app using ASP.NET Core, React/Overmind and SignalR

## Getting started

Requires [Bun](https://bun.sh), the [.NET SDK](https://dot.net) and Docker.

    bun install
    bun start:fake

`start:fake` starts Postgres in Docker and runs the app with fakes for Auth0 and mail, so it needs no accounts or secrets. Log in with any name; each name is its own user. Mail is written to the log. Fakes only work in Development.

With the app running, `bun seed:fake` adds two friends, Alice and Bob, who share lists and chat.

Push notifications are off until there is a VAPID key pair. `bun push:keys` stores one in the web project's user secrets; restart the backend to use it.

`bun start` runs against the real Auth0 and mail services, and needs their secrets.

## Infrastructure

The app runs on Azure App Service (Linux). [`infra/main.bicep`](infra/main.bicep) defines the plan, the app, its `staging` slot and the TLS certificate. The database and Key Vault are managed outside it.

Secrets live in the `gaver` Key Vault. The app reads them through Key Vault references, so the template only holds secret names. A secret named `mail--FeedbackAddress` becomes the setting `mail:FeedbackAddress`.

Every secret the template names must exist in Key Vault before you apply it. For push, that is a VAPID key pair, which `bunx web-push generate-vapid-keys` can make. A new pair cancels every existing push subscription.

Apply changes with [`infra/deploy.sh`](infra/deploy.sh), which updates the `gaver-web` deployment stack:

    infra/deploy.sh

CI deploys each push to `develop` to the `staging` slot, then swaps it into production after approval.

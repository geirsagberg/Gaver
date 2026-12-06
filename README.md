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

The app runs on Azure App Service (Linux). [`infra/main.bicep`](infra/main.bicep) defines the plan, the app, its `staging` slot, the TLS certificate and email through Azure Communication Services. The database and Key Vault are managed outside it.

Secrets live in the `gaver` Key Vault. The app reads them through Key Vault references, so the template only holds secret names. A secret named `mail--FeedbackAddress` becomes the setting `mail:FeedbackAddress`.

Every secret the template names must exist in Key Vault before you apply it. For push, that is a VAPID key pair, which `bunx web-push generate-vapid-keys` can make. A new pair cancels every existing push subscription.

Apply changes with [`infra/deploy.sh`](infra/deploy.sh), which updates the `gaver-web` deployment stack:

    infra/deploy.sh

The mail domain must be verified before Communication Services can send from it. The deploy outputs the DNS records it needs:

    az stack group show --name gaver-web --resource-group gaver --query outputs.mailDnsRecords

Add them at the DNS host, verify them under the domain in the portal, then connect the domain:

    infra/deploy.sh --parameters linkMailDomain=true

CI deploys each push to `develop` to the `staging` slot, then swaps it into production after approval. It skips the swap if staging no longer runs that commit, so an old approval cannot put an old build back in production. `/version` returns the commit an app runs.

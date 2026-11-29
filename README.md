# Gaver

Wish list app using ASP.NET Core, React/Overmind and SignalR

## Getting started

Requires [Bun](https://bun.sh), the [.NET SDK](https://dot.net) and Docker.

    bun install
    bun start:fake

`start:fake` starts Postgres in Docker and runs the app with fakes for Auth0 and mail, so it needs no accounts or secrets. Log in with any name; each name is its own user. Mail is written to the log. Fakes only work in Development.

`bun start` runs against the real Auth0 and mail services, and needs their secrets.

## Infrastructure

The app runs on Azure App Service (Linux). [`infra/main.bicep`](infra/main.bicep) defines the plan, the app, its `staging` slot and the TLS certificate. The database and Key Vault are managed outside it.

Secrets live in the `gaver` Key Vault. The app reads them through Key Vault references, so the template only holds secret names. A secret named `mail--SmtpPassword` becomes the setting `mail:SmtpPassword`.

Apply changes with [`infra/deploy.sh`](infra/deploy.sh), which updates the `gaver-web` deployment stack:

    infra/deploy.sh

CI deploys each push to `develop` to the `staging` slot, then swaps it into production after approval.

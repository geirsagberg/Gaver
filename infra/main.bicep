// Web hosting for Gaver: a Linux plan, the app with a staging slot, a
// managed certificate for the custom domain, and email through Azure
// Communication Services. The database, Key Vault and other stateful
// resources live outside this stack and are only referenced.

@description('Custom domain to bind. Set to an empty string until the domain points at this app.')
param customDomain string = 'gaver.sagberg.net'

param location string = resourceGroup().location

@description('Connects the mail domain to Communication Services. Azure only allows it once the domain is verified, so the first deploy leaves it off.')
param linkMailDomain bool = false

var appName = 'gaver-web'

// The GitHub Actions login that deploys code and swaps slots.
var deployerPrincipalId = 'fab0865c-a7e2-4a64-b9f7-2b6640a20b2c'
var websiteContributorRoleId = 'de139f84-1756-47ae-9be6-808fbbe84772'
var communicationOwnerRoleId = '09976791-48a7-449e-bb21-39d1a415f350'

// Secrets are read from Key Vault at runtime. Each secret name uses `--` as
// the section separator, which becomes `__` in the app setting name.
var secretNames = [
  'ConnectionStrings--AppConfig'
  'ConnectionStrings--GaverContext'
  'auth0--ClientSecret'
  'mail--FeedbackAddress'
  'mail--SendGridApiKey'
  'mail--SmtpUsername'
  'mail--SmtpPassword'
  'push--PrivateKey'
  'push--PublicKey'
]

var secretSettings = [
  for name in secretNames: {
    name: replace(name, '--', '__')
    value: '@Microsoft.KeyVault(VaultName=${keyVault.name};SecretName=${name})'
  }
]

var appSettings = concat(secretSettings, [
  {
    name: 'mail__Endpoint'
    value: 'https://${communicationService.properties.hostName}'
  }
])

var siteConfig = {
  linuxFxVersion: 'DOTNET|11'
  appCommandLine: 'dotnet Gaver.Web.dll'
  alwaysOn: true
  healthCheckPath: '/health'
  http20Enabled: true
  ftpsState: 'Disabled'
  minTlsVersion: '1.2'
  appSettings: appSettings
}

resource keyVault 'Microsoft.KeyVault/vaults@2023-07-01' existing = {
  name: 'gaver'
}

resource emailService 'Microsoft.Communication/emailServices@2023-04-01' = {
  name: 'gaver-email'
  location: 'global'
  properties: {
    dataLocation: 'Europe'
  }
}

// The DNS records this domain needs are in the mailDnsRecords output.
resource mailDomain 'Microsoft.Communication/emailServices/domains@2023-04-01' = {
  parent: emailService
  name: 'sagberg.net'
  location: 'global'
  properties: {
    domainManagement: 'CustomerManaged'
    userEngagementTracking: 'Disabled'
  }
}

resource noReplySender 'Microsoft.Communication/emailServices/domains/senderUsernames@2023-04-01' = if (linkMailDomain) {
  parent: mailDomain
  name: 'noreply'
  properties: {
    username: 'noreply'
    displayName: 'Gaver'
  }
}

// Must be in the same data location as the email service.
resource communicationService 'Microsoft.Communication/communicationServices@2023-04-01' = {
  name: 'gaver-mail'
  location: 'global'
  properties: {
    dataLocation: 'Europe'
    linkedDomains: linkMailDomain ? [mailDomain.id] : []
  }
}

resource plan 'Microsoft.Web/serverfarms@2024-04-01' = {
  name: 'gaver-linux'
  location: location
  kind: 'linux'
  sku: {
    name: 'P0v3'
  }
  properties: {
    reserved: true
  }
}

resource app 'Microsoft.Web/sites@2024-04-01' = {
  name: appName
  location: location
  kind: 'app,linux'
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    serverFarmId: plan.id
    httpsOnly: true
    siteConfig: siteConfig
  }
}

resource staging 'Microsoft.Web/sites/slots@2024-04-01' = {
  parent: app
  name: 'staging'
  location: location
  kind: 'app,linux'
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    serverFarmId: plan.id
    httpsOnly: true
    siteConfig: siteConfig
  }
}

resource deployerAccess 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  scope: app
  name: guid(app.id, deployerPrincipalId, websiteContributorRoleId)
  properties: {
    principalId: deployerPrincipalId
    principalType: 'ServicePrincipal'
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', websiteContributorRoleId)
  }
}

// Each slot has its own identity, and both need to read the secrets.
resource secretAccess 'Microsoft.KeyVault/vaults/accessPolicies@2023-07-01' = {
  parent: keyVault
  name: 'add'
  properties: {
    accessPolicies: [
      {
        tenantId: tenant().tenantId
        objectId: app.identity.principalId
        permissions: {
          secrets: ['get']
        }
      }
      {
        tenantId: tenant().tenantId
        objectId: staging.identity.principalId
        permissions: {
          secrets: ['get']
        }
      }
    ]
  }
}

// Both slots send mail as their own identity, so neither needs a secret for it.
resource appMailAccess 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  scope: communicationService
  name: guid(communicationService.id, app.id, communicationOwnerRoleId)
  properties: {
    principalId: app.identity.principalId
    principalType: 'ServicePrincipal'
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', communicationOwnerRoleId)
  }
}

resource stagingMailAccess 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  scope: communicationService
  name: guid(communicationService.id, staging.id, communicationOwnerRoleId)
  properties: {
    principalId: staging.identity.principalId
    principalType: 'ServicePrincipal'
    roleDefinitionId: subscriptionResourceId('Microsoft.Authorization/roleDefinitions', communicationOwnerRoleId)
  }
}

// A managed certificate needs the hostname bound first, and the binding can
// only use the certificate once it exists, so TLS is enabled in a module.
resource hostname 'Microsoft.Web/sites/hostNameBindings@2024-04-01' = if (!empty(customDomain)) {
  parent: app
  name: customDomain
  properties: {
    siteName: app.name
    hostNameType: 'Verified'
    customHostNameDnsRecordType: 'CName'
  }
}

resource certificate 'Microsoft.Web/certificates@2024-04-01' = if (!empty(customDomain)) {
  name: '${appName}-${customDomain}'
  location: location
  properties: {
    serverFarmId: plan.id
    canonicalName: customDomain
  }
  dependsOn: [hostname]
}

module tls 'tls.bicep' = if (!empty(customDomain)) {
  name: 'tls'
  params: {
    appName: app.name
    hostname: customDomain
    thumbprint: certificate!.properties.thumbprint
  }
}

output mailDnsRecords object = mailDomain.properties.verificationRecords

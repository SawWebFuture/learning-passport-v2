param location string = resourceGroup().location
param userAssignedIdentityName string
param acrName string

resource rgContributor 'Microsoft.Authorization/roleDefinitions@2022-04-01' existing = {
  name: 'b24988ac-6180-42a0-ab88-20f7382dd24c'
}

resource storageFileDataPrivilegedContributor 'Microsoft.Authorization/roleDefinitions@2022-04-01' existing = {
  name: '69566ab7-960f-475b-8e7c-b3118f30c6bd'
}

resource keyVaultContributor 'Microsoft.Authorization/roleDefinitions@2022-04-01' existing = {
  name: 'f25e0fa2-a7c8-4377-a976-54943a77a395'
}

resource acrPull 'Microsoft.Authorization/roleDefinitions@2022-04-01' existing = {
  name: '7f951dda-4ed3-4680-a7ca-43fe172d538d'
}

resource acr 'Microsoft.ContainerRegistry/registries@2023-07-01' existing = {
  name: acrName
}

resource serviceBusDataReceiver 'Microsoft.Authorization/roleDefinitions@2022-04-01' existing = {
  name: '4f6d3b9b-027b-4f4c-9142-0e5a2a2247e0' // Service Bus Data Reader role definition ID
}

resource serviceBusDataSender 'Microsoft.Authorization/roleDefinitions@2022-04-01' existing = {
  name: '69a216fc-b8fb-44d8-bc22-1f3c2cd27a39' // Service Bus Data Sender role definition ID
}

resource deploymentScriptIdentity 'Microsoft.ManagedIdentity/userAssignedIdentities@2023-01-31' = {
  name: userAssignedIdentityName
  location: location
}

resource rgContributorAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(resourceGroup().id, deploymentScriptIdentity.id, rgContributor.id)
  properties: {
    roleDefinitionId: rgContributor.id
    principalId: deploymentScriptIdentity.properties.principalId
    principalType: 'ServicePrincipal'
  }
}

resource fileShareDataContributorAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(resourceGroup().id, deploymentScriptIdentity.id, storageFileDataPrivilegedContributor.id)
  properties: {
    roleDefinitionId: storageFileDataPrivilegedContributor.id
    principalId: deploymentScriptIdentity.properties.principalId    
    principalType: 'ServicePrincipal'
  }
}

resource keyVaultContributorAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(resourceGroup().id, deploymentScriptIdentity.id, keyVaultContributor.id)
  properties: {
    principalId: deploymentScriptIdentity.properties.principalId
    roleDefinitionId: keyVaultContributor.id
    principalType: 'ServicePrincipal'
  }
}

resource acrPullAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(resourceGroup().id, deploymentScriptIdentity.id, acrPull.id)
  scope: acr
  properties: {
    principalId: deploymentScriptIdentity.properties.principalId
    roleDefinitionId: acrPull.id
    principalType: 'ServicePrincipal'
  }
}

resource serviceBusDataReceiverAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(resourceGroup().id, deploymentScriptIdentity.id, serviceBusDataReceiver.id)
  properties: {
    roleDefinitionId: serviceBusDataReceiver.id
    principalId: deploymentScriptIdentity.properties.principalId
    principalType: 'ServicePrincipal'
  }
}

resource serviceBusDataSenderAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(resourceGroup().id, deploymentScriptIdentity.id, serviceBusDataSender.id)
  properties: {
    roleDefinitionId: serviceBusDataSender.id
    principalId: deploymentScriptIdentity.properties.principalId
    principalType: 'ServicePrincipal'
  }
}

output identityName string = deploymentScriptIdentity.name
output identityObjectId string = deploymentScriptIdentity.properties.principalId
output identityTenantId string = deploymentScriptIdentity.properties.tenantId
output identityResourceId string = deploymentScriptIdentity.id
output identityClientId string = deploymentScriptIdentity.properties.clientId

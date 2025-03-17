param location string
param userAssignedIdentityName string

resource rgContributor 'Microsoft.Authorization/roleDefinitions@2022-04-01' existing = {
  name: 'b24988ac-6180-42a0-ab88-20f7382dd24c'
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

output identityName string = deploymentScriptIdentity.name
output identityObjectId string = deploymentScriptIdentity.properties.clientId
output identityTenantId string = deploymentScriptIdentity.properties.tenantId
output identityPrincipalId string = deploymentScriptIdentity.properties.principalId
output identityResourceId string = deploymentScriptIdentity.id

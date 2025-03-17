param containerRegistryName string
param managedIdentityPrincipalId string

resource containerRegistry 'Microsoft.ContainerRegistry/registries@2023-11-01-preview' existing = {
  name: containerRegistryName
}

resource roleDefinition_AcrPull 'Microsoft.Authorization/roleDefinitions@2022-05-01-preview' existing = {
  name: '7f951dda-4ed3-4680-a7ca-43fe172d538d'
}

resource roleAssignmentContainerRegistry 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(managedIdentityPrincipalId, containerRegistry.id)
  scope: containerRegistry
  properties: {
    principalId: managedIdentityPrincipalId
    roleDefinitionId: roleDefinition_AcrPull.id
    principalType: 'ServicePrincipal'
  }
}

output loginServer string = containerRegistry.properties.loginServer

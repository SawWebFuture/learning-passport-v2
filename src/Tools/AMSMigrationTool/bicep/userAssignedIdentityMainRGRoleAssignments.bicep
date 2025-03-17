param userAssignedIdentity {
  identityResourceId: string
  identityPrincipalId: string
  identityTenantId: string
  identityObjectId: string
}

resource mediaServicesOperator 'Microsoft.Authorization/roleDefinitions@2022-05-01-preview' existing = {
  name: 'e4395492-1534-4db2-bedf-88c14621589c'
}

resource mediaServicesOperatorAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(resourceGroup().id, userAssignedIdentity.identityResourceId, mediaServicesOperator.id)
  properties: {
    principalId: userAssignedIdentity.identityPrincipalId
    roleDefinitionId: mediaServicesOperator.id
    principalType: 'ServicePrincipal'
  }
}

resource reader 'Microsoft.Authorization/roleDefinitions@2022-05-01-preview' existing = {
  name: 'acdd72a7-3385-48ef-bd42-f606fba81ae7'
}

resource readerAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(resourceGroup().id, userAssignedIdentity.identityResourceId, reader.id)
  properties: {
    principalId: userAssignedIdentity.identityPrincipalId
    roleDefinitionId: reader.id
    principalType: 'ServicePrincipal'
  }
}

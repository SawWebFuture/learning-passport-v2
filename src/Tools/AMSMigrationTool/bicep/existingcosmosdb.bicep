param resourceNamePrefix string
param containerAppEnvironmentSubnetId string
param cosmosDbName string
param managedIdentityResourceId string
param managedIdentityPrincipalId string


// contribute role definition
resource rgContributor 'Microsoft.Authorization/roleDefinitions@2022-04-01' existing = {
  name: 'b24988ac-6180-42a0-ab88-20f7382dd24c'
}

// contribute role assignment to the rg of the existing cosmos db
resource rgContributorAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' =  {
  name: guid(resourceGroup().id, managedIdentityResourceId, rgContributor.id)
  properties: {
    roleDefinitionId: rgContributor.id
    principalId: managedIdentityPrincipalId
    principalType: 'ServicePrincipal'
  }
}

resource deploymentScript 'Microsoft.Resources/deploymentScripts@2020-10-01' =  {
  name: '${resourceNamePrefix}-get-existing-vnet-rules'
  location: resourceGroup().location
  kind: 'AzureCLI'
  identity: {
    type: 'UserAssigned'
    userAssignedIdentities: {
      '${managedIdentityResourceId}': {}
    }
  }
  properties: {
    azCliVersion: '2.61.0'
    retentionInterval: 'P1D'
    scriptContent: '''
    # Login to Azure using managed identity
    az login --identity

    az cosmosdb network-rule add --subnet $1 --name $2 --resource-group $3
    '''
    arguments: '${containerAppEnvironmentSubnetId} ${cosmosDbName} ${resourceGroup().name}'
  }
}

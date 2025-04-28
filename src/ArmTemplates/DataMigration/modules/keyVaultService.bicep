param dataFactoryName string

resource dataFactory 'Microsoft.DataFactory/factories@2018-06-01' existing = {
  name: dataFactoryName
}

resource keyVaultLinkedService 'Microsoft.DataFactory/factories/linkedservices@2018-06-01' = {
  parent: dataFactory
  name: 'KeyVaultService'
  properties: {
    type: 'AzureKeyVault'
    typeProperties: {
      baseUrl: '@{linkedService().vaultBaseUrl}'
    }
    parameters: {
      vaultBaseUrl: {
        type: 'String'
      }
    }
  }
}

output linkedServiceName string = keyVaultLinkedService.name

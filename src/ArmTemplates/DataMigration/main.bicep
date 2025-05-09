param dataFactoryName string

module variables 'modules/columnMappings.bicep' = {
  name: 'VariablesModule'
}

// ADF resource
resource dataFactory 'Microsoft.DataFactory/factories@2018-06-01' = {
  name: dataFactoryName
  location: resourceGroup().location
  identity: {
    type: 'SystemAssigned'
  }
}

module keyvault 'modules/keyvault.bicep' = {
  name: 'KeyVaultModule'
  params: {
    dataFactoryIdentityObjectId: dataFactory.identity.principalId
    dataFactoryIdentityTenantId: dataFactory.identity.tenantId
    keyVaultName: take('${toLower(dataFactoryName)}-kv-${take(uniqueString(resourceGroup().name, toLower(dataFactoryName)), 10)}', 24)
  }
}

// linked services
module keyVaultLinkedService 'modules/keyVaultService.bicep' = {
  name: 'KeyVaultServiceModule'
  params: {
    dataFactoryName: dataFactory.name
  }
}

module blobLinkedService 'modules/blobService.bicep' = {
  name: 'BlobServiceModule'
  params: {
    dataFactoryName: dataFactory.name
    keyVaultLinkedServiceName: keyVaultLinkedService.outputs.linkedServiceName
  }
}

module tableLinkedService 'modules/tableService.bicep' = {
  name: 'TableServiceModule'
  params: {
    dataFactoryName: dataFactory.name
    keyVaultLinkedServiceName: keyVaultLinkedService.outputs.linkedServiceName
  }
}

module sqlLinkedService 'modules/sqlService.bicep' = {
  name: 'SqlServiceModule'
  params: {
    dataFactoryName: dataFactory.name
    keyVaultLinkedServiceName: keyVaultLinkedService.outputs.linkedServiceName
  }
}
// linked services

// datasets
module binaryDataset 'modules/binaryDataset.bicep' = {
  name: 'BinaryDatasetModule'
  params: {
    dataFactoryName: dataFactory.name
    linkedServiceName: blobLinkedService.outputs.linkedServiceName
  }
}

module sqlDataset 'modules/sqlDataset.bicep' = {
  name: 'SqlDatasetModule'
  params: {
    dataFactoryName: dataFactory.name
    linkedServiceName: sqlLinkedService.outputs.linkedServiceName
  }
}

module tableDataset 'modules/tableDataset.bicep' = {
  name: 'TableDatasetModule'
  params: {
    dataFactoryName: dataFactory.name
    linkedServiceName: tableLinkedService.outputs.linkedServiceName
  }
}
// datasets

// pipelines
module blobCopyPipeline 'modules/blobCopy.bicep' = {
  name: 'BlobCopyPipelineModule'
  params: {
    dataFactoryName: dataFactory.name
    datasetName: binaryDataset.outputs.datasetName
  }
}

module tableCopyPipeline 'modules/tableCopy.bicep' = {
  name: 'TableCopyPipelineModule'
  params: {
    dataFactoryName: dataFactory.name
    datasetName: tableDataset.outputs.datasetName
  }
}

module sqlCopyPipeline 'modules/sqlCopy.bicep' = {
  name: 'SqlCopyPipelineModule'
  params: {
    dataFactoryName: dataFactory.name
    datasetName: sqlDataset.outputs.datasetName
    columnMappings: variables.outputs.columnMappings
  }
}

module urlMigrationPipeline 'modules/urlMigration.bicep' = {
  name: 'UrlMigrationPipelineModule'
  params: {
    dataFactoryName: dataFactory.name
    sqlLinkedServiceName: sqlLinkedService.outputs.linkedServiceName 
  }
}

module mainPipeline 'modules/mainPipeline.bicep' = {
  name: 'MainPipelineModule'
  params: {
    blobCopyPipelineName: blobCopyPipeline.outputs.pipelineName
    dataFactoryName: dataFactory.name
    sqlCopyPipelineName: sqlCopyPipeline.outputs.pipelineName
    sqlDatasetName: sqlDataset.outputs.datasetName
    sqlLinkedServiceName: sqlLinkedService.outputs.linkedServiceName
    tableCopyPipelineName: tableCopyPipeline.outputs.pipelineName
    urlMigrationPipelineName: urlMigrationPipeline.outputs.pipelineName
  }
}
// pipelines

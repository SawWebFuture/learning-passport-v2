param location string = resourceGroup().location
param utcValue string = utcNow()
param deploymentScriptIdentityName string
param acrName string
param subnetId string
param storageAccountName string

param imageName string
param imageTag string

@secure()
@description('ffmpeg binary URL')
param binaryUrl string

@secure()
@description('Encoder job package URL')
param encoderJobPackageUrl string

resource dsUserAssignedIdentity 'Microsoft.ManagedIdentity/userAssignedIdentities@2023-01-31' existing = {
  name: deploymentScriptIdentityName
}

resource encoderImageDeploymentScript 'Microsoft.Resources/deploymentScripts@2023-08-01' = {
  name: 'encoder-image-build'
  location: location
  kind: 'AzureCLI'
  identity: {
    type: 'UserAssigned'
    userAssignedIdentities: {
      '${dsUserAssignedIdentity.id}': {}
    }
  }
  properties: {
    forceUpdateTag: utcValue
    storageAccountSettings: {
      storageAccountName: storageAccountName
    }
    containerSettings: {
      subnetIds: [
        {
          id: subnetId
        }
      ]
    }
    azCliVersion: '2.60.0'
    timeout: 'PT1H'
    retentionInterval: 'P1D'
    scriptContent: loadTextContent('encoderimagebuild.sh') // [WARNING]: loadTextContent() has maximum character limit of 131072
    arguments: '${acrName} ${imageName} ${imageTag}'
    environmentVariables: [
      {
        name: 'BINARY_URL'
        value: binaryUrl
      }
      {
        name: 'CONTEXT_URL'
        value: encoderJobPackageUrl
      }
    ]
  }
}

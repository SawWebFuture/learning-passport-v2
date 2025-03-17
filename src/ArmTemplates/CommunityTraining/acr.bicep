param location string = resourceGroup().location
param portalName string

var acrName = take('${toLower(replace(portalName, '-', ''))}cr${uniqueString(resourceGroup().id, toLower(portalName))}', 16)

resource acr 'Microsoft.ContainerRegistry/registries@2023-07-01' = {
  name: acrName
  location: location
  sku: {
    name: 'Basic'
  }
}

output containerRegistryName string = acr.name

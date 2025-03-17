param frontdoorProfileName string

resource fdProfile 'Microsoft.Cdn/profiles@2024-09-01' = {
  name: frontdoorProfileName
  location: 'Global'
  tags: {}
  sku: {
    name: 'Standard_AzureFrontDoor'
  }
  properties: {
    originResponseTimeoutSeconds: 240
  }
}

output fdProfileName string = fdProfile.name

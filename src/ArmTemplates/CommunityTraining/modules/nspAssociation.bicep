param location string
@description('The name of the NSP.')
param networkSecurityPerimeterName string

@description('The name of the NSP Profile.')
param profileName string = 'defaultProfile'

@description('The resource id of the resource to associate.')
param passResourceId string

@description('The name of the association corresponding to resource.')
param resourceAssociationName string = 'association-${substring(passResourceId,(lastIndexOf(passResourceId,'/')+1))}'
@description('The association mode.')
param associationMode string = 'Learning'

resource networkSecurityPerimeter 'Microsoft.Network/networkSecurityPerimeters@2024-06-01-preview' existing = {
  name: networkSecurityPerimeterName
}

resource networkSecurityPerimeterName_profile 'Microsoft.Network/networkSecurityPerimeters/profiles@2024-06-01-preview' existing = {
  name: profileName
  parent: networkSecurityPerimeter
}

resource networkSecurityPerimeterName_resourceAssociation 'Microsoft.Network/networkSecurityPerimeters/resourceAssociations@2024-06-01-preview' = {
  parent: networkSecurityPerimeter
  name: resourceAssociationName
  location: location
  properties: {
    privateLinkResource: {
      id: passResourceId
    }
    profile: {
      id: networkSecurityPerimeterName_profile.id
    }
    accessMode: associationMode
  }
  dependsOn: [
    networkSecurityPerimeterName_profile
  ]
}
output nspAssociationId string = networkSecurityPerimeterName_resourceAssociation.id
output nspAssociationName string = networkSecurityPerimeterName_resourceAssociation.name
output nspAssociationPrivateLinkResourceId string = networkSecurityPerimeterName_resourceAssociation.properties.privateLinkResource.id
output nspAssociationProfileId string = networkSecurityPerimeterName_resourceAssociation.properties.profile.id

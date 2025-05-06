param location string
param networkSecurityPerimeterName string
param profileName string = 'defaultProfile'
param passResourceId string
param resourceAssociationName string = 'association-${substring(passResourceId,(lastIndexOf(passResourceId,'/')+1))}'
param associationMode string = 'Learning'

resource networkSecurityPerimeter 'Microsoft.Network/networkSecurityPerimeters@2024-06-01-preview' existing = {
  name: networkSecurityPerimeterName
}

resource networkSecurityPerimeterProfile 'Microsoft.Network/networkSecurityPerimeters/profiles@2024-06-01-preview' existing = {
  name: profileName
  parent: networkSecurityPerimeter
}

resource networkSecurityPerimeterResourceAssociation 'Microsoft.Network/networkSecurityPerimeters/resourceAssociations@2024-06-01-preview' = {
  parent: networkSecurityPerimeter
  name: resourceAssociationName
  location: location
  properties: {
    privateLinkResource: {
      id: passResourceId
    }
    profile: {
      id: networkSecurityPerimeterProfile.id
    }
    accessMode: associationMode
  }
  dependsOn: [
    networkSecurityPerimeterProfile
  ]
}
output nspAssociationId string = networkSecurityPerimeterResourceAssociation.id
output nspAssociationName string = networkSecurityPerimeterResourceAssociation.name
output nspAssociationPrivateLinkResourceId string = networkSecurityPerimeterResourceAssociation.properties.privateLinkResource.id
output nspAssociationProfileId string = networkSecurityPerimeterResourceAssociation.properties.profile.id

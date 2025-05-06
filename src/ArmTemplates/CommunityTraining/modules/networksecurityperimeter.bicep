param location string
param networkSecurityPerimeterName string 
param profileName string
param currentSubscriptionId string = '/subscriptions/${subscription().subscriptionId}'

resource networkSecurityPerimeter 'Microsoft.Network/networkSecurityPerimeters@2024-06-01-preview' = {
  name: networkSecurityPerimeterName
  location: location
  properties: {}
}

resource networkSecurityPerimeterProfile 'Microsoft.Network/networkSecurityPerimeters/profiles@2024-06-01-preview' = {
  name: profileName
  parent: networkSecurityPerimeter
  location: location
  properties: {}
}

resource networkSecurityPerimeterProfileAllowSub 'Microsoft.Network/networkSecurityPerimeters/profiles/accessRules@2024-06-01-preview' = {
  parent: networkSecurityPerimeterProfile
  name: 'AllowSub'
  properties: {
    direction: 'Inbound'
    addressPrefixes: []
    fullyQualifiedDomainNames: []
    subscriptions: [
      {
        id: currentSubscriptionId
      }
    ]
  }
}

output networkSecurityPerimeterId string = networkSecurityPerimeter.id
output profileId string = networkSecurityPerimeterProfile.id
output profileName string = networkSecurityPerimeterProfile.name


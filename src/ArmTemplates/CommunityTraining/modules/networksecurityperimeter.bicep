param location string
param networkSecurityPerimeterName string 
param profileName string
param currentSubscriptionId string = '/subscriptions/${subscription().subscriptionId}'

resource networkSecurityPerimeter 'Microsoft.Network/networkSecurityPerimeters@2024-06-01-preview' = {
  name: networkSecurityPerimeterName
  location: location
  properties: {}
}

resource networkSecurityPerimeterName_profile 'Microsoft.Network/networkSecurityPerimeters/profiles@2024-06-01-preview' = {
  name: profileName
  parent: networkSecurityPerimeter
  location: location
  properties: {}
}

resource networkSecurityPerimeterName_profile_AllowSub 'Microsoft.Network/networkSecurityPerimeters/profiles/accessRules@2024-06-01-preview' = {
  parent: networkSecurityPerimeterName_profile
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

resource networkSecurityPerimeterName_profile_AlloIP_Query 'Microsoft.Network/networkSecurityPerimeters/profiles/accessRules@2024-06-01-preview' = {
  parent: networkSecurityPerimeterName_profile
  name: 'AlloIP_Query'
  properties: {
    direction: 'Inbound'
    addressPrefixes: [
      '122.171.23.150/32'
    ]
    fullyQualifiedDomainNames: []
    subscriptions: []
  }
}

resource networkSecurityPerimeterName_profile_AllowedIPRange 'Microsoft.Network/networkSecurityPerimeters/profiles/accessRules@2024-06-01-preview' = {
  parent: networkSecurityPerimeterName_profile
  name: 'AllowedIPRange'
  properties: {
    direction: 'Inbound'
    addressPrefixes: [
      '100.79.216.36/32'
      '49.37.133.223/32'
      '49.37.135.125/32'
      '114.29.224.66/32'
      '114.29.224.53/32'
      '49.37.133.143/32'
      '169.254.169.254/32'
      '13.106.4.96/27'
      '13.106.78.32/27'
      '13.106.174.32/27'
      '13.106.174.128/26'
      '157.58.216.64/26'
      '167.220.249.128/26'
      '194.69.119.64/26'
      '207.68.130.64/26'
      '207.68.190.32/27'
      '4.194.0.0/16'
    ]
    fullyQualifiedDomainNames: []
    subscriptions: []
  }
}

resource networkSecurityPerimeterName_profile_AllowIP 'Microsoft.Network/networkSecurityPerimeters/profiles/accessRules@2024-06-01-preview' = {
  parent: networkSecurityPerimeterName_profile
  name: 'AllowIP'
  properties: {
    direction: 'Inbound'
    addressPrefixes: [
      '103.89.0.0/32'
      '152.59.170.169/32'
      '167.220.0.0/32'
      '122.171.0.0/32'
      '49.0.0.0/32'
      '136.226.0.0/32'
      '103.6.0.0/32'
      '121.46.0.0/32'
      '152.58.0.0/32'
      '106.213.0.0/32'
      '49.37.0.0/32'
      '1.38.0.0/32'
    ]
    fullyQualifiedDomainNames: []
    subscriptions: []
  }
}

resource networkSecurityPerimeterName_profile_AllowIPQuery 'Microsoft.Network/networkSecurityPerimeters/profiles/accessRules@2024-06-01-preview' = {
  parent: networkSecurityPerimeterName_profile
  name: 'AllowIPQuery'
  properties: {
    direction: 'Inbound'
    addressPrefixes: [
      '49.205.249.147/32'
    ]
    fullyQualifiedDomainNames: []
    subscriptions: []
  }
}

output networkSecurityPerimeterId string = networkSecurityPerimeter.id
output profileId string = networkSecurityPerimeterName_profile.id
output profileName string = networkSecurityPerimeterName_profile.name


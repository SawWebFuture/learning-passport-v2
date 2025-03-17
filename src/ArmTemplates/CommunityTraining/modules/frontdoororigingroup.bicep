param frontdoorProfileName string
param appServiceDomainName string
param storageAccountName string

resource frontDoorProfile 'Microsoft.Cdn/profiles@2024-09-01' existing = {
  name: frontdoorProfileName
}

resource webappOriginGroup 'Microsoft.Cdn/profiles/originGroups@2024-09-01' = {
  parent: frontDoorProfile
  name: 'WebappOriginGroup'
  properties: {
    loadBalancingSettings: {
      sampleSize: 4
      successfulSamplesRequired: 3
      additionalLatencyInMilliseconds: 50
    }
    healthProbeSettings: {
      probePath: '/'
      probeRequestType: 'HEAD'
      probeProtocol: 'Https'
      probeIntervalInSeconds: 100
    }
    trafficRestorationTimeToHealedOrNewEndpointsInMinutes: null
    sessionAffinityState: 'Disabled'
  }

  resource defaultOrigin 'origins@2024-09-01' = {
    name: 'WebApp'
    properties: {
      hostName: appServiceDomainName
      httpPort: 80
      httpsPort: 443
      originHostHeader: appServiceDomainName
      priority: 1
      weight: 1000
      enforceCertificateNameCheck: true
      sharedPrivateLinkResource: null
      enabledState: 'Enabled'
    }
  }
}

resource storageOriginGroup 'Microsoft.Cdn/profiles/originGroups@2024-09-01' = {
  parent: frontDoorProfile
  name: 'StorageOriginGroup'
  properties: {
    loadBalancingSettings: {
      sampleSize: 4
      successfulSamplesRequired: 3
      additionalLatencyInMilliseconds: 50
    }
    healthProbeSettings: {
      probePath: '/'
      probeRequestType: 'HEAD'
      probeProtocol: 'Https'
      probeIntervalInSeconds: 100
    }
    trafficRestorationTimeToHealedOrNewEndpointsInMinutes: null
    sessionAffinityState: 'Disabled'
  }

  resource defaultOrigin 'origins@2024-09-01' = {
    name: 'WebApp'
    properties: {
      hostName: '${storageAccountName}.blob.${environment().suffixes.storage}'
      httpPort: 80
      httpsPort: 443
      originHostHeader: '${storageAccountName}.blob.${environment().suffixes.storage}'
      priority: 1
      weight: 1000
      enforceCertificateNameCheck: true
      sharedPrivateLinkResource: null
      enabledState: 'Enabled'
    }
  }
}

output webappOriginGroupResourceId string = webappOriginGroup.id
output storageOriginGroupResourceId string = storageOriginGroup.id

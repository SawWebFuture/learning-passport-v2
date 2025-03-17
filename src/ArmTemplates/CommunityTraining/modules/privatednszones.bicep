param vnetId string

var redisDnsZoneName = 'privatelink.redis.cache.windows.net'

resource redisPrivateDnsZone 'Microsoft.Network/privateDnsZones@2020-06-01' = {
  name: redisDnsZoneName
  location: 'global'
  properties: {}
}

resource redisPrivateDnsZoneLink 'Microsoft.Network/privateDnsZones/virtualNetworkLinks@2020-06-01' = {
  parent: redisPrivateDnsZone
  name: guid(redisDnsZoneName, vnetId)
  location: 'global'
  properties: {
    registrationEnabled: false
    virtualNetwork: {
      id: vnetId
    }
  }
}

output privateDnsZoneIds object = {
  redis: redisPrivateDnsZone.id
}




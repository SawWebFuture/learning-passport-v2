param location string = resourceGroup().location
param redisCacheName string
param redisCacheSubnetId string
param redisPrivateDnsZoneId string

var redisChachePrivateEndpointName = '${redisCacheName}-pe'

resource azRedisCache 'Microsoft.Cache/redis@2023-04-01' = {
  name: redisCacheName
  location: location
  properties: {
    enableNonSslPort: false
    minimumTlsVersion: '1.3'
    sku: {
      name: 'Standard'
      capacity: 1
      family: 'C'
    }
    publicNetworkAccess: 'Disabled'
  }
  zones: []
}

resource redisCachePrivateEndpoint 'Microsoft.Network/privateEndpoints@2021-05-01' = {
  name: redisChachePrivateEndpointName
  location: location
  properties: {
    subnet: {
      id: redisCacheSubnetId
    }
    customNetworkInterfaceName: '${redisChachePrivateEndpointName}-nic'
    privateLinkServiceConnections: [
      {
        name: redisChachePrivateEndpointName
        properties: {
          privateLinkServiceId: azRedisCache.id
          groupIds: [
            'redisCache'
          ]
        }
      }
    ]
  }
}

resource dnsZoneGroup 'Microsoft.Network/privateEndpoints/privateDnsZoneGroups@2021-08-01' = {
  parent: redisCachePrivateEndpoint
  name: 'default'
  properties: {
    privateDnsZoneConfigs: [
      {
        name: 'privatelink-redis-cache-windows-net'
        properties: {
          privateDnsZoneId: redisPrivateDnsZoneId
        }
      }
    ]
  }
}

output redisCache object = azRedisCache

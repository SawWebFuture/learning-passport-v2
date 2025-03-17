param frontdoorProfileName string
param frontdoorEndpointName string
param webappOriginGroupResourceId string
param storageOriginGroupResourceId string

resource frontDoorProfile 'Microsoft.Cdn/profiles@2024-09-01' existing = {
  name: frontdoorProfileName
}

resource webAppRuleSet 'Microsoft.Cdn/profiles/ruleSets@2024-09-01' = {
  parent: frontDoorProfile
  name: 'WebAppRuleSet'

  resource disableApiCacheRule 'rules' = {
    name: 'disableApiCache'
    properties: {
      order: 100
      conditions: [
        {
          name: 'UrlPath'
          parameters: {
            typeName: 'DeliveryRuleUrlPathMatchConditionParameters'
            operator: 'BeginsWith'
            negateCondition: false
            matchValues: [
              'api/'
            ]
            transforms: [
              'Lowercase'
            ]
          }
        }
      ]
      actions: [
        {
          name: 'RouteConfigurationOverride'
          parameters: {
            typeName: 'DeliveryRuleRouteConfigurationOverrideActionParameters'
            cacheConfiguration: null
            originGroupOverride: null
          }
        }
      ]
      matchProcessingBehavior: 'Stop'
    }
  }

  resource storageUrlRewriteRule 'rules' = {
    name: 'StorageUrlRewrite'
    properties: {
      order: 101
      conditions: [
        {
          name: 'UrlPath'
          parameters: {
            typeName: 'DeliveryRuleUrlPathMatchConditionParameters'
            operator: 'BeginsWith'
            negateCondition: false
            matchValues: [
              'storage/'
            ]
            transforms: [
              'Lowercase'
            ]
          }
        }
      ]
      actions: [
        {
          name: 'UrlRewrite'
          parameters: {
            typeName: 'DeliveryRuleUrlRewriteActionParameters'
            sourcePattern: '/storage/'
            destination: '/'
            preserveUnmatchedPath: true
          }
        }
        {
          name: 'RouteConfigurationOverride'
          parameters: {
            typeName: 'DeliveryRuleRouteConfigurationOverrideActionParameters'
            cacheConfiguration: {
              isCompressionEnabled: 'Enabled'
              queryStringCachingBehavior: 'UseQueryString'
              queryParameters: null
              cacheBehavior: 'OverrideIfOriginMissing'
              cacheDuration: '1.00:00:00'
            }
            originGroupOverride: {
              originGroup: {
                id: storageOriginGroupResourceId
              }
              forwardingProtocol: 'HttpsOnly'
            }
          }
        }
      ]
    }
  }
}

resource frontDoorEndpoint 'Microsoft.Cdn/profiles/afdEndpoints@2024-09-01' = {
  parent: frontDoorProfile
  name: frontdoorEndpointName
  location: 'Global'
  properties: {
    enabledState: 'Enabled'
  }

  resource endpointRoute 'routes@2024-09-01' = {
    name: 'defaultRoute'
    properties: {
      customDomains: []
      originGroup: {
        id: webappOriginGroupResourceId
      }
      originPath: '/'
      ruleSets: [
        {
          id: webAppRuleSet.id
        }
      ]
      supportedProtocols: [
        'Https'
      ]
      patternsToMatch: [
        '/*'
      ]
      forwardingProtocol: 'HttpsOnly'
      linkToDefaultDomain: 'Enabled'
      httpsRedirect: 'Enabled'
      enabledState: 'Enabled'
      cacheConfiguration: {
        queryStringCachingBehavior: 'UseQueryString'
        compressionSettings: {
          isCompressionEnabled: true
          contentTypesToCompress: [
            'application/eot'
            'application/font'
            'application/font-sfnt'
            'application/javascript'
            'application/json'
            'application/opentype'
            'application/otf'
            'application/pkcs7-mime'
            'application/truetype'
            'application/ttf'
            'application/vnd.ms-fontobject'
            'application/xhtml+xml'
            'application/xml'
            'application/xml+rss'
            'application/x-font-opentype'
            'application/x-font-truetype'
            'application/x-font-ttf'
            'application/x-httpd-cgi'
            'application/x-javascript'
            'application/x-mpegurl'
            'application/x-opentype'
            'application/x-otf'
            'application/x-perl'
            'application/x-ttf'
            'font/eot'
            'font/ttf'
            'font/otf'
            'font/opentype'
            'image/svg+xml'
            'text/css'
            'text/csv'
            'text/html'
            'text/javascript'
            'text/js'
            'text/plain'
            'text/richtext'
            'text/tab-separated-values'
            'text/xml'
            'text/x-script'
            'text/x-component'
            'text/x-java-source'
          ]
        }
      }
    }
  }
}

output frontDoorEndpointHostName string = frontDoorEndpoint.properties.hostName

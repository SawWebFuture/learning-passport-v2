param location string = ''
param appServicePlanSku string
param appServicePlanName string

resource appServicePlan 'Microsoft.Web/serverfarms@2022-09-01' = {
  name: appServicePlanName
  location: location
  properties: {
    reserved: false
  }
  sku: {
    name: appServicePlanSku
  }
}

output appServicePlanId string = appServicePlan.id

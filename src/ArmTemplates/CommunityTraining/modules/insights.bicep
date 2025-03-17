param insightsName string
param location string
param workspaceResourceId string

resource insights 'Microsoft.Insights/components@2020-02-02' = {
  name: insightsName
  location: location
  kind: 'web'
  properties: {
    Application_Type: 'web'
    Flow_Type: 'Bluefield'
    WorkspaceResourceId: workspaceResourceId
  }
}

output connectionString string = insights.properties.ConnectionString
output insightsName string = insights.name

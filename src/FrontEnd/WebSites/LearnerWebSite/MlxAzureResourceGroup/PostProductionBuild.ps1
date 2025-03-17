$Getpackageparameter =  get-content -Raw -Path "ProvisionResources.json" | ConvertFrom-Json

# Setting the package uri in provision resources
(($Getpackageparameter.resources | where {$_.Name -eq "[concat(parameters('webSiteName'), '/staging')]"}).resources | where {$_.name -eq 'MSDeploy'}).properties.packageuri = $env:LatestBlobUrl

# Setting the datetime variable
(($Getpackageparameter.variables.DeploymentDateTime = $env:RELEASE_DEPLOYMENT_STARTTIME))

$Getpackageparameter | convertto-json -Depth 100 | Set-Content "ProvisionResources.json" -Force
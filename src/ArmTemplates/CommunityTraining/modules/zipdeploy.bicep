param siteName string
param stagingSlotDeployment bool

@secure()
param packageUrl string

resource zipDeploy 'Microsoft.Web/sites/extensions@2022-09-01' = if (!stagingSlotDeployment) {
  name: '${siteName}/ZipDeploy'
  properties: {
    packageUri: packageUrl
  }
}

resource stagingZipDeploy 'Microsoft.Web/sites/slots/extensions@2022-09-01' = if (stagingSlotDeployment) {
  name: '${siteName}/staging/ZipDeploy'
  properties: {
    packageUri: packageUrl
  }
}

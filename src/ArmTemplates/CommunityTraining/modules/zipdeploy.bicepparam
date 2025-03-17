using 'zipdeploy.bicep'

param siteName = readEnvironmentVariable('PORTAL_NAME', '')
param stagingSlotDeployment = bool(readEnvironmentVariable('IS_STAGING', 'false'))
param packageUrl = readEnvironmentVariable('APP_PACKAGE_URL', '')

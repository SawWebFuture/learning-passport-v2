using 'azuredeployupdate.bicep'

param portalName = readEnvironmentVariable('PORTAL_NAME', '')
param portalAdminEmailAddress = readEnvironmentVariable('PORTAL_ADMIN_EMAIL_ADDRESS', '')

param zipDeployPackageUrl =  readEnvironmentVariable('ZIP_DEPLOY_PACKAGE_URL', '')
param sqlPackageUrl = readEnvironmentVariable('SQL_PACKAGE_URL', '')
param functionAppPackageUrl = readEnvironmentVariable('FUNCTION_APP_PACKAGE_URL', '')
param dacpacUrl = readEnvironmentVariable('DACPAC_URL', '')
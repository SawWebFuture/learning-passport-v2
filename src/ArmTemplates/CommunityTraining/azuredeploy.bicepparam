using 'azuredeploy.bicep'

param trainingPortalName = readEnvironmentVariable('PORTAL_NAME', '')
param portalAdminEmailAddress = readEnvironmentVariable('PORTAL_ADMIN_EMAIL_ADDRESS', '')

param identityType = readEnvironmentVariable('IDENTITY_TYPE', 'AzureADB2C')
param tenantId = readEnvironmentVariable('TENANT_ID', '')
param domainName = readEnvironmentVariable('DOMAIN_NAME', '') 
param clientId = readEnvironmentVariable('CLIENT_ID', '')
param clientSecret = readEnvironmentVariable('CLIENT_SECRET', '')
param authenticationPolicy = readEnvironmentVariable('AUTHENTICATION_POLICY', 'B2C')
param teamsEnabled = false

param appServicePlanSku = readEnvironmentVariable('APP_SERVICE_PLAN_SKU', 'P1v3')
param sqlDatabaseSku = readEnvironmentVariable('SQL_DATABASE_SKU', 'S4')

param zipDeployPackageUrl =  readEnvironmentVariable('ZIP_DEPLOY_PACKAGE_URL', '')
param sqlPackageUrl = readEnvironmentVariable('SQL_PACKAGE_URL', '')
param functionAppPackageUrl = readEnvironmentVariable('FUNCTION_APP_PACKAGE_URL', '')
param dacpacUrl = readEnvironmentVariable('DACPAC_URL', '')
param encoderJobPackageUrl = readEnvironmentVariable('ENCODER_JOB_PACKAGE_URL', '')
param ffmpegBinaryUrl = readEnvironmentVariable('FFMPEG_BINARY_URL', '')

param imageName =  readEnvironmentVariable('IMAGE_NAME', '')
param imageTag =  readEnvironmentVariable('IMAGE_TAG', '')

param networkSecurityPerimeterName = readEnvironmentVariable('NSP_NAME', '')
param nspProfileName = 'defaultProfile'

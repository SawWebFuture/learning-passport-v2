#!/bin/bash

echo -e "\n\n $(date) \n\n------Beginning certificate setup------\n\n"

cd /server/

# Flag to determine whether Certificate Setup script needs to be run or not
# run_script_flag=$RESET_CERTIFICATE

# echo -e $(date) "Checking if the required certificate related files are present..."

# If any of the required certificate files are not found, then setup script needs to be run
# if [ ! -f "certificate.crt" ] || [ ! -f "certificate.key" ] || [ ! -f "password.txt" ] 
# then
# 	echo -e $(date) "One or more certificate related files not found."
# 	run_script_flag="true"
# else
# 	echo -e $(date) "All files present."
# fi

# Check whether script needs to be run
# if [ -z  $run_script_flag ] || [ ! ${run_script_flag,,} = "true" ]
# then
# 	echo -e $(date) "Skipping certificate setup."
# 	exit 0
# fi

# If control reaches here, then script needs to be run.
# Check if jq has been installed
echo -e $(date) "Checking if jq is installed..."
jq --version
if [ $? -ne 0 ]
then
	echo -e $(date) "Error. jq not installed."
	exit 1
else
	echo -e $(date) "jq installed."
fi

# If any of the required service principal details have not been set, then setup script cannot run
echo -e $(date) "Checking for service principal details..."
if [ -z $SERVICE_PRINCIPAL_USERNAME ] || [ -z $SERVICE_PRINCIPAL_TENANTID ] 
then
	echo -e $(date) "Error. One or more service principal details have not been set."
	exit 1
fi

# Check if IMDS token based FIC auth is required for fetching certificate, default is using app secret
echo -e $(date) "Checking for authentication method to fetch certificate..."
if [ "${ENABLE_IMDS_AUTH_CERT_SETUP,,}" = "true" ]
then
	# Fetching IMDS auth token
	API_VERSION="2018-02-01"
	RESOURCE="api://AzureADTokenExchange"
	IMDSAuthResponse=$(curl "http://169.254.169.254/metadata/identity/oauth2/token?api-version=${API_VERSION}&resource=${RESOURCE}" -H "Metadata:true" -s)

	FIC_TOKEN=$(echo $IMDSAuthResponse | jq -r '.access_token')

	echo -e $(date) "Checking for service principal FIC token..."
	if [ -z $FIC_TOKEN ] || [ $token = "null" ]
	then
		echo -e $(date) "Error. Unable to fetch FIC access token."
		exit 1
	fi

	authResponse=$(curl -X POST https://login.microsoftonline.com/$SERVICE_PRINCIPAL_TENANTID/oauth2/v2.0/token -d 'grant_type=client_credentials' -d "client_id=$SERVICE_PRINCIPAL_USERNAME" -d "client_assertion=$FIC_TOKEN" -d "client_assertion_type=urn:ietf:params:oauth:client-assertion-type:jwt-bearer" -d 'scope=https://vault.azure.net/.default')
else
	
	echo -e $(date) "Checking for service principal secret..."
	if [ -z $SERVICE_PRINCIPAL_PASSWORD ]
	then
		echo -e $(date) "Error. Service principal credentials have not been set."
		exit 1
	fi

	authResponse=$(curl -X POST https://login.microsoftonline.com/$SERVICE_PRINCIPAL_TENANTID/oauth2/v2.0/token -d 'grant_type=client_credentials' -d "client_id=$SERVICE_PRINCIPAL_USERNAME" -d "client_secret=$SERVICE_PRINCIPAL_PASSWORD" -d 'scope=https://vault.azure.net/.default')
fi

token=$(echo $authResponse | jq -r '.access_token')

if [ $? -ne 0 ] || [ -z $token ] || [ $token = "null" ]
then
	echo -e $(date) "Error. Unable to login."
	exit 1
else
	echo -e $(date) "Login successful..."
fi

# If any of the required keyvault related variables have not been set, then setup script cannot run
echo -e $(date) "Checking for keyvault variables..."
if [ -z $OFFLINE_CERTIFICATE_NAME ] || [ -z $KEYVAULT_NAME ] 
then
	echo -e $(date) "Error. One or more keyvault related variables have not been set."
	exit 1
fi

# Check if openssl is installed
echo -e $(date) "Checking if OpenSSL is installed..."
openssl version
if [ $? -ne 0 ]
then
	echo -e $(date) "Error. OpenSSL not installed."
	exit 1
else
	echo -e $(date) "OpenSSL installed."
fi

# Check if CERT_KEY_PASSWORD environment variable has been set
if [ -z $CERT_KEY_PASSWORD ]
then
	echo -e $(date) "Error. Certificate private key password is empty."
	exit 1
fi

# Fetch Certificate
certificateResponse=$(curl https://$KEYVAULT_NAME.vault.azure.net/secrets/$OFFLINE_CERTIFICATE_NAME?api-version=7.3 -H "Authorization: Bearer $token")
certError=$(echo $certificateResponse | jq -r '.error')

if [ $? -ne 0 ] || [ -z $certificateResponse ] || [ "$certError" != "null" ]
then
	echo -e $(date) "Error. Unable to download certificate."
	echo -e $(date) "$certError" 
	exit 1
fi

echo -e $(date) "Setting up certificate"

# Extract encrypted private key (.key) file from certificateResponse using CERT_KEY_PASSWORD env variable as the password 
echo $certificateResponse | jq -r ".value" | base64 -d | openssl pkcs12 -nocerts -out certificateKeyDownload.key -passin pass: -passout pass:"$CERT_KEY_PASSWORD"

# Extract .crt file from certificateResponse
echo $certificateResponse | jq -r ".value" | base64 -d | openssl pkcs12 -clcerts -nokeys -out certificateDownload.crt -passin pass:

# If the certificate files are not found or they are of size 0, then exit
if [ ! -s "certificateKeyDownload.key" ] || [ ! -s "certificateDownload.crt" ]  
then
	echo -e $(date) "Error. Unable to setup certificate files."
	exit 1
fi

# Clear any certificate related files
rm -rf /server/pfxcertificate.pfx
rm -rf /server/certificate.crt
rm -rf /server/certificate.key
rm -rf /server/password.txt

mv certificateKeyDownload.key certificate.key
mv certificateDownload.crt certificate.crt

# Create password file and write the password for the encrypted key to this file 
touch password.txt
echo $CERT_KEY_PASSWORD >> password.txt

echo -e "\n\n $(date) \n\n------Certificate import completed------\n\n"
exit 0

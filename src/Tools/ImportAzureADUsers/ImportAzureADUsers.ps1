# Run the following command to install Azure AD preview module for powershell
# Install-Module AzureADPreview

# Login with a tenant member having sufficient access 
Connect-AzureAD

# Get all parameters/columns for each user
Get-AzureADUser -All 1 | Select-Object * | Export-Csv -Encoding UTF8 -NoTypeInformation -Path 'users.csv'
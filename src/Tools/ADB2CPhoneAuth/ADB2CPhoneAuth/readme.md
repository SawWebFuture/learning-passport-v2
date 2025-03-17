# TimerTrigger - PowerShell

The `TimerTrigger` makes it incredibly easy to have your functions executed on a schedule. This sample demonstrates a simple use case of calling your function every 5 minutes.

## How it works

For a `TimerTrigger` to work, you provide a schedule in the form of a [cron expression](https://en.wikipedia.org/wiki/Cron#CRON_expression)(See the link for full details). A cron expression is a string with 6 separate expressions which represent a given schedule via patterns. The pattern we use to represent every 5 minutes is `0 */5 * * * *`. This, in plain text, means: "When seconds is equal to 0, minutes is divisible by 5, for any hour, day of the month, month, day of the week, or year".

## Documentation

* The purpose of this function app is to create a new entry in MCT Phone Auth Cosmos DB, and return the clientId and clientSecret.
* The generated clientId and clientSecret is required to setup PhoneAuth IDP in ADB2C.
* The function app first checks if the clientSecret exists in the keyvault, if the clientSecret exists, it will fetch the phoneAuthClientId from the keyvault and update in `idp:ADB2CPhoneExternalAuthClientId` appsetting.
* Else this function app will call MCT phone auth, which will create a new entry in phone cosmos db, and return the clientId and clientSecret.
    * It will then save it in the client's keyvault.
    * Add the clientId in `idp:ADB2CPhoneExternalAuthClientId` appsetting
    * [Optional] Add the ADB2C Authorization callback URL in `ADB2CCallbackURL` appsetting in the function app, else this step will have to be done manually
* Post completion of this process, the function app resets the `WEBSITE_RUN_FROM_PACKAGE` to Deployment Automation Function
* The customer is expected to fetch the clientId and clientSecret from the keyvault, and add it to adb2c custom idp.

## Steps to be followed by the MCT Team

* Once the function app executes successfully, fetch the PhoneAuth clientId from `idp:ADB2CPhoneExternalAuthClientId` residing in customer's function app setting
* Query the PhoneAuthCosmos DB with the clientId.
* Add the reply url if it does not contains the ADB2C Authorization callback URL, it will be in the format `https://your-tenant-name.b2clogin.com/your-tenant-name.onmicrosoft.com/oauth2/authresp` 
  * Authorization callback URL will be shared by the customer.
  * Alternatively this can be done by setting ADB2C Authorization callback URL in `ADB2CCallbackURL` appsetting in the function app, as mentioned above.
* Post this configuration, inform the customer to go fetch the clientId and clientSecret from keyvault, and add it to adb2c custom idp.

## Steps to be followed by the Customer

* The customer first needs to fetch the following secrets from keyvault [Add steps to fetch secrets from keyvault]
  * `PhoneExternalAuthClientId` : ClientId for Phone Auth
  * `PhoneExternalAuthClientSecret` : ClientSecret for Phone Auth
* Switch to ADB2C directory and go to https://portal.azure.com/#blade/Microsoft_AAD_B2CAdmin/TenantManagementMenuBlade/IdentityProviders to configure, the phone auth custom IDP.
* Click on `+ New OpenID Connect provider` and add the following params
    * `Name` : Give a user friendly name, example MCT Phone
    * `Metadata url` : Enter `https://phoneverification.azurefd.net/.well-known/openid-configuration`
    * `Client ID` : Enter the value of ClientId fetched in the previous step from keyvault.
    * `Client secret`: Enter the value of ClientSecret fetched in the previous step from keyvault.
    * `Scope` : Enter `openid offline_access`
    * `Response type` : Enter `code`
    * `Response Method` : Enter `form_post`
    * `Domain Hint` : Leave empty
    * `User ID` : Enter `sub`
    * `Display name` : Enter `sub`
    * `Given name` : Enter `given_name`
    * `Surname` : Enter `family_name`
    * `Email` : Enter `email`
* Save the settings and go to the `User flows` tab
* Select the user flow name given in MCT
* Got to `Identity Providers` and select the MCT Phone Auth Identity Provider and save.
* Phone is succesfully configured
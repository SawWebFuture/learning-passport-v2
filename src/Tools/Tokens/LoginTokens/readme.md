# Debug login issues

## What ?
This console application can be used to debug Azure Active Directory login issues. 

One of the major time-taking issues currently is how to debug the login process or view a sample token when the the MCT login process is itself broken. This console application can be used to validate all the Azure AD settings like Client-Id, Client-Secret etc. 

In addition to that, the console application prints the corresponding tokens along with the claims present in the token. This output can be used to check whether some required information is missing in the tokens. 

The above process can be achieved to some length using logs, but this helps in a more real time customer debugging scenarios.

## How to run ?

Before running the console application, add a new reply url "https://login.live.com/oauth20_desktop.srf" to the Azure Active Directory application.

1) Run the 'exe' file for the project.
2) Initially the application asks for 3 parameters: ClientId, ClientSecret and TenantId.
3) Thereafter a url is generated. Run the url in the browser, follow the login process, and a url of the format "https://login.live.com/oauth20_desktop.srf?code=CODE_VALUE&session_state=SESSION_STATE" would be visible in the browser. 
4) Copy the value for the 'code' query parameter and paste it in the console application. Press enter.
5) Tokens along with their claims would be visible on the screen.

## Debugging
For any invalid settings or other failures, appropriate exceptions would be visible.
If tokens are correctly formed but the login is still failing, ensure that the Id-Token claims contain at least one of the 'upn' or 'email' claim. If both of these are missing, changes need to done at Azure AD application. Follow the steps for MCT onboarding for Azure AD deployment or contact Azure support.
If at least one of these claims is present but the login is still failing, compare the AD application settings with the settings configured at the Azure App Service.
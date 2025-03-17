// ***********************************************************************
// <copyright file="Program.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
//

namespace LoginTokens
{
    using Microsoft.Identity.Client;
    using System;
    using System.Collections.Generic;
    using System.IdentityModel.Tokens.Jwt;
    using System.Security.Claims;
    using System.Threading.Tasks;

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Initialize application parameters
                ConfidentialClientApplicationOptions applicationOptions = new ConfidentialClientApplicationOptions();
                Console.Write("Please enter ClientId: ");
                applicationOptions.ClientId = Console.ReadLine();
                Console.Write("Please enter ClientSecret: ");
                applicationOptions.ClientSecret = Console.ReadLine();
                Console.Write("Please enter TenantId: ");
                applicationOptions.TenantId = Console.ReadLine();
                applicationOptions.RedirectUri = "https://login.live.com/oauth20_desktop.srf";
                List<string> scopes = new List<string>() { "openid", "profile", string.Concat("api://", applicationOptions.ClientId, "/access_as_user"), "email", "offline_access" };

                // Generate authorization code
                ConfidentialClientApplicationBuilder applicationBuilder = ConfidentialClientApplicationBuilder.CreateWithApplicationOptions(applicationOptions);
                IConfidentialClientApplication clientApplication = applicationBuilder.Build();
                GetAuthorizationRequestUrlParameterBuilder authorizationRequestUrlParameterBuilder = clientApplication.GetAuthorizationRequestUrl(scopes);
                Task<Uri> codeTask = authorizationRequestUrlParameterBuilder.ExecuteAsync();
                codeTask.Wait();
                Uri codeRequestUri = codeTask.Result;
                Console.WriteLine("\n\nCopy the below url and open it in a browser. \nAfter completing the login process, a 'code' would be visible in the query parameters. Get that value and paste it below.\n");
                Console.WriteLine(codeRequestUri.ToString());
                Console.Write("\n\nCode:");

                // Generate token
                string code = Console.ReadLine();
                AcquireTokenByAuthorizationCodeParameterBuilder atacpb = clientApplication.AcquireTokenByAuthorizationCode(new List<string>() { "openid", "profile", "api://" + applicationOptions.ClientId + "/access_as_user", "email", "offline_access" }, code);
                Task<AuthenticationResult> tokenTask = atacpb.ExecuteAsync();
                tokenTask.Wait();
                string accessToken = tokenTask.Result.AccessToken;
                Console.WriteLine(string.Concat("\n\nAccess Token: ", accessToken));
                string idToken = tokenTask.Result.IdToken;
                Console.WriteLine(string.Concat("\n\nID Token: ", idToken));

                // Print access token claims
                Console.WriteLine("\n\nAccess Token claims: ");
                JwtSecurityToken jwtAccessToken = new JwtSecurityToken(accessToken);
                foreach(Claim c in jwtAccessToken.Claims)
                {
                    Console.WriteLine(string.Concat(c.Type, ": ", c.Value));
                }

                // Print ID token claims
                Console.WriteLine("\n\nID Token claims: ");
                JwtSecurityToken jwtIDToken = new JwtSecurityToken(idToken);
                foreach (Claim c in jwtIDToken.Claims)
                {
                    Console.WriteLine(string.Concat(c.Type, ": ", c.Value));
                }

                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine(string.Concat("\n\nException:", ex.ToString()));
                Console.ReadLine();
            }
        }
    }
}
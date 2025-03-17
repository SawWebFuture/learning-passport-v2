using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Azure.Services.AppAuthentication;
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using RestSharp;

namespace Microsoft
{
    public static class SyncADUsers
    {
        private static string GraphAPITokenURL = "https://login.microsoftonline.com/{0}/oauth2/v2.0/token";
        private static string deltaLink = "https://graph.microsoft.com/v1.0/users/delta";
        private static string nextLink = "";
        private static string clientId = "";
        private static string clientSecret = "";
        private static string resourceName = "api://{0}";
        private static string MCT_URL =  "https://{0}/api/v1/users"; 

        [FunctionName("SyncADUsers")]
        public static async Task RunAsync([TimerTrigger("0 0 */12 * * *")] TimerInfo myTimer, ILogger log)
        {
            log.LogInformation($"C# Timer trigger function executed at: {DateTime.Now}");
            log.LogInformation($"Started processing of users, this may take some time...");

            initializeVariables();

            string graphAPIToken = GetGraphAPIToken(GraphAPITokenURL, clientId, clientSecret, log);
            string MSItoken = await GetMSIToken(resourceName, log);

            JObject aadJson = new JObject();
            JObject contact = new JObject();
            HttpStatusCode responseStatus = new HttpStatusCode();
            if (!string.IsNullOrWhiteSpace(deltaLink))
            {
                aadJson = GetAADUsers(deltaLink, graphAPIToken, log);
                contact = ParseAADUsers(aadJson, log);
                responseStatus = MCTAPICall(MCT_URL, MSItoken, contact, log);
                if(responseStatus != HttpStatusCode.NoContent)
                {
                  log.LogInformation($"Error in saving user to MCT with error code :  {responseStatus}");
                  return;
                }
            }

            while (!string.IsNullOrWhiteSpace(nextLink))
            {
                aadJson = GetAADUsers(nextLink, graphAPIToken, log);
                contact = ParseAADUsers(aadJson, log);
                responseStatus = MCTAPICall(MCT_URL, MSItoken, contact, log);
                if (responseStatus != HttpStatusCode.NoContent)
                {
                    log.LogInformation($"Error in saving user to MCT with error code :  {responseStatus}");
                    return;
                }
            }
            log.LogInformation("All users saved to MCT");
        }

        private static void initializeVariables()
        {
           // TODO initialize variables from app settings
        }

        private static string GetGraphAPIToken(string url, string clientId, string clientSecret, ILogger log)
        {
            var client = new RestClient(url);
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            request.AddParameter("client_id", clientId);
            request.AddParameter("scope", "https://graph.microsoft.com/.default");
            request.AddParameter("client_secret", clientSecret);
            request.AddParameter("grant_type", "client_credentials");
            IRestResponse response = client.Execute(request);
            JObject json = JObject.Parse(response.Content);
            return json.GetValue("access_token")?.ToString();
        }

        public static async Task<string> GetMSIToken(string resourceName, ILogger log)
        {
            AzureServiceTokenProvider tokenPovider = new AzureServiceTokenProvider();
            return await tokenPovider.GetAccessTokenAsync(resourceName);
        }
        private static JObject GetAADUsers(string url, string graphAPIToken, ILogger log)
        {
            var aadClient = new RestClient(url);
            aadClient.Timeout = -1;
            var aadRequest = new RestRequest(Method.GET);
            aadRequest.AddHeader("Authorization", "Bearer " + graphAPIToken);
            IRestResponse aadResponse = aadClient.Execute(aadRequest);
            JObject aadJson = JObject.Parse(aadResponse.Content);
            return aadJson;
        }

        private static JObject ParseAADUsers(JObject aadJson, ILogger log)
        {
            deltaLink = aadJson.GetValue("@odata.deltaLink")?.ToString();
            nextLink = aadJson.GetValue("@odata.nextLink")?.ToString();
            JArray values = aadJson["value"] as JArray;
            JArray ContactList = new JArray();
            foreach (var value in values)
            {
                var itemProperties = value.Children<JProperty>();
                var myElement = itemProperties.FirstOrDefault(x => x.Name == "mail");
                if (myElement == null)
                {
                    myElement = itemProperties.FirstOrDefault(x => x.Name == "userPrincipalName");
                }
                if (myElement == null)
                {
                    continue;
                }
                var myElementValue = myElement.Value;
                JObject contact = new JObject();
                contact.Add("contact",myElementValue);
                ContactList.Add(contact);

            }
            JObject users = new JObject();
            users.Add("users", ContactList);
            log.LogInformation(users.ToString());

            return users;
        }

        public static HttpStatusCode MCTAPICall(string MCTURL, string token, JObject body, ILogger log)
        {
            var client = new RestClient(MCTURL);
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("ClientType", "Service");
            request.AddHeader("Authorization", "Bearer " + token);
            request.AddHeader("Content-Type", "application/json");
            request.AddParameter("application/json", body, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            if (response.StatusCode == HttpStatusCode.NoContent)
            {
                log.LogInformation("Users saved to MCT");
            }
            return response.StatusCode;
        } 
    }
}

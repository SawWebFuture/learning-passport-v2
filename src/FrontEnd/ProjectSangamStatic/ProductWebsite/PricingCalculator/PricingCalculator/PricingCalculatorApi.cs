
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using System;
using Microsoft.Azure.WebJobs.Host;
using Newtonsoft.Json;
using PricingCalculator.Helpers;
using PricingCalculator.Models;
using System.Net;
using System.Net.Http;

namespace PricingCalculator
{
    public static class PricingCalculatorApi
    {
        private const string ApplicationJsonContentType = "application/json";

        [FunctionName("calculate")]
        public static HttpResponseMessage Calculate([HttpTrigger(AuthorizationLevel.Anonymous, "get", "post", Route = "pricing")]HttpRequestMessage req, TraceWriter log)
        {
            var query = System.Web.HttpUtility.ParseQueryString(req.RequestUri.Query);
            PricingHelper helper = new PricingHelper();
            _ = req.CreateResponse(HttpStatusCode.BadRequest, "Something went wrong!");
            var totalUsersQueryString = query.Get("totalUsers");
            var monthlyActiveUsersQueryString = query.Get("monthlyActiveUsers");
            var watchedVideosQueryString = query.Get("watchedVideos");
            var numofVideosQueryString = query.Get("numofVideos");
            var tierQueryString = query.Get("tier");
            var organizationTypeQueryString = query.Get("organizationType");

            var zonalRedundancy = query.Get("zonalRedundancy");
            var disasterRecovery = query.Get("disasterRecovery");

            //var appServiceTier = query.Get("appServiceTier");
            //var sqlTier = query.Get("sqlTier");
            HttpResponseMessage response = null;
            if (string.IsNullOrWhiteSpace(totalUsersQueryString))
            {
                response = req.CreateResponse(HttpStatusCode.BadRequest, "Please pass totalUsers on the query string");
            }
            else if (!long.TryParse(totalUsersQueryString, out long totalUsers))
            {
                response = req.CreateResponse(HttpStatusCode.BadRequest, "Please pass valud totalUsers on the query string");
            }
            else if (string.IsNullOrWhiteSpace(monthlyActiveUsersQueryString))
            {
                response = req.CreateResponse(HttpStatusCode.BadRequest, "Please pass monthlyActiveUsers on the query string");
            }
            else if (!long.TryParse(monthlyActiveUsersQueryString, out long monthlyActiveUsers))
            {
                response = req.CreateResponse(HttpStatusCode.BadRequest, "Please pass valid monthlyActiveUsers on the query string");
            }
            else if (string.IsNullOrWhiteSpace(watchedVideosQueryString))
            {
                response = req.CreateResponse(HttpStatusCode.BadRequest, "Please pass watchedVideos on the query string");
            }
            else if (!int.TryParse(watchedVideosQueryString, out int watchedVideos))
            {
                response = req.CreateResponse(HttpStatusCode.BadRequest, "Please pass valid watchedVideos on the query string");
            }
            else if (string.IsNullOrWhiteSpace(numofVideosQueryString))
            {
                response = req.CreateResponse(HttpStatusCode.BadRequest, "Please pass numofVideos on the query string");
            }
            else if (!int.TryParse(numofVideosQueryString, out int numofVideos))
            {
                response = req.CreateResponse(HttpStatusCode.BadRequest, "Please pass valid numofVideos on the query string");
            }
            else if (string.IsNullOrWhiteSpace(tierQueryString))
            {
                response = req.CreateResponse(HttpStatusCode.BadRequest, "Please pass tier on the query string");
            }
            else if (string.IsNullOrWhiteSpace(organizationTypeQueryString))
            {
                response = req.CreateResponse(HttpStatusCode.BadRequest, "Please pass organizationType on the query string");
            }
            else if (string.IsNullOrWhiteSpace(zonalRedundancy))
            {
                response = req.CreateResponse(HttpStatusCode.BadRequest, "Please pass zonalRedundancy on the query string");
            }
            else if (string.IsNullOrWhiteSpace(disasterRecovery))
            {
                response = req.CreateResponse(HttpStatusCode.BadRequest, "Please pass disasterRecovery on the query string");
            }
            else if(disasterRecovery.ToLower() != "true" && disasterRecovery.ToLower() != "false")
            {
                response = req.CreateResponse(HttpStatusCode.BadRequest, "Please pass proper value for disasterRecovery on the query string");
            }
            else
            {
                Enum.TryParse(zonalRedundancy, out Redundancy redundancy);
                bool isDREnabled = disasterRecovery.ToLower() == "true";

                if (response == null)
                {
                    var tier = query.Get("tier");
                    var organizationType = query.Get("organizationType");
                    Enum.TryParse(organizationType, out OrganizationType orgType);
                    CostDetails premium, standard;

                    if (tier.ToLower() == "all")
                    {
                        ApiResponse responseObj = new ApiResponse();
                        if (orgType == OrganizationType.Commercial)
                        {
                            premium = helper.GetPricing(monthlyActiveUsers, watchedVideos, numofVideos, MCTPlan.Premium, OrganizationType.Commercial, redundancy, isDREnabled);
                            standard = helper.GetPricing(monthlyActiveUsers, watchedVideos, numofVideos, MCTPlan.Standard, OrganizationType.Commercial, redundancy, isDREnabled);
                        }
                        else
                        {
                            premium = helper.GetPricing(monthlyActiveUsers, watchedVideos, numofVideos, MCTPlan.Premium, OrganizationType.NotForProfit, redundancy, isDREnabled);
                            standard = helper.GetPricing(monthlyActiveUsers, watchedVideos, numofVideos, MCTPlan.Standard, OrganizationType.NotForProfit, redundancy, isDREnabled);
                        }

                        responseObj.premium = premium;
                        responseObj.standard = standard;

                        response = req.CreateResponse(HttpStatusCode.OK, responseObj, ApplicationJsonContentType);
                    }
                    else
                    {
                        try
                        {
                            Enum.TryParse(tier, out MCTPlan mctPlan);
                            CostDetails result = helper.GetPricing(monthlyActiveUsers, watchedVideos, numofVideos, mctPlan, orgType, redundancy, isDREnabled);
                            response = req.CreateResponse(HttpStatusCode.OK, result, ApplicationJsonContentType);
                        }
                        catch (Exception)
                        {
                            response = req.CreateResponse(HttpStatusCode.BadRequest, "Please pass valid tier and organizationType on the query string");
                        }
                    }
                }
            }

            response.Headers.Add("Access-Control-Allow-Origin", "https://microsoftcommunitytraining.com");
            response.Headers.Add("Access-Control-Allow-Methods", "GET, OPTIONS, HEAD");
            return response;
        }
    }
}

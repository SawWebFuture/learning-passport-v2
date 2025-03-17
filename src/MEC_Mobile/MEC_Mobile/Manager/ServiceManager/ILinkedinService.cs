// ***********************************************************************
// <copyright file="ILinkedinService.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;
    using System.Threading.Tasks;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model;
    using Newtonsoft.Json.Linq;
    using Xamarin.Auth;

    /// <summary>
    /// Defines the <see cref="ILinkedInService" />
    /// </summary>
    internal class ILinkedInService
    {
        /// <summary>
        /// Defines the store
        /// </summary>
        private readonly AccountStore store;

        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ILinkedInService> LinkedinServiceInstance =
            new Lazy<ILinkedInService>(() => new ILinkedInService());

        /// <summary>
        /// Prevents a default instance of the <see cref="ILinkedInService"/> class from being created.
        /// </summary>
        private ILinkedInService()
        {
            this.store = AccountStoreHelper.GetAccountStoreHelper().GetAccountStore();
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ILinkedInService Instance => LinkedinServiceInstance.Value;

        /// <summary>
        /// The GetAllJobs
        /// </summary>
        /// <param name="start">The start<see cref="int"/></param>
        /// <param name="count">The count<see cref="int"/></param>
        /// <returns>The <see cref="Task{List{Job}}"/></returns>
        public async Task<List<Job>> GetAllJobs(int start, int count)
        {
            List<Job> jobsList = new List<Job>();
            try
            {
                Account account = this.store.FindAccountsForService(DeploymentConstants.AppTitle).FirstOrDefault();
                string url = string.Format(StringConstants.RecommendedJobUrl, start, count);
                OAuth2Request request = new OAuth2Request("GET", new Uri(url), null, account)
                {
                    AccessTokenParameterName = "oauth2_access_token"
                };
                Response response = await request.GetResponseAsync();
                if (response != null)
                {
                    string jobsJsonData = await response.GetResponseTextAsync();
                    jobsList = this.ParseJson(jobsJsonData);
                }
            }

            catch (Exception ex)
            {
                Debug.WriteLine("NW Error" + "Error getting Jobs: " + ex.Message);
                throw new ErrorManager.ServiceManagerError(ex.Message, ex);
            }

            return jobsList;
        }

        /// <summary>
        /// The ParseJson
        /// </summary>
        /// <param name="linkedInJobsData">The linkedInJobsData<see cref="string"/></param>
        /// <returns>The <see cref="List{Job}"/></returns>
        public List<Job> ParseJson(string linkedInJobsData)
        {
            List<Job> jobsList = new List<Job>();

            JObject joResponse = JObject.Parse(linkedInJobsData);

            foreach (JToken result in joResponse["elements"])
            {
                List<CompensationRanges> compensationRangesList = new List<CompensationRanges>();
                JObject jobData = (JObject)result["job"];
                string jobDescriptionSnippet = (string)jobData["jobDescriptionSnippet"];
                string companyName = (string)jobData["companyName"];
                string locationDescription = (string)jobData["locationDescription"];
                string id = (string)jobData["id"];
                string title = (string)jobData["title"];
                Job job = new Job
                {
                    CompanyName = companyName,
                    Id = int.Parse(id)
                };
                job.JobLink = string.Format(StringConstants.LinkedInJobViewUrl, job.Id);
                job.JobDescription = jobDescriptionSnippet;
                job.JobName = title;
                job.Location = locationDescription;

                if (jobData["compensationRanges"] != null)
                {
                    foreach (JToken compensationRangesResult in jobData["compensationRanges"])
                    {
                        string period = (string)compensationRangesResult["period"];
                        string type = (string)compensationRangesResult["type"];
                        CompensationRanges compensationRanges = new CompensationRanges
                        {
                            Type = type,
                            Period = period
                        };

                        JObject lowEndData = (JObject)compensationRangesResult["lowEnd"];
                        string lowEndAmount = (string)lowEndData["amount"];
                        string lowEndCurrencyCode = (string)lowEndData["currencyCode"];

                        CompensationRanges.LowEnd lowEndResult = new CompensationRanges.LowEnd
                        {
                            Amount = lowEndAmount,
                            Currency = lowEndCurrencyCode
                        };
                        compensationRanges.LowEndResult = lowEndResult;

                        JObject highEndData = (JObject)compensationRangesResult["highEnd"];
                        string highEndAmount = (string)highEndData["amount"];
                        string highEndCurrencyCode = (string)highEndData["currencyCode"];

                        CompensationRanges.HighEnd highEndResult = new CompensationRanges.HighEnd
                        {
                            Amount = highEndAmount,
                            Currency = highEndCurrencyCode
                        };
                        compensationRanges.HighEndResult = highEndResult;

                        compensationRangesList.Add(compensationRanges);
                    }
                    job.CompensationRangesResultList = compensationRangesList;
                    CompensationRanges compensationRangesData = compensationRangesList.FirstOrDefault();
                    if (null != compensationRangesData)
                    {
                        if (null != compensationRangesData.Period)
                        {
                            if (compensationRangesData.Period.IndexOf("MONTH", StringComparison.CurrentCultureIgnoreCase) >= 0)
                            {
                                job.Salary_Meta = "per month";
                            }
                            else if (compensationRangesData.Period.IndexOf("YEAR", StringComparison.CurrentCultureIgnoreCase) >= 0)
                            {
                                job.Salary_Meta = "per year";
                            }
                        }
                        else
                        {
                            job.Salary_Meta = "per month";
                        }

                        job.SalaryType = compensationRangesData.Type;
                        if (null != compensationRangesData.LowEndResult)
                        {
                            job.LowEndAmount = compensationRangesData.LowEndResult.Amount;
                            job.Currency = compensationRangesData.LowEndResult.Currency;
                        }
                        if (null != compensationRangesData.HighEndResult)
                        {
                            job.HighEndAmount = compensationRangesData.HighEndResult.Amount;
                            job.Currency = compensationRangesData.HighEndResult.Currency;
                        }
                    }
                }
                jobsList.Add(job);
            }
            return jobsList;
        }
    }
}

// ***********************************************************************
// <copyright file="TokenServiceInternal.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace CustomerSASTokens.SAL
{
    using System;
    using System.IO;
    using System.Net;
    using System.Net.Http;
    using System.Web;
    using CustomerSASTokens.Errors;
    using CustomerSASTokens.Exceptions;
    using CustomerSASTokens.Helpers;
    using CustomerSASTokens.Models;
    using CustomerSASTokens.SAL.Interfaces;
    using GenerateSASToken.Storage.Implementations;
    using GenerateSASToken.Utilities;
    using Newtonsoft.Json;
    using static CustomerSASTokens.Helpers.Constants;

    /// <summary>
    /// Class Token Service Internal
    /// </summary>
    public class TokenServiceInternal : ITokenServiceInternal
    {
        /// <summary>
        /// Create customer tokens
        /// </summary>
        /// <param name="request">Incoming request</param>
        /// <returns>API response</returns>
        public HttpResponseMessage CreateCustomerTokens(HttpRequestMessage request)
        {
            string customerDetails = string.Empty;
            using (StreamReader reader = new StreamReader(HttpContext.Current.Request.InputStream))
            {
                customerDetails = reader.ReadToEnd();
            }

            if (string.IsNullOrWhiteSpace(customerDetails))
            {
                throw new SangamException(ErrorResources.ErrorInvalidBody, ErrorResourceCode.ErrorInvalidBody, HttpStatusCode.BadRequest, Severity.Minor);
            }

            CustomerDetails customer = null;
            try
            {
                customer = JsonConvert.DeserializeObject<CustomerDetails>(customerDetails);
            }
            catch (JsonException)
            {
                throw new SangamException(ErrorResources.ErrorInvalidBody, ErrorResourceCode.ErrorInvalidBody, HttpStatusCode.BadRequest, Severity.Minor);
            }

            //// [ToDo]: Validate white-listing status

            StorageTable storageInstance = new GenerateSASToken.Storage.Implementations.StorageTable(Secrets.GetStorageConnectionString());

            if (!storageInstance.ElementExists(GenerateSASToken.Utilities.Constants.CustomerDataFieldName, customer.WebsiteName, GenerateSASToken.Utilities.Constants.CustomerDetailsTable))
            {
                var customerInformation = CommonHelper.CreateCustomerTokens(customer.WebsiteName, customer.SubscriptionId, storageInstance);

                return request.CreateResponse(
                    HttpStatusCode.OK,
                    new CustomerTokens()
                    {
                        CustomerGUID = customerInformation.CustomerId,
                        TelemetryToken = customerInformation.TelemetrySAS,
                        DiagnosticsToken = customerInformation.ErrorSAS
                    });
            }
            else
            {
                throw new SangamException(ErrorResources.ErrorDuplicateRequest, ErrorResourceCode.ErrorDuplicateRequest, HttpStatusCode.BadRequest, Severity.Minor);
            }            
        }

        /// <summary>
        /// Refresh customer tokens
        /// </summary>
        /// <param name="request">Incoming request</param>
        /// <returns>API response</returns>
        public HttpResponseMessage RefreshCustomerTokens(HttpRequestMessage request)
        {
            throw new NotImplementedException();
        }
    }
}
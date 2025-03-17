// ***********************************************************************
// <copyright file="TokensController.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace CustomerSASTokens.Controllers
{
    using System;
    using System.Net;
    using System.Net.Http;
    using System.Web.Http;
    using CustomerSASTokens.Errors;
    using CustomerSASTokens.Exceptions;
    using CustomerSASTokens.Logging;
    using CustomerSASTokens.SAL.Interfaces;
    using Microsoft.Web.Http;
    using static CustomerSASTokens.Logging.LoggerHelper;

    /// <summary>
    /// Class Tokens Controller
    /// </summary>
    [ApiVersion("1.0")]
    public class TokensController : BaseController
    {
        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly ITokenServiceInternal tokenService;

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="TokensController" /> class.
        /// </summary>
        /// <param name="tokenService">The profile service.</param>
        public TokensController(ITokenServiceInternal tokenService)
        {
            this.tokenService = tokenService;
        }
        #endregion

        /// <summary>
        /// Create customer tokens
        /// </summary>
        /// <returns>Customer SAS tokens</returns>
        [HttpPost]
        [Route("api/v{version:apiVersion}/diagnostics")]
        public HttpResponseMessage CreateCustomerTokens()
        {
            try
            {
                return this.tokenService.CreateCustomerTokens(this.Request);
            }
            catch (SangamException ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.CreateTokens);
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.CreateTokens);
            }
        }
    }
}

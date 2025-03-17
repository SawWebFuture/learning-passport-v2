// ***********************************************************************
// <copyright file="SearchController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.API
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth.Helpers;
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class SearchController.
    /// </summary>
    /// <seealso cref="BaseController" />
    [ApiController]
    [Authorize]
    [ApiVersion("1.0")]
    public class SearchController : BaseController
    {
        /// <summary>
        /// Search service injected in the constructor
        /// </summary>
        private readonly ISearchServiceInternal searchService;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="searchService">Search service object injected by DI</param>
        public SearchController(ILogger<SearchController> logger, ISearchServiceInternal searchService)
    : base(logger)
        {
            this.searchService = searchService;
        }
        #endregion

        #region Public APIs

        /// <summary>
        /// Get content items i.e. courses, categories and lessons that are most relevant to the provided search term
        /// </summary>
        /// <param name="search">The provided search term</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful retrieval of search result(s)</response>
        /// <response code="400">Search term is empty</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/content")]
        public IActionResult SearchContentKnowledgeBase([FromQuery][Required] string search)
        {
            try
            {
                return Ok(this.searchService.SearchFromCKBIndex(search, HttpContext.GetCurrentUser().Id));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.CKBIndexSearch);
            }
        }

        /// <summary>
        /// Get suggested content item i.e. courses, categories and lesson suggestions that are most relevant to the provided search term
        /// </summary>
        /// <param name="suggest">The provided term</param>
        /// <returns>Http Response Message with status code OK if no exception occurred</returns>
        /// <response code="200">Successful retrieval of suggestions based on provided term</response>
        /// <response code="400">Provided term is empty</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/content/suggest")]
        public async Task<IActionResult> SuggestContentKnowledgeBaseAsync([FromQuery][Required] string suggest)
        {
            try
            {
                return Ok(await this.searchService.SuggestFromCKBIndexAsync(suggest, HttpContext.GetCurrentUser().Id));
            }
            catch (Exception ex)
            {
                return this.HandleFaultResponse(ex, ScenarioTags.CKBIndexSuggest);
            }
        }
        #endregion
    }
}

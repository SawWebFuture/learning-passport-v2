// ***********************************************************************
// <copyright file="TabController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.Controllers
{
    using Microsoft.AspNetCore.Mvc;

    /// <summary>
    /// Class Tab controller
    /// </summary>
    public class TabController : Controller
    {
        /// <summary>
        /// Teams tab
        /// </summary>
        /// <returns>View for tab</returns>
        public ActionResult TeamsTab()
        {
            return this.View();
        }
    }
}
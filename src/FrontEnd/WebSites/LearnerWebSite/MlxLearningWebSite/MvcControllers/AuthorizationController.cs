// ***********************************************************************
// <copyright file="AuthorizationController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Auth
{
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Learning.Mlx.FrontEnd.Controllers;

    /// <summary>
    /// Authorization controller related views
    /// </summary>
    public class AuthorizationController : Controller
    {
        /// <summary>
        /// Shows the AccessDenied view
        /// </summary>
        /// <returns>Returns access denied view</returns>
        [HttpGet]
        public ActionResult AccessDenied()
        {
            return this.View();
        }
    }
}
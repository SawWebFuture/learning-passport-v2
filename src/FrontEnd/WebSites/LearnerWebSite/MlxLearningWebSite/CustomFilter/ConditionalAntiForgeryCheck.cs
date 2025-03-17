// ---------------------------------------------------------------------------
// <copyright file="ConditionalAntiForgeryCheck.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// ---------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.FrontEnd.CustomFilter
{
    using System;
    using System.Linq;
    using System.Net;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;
    using Microsoft.AspNetCore.Mvc.ModelBinding;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Ignore Anti forgery token based on App settings
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class ConditionalAntiForgeryCheck : IgnoreAntiforgeryTokenAttribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ConditionalAntiForgeryCheck" /> class.
        /// </summary>
        public ConditionalAntiForgeryCheck()
        {
            if (ConfigHelper.SkipAntiForgeryCheck)
            {
                // The default value of any attribute's order is 1000.
                // Keeping this higher number so that, it gets executed in the end
                base.Order = 1001;
            }
            else
            {
                // The CSRF authorization happens at order 0, keeping it before that ensres
                // the CSRF autorization check gets executed after this
                base.Order = -1;
            }
        }
    }
}
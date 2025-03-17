// ---------------------------------------------------------------------------
// <copyright file="ValidateModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// ---------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.FrontEnd.CustomFilter
{
    using System.Linq;
    using System.Net;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Filters;
    using Microsoft.AspNetCore.Mvc.ModelBinding;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Validate all model objects passed to web APIs
    /// </summary>
    public class ValidateModel : ActionFilterAttribute
    {
        /// <summary>
        /// Check model state just before executing controller action
        /// </summary>
        /// <param name="actionContext">Action context</param>
        public override void OnActionExecuting(ActionExecutingContext actionContext)
        {
            if (!actionContext.ModelState.IsValid)
            {
                var errors = actionContext.ModelState.Values.SelectMany(k => k.Errors);
                if (errors.Any())
                {
                    // Get the first property that failed validation in the request                                        
                    ModelStateEntry property = actionContext.ModelState.Values.Where(v => v.ValidationState == ModelValidationState.Invalid).First();
                    string reason = property.Errors.First().Exception == null ? property.Errors.First().ErrorMessage : property.Errors.First().Exception.Message;
                    
                    throw new HttpException(
                         httpStatus: HttpStatusCode.BadRequest,
                         code: ErrorCode.InvalidRequest.ToString(),
                         message: reason);
                }
            }
        }
    }
}
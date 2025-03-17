// <copyright file="ExceptionMiddleware.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Middlewares
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Controllers;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth.Helpers;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Commons.Models;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    
    using Newtonsoft.Json;
    
    using static System.Net.Mime.MediaTypeNames;

    /// <summary>
    /// Global exception handler that will catch any exceptions
    /// and write the error schema into the HTTP Response
    /// </summary>
    public class ExceptionMiddleware
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<ExceptionMiddleware> logger;

        /// <summary>
        /// The next request delegate to be invoked after this middleware
        /// </summary>
        private readonly RequestDelegate next;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExceptionMiddleware"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="next">Request delegate.</param>
        public ExceptionMiddleware(
            ILogger<ExceptionMiddleware> logger,
            RequestDelegate next)
        {
            this.logger = logger;
            this.next = next;
        }

        /// <summary>
        /// Invoke method called when the middleware is executed
        /// </summary>
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await next(httpContext);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, RequestHelper.GetRequestData(httpContext.Request)));
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        /// <summary>
        /// Generates error response from exception.
        /// </summary>
        /// <param name="exception">The exception message.</param>
        private static (HttpStatusCode, ErrorResponse) CreateErrorResponse(Exception exception)
        {
            HttpStatusCode statusCode = HttpStatusCode.Ambiguous;
            Error error = default;
            switch (exception)
            {
                case HttpException mctExp:
                    (statusCode, error) = ToError(mctExp);
                    break;
                case HttpAggregateException aggExp:
                    (statusCode, error) = ToError(aggExp);
                    break;
                default:
                    // Do nothing let the generic exception filter handle it.
                    break;
            }

            return (statusCode, new ErrorResponse(error));
        }

        /// <summary>
        /// Creates Error object using MctException.
        /// </summary>
        /// <param name="mctExp">Required. MctException to be converted to Error.</param>
        private static (HttpStatusCode, Error) ToError(HttpException mctExp)
        {
            // Note: For now error headers have been ignored.
            var error = new Error
            {
                Code = mctExp.Code,
                Message = mctExp.Message,
                Target = mctExp.Target,
            };

            if (mctExp.InnerException != null)
            {
                error.InnerError = ToInnerError(mctExp.InnerException);
            }

            return (mctExp.HttpStatus, error);
        }

        /// <summary>
        /// Creates Error object using aggregated MctException.
        /// </summary>
        /// <param name="mctaggExp">Required. Aggregated MctException.</param>
        private static (HttpStatusCode, Error) ToError(HttpAggregateException mctaggExp)
        {
            var error = new Error
            {
                Code = ErrorCode.MultipleErrorsOccurred.ToString(),
                Message = string.IsNullOrEmpty(mctaggExp.ErrorMessage) ? "Multiple errors encountered." : mctaggExp.ErrorMessage,
                Details = new List<Error>()
            };

            // Flattens an AggregateException instances into a single, new instance.
            var flattenedException = mctaggExp.Flatten();

            HttpStatusCode maxErrorCode = HttpStatusCode.Ambiguous;
            foreach (var exp in flattenedException.InnerExceptions)
            {
                if (exp is HttpException || exp is HttpAggregateException)
                {
                    if (exp is HttpException mctExp)
                    {
                        Error detail = default;
                        if (mctExp.HttpStatus > maxErrorCode)
                        {
                            maxErrorCode = mctExp.HttpStatus;
                        }

                        (_, detail) = ToError(mctExp);
                        error.Details.Add(detail);
                    }
                    else if (exp is HttpAggregateException mctAggExp)
                    {
                        (HttpStatusCode httpStatus, Error detail) = ToError(mctAggExp);
                        if (httpStatus > maxErrorCode)
                        {
                            maxErrorCode = httpStatus;
                        }

                        error.Details.Add(detail);
                    }
                }
            }

            return (maxErrorCode, error);
        }

        /// <summary>
        /// Converts exception to error.
        /// </summary>
        private static Error ToInnerError(Exception innerExp)
        {
            if (innerExp is HttpException || innerExp is HttpAggregateException)
            {
                if (innerExp is HttpException mctExp)
                {
                    var innerError = new Error()
                    {
                        Code = mctExp.Code,
                        Message = mctExp.Message,
                        AdditionalInfo = mctExp.AdditionalInfo,
                    };

                    if (mctExp.InnerException != null)
                    {
                        innerError.InnerError = ToInnerError(mctExp.InnerException);
                    }

                    return innerError;
                }
                else if (innerExp is HttpAggregateException mctAggExp)
                {
                    (_, Error error) = ToError(mctAggExp);
                    return error;
                }
            }

            return null;
        }

        /// <summary>
        /// Exception handler to form the object result response
        /// </summary>
        private async Task HandleExceptionAsync(HttpContext httpContext, Exception exception)
        {
            var endpoint = httpContext.GetEndpoint();

            // handle cases where the endpoint is not
            // managed by MCT application controllers
            // for e.g /signin-AD is a valid callback URL for MCT
            // but there's no endpoint routing enabled for this URL
            // hence when error occurs in login, the exception middleware is not able
            // to fetch an endpoint thus sending the callstack as response instead of 
            // redirecting to the custom error page
            if (endpoint == null)
            {
                return;
            }

            var actionDescriptor = endpoint.Metadata.OfType<ControllerActionDescriptor>().FirstOrDefault();

            if (actionDescriptor == null)
            {
                return;
            }

            var controllerType = actionDescriptor.ControllerTypeInfo;

            var controllerBase = typeof(ControllerBase);
            var controller = typeof(Controller);

            // API error handler
            if (controllerType.IsSubclassOf(controllerBase) && !controllerType.IsSubclassOf(controller))
            {
                if (exception is HttpException || exception is HttpAggregateException)
                {
                    (HttpStatusCode statusCode, ErrorResponse errorResponse) = CreateErrorResponse(exception);

                    httpContext.Response.StatusCode = (int)statusCode;
                    httpContext.Response.ContentType = Application.Json;
                    
                    await httpContext.Response.WriteAsync(JsonConvert.SerializeObject(errorResponse));
                }
                else
                {
                    var statusCode = ExceptionHandlingUtils.GetStatusCode(exception);
                    var fault = ExceptionHandlingUtils.GetFaultObject(exception, statusCode);

                    httpContext.Response.StatusCode = (int)statusCode;
                    httpContext.Response.ContentType = Application.Json;

                    await httpContext.Response.WriteAsync(JsonConvert.SerializeObject(fault));
                }
            }
        }
    }
}

// <copyright file="MiddlewareExtensions.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Middlewares
{
    using Microsoft.AspNetCore.Builder;

    /// <summary>
    /// Class MiddlewareExtensions
    /// </summary>
    public static class MiddlewareExtensions
    {
        /// <summary>
        /// Application Builder
        /// </summary>
        /// <param name="applicationBuilder">Application builder instance</param>
        /// <returns>Application builder instance</returns>
        public static IApplicationBuilder UseMlxAuthorization(this IApplicationBuilder applicationBuilder)
        {
            return applicationBuilder.UseMiddleware<MlxAuthorization>();
        }

        /// <summary>
        /// Application Builder
        /// </summary>
        /// <param name="applicationBuilder">Application builder instance</param>
        /// <returns>Application builder instance</returns>
        public static IApplicationBuilder UseAddHeaders(this IApplicationBuilder applicationBuilder)
        {
            return applicationBuilder.UseMiddleware<AddHeaders>();
        }

        /// <summary>
        /// Application Builder
        /// </summary>
        /// <param name="builder">Application builder instance</param>
        /// <returns>Application builder instance</returns>
        public static IApplicationBuilder UseSwaggerAccessHandler(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SwaggerAccessMessageHandler>();
        }

        /// <summary>
        /// App builder extension to register <see cref="ExceptionMiddleware"/>
        /// </summary>
        public static IApplicationBuilder UseExceptionMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ExceptionMiddleware>();
        }
    }
}
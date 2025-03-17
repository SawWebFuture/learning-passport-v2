//-------------------------------------------------------------------------------------
// <copyright file="AsyncOperationProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.SAL.Async
{
    using System;
    using System.Threading.Tasks;

    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Interface for Async operation processor.
    /// </summary>
    /// <seealso cref="AsyncOperationProcessor" />
    public abstract class AsyncOperationProcessor
    {
        /// <summary>
        /// Database command timeout.
        /// </summary>
        protected const int DbCommandTimeOut = Constants.DbConnectionTimeoutForAsync;

        /// <summary>
        /// execute the task defined as per message.
        /// </summary>
        /// <param name="message">Queue message object</param>
        public abstract Task ExecuteAsync(AsyncTaskExecutorMessage message);
    }
}

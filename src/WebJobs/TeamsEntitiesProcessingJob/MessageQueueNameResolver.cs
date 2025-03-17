// ***********************************************************************
// <copyright file="MessageQueueNameResolver.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace TeamsEntitiesProcessingJob
{
    using Microsoft.Azure.WebJobs;
    using Microsoft.Learning.Mlx.DAL.Helpers;

    /// <summary>
    /// Class MessageQueueNameResolver
    /// </summary>
    public class MessageQueueNameResolver : INameResolver
    {
        /// <summary>
        /// Return queue name
        /// </summary>
        /// <param name="queue">Queue type</param>
        /// <returns>Queue name</returns>
        public string Resolve(string queue)
        {
            return TeamsHelper.GetQueueName(queue);
        }
    }
}

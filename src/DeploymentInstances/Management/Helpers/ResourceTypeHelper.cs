// ***********************************************************************
// <copyright file="ResourceTypeHelper.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Helpers
{
    using System.Collections.Generic;
    using Management.Models.ManagedApplication;

    /// <summary>
    /// Class ResourceTypeHelper
    /// </summary>
    public class ResourceTypeHelper
    {
        /// <summary>
        /// Gets the resource type mapping
        /// </summary>
        public static Dictionary<string, string> ResourceType { get; } = new Dictionary<string, string>()
        {
            { nameof(ManagedResourcesStatus.AppService), "Microsoft.Web/sites" },
            { nameof(ManagedResourcesStatus.AppServiceStagingSlot), "Microsoft.Web/sites/slots" },
            { nameof(ManagedResourcesStatus.FunctionApp), "Microsoft.Web/sites" },
            { nameof(ManagedResourcesStatus.SQLServer), "Microsoft.Sql/servers" },
            { nameof(ManagedResourcesStatus.ProductionDatabase), "Microsoft.Sql/servers/databases" },
            { nameof(ManagedResourcesStatus.StagingDatabase), "Microsoft.Sql/servers/databases" },
            { nameof(ManagedResourcesStatus.KeyVault), "Microsoft.KeyVault/vaults" },
            { nameof(ManagedResourcesStatus.ApplicationInsights), "Microsoft.Insights/components" },
            { nameof(ManagedResourcesStatus.CDNProfile), "Microsoft.Cdn/profiles" },
            { nameof(ManagedResourcesStatus.CDNEndpoint), "Microsoft.Cdn/profiles/endpoints" },
            { nameof(ManagedResourcesStatus.MediaServices), "Microsoft.Media/mediaservices" },
            { nameof(ManagedResourcesStatus.StreamingEndpoint), "Microsoft.Media/mediaservices/streamingEndpoints" },
            { nameof(ManagedResourcesStatus.StorageAccount), "Microsoft.Storage/storageAccounts" },
            { nameof(ManagedResourcesStatus.FrontDoor), "Microsoft.Network/frontDoors" }
        };

        /// <summary>
        /// Gets the resource kind of a resource
        /// </summary>
        public static Dictionary<string, string> ResourceKind { get; } = new Dictionary<string, string>()
        {
            { nameof(ManagedResourcesStatus.AppService), "app" },
            { nameof(ManagedResourcesStatus.FunctionApp), "functionapp" }
        };
    }
}

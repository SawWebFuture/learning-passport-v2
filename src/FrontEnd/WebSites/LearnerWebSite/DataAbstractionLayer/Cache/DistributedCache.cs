//-------------------------------------------------------------------------------------
// <copyright file="DistributedCache.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.DAL.Cache
{
    using System;
    using System.IO;
    using Microsoft.ApplicationInsights;
    using Microsoft.ApplicationInsights.DataContracts;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Diagnostics;
    using ProtoBuf;
    using StackExchange.Redis;

    /// <summary>
    /// Distributed Cache implementation using redis.
    /// </summary>
    public class DistributedCache : ICache
    {
        /// <summary>
        /// The lazy connection
        /// </summary>
        private readonly ConnectionMultiplexer Connection;

        /// <summary>
        /// Initializes a new instance of the <see cref="DistributedCache"/> class.
        /// </summary>
        public DistributedCache()
        {
            Connection = ConnectionMultiplexer.Connect(Secrets.GetCacheConnectionString());
        }

        /// <summary>
        /// The redis database connection
        /// </summary>
        private IDatabase databaseConnection;

        /// <summary>
        /// Gets the instance of redis database and subsequent redis operations are performed on this database object.
        /// </summary>
        /// <value>The redis database.</value>
        private IDatabase Database
        {
            get
            {
                if (this.databaseConnection == null)
                {
                    this.databaseConnection = Connection.GetDatabase();
                }

                return this.databaseConnection;
            }
        }

        /// <inheritdoc/>
        public void Add<T>(ILogger logger, string key, T value, TimeSpan? expiry = null)
        {
            using var stream = new MemoryStream();
            Serializer.Serialize(stream, value);

            expiry ??= CacheConstants.DefaultExpiration;

            if (!ConfigHelper.DisableRedisTracking)
            {
                using (var operation = AppInsightsTelemetryHelper.StandardTelemetryClient.StartOperation<DependencyTelemetry>("REDIS CACHE ADD"))
                {
                    this.Database.StringSet(key, stream.ToArray(), expiry);
                }
            }
            else
            {
                this.Database.StringSet(key, stream.ToArray(), expiry);
            }
        }

        /// <inheritdoc/>
        public bool Contains(string key)
        {
            if (!ConfigHelper.DisableRedisTracking)
            {
                using (var operation = AppInsightsTelemetryHelper.StandardTelemetryClient.StartOperation<DependencyTelemetry>("REDIS CACHE KEY EXISTS"))
                {
                    return this.Database.KeyExists(key);
                }
            }
            else
            {
                return this.Database.KeyExists(key);
            }
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            var endpoints = Connection.GetEndPoints(true);
            foreach (var endpoint in endpoints)
            {
                var server = Connection.GetServer(endpoint);
                server.FlushAllDatabases();
            }
        }

        /// <inheritdoc/>
        public T Get<T>(ILogger logger, string key)
        {
            RedisValue value;

            if (!ConfigHelper.DisableRedisTracking)
            {
                using (var operation = AppInsightsTelemetryHelper.StandardTelemetryClient.StartOperation<DependencyTelemetry>("REDIS CACHE GET"))
                {
                    value = this.Database.StringGet(key);
                }
            }
            else
            {
                value = this.Database.StringGet(key);
            }

            if (value.HasValue)
            {
                return Serializer.Deserialize<T>(value);
            }

            return default;
        }

        /// <inheritdoc/>
        public void Remove(string key)
        {
            if (!ConfigHelper.DisableRedisTracking)
            {
                using (var operation = AppInsightsTelemetryHelper.StandardTelemetryClient.StartOperation<DependencyTelemetry>("REDIS CACHE DELETE"))
                {
                    this.Database.KeyDelete(key);
                }
            }
            else
            {
                this.Database.KeyDelete(key);
            }
        }
    }
}

// ***********************************************************************************
// <copyright file="MemoryCacheImplTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.DAL.Cache
{
    using System;
    using System.Runtime.Caching;
    using System.Threading;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Moq;
    using Xunit;

    /// <summary>
    /// Test class for memory cache implementation
    /// </summary>
    public class MemoryCacheImplTests
    {
        /// <summary>
        /// Private instance of the memory cache implementation.
        /// </summary>
        private readonly ICache memoryCache;

        /// <summary>
        /// Initializes a new instance of the <see cref="MemoryCacheImplTests"/> class.
        /// </summary>
        public MemoryCacheImplTests()
        {
            this.memoryCache = new MemoryCacheImpl(new MemoryCache(CacheConstants.CacheStoreName));
        }

        /// <summary>
        /// Tests whether cache expiration duration when provided in memory cache is respected appropriately
        /// </summary>
        [Fact]
        public void CacheExpirationRespected()
        {
            string testCacheKey = "TestCacheKey", testCacheValue = "TestCacheValue";
            this.memoryCache.Add(new Mock<ILogger>().Object, testCacheKey, testCacheValue, TimeSpan.FromSeconds(1));

            // Verify values exist after adding
            Assert.True(this.memoryCache.Contains(testCacheKey));
            Assert.Equal(testCacheValue, this.memoryCache.Get<string>(new Mock<ILogger>().Object, testCacheKey));

            // Wait for 2 seconds for cache values to expire
            Thread.Sleep(2000);

            // Verify values do not exist after sufficient wait
            Assert.False(this.memoryCache.Contains(testCacheKey));
            Assert.NotEqual(testCacheValue, this.memoryCache.Get<string>(new Mock<ILogger>().Object, testCacheKey));
        }
    }
}

// ***********************************************************************
// <copyright file="ServiceAuthHelperTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MlxLearningWebSite.Tests.Auth.ServiceAuthentication
{
    using Microsoft.Extensions.Configuration;
    using Microsoft.Learning.Mlx.Auth.ExternalAuthProviders.ServiceAuthentication;
    using Xunit;

    public class ServiceAuthHelperTests
    {
        [Fact]
        public void ValidObjectIdAndPopulatedConfigReturnsTrue()
        {
            IConfiguration config = this.CreateConfigurationInstance("ServiceObjectIds", AuthTestConstants.ValidObjectId);

            ServiceAuthHelper serviceAuthHelper = new ServiceAuthHelper(config);

            Assert.True(serviceAuthHelper.IsValidServiceObjectId(AuthTestConstants.ValidObjectId));
        }

        [Fact]
        public void InvalidObjectIdAndPopulatedConfigReturnsFalse()
        {
            IConfiguration config = this.CreateConfigurationInstance("ServiceObjectIds", AuthTestConstants.ValidObjectId);

            ServiceAuthHelper serviceAuthHelper = new ServiceAuthHelper(config);

            Assert.False(serviceAuthHelper.IsValidServiceObjectId(string.Concat(AuthTestConstants.ValidObjectId, "test")));
        }

        [Fact]
        public void ValidObjectIdAndPopulatedConfigArrayReturnsTrue()
        {
            IConfiguration config = this.CreateConfigurationInstance("ServiceObjectIds", string.Concat("test1;", AuthTestConstants.ValidObjectId, ";test2"));

            ServiceAuthHelper serviceAuthHelper = new ServiceAuthHelper(config);

            Assert.True(serviceAuthHelper.IsValidServiceObjectId(AuthTestConstants.ValidObjectId));
        }

        [Fact]
        public void InvalidObjectIdAndPopulatedConfigArrayReturnsFalse()
        {
            IConfiguration config = this.CreateConfigurationInstance("ServiceObjectIds", string.Concat("test1;", AuthTestConstants.ValidObjectId, ";test2"));

            ServiceAuthHelper serviceAuthHelper = new ServiceAuthHelper(config);

            Assert.False(serviceAuthHelper.IsValidServiceObjectId(string.Concat(AuthTestConstants.ValidObjectId, "test")));
        }

        [Fact]
        public void ValidObjectIdAndEmptyConfigReturnsFalse()
        {
            IConfiguration config = this.CreateConfigurationInstance("ServiceObjectIds", string.Empty);

            ServiceAuthHelper serviceAuthHelper = new ServiceAuthHelper(config);

            Assert.False(serviceAuthHelper.IsValidServiceObjectId(AuthTestConstants.ValidObjectId));
        }

        [Fact]
        public void EmptyObjectIdAndPopulatedConfigReturnsFalse()
        {
            IConfiguration config = this.CreateConfigurationInstance("ServiceObjectIds", AuthTestConstants.ValidObjectId);

            ServiceAuthHelper serviceAuthHelper = new ServiceAuthHelper(config);

            Assert.False(serviceAuthHelper.IsValidServiceObjectId(string.Empty));
        }

        [Fact]
        public void EmptyObjectIdAndEmptyConfigReturnsFalse()
        {
            IConfiguration config = this.CreateConfigurationInstance("ServiceObjectIds", string.Empty);

            ServiceAuthHelper serviceAuthHelper = new ServiceAuthHelper(config);

            Assert.False(serviceAuthHelper.IsValidServiceObjectId(string.Empty));
        }

        [Fact]
        public void ValidApplicationIdAndPopulatedConfigReturnsTrue()
        {
            IConfiguration config = this.CreateConfigurationInstance("ServiceApplicationIds", AuthTestConstants.ValidApplicationId);

            ServiceAuthHelper serviceAuthHelper = new ServiceAuthHelper(config);

            Assert.True(serviceAuthHelper.IsValidServiceAppId(AuthTestConstants.ValidApplicationId));
        }

        [Fact]
        public void InvalidApplicationIdAndPopulatedConfigReturnsFalse()
        {
            IConfiguration config = this.CreateConfigurationInstance("ServiceApplicationIds", AuthTestConstants.ValidApplicationId);

            ServiceAuthHelper serviceAuthHelper = new ServiceAuthHelper(config);

            Assert.False(serviceAuthHelper.IsValidServiceAppId(string.Concat(AuthTestConstants.ValidApplicationId, "test")));
        }

        [Fact]
        public void ValidApplicationIdAndPopulatedConfigArrayReturnsTrue()
        {
            IConfiguration config = this.CreateConfigurationInstance("ServiceApplicationIds", string.Concat("test1;", AuthTestConstants.ValidApplicationId, ";test2"));

            ServiceAuthHelper serviceAuthHelper = new ServiceAuthHelper(config);

            Assert.True(serviceAuthHelper.IsValidServiceAppId(AuthTestConstants.ValidApplicationId));
        }

        [Fact]
        public void InvalidApplicationIdAndPopulatedConfigArrayReturnsFalse()
        {
            IConfiguration config = this.CreateConfigurationInstance("ServiceApplicationIds", string.Concat("test1;", AuthTestConstants.ValidApplicationId, ";test2"));

            ServiceAuthHelper serviceAuthHelper = new ServiceAuthHelper(config);

            Assert.False(serviceAuthHelper.IsValidServiceAppId(string.Concat(AuthTestConstants.ValidApplicationId, "test")));
        }

        [Fact]
        public void ValidApplicationIdAndEmptyConfigReturnsFalse()
        {
            IConfiguration config = this.CreateConfigurationInstance("ServiceApplicationIds", string.Empty);

            ServiceAuthHelper serviceAuthHelper = new ServiceAuthHelper(config);

            Assert.False(serviceAuthHelper.IsValidServiceAppId(AuthTestConstants.ValidApplicationId));
        }

        [Fact]
        public void EmptyApplicationIdAndPopulatedConfigReturnsFalse()
        {
            IConfiguration config = this.CreateConfigurationInstance("ServiceApplicationIds", AuthTestConstants.ValidApplicationId);

            ServiceAuthHelper serviceAuthHelper = new ServiceAuthHelper(config);

            Assert.False(serviceAuthHelper.IsValidServiceAppId(string.Empty));
        }

        [Fact]
        public void EmptyApplicationIdAndEmptyConfigReturnsFalse()
        {
            IConfiguration config = this.CreateConfigurationInstance("ServiceApplicationIds", string.Empty);

            ServiceAuthHelper serviceAuthHelper = new ServiceAuthHelper(config);

            Assert.False(serviceAuthHelper.IsValidServiceAppId(string.Empty));
        }

        private IConfiguration CreateConfigurationInstance(string configKey, string configValue)
        {
            IConfiguration configuration = new ConfigurationBuilder()
               .AddInMemoryCollection()
               .Build();

            configuration[configKey] = configValue;

            return configuration;
        }
    }
}

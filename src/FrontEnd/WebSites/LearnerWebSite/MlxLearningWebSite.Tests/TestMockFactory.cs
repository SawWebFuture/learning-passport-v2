// ***********************************************************************
// <copyright file="TestMockFactory.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace MlxLearningWebSite.Tests
{
    using System.IO;
    using System.Runtime.Serialization.Formatters.Binary;
    using AutoMapper;
    using Azure.Messaging.ServiceBus;
    using Microsoft.Azure.Storage;
    using Microsoft.Azure.Storage.Auth;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts.ServiceContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Mapping;
    using Microsoft.Learning.Mlx.DAL.Queues;
    using Microsoft.Learning.Mlx.MCTMediaServices.Implementations;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.NotificationLayer.Implementation;
    using Microsoft.Learning.Mlx.StAL;
    using Moq;

    /// <summary>
    /// Helper class for Unit tests.
    /// </summary>
    public static class TestMockFactory
    {
        /// <summary>
        /// Create a mock cloud storage helper object.
        /// </summary>
        /// <returns>The mock cloud storage helper object.</returns>
        public static Mock<CloudStorageHelper> GetMockCloudStorageHelper()
        {
            var c = new StorageCredentials(TestConstants.TestStorageAccountName, TestConstants.TestStorageAccountKey);
            var storageAccount = new Mock<CloudStorageAccount>(c, true);
            var cloudStorage = new Mock<CloudStorage>(storageAccount.Object);

            return new Mock<CloudStorageHelper>(new Mock<ILogger<CloudStorageHelper>>().Object, cloudStorage.Object);
        }

        /// <summary>
        /// Create a mock learner object as per SAL layer.
        /// </summary>
        /// <returns>The mock mock learner object .</returns>
        public static MlxUser GetMockLearnerModel()
        {
            return new MlxUser()
            {
                RoleBitmask = 3,
                FirstName = "Jane",
                LastName = "Doe",
                Id = 1,
                EmailAddress = "+91 1012640639",
                OrganizationId = 1,
            };
        }

        public static Mock<AsyncOperationOrchestrator> GetMockAsyncOrchestrator(Mock<IDataAccessFactory> mockDataAccessFactory, Mock<QueueServiceProvider> mockQueueServiceProvider, Mock<ConfigHelper> mockConfigHelper)
        {            
            Mock<AsyncOperationOrchestrator> mockAsyncOrchestrator = new Mock<AsyncOperationOrchestrator>(
                mockQueueServiceProvider.Object,
                mockConfigHelper.Object,
                mockDataAccessFactory.Object);

            return mockAsyncOrchestrator;
        }

        public static IMapper GetMapperInstance()
        {
            var mappingConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new CourseProfile());
                mc.AddProfile(new LessonProfile());
                mc.AddProfile(new KCProfile());
            });

            return mappingConfig.CreateMapper();
        }
    }
}

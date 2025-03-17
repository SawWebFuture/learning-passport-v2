// ***********************************************************************************
// <copyright file="EdgeDeviceContentSyncHelperTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.SAL.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.StaticFiles;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Storage;
    using Microsoft.Learning.Mlx.FrontEnd.API;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Offline;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Moq;
    using Xunit;

    public class EdgeDeviceContentSyncHelperTests
    {
        private readonly Mock<ICategoryServiceInternal> mockCategoryService;

        private readonly Mock<IEditCourseServiceInternal> mockEditCourseService;

        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly Mock<ContentExchangeHelper> mockContentExchangeHelper;

        private readonly EdgeDeviceContentSyncHelper edgeDeviceContentSyncHelper;

        public EdgeDeviceContentSyncHelperTests()
        {
            mockCategoryService = new Mock<ICategoryServiceInternal>();
            mockEditCourseService = new Mock<IEditCourseServiceInternal>();
            mockDataAccessFactory = new Mock<IDataAccessFactory>();

            var mockCloudStorageHelper = Tests.TestMockFactory.GetMockCloudStorageHelper();
            var mockCacheBlobSas = new Mock<ICBlobSAS>();
            var mockBlobStore = new Mock<BlobStore>(mockCloudStorageHelper.Object);
            var mockCommonImageHelper = new Mock<CommonImageHelper>(new Mock<ILogger<CommonImageHelper>>().Object, mockDataAccessFactory.Object, mockCloudStorageHelper.Object, mockBlobStore.Object);
            var mockFileExtensionContentTypeProvider = new Mock<FileExtensionContentTypeProvider>();
            var mockScormHelper = new Mock<ScormHelper>();
            mockContentExchangeHelper = new Mock<ContentExchangeHelper>(mockBlobStore.Object, mockCommonImageHelper.Object, mockFileExtensionContentTypeProvider.Object, mockScormHelper.Object, mockCloudStorageHelper.Object);
            edgeDeviceContentSyncHelper = new EdgeDeviceContentSyncHelper(new Mock<ILogger<EdgeDeviceContentSyncHelper>>().Object, mockCategoryService.Object, mockContentExchangeHelper.Object, mockDataAccessFactory.Object, mockEditCourseService.Object);
        }

        [Theory]
        [InlineData(ContentSyncActionType.CourseUpload)]
        [InlineData(ContentSyncActionType.CourseDelete)]
        [InlineData(ContentSyncActionType.SyncBranding)]
        public void GetContentSyncRequestsForActionTypes(ContentSyncActionType syncActionType)
        {
            List<ContentSyncRequest> requests = new List<ContentSyncRequest>
            {
                new ContentSyncRequest { Id = 1, Action = ContentSyncActionType.CourseUpload, Body = "body" },
                new ContentSyncRequest { Id = 2, Action = ContentSyncActionType.CourseDelete, Body = "body" },
                new ContentSyncRequest { Id = 3, Action = ContentSyncActionType.CourseUpload, Body = "body" },
                new ContentSyncRequest { Id = 4, Action = ContentSyncActionType.CourseDelete, Body = "body" }
            };

            List<ContentSyncRequest> requestListResult = edgeDeviceContentSyncHelper.GetContentSyncRequestsForActionType(requests, syncActionType).ToList();
            Assert.All(requestListResult, request => Assert.Equal(syncActionType, request.Action));
        }

        [Fact]
        public void ClearRedundantAcknowldgementsInDeviceProperties()
        {
            ContentSyncModel desiredPropertiesContentSyncDataMock = new ContentSyncModel
            {
                Requests = new List<ContentSyncRequest>()
            };

            ContentSyncModel reportedPropertiesContentSyncDataMock = new ContentSyncModel
            {
                Acknowledgements = new List<ContentSyncMessage>
                {
                    new ContentSyncMessage { Id = 1, Body = "body" },
                    new ContentSyncMessage { Id = 2, Body = "body" }
                }
            };

            var result = edgeDeviceContentSyncHelper.ClearRedundantAcknowldgements(reportedPropertiesContentSyncDataMock, desiredPropertiesContentSyncDataMock);
            Assert.Empty(result.Acknowledgements);
        }
    }
}

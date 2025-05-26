// ********************************************************************************
// <copyright file="IOTHubConnectionHelperTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ********************************************************************************

namespace MlxLearningWebSite.Tests.DAL.Offline
{
    using Azure.Identity;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Azure.Devices;
    using Microsoft.Azure.Devices.Shared;
    using Microsoft.Azure.Storage.Blob;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts.ServiceContracts;
    using Microsoft.Learning.Mlx.DAL.Offline;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Offline;
    using Microsoft.Learning.Mlx.StAL;
    using Moq;
    using Newtonsoft.Json;
    using Xunit;

    public class IOTHubConnectionHelperTest
    {
        private readonly Mock<CloudStorageHelper> mockCloudStorageHelper;

        private readonly IOTHubConnectionHelper iotHubConnectionHelper;

        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly Mock<RegistryManager> mockRegistryManager;

        public IOTHubConnectionHelperTest()
        {
            mockCloudStorageHelper = TestMockFactory.GetMockCloudStorageHelper();
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockRegistryManager = new Mock<RegistryManager>();
            iotHubConnectionHelper = new IOTHubConnectionHelper(new Mock<ILogger<IOTHubConnectionHelper>>().Object, mockCloudStorageHelper.Object, mockDataAccessFactory.Object, new ManagedIdentityCredential(), mockRegistryManager.Object);
        }

        [Fact]
        public async Task UpdateDevicePropertiesAsync_NoInvocations_IfNoOfflineContent()
        {
            // newly setup device with no existing properties.
            Twin deviceTwin = new Twin
            {
                DeviceId = "deviceId",
                ModuleId = "moduleId",
                ETag = "etag"
            };
            var mockEdgeDeviceContentSync = new Mock<IEdgeDeviceContentSync>();
            mockDataAccessFactory.Setup(mock => mock.GetEdgeDeviceContentSyncInstance(It.IsAny<DatabaseType>())).Returns(mockEdgeDeviceContentSync.Object);
            mockEdgeDeviceContentSync.Setup(mock => mock.GetContentForSyncingAsync(It.IsAny<string>(), It.IsAny<int>())).ReturnsAsync(new List<SQLContentSyncRequestModel>());
            
            mockCloudStorageHelper.Setup(m => m.GetSASUrlForContainer(It.IsAny<string>(), It.IsAny<SharedAccessBlobPermissions>(), It.IsAny<DateTime>())).Returns("sasUrl");

            await iotHubConnectionHelper.UpdateDevicePropertiesAsync(deviceTwin);

            // validations
            var expectedProperties = new ContentSyncModel
            {
                ContainerSasUrl = "sasUrl",
                Requests = new List<ContentSyncRequest>()
            };
            string desiredPropertiesString = JsonConvert.SerializeObject(expectedProperties);
            var expectedDesiredPropeties = $@"{{properties: {{ desired: {{messages: {desiredPropertiesString}}} }} }}";

            mockRegistryManager.Verify(m => m.UpdateTwinAsync("deviceId", "moduleId", expectedDesiredPropeties, "etag"), Times.Once());
        }

        [Fact]
        public async Task UpdateDevicePropertiesAsync_NoInvocations_IfDesiredUpdatedRecently()
        {
            // newly setup device with no existing properties.
            Twin deviceTwin = new Twin
            {
                DeviceId = "deviceId",
                ModuleId = "moduleId",
                ETag = "etag"
            };

            deviceTwin.Properties.Desired = new TwinCollection($@"{{$metadata:{{messages:{{$lastUpdated:'2040-11-04T13:01:03.8661616Z'}} }} }}");
            deviceTwin.Properties.Reported = new TwinCollection($@"{{$metadata:{{messages:{{$lastUpdated:'2040-11-03T13:01:03.8661616Z'}} }} }}");

            await iotHubConnectionHelper.UpdateDevicePropertiesAsync(deviceTwin);

            // assert no interactions.
            mockRegistryManager.Verify(m => m.UpdateTwinAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task UpdateDevicePropertiesAsync_AddsNewRequest()
        {
            // newly setup device with no existing properties.
            Twin deviceTwin = new Twin
            {
                DeviceId = "deviceId",
                ModuleId = "moduleId",
                ETag = "etag"
            };
            deviceTwin.Properties.Desired = new TwinCollection($@"{{}}");
            deviceTwin.Properties.Reported = new TwinCollection($@"{{}}");

            SQLContentSyncRequestModel content = new SQLContentSyncRequestModel
            {
                Id = 1, 
                ActionType = 0,
                CourseUuid = System.Guid.NewGuid(),
                CategoryUuid = System.Guid.NewGuid(),
                CategoryName = "CategoryName"
            };

            List<SQLContentSyncRequestModel> listContent = new List<SQLContentSyncRequestModel>();
            listContent.Add(content);

            var mockEdgeDeviceContentSync = new Mock<IEdgeDeviceContentSync>();
            mockEdgeDeviceContentSync.Setup(mock => mock.GetContentForSyncingAsync("deviceId", It.IsAny<int>())).ReturnsAsync(listContent);
            mockDataAccessFactory.Setup(mock => mock.GetEdgeDeviceContentSyncInstance(It.IsAny<DatabaseType>())).Returns(mockEdgeDeviceContentSync.Object);

            mockCloudStorageHelper.Setup(m => m.GetSASUrlForContainer(It.IsAny<string>(), It.IsAny<SharedAccessBlobPermissions>(), It.IsAny<DateTime>())).Returns("sasUrl");

            // actual call 
            var newSyncRequest = new ContentSyncRequest
            {
                Id = 1, Action = ContentSyncActionType.CourseUpload, Body = JsonConvert.SerializeObject(new CourseUploadSyncMessage
            {
                Id = content.CourseUuid.ToString(),
                CategoryId = content.CategoryUuid.ToString(),
                CategoryName = content.CategoryName
            })
            };

            var request = new List<ContentSyncRequest>() { newSyncRequest };
            await iotHubConnectionHelper.UpdateDevicePropertiesAsync(deviceTwin);

            // validations
            var expectedProperties = new ContentSyncModel
            {
                ContainerSasUrl = "sasUrl",
                Requests = request
            };
            string desiredPropertiesString = JsonConvert.SerializeObject(expectedProperties);
            var expectedDesiredPropeties = $@"{{properties: {{ desired: {{messages: {desiredPropertiesString}}} }} }}";

            mockRegistryManager.Verify(m => m.UpdateTwinAsync("deviceId", "moduleId", expectedDesiredPropeties, "etag"), Times.Once());
        }

        [Fact]
        public async Task UpdateDevicePropertiesAsync_UpdateAcknowledgedRequests()
        {
            // newly setup device with no existing properties.
            Twin deviceTwin = new Twin
            {
                DeviceId = "deviceId",
                ModuleId = "moduleId",
                ETag = "etag"
            };
            var existingRequest1 = new ContentSyncRequest { Id = 1, Action = ContentSyncActionType.CourseUpload, Body = "Body1" };
            var existingRequest2 = new ContentSyncRequest { Id = 2, Action = ContentSyncActionType.CourseUpload, Body = "Body2" };
            var existingRequest3 = new ContentSyncRequest { Id = 3, Action = ContentSyncActionType.CourseUpload, Body = "Body3" };
            var existingDesiredProperty = new ContentSyncModel
            {
                ContainerSasUrl = "sasUrl",
                Requests = new List<ContentSyncRequest>() { existingRequest1, existingRequest2, existingRequest3 }
            };
            var existingProperties = $@"{{messages: {JsonConvert.SerializeObject(existingDesiredProperty)}}}";
            deviceTwin.Properties.Desired = new TwinCollection(existingProperties);
            
            var acknowledgement1 = new ContentSyncMessage() { Id = 1 };
            var acknowledgement2 = new ContentSyncMessage() { Id = 2 };
            var reportedProperties = new ContentSyncModel { Acknowledgements = new List<ContentSyncMessage>() { acknowledgement1, acknowledgement2 } };

            deviceTwin.Properties.Reported = new TwinCollection($@"{{messages: {JsonConvert.SerializeObject(reportedProperties)}}}");

            SQLContentSyncRequestModel content3 = new SQLContentSyncRequestModel
            {
                Id = 3,
                ActionType = 0,
                CourseUuid = Guid.NewGuid(),
                CategoryUuid = Guid.NewGuid(),
                CategoryName = "CategoryName"
            };

            List<SQLContentSyncRequestModel> listContent = new List<SQLContentSyncRequestModel>
            {
                content3
            };

            var mockEdgeDeviceContentSync = new Mock<IEdgeDeviceContentSync>();
            mockDataAccessFactory.Setup(mock => mock.GetEdgeDeviceContentSyncInstance(It.IsAny<DatabaseType>())).Returns(mockEdgeDeviceContentSync.Object);
            mockEdgeDeviceContentSync.Setup(mock => mock.GetContentForSyncingAsync("deviceId", It.IsAny<int>())).ReturnsAsync(listContent);
            mockCloudStorageHelper.Setup(m => m.GetSASUrlForContainer(It.IsAny<string>(), It.IsAny<SharedAccessBlobPermissions>(), It.IsAny<DateTime>())).Returns("sasUrl");

            // actual call 
            await iotHubConnectionHelper.UpdateDevicePropertiesAsync(deviceTwin);

            // actual call 
            var newSyncRequest3 = new ContentSyncRequest
            {
                Id = 3,
                Action = ContentSyncActionType.CourseUpload,
                Body = JsonConvert.SerializeObject(new CourseUploadSyncMessage
                {
                    Id = content3.CourseUuid.ToString(),
                    CategoryId = content3.CategoryUuid.ToString(),
                    CategoryName = content3.CategoryName
                })
            };

            var request = new List<ContentSyncRequest>() { newSyncRequest3 };

            // validations
            var expectedProperties = new ContentSyncModel
            {
                ContainerSasUrl = "sasUrl",
                Requests = request
            };
            var expectedDesiredPropeties = $@"{{properties: {{ desired: {{messages: {JsonConvert.SerializeObject(expectedProperties)}}} }} }}";

            mockCloudStorageHelper.Verify(m => m.IsSASTokenStale(It.IsAny<string>(), It.IsAny<int>()), Times.Once());
            mockEdgeDeviceContentSync.Verify(m => m.UpdateAcknowledgement(new List<int>() { 1, 2 }), Times.Once());
            mockEdgeDeviceContentSync.Verify(m => m.IncrementRetryCount(new List<int>() { 3 }), Times.Once());
            mockRegistryManager.Verify(m => m.UpdateTwinAsync("deviceId", "moduleId", expectedDesiredPropeties, "etag"), Times.Once());
        }

        [Fact]
        public async Task UpdateDevicePropertiesAsync_UpdatesSasTokenIfStale()
        {
            // newly setup device with no existing properties.
            Twin deviceTwin = new Twin
            {
                DeviceId = "deviceId",
                ModuleId = "moduleId",
                ETag = "etag"
            };

            var existingDesiredProperty = new ContentSyncModel
            {
                ContainerSasUrl = "sasUrl",
                Requests = null
            };

            var existingProperties = $@"{{messages: {JsonConvert.SerializeObject(existingDesiredProperty)}}}";
            deviceTwin.Properties.Desired = new TwinCollection(existingProperties);
            deviceTwin.Properties.Reported = new TwinCollection($@"{{}}");

            mockCloudStorageHelper.Setup(m => m.IsSASTokenStale(It.IsAny<string>(), It.IsAny<int>())).Returns(true);
            mockCloudStorageHelper.Setup(m => m.GetSASUrlForContainer(It.IsAny<string>(), It.IsAny<SharedAccessBlobPermissions>(), It.IsAny<DateTime>())).Returns("UpdatedSAS");

            var mockEdgeDeviceContentSync = new Mock<IEdgeDeviceContentSync>();
            mockDataAccessFactory.Setup(mock => mock.GetEdgeDeviceContentSyncInstance(It.IsAny<DatabaseType>())).Returns(mockEdgeDeviceContentSync.Object);
            mockEdgeDeviceContentSync.Setup(mock => mock.GetContentForSyncingAsync(It.IsAny<string>(), It.IsAny<int>())).ReturnsAsync(new List<SQLContentSyncRequestModel>());

            // actual call 
            await iotHubConnectionHelper.UpdateDevicePropertiesAsync(deviceTwin);

            // validations
            var expectedProperties = new ContentSyncModel
            {
                ContainerSasUrl = "UpdatedSAS",
                Requests = new List<ContentSyncRequest>()
            };
            var expectedDesiredPropeties = $@"{{properties: {{ desired: {{messages: {JsonConvert.SerializeObject(expectedProperties)}}} }} }}";

            mockRegistryManager.Verify(m => m.UpdateTwinAsync("deviceId", "moduleId", expectedDesiredPropeties, "etag"), Times.Once());
        }

        [Fact]
        public async Task UpdateDeviceIdentity()
        {
            EdgeDevice edgeDevice = new EdgeDevice
            {
                DevicePrefix = "P",
                DeviceName = "Device-name"
            };

            Twin deviceTwin = new Twin
            {
                DeviceId = "deviceId",
                ModuleId = "moduleId",
                ETag = "etag"
            };

            mockRegistryManager.Setup(m => m.GetTwinAsync("Device-name", "mctwebsite")).ReturnsAsync(deviceTwin);

            // actual call
            await iotHubConnectionHelper.PublishDeviceIdentityAsync(edgeDevice);

            EdgeDeviceIdentityRegistrationModel edgeDeviceIdentity = new EdgeDeviceIdentityRegistrationModel
            {
                DevicePrefix = edgeDevice.DevicePrefix
            };

            string identityString = JsonConvert.SerializeObject(edgeDeviceIdentity);
            var expectedDesiredProperties = $@"{{properties: {{ desired: {{{"identity"}: {identityString}}} }} }}";
            mockRegistryManager.Verify(m => m.UpdateTwinAsync("deviceId", "moduleId", expectedDesiredProperties, "etag"), Times.Once());
        }
    }
}
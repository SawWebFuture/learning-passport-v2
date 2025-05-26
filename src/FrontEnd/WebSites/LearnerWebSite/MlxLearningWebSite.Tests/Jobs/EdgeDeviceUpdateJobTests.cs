// ***********************************************************************
// <copyright file="EdgeDeviceUpdateJobTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace MlxLearningWebSite.Tests.Jobs
{
    using System;
    using System.Threading.Tasks;
    using Azure.Identity;
    using Microsoft.Azure.Devices;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.ServiceContracts;
    using Microsoft.Learning.Mlx.DAL.Offline;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models.Offline;
    using Microsoft.Learning.Mlx.SAL.Offline;
    using Microsoft.Learning.Mlx.StAL;
    using Moq;
    using Xunit;

    public class EdgeDeviceUpdateJobTests
    {
        private readonly EdgeDeviceUpdateHelper edgeDeviceUpdateHelper;

        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly Mock<IOTHubConnectionHelper> mockIotHubConnectionHelper;

        private readonly EdgeDeviceRegistrationData sampleDeviceRegistration = new EdgeDeviceRegistrationData
        {
            DeviceId = "TestDevice"
        };

        private readonly EdgeDevice sampleDeviceNoPrefixInactive = new EdgeDevice
        {
            DeviceId = 1,
            DeviceName = "TestDevice",
            DevicePrefix = null,
            IsActive = false
        };

        private readonly EdgeDevice sampleDevice = new EdgeDevice
        {
            DeviceId = 2,
            DeviceName = "TestDevice",
            DevicePrefix = "C",
            IsActive = true
        };

        public EdgeDeviceUpdateJobTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();

            Mock<CloudStorageHelper> mockCloudStorageHelper = TestMockFactory.GetMockCloudStorageHelper();
            Mock<RegistryManager> mockRegistryManager = new Mock<RegistryManager>();
            mockIotHubConnectionHelper = new Mock<IOTHubConnectionHelper>(new Mock<ILogger<IOTHubConnectionHelper>>().Object, mockCloudStorageHelper.Object, mockDataAccessFactory.Object, new ManagedIdentityCredential(), mockRegistryManager.Object);
            edgeDeviceUpdateHelper = new EdgeDeviceUpdateHelper(new Mock<ILogger<EdgeDeviceUpdateHelper>>().Object, mockIotHubConnectionHelper.Object, mockDataAccessFactory.Object);
        }

        [Fact]
        public async Task RegisterDeviceAsync_Valid()
        {
            Mock<IEdgeDevice> mockEdgeDeviceDAO = new Mock<IEdgeDevice>();

            mockEdgeDeviceDAO.Setup(m => m.GetEdgeDeviceByNameAsync(sampleDeviceRegistration.DeviceId)).ReturnsAsync(default(EdgeDevice));
            mockDataAccessFactory.Setup(m => m.GetEdgeDeviceInstance(DatabaseType.MSSQL)).Returns(mockEdgeDeviceDAO.Object);

            var result = await edgeDeviceUpdateHelper.RegisterDeviceAsync(sampleDeviceRegistration);
            Assert.True(result);
        }

        [Fact]
        public async Task RegisterDeviceAsync_DeviceExists()
        {
            Mock<IEdgeDevice> mockEdgeDeviceDAO = new Mock<IEdgeDevice>();

            mockEdgeDeviceDAO.Setup(m => m.GetEdgeDeviceByNameAsync(sampleDeviceRegistration.DeviceId)).ReturnsAsync(sampleDeviceNoPrefixInactive);
            mockDataAccessFactory.Setup(m => m.GetEdgeDeviceInstance(DatabaseType.MSSQL)).Returns(mockEdgeDeviceDAO.Object);

            var result = await edgeDeviceUpdateHelper.RegisterDeviceAsync(sampleDeviceRegistration);
            Assert.True(result);
        }

        [Fact]
        public async Task RegisterDeviceAsync_NewDevice_DeviceAdditionFails()
        {
            Mock<IEdgeDevice> mockEdgeDeviceDAO = new Mock<IEdgeDevice>();

            mockEdgeDeviceDAO.Setup(m => m.GetEdgeDeviceByNameAsync(sampleDeviceRegistration.DeviceId)).ReturnsAsync(default(EdgeDevice));
            mockEdgeDeviceDAO.Setup(m => m.AddEdgeDevice(It.IsAny<EdgeDevice>())).Throws(new Exception());
            mockDataAccessFactory.Setup(m => m.GetEdgeDeviceInstance(DatabaseType.MSSQL)).Returns(mockEdgeDeviceDAO.Object);

            var ex = Assert.ThrowsAsync<SangamException>(async () => await edgeDeviceUpdateHelper.RegisterDeviceAsync(sampleDeviceRegistration));
        }

        [Fact]
        public async Task RegisterDeviceAsync_NewDevice_DeviceUpdateFails()
        {
            Mock<IEdgeDevice> mockEdgeDeviceDAO = new Mock<IEdgeDevice>();

            mockEdgeDeviceDAO.Setup(m => m.GetEdgeDeviceByNameAsync(sampleDeviceRegistration.DeviceId)).ReturnsAsync(default(EdgeDevice));
            mockEdgeDeviceDAO.Setup(m => m.UpdateEdgeDevice(It.IsAny<EdgeDevice>())).Throws(new Exception());
            mockDataAccessFactory.Setup(m => m.GetEdgeDeviceInstance(DatabaseType.MSSQL)).Returns(mockEdgeDeviceDAO.Object);

            var ex = Assert.ThrowsAsync<SangamException>(async () => await edgeDeviceUpdateHelper.RegisterDeviceAsync(sampleDeviceRegistration));
        }

        [Fact]
        public async Task RegisterDeviceAsync_ExistingDevice_DeviceUpdateFails()
        {
            Mock<IEdgeDevice> mockEdgeDeviceDAO = new Mock<IEdgeDevice>();

            mockEdgeDeviceDAO.Setup(m => m.GetEdgeDeviceByNameAsync(sampleDeviceRegistration.DeviceId)).ReturnsAsync(sampleDeviceNoPrefixInactive);
            mockEdgeDeviceDAO.Setup(m => m.UpdateEdgeDevice(It.IsAny<EdgeDevice>())).Throws(new Exception());
            mockDataAccessFactory.Setup(m => m.GetEdgeDeviceInstance(DatabaseType.MSSQL)).Returns(mockEdgeDeviceDAO.Object);

            var ex = Assert.ThrowsAsync<SangamException>(async () => await edgeDeviceUpdateHelper.RegisterDeviceAsync(sampleDeviceRegistration));
        }

        [Fact]
        public async Task RegisterDeviceAsync_PublishReportedPropertiesFails()
        {
            Mock<IEdgeDevice> mockEdgeDeviceDAO = new Mock<IEdgeDevice>();

            mockEdgeDeviceDAO.Setup(m => m.GetEdgeDeviceByNameAsync(sampleDeviceRegistration.DeviceId)).ReturnsAsync(default(EdgeDevice));
            mockDataAccessFactory.Setup(m => m.GetEdgeDeviceInstance(DatabaseType.MSSQL)).Returns(mockEdgeDeviceDAO.Object);
            mockIotHubConnectionHelper.Setup(m => m.PublishDeviceIdentityAsync(It.IsAny<EdgeDevice>())).ThrowsAsync(new Exception());
            var ex = Assert.ThrowsAsync<SangamException>(async () => await edgeDeviceUpdateHelper.RegisterDeviceAsync(sampleDeviceRegistration));
        }

        [Fact]
        public async Task DeactivateDeviceAsync_Valid()
        {
            Mock<IEdgeDevice> mockEdgeDeviceDAO = new Mock<IEdgeDevice>();

            mockEdgeDeviceDAO.Setup(m => m.GetEdgeDeviceByNameAsync(sampleDeviceRegistration.DeviceId)).ReturnsAsync(sampleDevice);
            mockDataAccessFactory.Setup(m => m.GetEdgeDeviceInstance(DatabaseType.MSSQL)).Returns(mockEdgeDeviceDAO.Object);

            var result = await edgeDeviceUpdateHelper.DeactivateDeviceAsync(sampleDeviceRegistration);
            Assert.True(result);
        }

        [Fact]
        public async Task DeactivateDeviceAsync_DeviceNotExists()
        {
            Mock<IEdgeDevice> mockEdgeDeviceDAO = new Mock<IEdgeDevice>();

            mockEdgeDeviceDAO.Setup(m => m.GetEdgeDeviceByNameAsync(sampleDeviceRegistration.DeviceId)).ReturnsAsync(default(EdgeDevice));
            mockDataAccessFactory.Setup(m => m.GetEdgeDeviceInstance(DatabaseType.MSSQL)).Returns(mockEdgeDeviceDAO.Object);

            var ex = Assert.ThrowsAsync<SangamException>(async () => await edgeDeviceUpdateHelper.DeactivateDeviceAsync(sampleDeviceRegistration));
        }

        [Fact]
        public async Task DeactivateDeviceAsync_ExistingDevice_DeviceUpdateFails()
        {
            Mock<IEdgeDevice> mockEdgeDeviceDAO = new Mock<IEdgeDevice>();

            mockEdgeDeviceDAO.Setup(m => m.GetEdgeDeviceByNameAsync(sampleDeviceRegistration.DeviceId)).ReturnsAsync(sampleDevice);
            mockEdgeDeviceDAO.Setup(m => m.UpdateEdgeDevice(It.IsAny<EdgeDevice>())).Throws(new Exception());
            mockDataAccessFactory.Setup(m => m.GetEdgeDeviceInstance(DatabaseType.MSSQL)).Returns(mockEdgeDeviceDAO.Object);

            var ex = Assert.ThrowsAsync<SangamException>(async () => await edgeDeviceUpdateHelper.DeactivateDeviceAsync(sampleDeviceRegistration));
        }
    }
}

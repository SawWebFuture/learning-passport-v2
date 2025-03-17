// ***********************************************************************************
// <copyright file="EdgeDeviceIdentityHelperTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Learning.Mlx.DAL;
using Microsoft.Learning.Mlx.DAL.Contracts;
using Microsoft.Learning.Mlx.DataAccess.Entities;
using Microsoft.Learning.Mlx.Models.Offline;
using Microsoft.Learning.Mlx.SAL.Helpers;
using Moq;
using Xunit;

namespace MlxLearningWebSite.Tests.SAL.Helpers
{
    public class EdgeDeviceIdentityHelperTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly Mock<IotEdgeDeviceConnectionHelper> mockIotEdgeDeviceConnectionHelper;

        private readonly EdgeDeviceIdentityHelper edgeDeviceIdentityHelper;

        private readonly EdgeDeviceIdentityRegistrationModel sampleDeviceIdentityRegistration = new EdgeDeviceIdentityRegistrationModel
        {
            DevicePrefix = "TD"
        };

        private readonly EdgeDevice sampleEdgeDevice = new EdgeDevice
        {
            DevicePrefix = "TD",
            DeviceName = "TestDevice",
            DeviceId = 1
        };

        public EdgeDeviceIdentityHelperTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockIotEdgeDeviceConnectionHelper = new Mock<IotEdgeDeviceConnectionHelper>(new Mock<ILogger<IotEdgeDeviceConnectionHelper>>().Object);
            edgeDeviceIdentityHelper = new EdgeDeviceIdentityHelper(new Mock<ILogger<EdgeDeviceIdentityHelper>>().Object, mockIotEdgeDeviceConnectionHelper.Object, mockDataAccessFactory.Object);
        }

        [Fact]
        public async Task RegisterEdgeDeviceIdentityAsync_RegisterSuccess()
        {
            Mock<IEdgeDevice> mockEdgeDeviceDAO = new Mock<IEdgeDevice>();
            mockEdgeDeviceDAO.Setup(mock => mock.GetEdgeDeviceByNameAsync(It.IsAny<string>())).ReturnsAsync(default(EdgeDevice));
            mockEdgeDeviceDAO.Setup(mock => mock.AddEdgeDevice(It.IsAny<EdgeDevice>())).Returns(1);
            mockDataAccessFactory.Setup(mock => mock.GetEdgeDeviceInstance(DatabaseType.MSSQL)).Returns(mockEdgeDeviceDAO.Object);
            mockIotEdgeDeviceConnectionHelper.Setup(mock => mock.GetDesiredDeviceIdentityAsync()).ReturnsAsync(sampleDeviceIdentityRegistration);

            var result = await edgeDeviceIdentityHelper.RegisterEdgeDeviceIdentityAsync();

            mockEdgeDeviceDAO.Verify(mock => mock.AddEdgeDevice(It.IsAny<EdgeDevice>()), Times.Once);
            Assert.True(result);
        }

        [Fact]
        public async Task RegisterEdgeDeviceIdentityAsync_RegisterFailure_DbInsertFailure()
        {
            Mock<IEdgeDevice> mockEdgeDeviceDAO = new Mock<IEdgeDevice>();
            mockEdgeDeviceDAO.Setup(mock => mock.GetEdgeDeviceByNameAsync(It.IsAny<string>())).ReturnsAsync(default(EdgeDevice));
            mockEdgeDeviceDAO.Setup(mock => mock.AddEdgeDevice(It.IsAny<EdgeDevice>())).Throws(new Exception("Db insert failure"));
            mockDataAccessFactory.Setup(mock => mock.GetEdgeDeviceInstance(DatabaseType.MSSQL)).Returns(mockEdgeDeviceDAO.Object);
            mockIotEdgeDeviceConnectionHelper.Setup(mock => mock.GetDesiredDeviceIdentityAsync()).ReturnsAsync(sampleDeviceIdentityRegistration);

            var result = await edgeDeviceIdentityHelper.RegisterEdgeDeviceIdentityAsync();

            mockEdgeDeviceDAO.Verify(mock => mock.AddEdgeDevice(It.IsAny<EdgeDevice>()), Times.Once);
            Assert.False(result);
        }

        [Fact]
        public async Task RegisterEdgeDeviceIdentityAsync_RegisterFailure_EmptyDeviceProps()
        {
            Mock<IEdgeDevice> mockEdgeDeviceDAO = new Mock<IEdgeDevice>();
            mockEdgeDeviceDAO.Setup(mock => mock.GetEdgeDeviceByNameAsync(It.IsAny<string>())).ReturnsAsync(default(EdgeDevice));
            mockDataAccessFactory.Setup(mock => mock.GetEdgeDeviceInstance(DatabaseType.MSSQL)).Returns(mockEdgeDeviceDAO.Object);
            mockIotEdgeDeviceConnectionHelper.Setup(mock => mock.GetDesiredDeviceIdentityAsync()).ReturnsAsync((EdgeDeviceIdentityRegistrationModel)null);

            var result = await edgeDeviceIdentityHelper.RegisterEdgeDeviceIdentityAsync();

            mockEdgeDeviceDAO.Verify(mock => mock.AddEdgeDevice(It.IsAny<EdgeDevice>()), Times.Never);
            Assert.False(result);
        }

        [Fact]
        public async Task RegisterEdgeDeviceIdentityAsync_RegisterSuccess_AlreadyRegistered()
        {
            Mock<IEdgeDevice> mockEdgeDeviceDAO = new Mock<IEdgeDevice>();
            mockEdgeDeviceDAO.Setup(mock => mock.GetEdgeDeviceByNameAsync(It.IsAny<string>())).ReturnsAsync(sampleEdgeDevice);
            mockDataAccessFactory.Setup(mock => mock.GetEdgeDeviceInstance(DatabaseType.MSSQL)).Returns(mockEdgeDeviceDAO.Object);

            var result = await edgeDeviceIdentityHelper.RegisterEdgeDeviceIdentityAsync();

            mockEdgeDeviceDAO.Verify(mock => mock.AddEdgeDevice(It.IsAny<EdgeDevice>()), Times.Never);
            Assert.True(result);
        }
    }
}

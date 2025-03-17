// ***********************************************************************************
// <copyright file="EdgeDeviceServiceInternalTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.SAL
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.Models.Offline;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Moq;
    using Xunit;

    /// <summary>
    /// Unit tests for EdgeDeviceServiceInternal class
    /// </summary>
    public class EdgeDeviceServiceInternalTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly EdgeDeviceServiceInternal edgeDeviceServiceInternal;

        public EdgeDeviceServiceInternalTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            edgeDeviceServiceInternal = new EdgeDeviceServiceInternal(mockDataAccessFactory.Object);
        }

        [Theory]
        [InlineData(0, 100)]
        [InlineData(0, 50)]
        [InlineData(10, 100)]
        [InlineData(5, 20)]
        [InlineData(100, 10)]
        public async Task GetEdgeDevices_NextLinkNotNull(int skip, int pageSize)
        {
            int totalDeviceCount = 120;
            Mock<IEdgeDevice> sqlEdgeDevice = new Mock<IEdgeDevice>();
            sqlEdgeDevice.Setup(mock => mock.GetDeviceCountAsync()).ReturnsAsync(totalDeviceCount);
            sqlEdgeDevice.Setup(mock => mock.GetEdgeDevices(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<EdgeDeviceModel>());

            mockDataAccessFactory.Setup(mock => mock.GetEdgeDeviceInstance(DatabaseType.MSSQL)).Returns(sqlEdgeDevice.Object);
            
            string expectedNextLink = $"?skip={skip + pageSize}&pageSize={pageSize}";

            var result = await edgeDeviceServiceInternal.GetEdgeDevicesAsync(skip, pageSize);
            Assert.IsType<List<EdgeDeviceModel>>(result.EdgeDevices);
            Assert.Equal(totalDeviceCount, result.TotalDeviceCount);
            Assert.NotNull(result.NextLink);
            Assert.Equal(expectedNextLink, result.NextLink);
        }

        [Theory]
        [InlineData(30, 100)]
        [InlineData(0, 150)]
        [InlineData(150, 10)]
        [InlineData(150, 150)]
        public async Task GetEdgeDevices_NextLinkNull(int skip, int pageSize)
        {
            int totalDeviceCount = 120;
            Mock<IEdgeDevice> sqlEdgeDevice = new Mock<IEdgeDevice>();
            sqlEdgeDevice.Setup(mock => mock.GetDeviceCountAsync()).ReturnsAsync(totalDeviceCount);
            sqlEdgeDevice.Setup(mock => mock.GetEdgeDevices(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<EdgeDeviceModel>());

            mockDataAccessFactory.Setup(mock => mock.GetEdgeDeviceInstance(DatabaseType.MSSQL)).Returns(sqlEdgeDevice.Object);

            var result = await edgeDeviceServiceInternal.GetEdgeDevicesAsync(skip, pageSize);
            Assert.IsType<List<EdgeDeviceModel>>(result.EdgeDevices);
            Assert.Equal(totalDeviceCount, result.TotalDeviceCount);
            Assert.Null(result.NextLink);
        }

        [Fact]
        public async Task GetEdgeDevices_ThrowsIfGetDeviceCountFails()
        {
            Mock<IEdgeDevice> sqlEdgeDevice = new Mock<IEdgeDevice>();
            sqlEdgeDevice.Setup(mock => mock.GetDeviceCountAsync()).Throws(new Exception());
            
            mockDataAccessFactory.Setup(mock => mock.GetEdgeDeviceInstance(DatabaseType.MSSQL)).Returns(sqlEdgeDevice.Object);

            var exception = await Assert.ThrowsAsync<Exception>(() => edgeDeviceServiceInternal.GetEdgeDevicesAsync(It.IsAny<int>(), It.IsAny<int>()));
        }

        [Fact]
        public async Task GetEdgeDevices_ThrowsIfGetDevicesFails()
        {
            Mock<IEdgeDevice> sqlEdgeDevice = new Mock<IEdgeDevice>();
            sqlEdgeDevice.Setup(mock => mock.GetEdgeDevices(It.IsAny<int>(), It.IsAny<int>())).Throws(new Exception());

            mockDataAccessFactory.Setup(mock => mock.GetEdgeDeviceInstance(DatabaseType.MSSQL)).Returns(sqlEdgeDevice.Object);

            var exception = await Assert.ThrowsAsync<Exception>(() => edgeDeviceServiceInternal.GetEdgeDevicesAsync(It.IsAny<int>(), It.IsAny<int>()));
        }
    }
}

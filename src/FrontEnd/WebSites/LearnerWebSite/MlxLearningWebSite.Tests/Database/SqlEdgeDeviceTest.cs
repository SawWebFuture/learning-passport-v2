// ***********************************************************************************
// <copyright file="SqlEdgeDeviceTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Implementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models.Offline;
    using Moq;
    using Xunit;

    [Collection("DatabaseTests")]

    public class SqlEdgeDeviceTest : IDisposable
    {
        private readonly IEdgeDevice sqlEdgeDevices;

        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        public SqlEdgeDeviceTest()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockDataAccessFactory.Setup(m => m.GetAuditLogInstance(DatabaseType.MSSQL)).Returns(new Mock<IAuditLog>().Object);
            sqlEdgeDevices = new SqlEdgeDevice(DbTestsHelper.GetDatabaseContext(), mockDataAccessFactory.Object);
        }

        [Fact]
        public async Task GetEdgeDeviceByNameAsync_ValidDevice()
        {
            EdgeDevice device = DbTestsHelper.CreateEdgeDevice("TestDevice1", "TD1");
            EdgeDevice result = await sqlEdgeDevices.GetEdgeDeviceByNameAsync(device.DeviceName);
            CompareEntites(device, result);
        }

        [Fact]
        public async Task GetEdgeDeviceByNameAsync_InvalidDevice()
        {
            EdgeDevice device = DbTestsHelper.CreateEdgeDevice("TestDevice2", "TD2");
            EdgeDevice result = await sqlEdgeDevices.GetEdgeDeviceByNameAsync(Guid.NewGuid().ToString());
            Assert.Null(result);
        }

        [Fact]
        public async Task AddEdgeDevice_ValidDevice()
        {
            EdgeDevice edgeDevice = new EdgeDevice
            {
                DeviceName = "Edge1",
                DevicePrefix = "E1"
            };

            int result = -1;

            result = sqlEdgeDevices.AddEdgeDevice(edgeDevice);

            EdgeDevice actualDevice = await sqlEdgeDevices.GetEdgeDeviceByNameAsync(edgeDevice.DeviceName);
            Assert.NotEqual(-1, result);
            CompareEntites(edgeDevice, actualDevice);
        }

        [Fact]
        public void AddEdgeDevice_InvalidDevice()
        {
            EdgeDevice edgeDevice = new EdgeDevice
            {
                DeviceName = "Edge2",
                DevicePrefix = "E2"
            };

            DbTestsHelper.CreateEdgeDevice(edgeDevice.DeviceName, edgeDevice.DevicePrefix);

            var ex = Assert.Throws<SangamException>(() => sqlEdgeDevices.AddEdgeDevice(edgeDevice));
        }

        [Fact]
        public async Task UpdateDevice_ValidDevice()
        {
            EdgeDevice edgeDevice = new EdgeDevice
            {
                DeviceName = "Edge3",
                DevicePrefix = "E3"
            };

            DbTestsHelper.CreateEdgeDevice(edgeDevice.DeviceName, edgeDevice.DevicePrefix);

            edgeDevice = await sqlEdgeDevices.GetEdgeDeviceByNameAsync(edgeDevice.DeviceName);

            edgeDevice.DevicePrefix = "E3_1";
            edgeDevice.IsActive = false;

            sqlEdgeDevices.UpdateEdgeDevice(edgeDevice);

            EdgeDevice actualDevice = await sqlEdgeDevices.GetEdgeDeviceByNameAsync(edgeDevice.DeviceName);
            CompareEntites(edgeDevice, actualDevice);
        }

        [Fact]
        public async Task UpdateDevice_InvalidDevice()
        {
            EdgeDevice edgeDevice = new EdgeDevice
            {
                DeviceName = "Edge4",
                DevicePrefix = "E4"
            };

            DbTestsHelper.CreateEdgeDevice(edgeDevice.DeviceName, edgeDevice.DevicePrefix);

            edgeDevice = await sqlEdgeDevices.GetEdgeDeviceByNameAsync(edgeDevice.DeviceName);

            EdgeDevice edgeDeviceUpdate = new EdgeDevice
            {
                DeviceId = edgeDevice.DeviceId + 100,
                DeviceName = edgeDevice.DeviceName,
                DevicePrefix = "E4_1",
                IsActive = !edgeDevice.IsActive,
            };

            var ex = Assert.Throws<SangamException>(() => sqlEdgeDevices.UpdateEdgeDevice(edgeDeviceUpdate));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(10)]
        public async Task GetDeviceCountAsync(int count)
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            await dbContext.Database.ExecuteSqlCommandAsync("DELETE FROM MSLCatalog.EdgeDevice");

            for (int i = 0; i < count; i++)
            {
                DbTestsHelper.CreateEdgeDevice("Device" + i.ToString(), i.ToString());
            }

            var result = await sqlEdgeDevices.GetDeviceCountAsync();
            Assert.Equal(count, result);
        }

        [Theory]
        [InlineData(0, 10)]
        [InlineData(5, 15)]
        [InlineData(10, 100)]
        [InlineData(20, 5)]

        public async Task GetEdgeDevices(int skip, int pageSize)
        {
            // Clearing rows in table
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            await dbContext.Database.ExecuteSqlCommandAsync("DELETE FROM MSLCatalog.EdgeDevice");
            
            // Creating 20 devices
            int totalDeviceCount = 20;
            List<EdgeDevice> edgeDeviceList = new List<EdgeDevice>();

            for (int i = 0; i < totalDeviceCount; i++)
            {
                EdgeDevice edgeDevice = DbTestsHelper.CreateEdgeDevice("Device" + i.ToString(), i.ToString());
                edgeDeviceList.Add(edgeDevice);
            }

            // Calling method to be tested
            List<EdgeDeviceModel> result = sqlEdgeDevices.GetEdgeDevices(skip, pageSize).ToList();

            if (skip + pageSize < totalDeviceCount)
            {
                Assert.Equal(pageSize, result.Count);
                for (int i = 0; i < pageSize; i++)
                {
                    CompareEntities(edgeDeviceList.ElementAt(skip + i), result.ElementAt(i));
                }
            }
            else
            {
                int expectedCount = Math.Max(totalDeviceCount - skip, 0);
                Assert.Equal(expectedCount, result.Count);
                
                if (expectedCount > 0)
                {
                    for (int i = 0; i < expectedCount; i++)
                    {
                        CompareEntities(edgeDeviceList.ElementAt(skip + i), result.ElementAt(i));
                    }                    
                }
            }
        }

        /// <summary>
        /// Cleanup all tables post the run.
        /// [TODO]:: find a better way to do this.
        /// </summary>
        public void Dispose()
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.AuditLog");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.EdgeDevice");
            dbContext.SaveChanges();
        }

        private void CompareEntites(EdgeDevice expected, EdgeDevice actual)
        {
            Assert.Equal(expected.DeviceId, actual.DeviceId);
            Assert.Equal(expected.DeviceName, actual.DeviceName);
            Assert.Equal(expected.DevicePrefix, actual.DevicePrefix);
            Assert.Equal(expected.IsActive, actual.IsActive);
        }

        private void CompareEntities(EdgeDevice expected, EdgeDeviceModel actual)
        {
            Assert.Equal(expected.DeviceId, actual.DeviceId);
            Assert.Equal(expected.DeviceName, actual.DeviceName);
            Assert.Equal(expected.DevicePrefix, actual.DevicePrefix);
            Assert.Equal(expected.IsActive, actual.IsActive);
        }
    }
}

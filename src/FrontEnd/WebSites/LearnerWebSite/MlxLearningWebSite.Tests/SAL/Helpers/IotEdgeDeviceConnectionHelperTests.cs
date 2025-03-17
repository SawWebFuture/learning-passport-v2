// ***********************************************************************************
// <copyright file="IotEdgeDeviceConnectionHelperTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.SAL.Helpers
{
    using System.Collections.Generic;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Models.Offline;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Moq;
    using Xunit;

    public class IotEdgeDeviceConnectionHelperTests
    {
        private const string DesiredPropertiesWithoutContentSyncData = @"{desired:{}}";

        private const string DesiredPropertiesWithContentSyncData = @"{messages:{requests : [{action: 0, id: 1, body: '{ id:\'courseUUID1\', categoryId:\'categoryUUID1\', categoryName:\'sampleCategory\'}'}], containerSasUrl: 'sampleurl' }}";

        private const string ReportedPropertiesWithoutContentSyncData = @"{reported:{}}";

        private const string ReportedPropertiesWithContentSyncData = @"{messages:{containerSasUrl:null, requests:null, acknowledgements:[{id:1,body:null}]}}";

        private readonly IotEdgeDeviceConnectionHelper iotEdgeDeviceConnectionHelper;

        public IotEdgeDeviceConnectionHelperTests()
        {
            iotEdgeDeviceConnectionHelper = new IotEdgeDeviceConnectionHelper(new Mock<ILogger<IotEdgeDeviceConnectionHelper>>().Object);
        }

        [Theory]
        [InlineData(DesiredPropertiesWithoutContentSyncData)]
        [InlineData(ReportedPropertiesWithoutContentSyncData)]
        public void GetContentSyncDataFromDeviceProperties_NoContentSyncData(string deviceProperties)
        {
            var result = iotEdgeDeviceConnectionHelper.GetContentSyncDataFromDeviceProperties(deviceProperties);
            Assert.IsType<ContentSyncModel>(result);
            Assert.Null(result.ContainerSasUrl);
            Assert.Null(result.Acknowledgements);
            Assert.Null(result.Requests);
        }

        [Fact]
        public void GetContentSyncDataFromDeviceProperties_WithContentSyncData_DesiredProperties()
        {
            var result = iotEdgeDeviceConnectionHelper.GetContentSyncDataFromDeviceProperties(DesiredPropertiesWithContentSyncData);
            Assert.NotNull(result);
            Assert.IsType<ContentSyncModel>(result);
            Assert.IsType<List<ContentSyncRequest>>(result.Requests);
            Assert.IsType<string>(result.ContainerSasUrl);
            Assert.Null(result.Acknowledgements);
        }

        [Fact]
        public void GetContentSyncDataFromDeviceProperties_WithContentSyncData_ReportedProperties()
        {
            var result = iotEdgeDeviceConnectionHelper.GetContentSyncDataFromDeviceProperties(ReportedPropertiesWithContentSyncData);
            Assert.NotNull(result);
            Assert.IsType<ContentSyncModel>(result);
            Assert.IsType<List<ContentSyncMessage>>(result.Acknowledgements);
            Assert.Null(result.ContainerSasUrl);
            Assert.Null(result.Requests);
        }
    }
}

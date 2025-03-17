// ***********************************************************************
// <copyright file="EditCourseHelperTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MlxLearningWebSite.Tests.Helpers
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Queues;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.NotificationLayer.Implementation;
    using Moq;
    using Xunit;

    public class EditCourseHelperTests
    {
        private EditCourseHelper editCourseHelper;
        private Mock<IDataAccessFactory> mockDataAccessFactory;

        public EditCourseHelperTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            var mockConfigHelper = new Mock<ConfigHelper>();
            var mockCloudStorageHelper = TestMockFactory.GetMockCloudStorageHelper();
            var mockQueueServiceProvider = new Mock<QueueServiceProvider>(mockCloudStorageHelper.Object);
            var mockAsyncOrchestrator = TestMockFactory.GetMockAsyncOrchestrator(mockDataAccessFactory, mockQueueServiceProvider, mockConfigHelper);

            var mockManageUser = new Mock<IManageUserService>();
            var mockUserAdditionAsyncProcessor = new Mock<UserAdditionAsyncProcessor>(new Mock<ILogger<UserAdditionAsyncProcessor>>().Object, mockDataAccessFactory.Object);
            var mockSmartGroupOperationHelper = new Mock<SmartGroupOperationHelper>(new Mock<ILogger<SmartGroupOperationHelper>>().Object, mockDataAccessFactory.Object);
            var mockSmartGroupUserUpdationAsyncProcessor = new Mock<SmartGroupUserUpdationAsyncProcessor>(new Mock<ILogger<SmartGroupUserUpdationAsyncProcessor>>().Object, mockDataAccessFactory.Object, mockSmartGroupOperationHelper.Object);
            var mockUserDataImportHelper = new Mock<UserDataImportHelper>(new Mock<ILogger<UserDataImportHelper>>().Object, mockDataAccessFactory.Object, mockAsyncOrchestrator.Object, mockUserAdditionAsyncProcessor.Object, mockSmartGroupUserUpdationAsyncProcessor.Object, mockManageUser.Object);

            Mock<NotificationProcessorFactory> mockNotificationProcessorFactory = new Mock<NotificationProcessorFactory>(new Mock<ILogger<NotificationProcessorFactory>>().Object, mockDataAccessFactory.Object, mockConfigHelper.Object);
            var mockNotificationHelper = new Mock<NotificationHelper>(mockDataAccessFactory.Object, mockNotificationProcessorFactory.Object, mockConfigHelper.Object);

            editCourseHelper = new EditCourseHelper(
                mockDataAccessFactory.Object,
                mockUserDataImportHelper.Object,
                mockNotificationHelper.Object);
        }

        [Fact]
        public async Task ImportUsersIntoCourse_ValidDataSuccess()
        {
            var mockCourseDAO = new Mock<ICourse>();
            var mockCourseDTO = new Mock<CourseDTO>();
            var mockCourseUserDAO = new Mock<ICourseUser>();
            int courseId = 1;
            int userId = 1;

            mockDataAccessFactory.Setup(mock => mock.GetCourseUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockCourseUserDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDAO.Object);
            mockCourseDAO.Setup(mock => mock.Get(It.IsAny<int>())).Returns(mockCourseDTO.Object);

            var mockServiceHelper = new Mock<ServiceHelper>();

            string CustomProfileFields = @"[{""Type"":0,""Hidden"":false,""DisplayOrder"":13,""Name"":""City"",""Editable"":true,""Mandatory"":true,""PossibleValues"":null,""ValidationLogic"":"""",""MappingId"":8,""Value"":null},{""Type"":0,""Hidden"":false,""DisplayOrder"":6,""Name"":""ha"",""Editable"":true,""Mandatory"":false,""PossibleValues"":null,""ValidationLogic"":"""",""MappingId"":1,""Value"":null},{""Type"":1,""Hidden"":false,""DisplayOrder"":7,""Name"":""XYZ"",""Editable"":true,""Mandatory"":true,""PossibleValues"":[""A"",""B"",""C"",""D""],""ValidationLogic"":"""",""MappingId"":2,""Value"":null},{""Type"":2,""Hidden"":false,""DisplayOrder"":8,""Name"":""Multi select"",""Editable"":true,""Mandatory"":false,""PossibleValues"":[""React"",""C#"",""JavaScript"",""HTML""],""ValidationLogic"":"""",""MappingId"":3,""Value"":null},{""Type"":0,""Hidden"":true,""DisplayOrder"":9,""Name"":""Hidden"",""Editable"":true,""Mandatory"":false,""PossibleValues"":null,""ValidationLogic"":"""",""MappingId"":4,""Value"":null},{""Type"":0,""Hidden"":false,""DisplayOrder"":10,""Name"":""Non editable"",""Editable"":false,""Mandatory"":false,""PossibleValues"":null,""ValidationLogic"":"""",""MappingId"":5,""Value"":null},{""Type"":1,""Hidden"":true,""DisplayOrder"":11,""Name"":""Dropdown and Hidden"",""Editable"":true,""Mandatory"":false,""PossibleValues"":[""A"",""B"",""C"",""D""],""ValidationLogic"":"""",""MappingId"":6,""Value"":null},{""Type"":2,""Hidden"":false,""DisplayOrder"":12,""Name"":""Multi non editable"",""Editable"":false,""Mandatory"":false,""PossibleValues"":[""AA"",""BB"",""CC"",""DD""],""ValidationLogic"":"""",""MappingId"":7,""Value"":null}]";
            CsvUserData csvUserData = new CsvUserData();
            csvUserData.CustomProfileFields = CustomProfileFields;

            List<CsvUserData> listCsvUserData = new List<CsvUserData>();
            listCsvUserData.Add(csvUserData);

            editCourseHelper.ImportUsersIntoCourse(courseId, userId, listCsvUserData, null);
            mockDataAccessFactory.Verify(mock => mock.GetCourseInstance(It.IsAny<int?>()), Times.Once());
        }
    }
}

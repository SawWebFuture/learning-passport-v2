// ***********************************************************************************
// <copyright file="CourseNotificationGenerationAsyncProcessorTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.SAL.AsyncOperationProvider
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.NotificationLayer.Implementation;
    using Moq;
    using Newtonsoft.Json;
    using Xunit;

    /// <summary>
    /// Unit tests for CourseNotificationGenerationAsyncProcessorTests class.
    /// </summary>
    public class CourseNotificationGenerationAsyncProcessorTests
    {
        private readonly Mock<NotificationHelper> mockNotificationHelper;
        private readonly CourseNotificationGenerationAsyncProcessor courseNotificationGenerationAsyncProcessor;

        public CourseNotificationGenerationAsyncProcessorTests()
        {
            var mockDataAccessFactory = new Mock<IDataAccessFactory>();
            var mockConfigHelper = new Mock<ConfigHelper>();
            Mock<NotificationProcessorFactory> mockNotificationProcessorFactory = new Mock<NotificationProcessorFactory>(new Mock<ILogger<NotificationProcessorFactory>>().Object, mockDataAccessFactory.Object, mockConfigHelper.Object);
            mockNotificationHelper = new Mock<NotificationHelper>(mockDataAccessFactory.Object, mockNotificationProcessorFactory.Object, mockConfigHelper.Object);
            courseNotificationGenerationAsyncProcessor = new CourseNotificationGenerationAsyncProcessor(new Mock<ILogger<CourseNotificationGenerationAsyncProcessor>>().Object, mockNotificationHelper.Object);
        }

        [Fact]
        public async Task ProcessCourseNotificationGeneration_Valid_Method_Invoke()
        {
            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.CourseNotificationGeneration,
                Content = JsonConvert.SerializeObject(new CourseNotificationGenerationMessage
                {
                    Courses = new List<CourseInfo>(),
                    CallerId = 1,
                    UserIds = new List<int>(),
                    Message = string.Empty,
                    CourseRegistrationFlow = (byte)CourseRegistrationFlow.OpenToAll
                })
            };

            await courseNotificationGenerationAsyncProcessor.ExecuteAsync(queueMessage);
            mockNotificationHelper.Verify(mock => mock.GenerateCourseNotification(It.IsAny<List<CourseInfo>>(), 1, It.IsAny<List<int>>(), string.Empty,  (byte)CourseRegistrationFlow.OpenToAll, It.IsAny<int?>()), Times.Once());
        }
    }
}

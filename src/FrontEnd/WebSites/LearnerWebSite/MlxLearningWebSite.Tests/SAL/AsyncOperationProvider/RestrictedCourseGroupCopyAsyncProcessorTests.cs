// ***********************************************************************************
// <copyright file="RestrictedCourseGroupCopyAsyncProcessorTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.SAL.AsyncOperationProvider
{
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Moq;
    using Newtonsoft.Json;
    using Xunit;

    /// <summary>
    /// Unit tests for RestrictedCourseGroupCopyAsyncProcessor class.
    /// </summary>
    public class RestrictedCourseGroupCopyAsyncProcessorTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;
        private readonly RestrictedCourseGroupCopyAsyncProcessor restrictedCourseGroupCopyAsyncProcessor;

        public RestrictedCourseGroupCopyAsyncProcessorTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            restrictedCourseGroupCopyAsyncProcessor = new RestrictedCourseGroupCopyAsyncProcessor(new Mock<ILogger<RestrictedCourseGroupCopyAsyncProcessor>>().Object, mockDataAccessFactory.Object);
        }

        [Fact]
        public async Task ProcessRestrictedCourseGroupCopy_Valid_Method_Invoke()
        {
            var mockGroupDao = new Mock<IGroup>();
            mockDataAccessFactory.Setup(mock => mock.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDao.Object);
            
            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.RestrictedCourseGroupCopy,
                Content = JsonConvert.SerializeObject(new RestrictCourseInGroupMessage
                {
                    AdminUserId = 1
                })
            };

            await restrictedCourseGroupCopyAsyncProcessor.ExecuteAsync(queueMessage);
            mockGroupDao.Verify(mock => mock.CopyCourseFromCourseGroupToRestrictedCourseGroup(1), Times.Once());
        }
    }
}

// ***********************************************************************************
// <copyright file="LearnerSmartGroupMembershipUpdateAsyncProcessorTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.SAL.AsyncOperationProvider
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Moq;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Xunit;

    /// <summary>
    /// Unit tests for LearnerSmartGroupMembershipUpdateAsyncProcessor class.
    /// </summary>
    public class LearnerSmartGroupMembershipUpdateAsyncProcessorTests
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;
        private readonly Mock<SmartGroupOperationHelper> mockSmartGroupOperationHelper;
        private readonly LearnerSmartGroupMembershipUpdateAsyncProcessor learnerSmartGroupMembershipUpdateAsyncProcessor;

        public LearnerSmartGroupMembershipUpdateAsyncProcessorTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockSmartGroupOperationHelper = new Mock<SmartGroupOperationHelper>(new Mock<ILogger<SmartGroupOperationHelper>>().Object, mockDataAccessFactory.Object);
            learnerSmartGroupMembershipUpdateAsyncProcessor = new LearnerSmartGroupMembershipUpdateAsyncProcessor(new Mock<ILogger<LearnerSmartGroupMembershipUpdateAsyncProcessor>>().Object, mockDataAccessFactory.Object, mockSmartGroupOperationHelper.Object);
        }

        [Fact]
        public async Task ProcessUpdateLearningPathCompletion_Valid_Method_Invoke()
        {
            var mockUserDAO = new Mock<IUser>();
            MLXUser user = TestConstants.TestLearner;
            user.CustomProfileFields = JsonConvert.SerializeObject(new JObject());

            mockUserDAO.Setup(mock => mock.Get(It.IsAny<int>())).Returns(user);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);

            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.LearnerSmartGroupMembershipUpdate,
                Content = JsonConvert.SerializeObject(new LearnerSmartGroupMembershipUpdateMessage
                {
                    UserId = 1,
                    CallerId = 1,
                    CurrentCPFValues = new List<ProfileField>(),
                    UpdatedCPFValues = JObject.Parse("{'key':'value'}")
                })
            };

            await learnerSmartGroupMembershipUpdateAsyncProcessor.ExecuteAsync(queueMessage);
            mockSmartGroupOperationHelper.Verify(mock => mock.UpdateUserToSmartGroups(It.IsAny<MLXUser>(), 1, It.IsAny<int>(), false), Times.Once);
        }
    }
}

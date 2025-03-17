// ***********************************************************************
// <copyright file="SQLHelperTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MlxLearningWebSite.Tests.Helpers
{
    using System;
    using System.Net;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Xunit;

    public class SQLHelperTests
    {
        private SQLHelper sqlHelper;

        public SQLHelperTests()
        {
            sqlHelper = new SQLHelper();
        }

        [Fact]
        public void InvalidDatabaseConnectionStringReturnsException()
        {
            var ex = Assert.Throws<SangamException>(() => sqlHelper.DeployDatabase(string.Empty, "test1", "test2", "test3"));

            Assert.Equal(ErrorResource.ErrorDatabaseDeploymentInvalidParameters, ex.Message);
            Assert.Equal(HttpStatusCode.PreconditionFailed, ex.HttpStatusCode);
            Assert.Equal(ErrorResourceCode.ErrorDatabaseDeploymentInvalidParameters, ex.ErrorCode);
        }

        [Fact]
        public void InvalidAdminEmailAddressReturnsException()
        {
            var ex = Assert.Throws<SangamException>(() => sqlHelper.DeployDatabase("test1", string.Empty, "test2", "test3"));

            Assert.Equal(ErrorResource.ErrorDatabaseDeploymentInvalidParameters, ex.Message);
            Assert.Equal(HttpStatusCode.PreconditionFailed, ex.HttpStatusCode);
            Assert.Equal(ErrorResourceCode.ErrorDatabaseDeploymentInvalidParameters, ex.ErrorCode);
        }

        [Fact]
        public void InvalidSQLAdminUsernameReturnsException()
        {
            var ex = Assert.Throws<SangamException>(() => sqlHelper.DeployDatabase("test1", "test2", string.Empty, "test3"));

            Assert.Equal(ErrorResource.ErrorDatabaseDeploymentInvalidParameters, ex.Message);
            Assert.Equal(HttpStatusCode.PreconditionFailed, ex.HttpStatusCode);
            Assert.Equal(ErrorResourceCode.ErrorDatabaseDeploymentInvalidParameters, ex.ErrorCode);
        }

        [Fact]
        public void InvalidSQLAdminPasswordReturnsException()
        {
            var ex = Assert.Throws<SangamException>(() => sqlHelper.DeployDatabase("test1", "test2", "test3", string.Empty));

            Assert.Equal(ErrorResource.ErrorDatabaseDeploymentInvalidParameters, ex.Message);
            Assert.Equal(HttpStatusCode.PreconditionFailed, ex.HttpStatusCode);
            Assert.Equal(ErrorResourceCode.ErrorDatabaseDeploymentInvalidParameters, ex.ErrorCode);
        }

        [Fact]
        public void ValidValuesDoNotReturnSangamException()
        {
            // Code after the above tests is parsing and separate library code. Skipping testing those.
            Assert.Throws<ArgumentException>(() => sqlHelper.DeployDatabase("test1", "test2", "test3", "test4"));
        }
    }
}

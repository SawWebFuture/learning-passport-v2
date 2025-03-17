// <copyright file="EFConnectionResiliencyTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Infrastructure;
    using System.Data.Entity.Infrastructure.Interception;
    using System.Linq;    
    using Xunit;

    [Collection("DatabaseTests")]
    public class EFConnectionResiliencyTests : IDisposable
    {
        private readonly DatabaseFixture Fixture;

        public EFConnectionResiliencyTests(DatabaseFixture fixture)
        {
            this.Fixture = fixture;
        }

        [Theory]
        [MemberData(nameof(TransientAzureSqlErrorCodes))]
        public void ExecuteEFQuery_ThrowsRetryLimitExceededException(int errorNumber)
        {
            // add database interceptor to throw dummy transient errors
            // interceptor is added only when DbInterception.Add() is called
            var interceptor = new DatabaseInterceptor(3, errorNumber);
            DbInterception.Add(interceptor);

            // trigger any database data loading
            using var context = DbTestsHelper.GetDatabaseContext();
            var ex = Assert.Throws<RetryLimitExceededException>(() => context.MLXUser.FirstOrDefault(u => u.UserID == Fixture.User.UserID));

            // removing interceptor since each test will add different interceptor config
            // e.g: sql error code
            DbInterception.Remove(interceptor);
        }

        [Theory]
        [MemberData(nameof(TransientAzureSqlErrorCodes))]
        public void ExecuteEFQuery_SuccessAfterRetry_UserNotNull(int errorNumber)
        {
            // add database interceptor to throw dummy transient errors
            // interceptor is added only when DbInterception.Add() is called
            var interceptor = new DatabaseInterceptor(1, errorNumber);
            DbInterception.Add(interceptor);

            // trigger any database data loading
            using var context = DbTestsHelper.GetDatabaseContext();
            var user = context.MLXUser.FirstOrDefault(u => u.UserID == Fixture.User.UserID);

            Assert.NotNull(user);
            Assert.Equal(Fixture.User.EmailAddress, user.EmailAddress);
            Assert.Equal(Fixture.User.FirstName, user.FirstName);

            // removing interceptor since each test will add different interceptor config
            // e.g: sql error code
            DbInterception.Remove(interceptor);
        }

        public void Dispose()
        {
        }

        public static IEnumerable<object[]> TransientAzureSqlErrorCodes => new List<object[]>
        {
            new object[] { 40613 },
            new object[] { 40197 },
            new object[] { 10929 },
            new object[] { 10928 },
            new object[] { 10060 },
            new object[] { 10054 },
            new object[] { 10053 },
            new object[] { 233 },
            new object[] { 64 },
            new object[] { 20 }
        };
    }
}

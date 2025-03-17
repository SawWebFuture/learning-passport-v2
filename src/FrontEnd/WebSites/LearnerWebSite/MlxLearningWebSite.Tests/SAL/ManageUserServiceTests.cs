// ************************************************************************************
// <copyright file="ManageUserServiceTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.SAL
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth.Models;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Moq;
    using Xunit;

    public class ManageUserServiceTests
    {
        private const string Username = "username";

        private const string PwdText = "mockpwd@1";

        private readonly Mock<UserManager<OfflineApplicationUser>> mockUserManager;

        private readonly Mock<IUser> mockDBUser;

        private readonly ManageUserService manageUserService;

        public ManageUserServiceTests()
        { 
            var store = new Mock<IUserStore<OfflineApplicationUser>>();
            mockUserManager = new Mock<UserManager<OfflineApplicationUser>>(store.Object, null, null, null, null, null, null, null, null);
            mockUserManager.Object.UserValidators.Add(new UserValidator<OfflineApplicationUser>());
            mockUserManager.Object.PasswordValidators.Add(new PasswordValidator<OfflineApplicationUser>());

            var serviceProvider = new Mock<IServiceProvider>();
            serviceProvider
                .Setup(x => x.GetService(typeof(UserManager<OfflineApplicationUser>)))
                .Returns(mockUserManager.Object);
            var serviceScope = new Mock<IServiceScope>();
            serviceScope
                .Setup(x => x.ServiceProvider)
                .Returns(serviceProvider.Object);
            var mockServiceScopeFactory = new Mock<IServiceScopeFactory>();
            mockServiceScopeFactory.Setup(x => x.CreateScope()).Returns(serviceScope.Object);

            mockDBUser = new Mock<IUser>();
            var mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockDataAccessFactory.Setup(m => m.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockDBUser.Object);
            
            manageUserService = new ManageUserService(new Mock<ILogger<ManageUserService>>().Object, mockServiceScopeFactory.Object, mockDataAccessFactory.Object);
        }

        [Fact]
        public async Task AddUserAsync_ThrowsIfUserExists()
        {
            var OfflineApplicationUser = new OfflineApplicationUser { UserName = Username };
            mockUserManager.Setup(x => x.FindByNameAsync(Username)).ReturnsAsync(OfflineApplicationUser);

            mockUserManager.Setup(x => x.CreateAsync(It.IsAny<OfflineApplicationUser>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Failed(new IdentityError { }));

            var ex = await Assert.ThrowsAsync<SangamException>(() => manageUserService.AddUserAsync(Username, PwdText, null, null));
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, ex.HttpStatusCode);
            Assert.Equal(ErrorResourceCode.ErrorUserContactPreexists, ex.ErrorCode);
        }

        [Fact]
        public async Task AddUserAsync_ThrowsIfUserCreationFails()
        {
            mockUserManager.Setup(x => x.FindByNameAsync(Username)).ReturnsAsync((OfflineApplicationUser)null);
            mockUserManager.Setup(x => x.CreateAsync(It.IsAny<OfflineApplicationUser>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Failed(new IdentityError { }));

            var ex = await Assert.ThrowsAsync<SangamException>(() => manageUserService.AddUserAsync(Username, PwdText, null, null));
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, ex.HttpStatusCode);
            Assert.Equal(ErrorResourceCode.ErrorInvalidParameterValue, ex.ErrorCode);
        }

        [Fact]
        public async Task AddUserAsync_GeneratePasswordIfMisssing()
        {
            mockUserManager.Setup(x => x.FindByNameAsync(Username)).ReturnsAsync((OfflineApplicationUser)null);
            mockUserManager.Setup(x => x.CreateAsync(It.IsAny<OfflineApplicationUser>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Success);

            string returnedPassword = await manageUserService.AddUserAsync(Username, null, null, null);
            Assert.NotNull(returnedPassword);

            mockUserManager.Verify(x => x.CreateAsync(It.IsAny<OfflineApplicationUser>(), returnedPassword));
            mockDBUser.Verify(m => m.AddUpdateUser(Username, null, null, It.IsAny<string>(), null, false, ObjectType.User), Times.Once());
        }

        [Fact]
        public async Task AddUserAsync_CreateUserWithProvidedPassword()
        {
            mockUserManager.Setup(x => x.CreateAsync(It.IsAny<OfflineApplicationUser>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Success);

            string returnedPassword = await manageUserService.AddUserAsync(Username, PwdText, null, null);
            
            Assert.Equal(returnedPassword, PwdText);
            var expectedUser = new OfflineApplicationUser { UserName = Username };

            mockUserManager.Verify(x => x.CreateAsync(It.IsAny<OfflineApplicationUser>(), PwdText));
            mockDBUser.Verify(m => m.AddUpdateUser(Username, null, null, It.IsAny<string>(), null, false, ObjectType.User), Times.Once());
        }

        [Fact]
        public async Task UpdateUserPasswordAsync_FailsIfUserNotFound()
        {
            mockUserManager.Setup(x => x.FindByNameAsync(Username)).ReturnsAsync((OfflineApplicationUser)null);

            var ex = await Assert.ThrowsAsync<SangamException>(() => manageUserService.UpdateUserPasswordAsync(Username, PwdText));

            Assert.Equal(System.Net.HttpStatusCode.BadRequest, ex.HttpStatusCode);
            Assert.Equal(ErrorResourceCode.ErrorUserContactNotFound, ex.ErrorCode);

            mockUserManager.Verify(m => m.RemovePasswordAsync(It.IsAny<OfflineApplicationUser>()), Times.Never);
            mockUserManager.Verify(m => m.AddPasswordAsync(It.IsAny<OfflineApplicationUser>(), PwdText), Times.Never);
        }

        [Fact]
        public async Task UpdateUserPasswordAsync_ThrowsIfPasswordUpdateFails()
        {
            var OfflineApplicationUser = new OfflineApplicationUser { UserName = Username };
            mockUserManager.Setup(x => x.FindByNameAsync(Username)).ReturnsAsync(OfflineApplicationUser);
            mockUserManager.Setup(x => x.AddPasswordAsync(OfflineApplicationUser, PwdText)).ReturnsAsync(IdentityResult.Failed(new IdentityError { }));

            var ex = await Assert.ThrowsAsync<SangamException>(() => manageUserService.UpdateUserPasswordAsync(Username, PwdText));
            Assert.Equal(ErrorResourceCode.ErrorInvalidParameterValue, ex.ErrorCode);

            mockUserManager.Verify(m => m.FindByNameAsync(Username), Times.Once);
            mockUserManager.Verify(m => m.RemovePasswordAsync(OfflineApplicationUser), Times.Once);
            mockUserManager.Verify(m => m.AddPasswordAsync(OfflineApplicationUser, PwdText), Times.Once);
        }

        [Fact]
        public async Task UpdateUserPasswordAsync_Success()
        {
            var OfflineApplicationUser = new OfflineApplicationUser { UserName = Username };
            mockUserManager.Setup(x => x.FindByNameAsync(Username)).ReturnsAsync(OfflineApplicationUser);
            mockUserManager.Setup(x => x.AddPasswordAsync(OfflineApplicationUser, PwdText)).ReturnsAsync(IdentityResult.Success);

            await manageUserService.UpdateUserPasswordAsync(Username, PwdText);

            mockUserManager.Verify(m => m.FindByNameAsync(Username), Times.Once);
            mockUserManager.Verify(m => m.RemovePasswordAsync(OfflineApplicationUser), Times.Once);
            mockUserManager.Verify(m => m.AddPasswordAsync(OfflineApplicationUser, PwdText), Times.Once);
        }

        [Fact]
        public async Task ErrorsToString_Success()
        {
            List<IdentityError> identityErrorList = new List<IdentityError>();
            IdentityError identityError = new IdentityError();
            identityError.Code = "Test Error Code 111";
            identityError.Description = "Test Error Description";
            identityErrorList.Add(identityError);

            var result = manageUserService.ErrorsToString(identityErrorList);
            Assert.Contains("Test Error Description", result);
        }

        [Fact]
        public async Task GeneratePassword_Success()
        {
            var result = manageUserService.GeneratePassword();
            Assert.Contains(result, char.IsUpper);
            Assert.Contains(result, char.IsLower);
            Assert.Contains(result, char.IsDigit);
        }
    }
}

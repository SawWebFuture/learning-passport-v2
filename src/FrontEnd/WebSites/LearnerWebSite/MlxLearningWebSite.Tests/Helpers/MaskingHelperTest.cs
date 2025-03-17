// ***********************************************************************
// <copyright file="MaskingHelperTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MlxLearningWebSite.Tests.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Moq;
    using Xunit;
    
    using Commons = Microsoft.Learning.Mlx.Commons;

    /// <summary>
    /// Tests for masking helper
    /// </summary>
    public class MaskingHelperTests
    {
        private readonly MaskingHelper maskingHelper;

        private readonly Mock<Commons.ConfigHelper> mockConfigHelper;

        public MaskingHelperTests()
        {
            mockConfigHelper = new Mock<Commons.ConfigHelper>();
            maskingHelper = new MaskingHelper(mockConfigHelper.Object);
        }

        [Fact]
        public void VerifyMaskingForInputFields()
        {
            List<UserInfo> users = new List<UserInfo>()
            { 
                new UserInfo { ContactInfo = "1048523706", FirstName = "Global", LastName = "Admin", Name = "Name", State = "Kentucky" },
            };

            List<MlxUser> mlxUsers = new List<MlxUser>()
            {
                new MlxUser { Phone = "1048523706", FirstName = "Global", LastName = "Admin" },
            };

            mockConfigHelper.Setup(cf => cf.GetMaskedProfileFields()).Returns(new List<string> { "First Name", "Contact", "Last Name", "Name", "Study" });

            maskingHelper.Mask(users, typeof(UserInfo));
            maskingHelper.Mask(mlxUsers, typeof(MlxUser));

            var user = users.FirstOrDefault();
            var mlxUser = mlxUsers.FirstOrDefault();
            Assert.Equal(Constants.MaskedValue, user.ContactInfo);
            Assert.Equal(Constants.MaskedValue, user.FirstName);
            Assert.Equal(Constants.MaskedValue, user.LastName);
            Assert.Equal(Constants.MaskedValue, user.Name);
            Assert.Equal("Kentucky", user.State);

            Assert.Equal(Constants.MaskedValue, mlxUser.Phone);
            Assert.Equal(Constants.MaskedValue, mlxUser.FirstName);
            Assert.Equal(Constants.MaskedValue, mlxUser.LastName);
            Assert.Equal(string.Format("{0} {1}", Constants.MaskedValue, Constants.MaskedValue), mlxUser.Name);
        }
    }
}

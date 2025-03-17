// <copyright file="OrganizationAdminServiceInternalTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.SAL
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;
    using Moq;
    using Xunit;

    /// <summary>
    /// Unit tests for <see cref="OrganizationAdminServiceInternal"/> class.
    /// </summary>
    public class OrganizationAdminServiceInternalTests
    {
        private readonly OrganizationAdminServiceInternal organizationAdminService;

        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly Mock<ConfigHelper> mockConfigHelper;

        private readonly Mock<MaskingHelper> mockMaskingHelper;

        public static IEnumerable<object[]> Users => new List<object[]>
        {
            new object[] { new MlxUser { EmailAddress = "firstname@gmail.com", OrganizationId = 2 }, true, true },
            new object[] { new MlxUser { EmailAddress = "hello@gmail.com", OrganizationId = 2 }, false, false },
            new object[] { TestConstants.SuperAdmin, true, true }
        };

        public OrganizationAdminServiceInternalTests()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockConfigHelper = new Mock<ConfigHelper>();
            mockMaskingHelper = new Mock<MaskingHelper>(mockConfigHelper.Object);
            organizationAdminService = new OrganizationAdminServiceInternal(mockDataAccessFactory.Object, mockMaskingHelper.Object);
        }

        [Fact]
        public void AddOrganizationAdmin_Success_ValidData()
        {
            // by default config helper takes 2 as idpSelection (phone)
            // since Config helper is not mockable hence setting the orgAdmin data (contact) explicitely for success
            // [ToDo]: Add tests to test identity input validation based on idpSelection
            // When ServiceHelper & Config Helper are mockable
            var organizationAdminData = new OrganizationAdminDTO
            {
                Contact = TestConstants.TestPhoneContact,
                OrganizationIds = new List<int> { 2, 3 }
            };
            var mockOrgAdminDAO = new Mock<IOrganizationAdmin>();
            mockDataAccessFactory.Setup(m => m.GetOrgAdminInstance(It.IsAny<DatabaseType>())).Returns(mockOrgAdminDAO.Object);

            organizationAdminService.AddOrganizationAdmin(organizationAdminData, It.IsAny<int>());

            // assertions
            mockOrgAdminDAO.Verify(m => m.AddOrganizationAdmin(organizationAdminData, It.IsAny<int>()), Times.Once);
            mockDataAccessFactory.Verify(mock => mock.GetOrgAdminInstance(It.IsAny<DatabaseType>()), Times.Once);
        }

        [Fact]
        public void UpdateOrganizationAdmin_Success_ValidData()
        {
            var organizationAdminData = new OrganizationAdminDTO
            {
                Contact = TestConstants.TestEmail1,
                OrganizationIds = new List<int> { 2, 3 }
            };
            var mockOrgAdminDAO = new Mock<IOrganizationAdmin>();
            mockDataAccessFactory.Setup(m => m.GetOrgAdminInstance(It.IsAny<DatabaseType>())).Returns(mockOrgAdminDAO.Object);

            organizationAdminService.UpdateOrganizationAdmin(organizationAdminData, It.IsAny<int>());

            // assertions
            mockOrgAdminDAO.Verify(m => m.UpdateOrganizationAdmin(organizationAdminData, It.IsAny<int>()), Times.Once);
            mockDataAccessFactory.Verify(mock => mock.GetOrgAdminInstance(It.IsAny<DatabaseType>()), Times.Once);
        }

        [Fact]
        public void DeleteOrganizationAdmin_Success_ValidData()
        {
            var adminContact = new ContactsDataHolder
            {
                Contacts = new List<string> { TestConstants.TestEmail1 }
            };

            var mockOrgAdminDAO = new Mock<IOrganizationAdmin>();
            mockDataAccessFactory.Setup(m => m.GetOrgAdminInstance(It.IsAny<DatabaseType>())).Returns(mockOrgAdminDAO.Object);

            organizationAdminService.DeleteOrganizationAdmin(It.IsAny<int>(), adminContact);

            // assertions
            mockOrgAdminDAO.Verify(m => m.DeleteOrganizationAdmin(It.IsAny<int>(), It.IsAny<string>()), Times.Once);
            mockDataAccessFactory.Verify(m => m.GetOrgAdminInstance(It.IsAny<DatabaseType>()), Times.Once);
        }

        [Fact]
        public void GetOrganizationAdmins_SuccessValidData()
        {
            var mockOrgAdminDAO = new Mock<IOrganizationAdmin>();
            mockDataAccessFactory.Setup(m => m.GetOrgAdminInstance(It.IsAny<DatabaseType>())).Returns(mockOrgAdminDAO.Object);
            var orgAdminList = organizationAdminService.GetOrganizationAdmins();

            mockOrgAdminDAO.Verify(m => m.GetOrganizationAdmins(), Times.Once);
            mockDataAccessFactory.Verify(m => m.GetOrgAdminInstance(It.IsAny<DatabaseType>()), Times.Once);
        }

        [Fact]
        public void GetOrganizationAdminsForUser_SuccessValidData()
        {
            var mockOrgAdminDAO = new Mock<IOrganizationAdmin>();
            mockDataAccessFactory.Setup(m => m.GetOrgAdminInstance(It.IsAny<DatabaseType>())).Returns(mockOrgAdminDAO.Object);
            var mlxUser = new MlxUser
            {
                Id = 1,
                FirstName = "FirstName",
                LastName = "LastName",
                EmailAddress = "firstname@gmail.com",
                ProfilePicUrl = "http://profilepicurl.com",
                OrganizationId = 2
            };

            var allOrgAdmins = new List<OrganizationAdminDTO>()
            {
                new OrganizationAdminDTO { Contact = "firstname@gmail.com", Organizations = new List<OrganizationDTO> { new OrganizationDTO() { Id = 2, Name = "Org1", Description = "Org1" } } },
                new OrganizationAdminDTO { Contact = "secondname@gmail.com", Organizations = new List<OrganizationDTO> { new OrganizationDTO() { Id = 2, Name = "Org2", Description = "Org2" } } },
                new OrganizationAdminDTO { Contact = "thirdname@gmail.com", Organizations = new List<OrganizationDTO> { new OrganizationDTO() { Id = 3, Name = "Org3", Description = "Org3" } } },
            };
            
            mockOrgAdminDAO.Setup(x => x.GetOrganizationAdmins()).Returns(allOrgAdmins);

            var orgAdminList = organizationAdminService.GetOrganizationAdmins(false, mlxUser.EmailAddress);
            var superAdminOrgAdminList = organizationAdminService.GetOrganizationAdmins(true, TestConstants.SuperAdmin.EmailAddress);

            // asserts
            Assert.Equal(2, orgAdminList.Count);
            Assert.Equal(3, superAdminOrgAdminList.Count);
            mockOrgAdminDAO.Verify(m => m.GetOrganizationAdmins(), Times.Exactly(2));
            mockDataAccessFactory.Verify(m => m.GetOrgAdminInstance(It.IsAny<DatabaseType>()), Times.Exactly(2));
        }

        [Fact]
        public void GetOrganizationAdminsForUser_EmptyData()
        {
            var mockOrgAdminDAO = new Mock<IOrganizationAdmin>();
            mockDataAccessFactory.Setup(m => m.GetOrgAdminInstance(It.IsAny<DatabaseType>())).Returns(mockOrgAdminDAO.Object);
            var mlxUser = new MlxUser
            {
                Id = 1,
                FirstName = "FirstName",
                LastName = "LastName",
                EmailAddress = "firstname@gmail.com",
                ProfilePicUrl = "http://profilepicurl.com",
                OrganizationId = 2
            };

            mockOrgAdminDAO.Setup(x => x.GetOrganizationAdmins()).Returns(new List<OrganizationAdminDTO>());

            var orgAdminList = organizationAdminService.GetOrganizationAdmins(false, mlxUser.EmailAddress);
            var superAdminOrgAdminList = organizationAdminService.GetOrganizationAdmins(true, TestConstants.SuperAdmin.EmailAddress);

            // asserts
            Assert.Empty(orgAdminList);
            Assert.Empty(superAdminOrgAdminList);
            mockOrgAdminDAO.Verify(m => m.GetOrganizationAdmins(), Times.Exactly(2));
            mockDataAccessFactory.Verify(m => m.GetOrgAdminInstance(It.IsAny<DatabaseType>()), Times.Exactly(2));
        }

        [Fact]
        public void GetOrganizationForUser_SuccessValidData()
        {
            var mockOrgAdminDAO = new Mock<IOrganizationAdmin>();
            mockDataAccessFactory.Setup(m => m.GetOrgAdminInstance(It.IsAny<DatabaseType>())).Returns(mockOrgAdminDAO.Object);
            var mlxUser = new MlxUser
            {
                Id = 1,
                FirstName = "FirstName",
                LastName = "LastName",
                EmailAddress = "firstname@gmail.com",
                ProfilePicUrl = "http://profilepicurl.com",
                OrganizationId = 2
            };
            var orgAdminList = organizationAdminService.GetOrganizationsForUser(false, mlxUser.EmailAddress);

            mockOrgAdminDAO.Verify(m => m.GetOrganizationsForUser(It.IsAny<string>()), Times.Once);
            mockDataAccessFactory.Verify(m => m.GetOrgAdminInstance(It.IsAny<DatabaseType>()), Times.Once);
        }

        [Fact]
        public void GetOrganizationForSuperAdmin_SuccessValidData()
        {
            var mockOrgDAO = new Mock<IOrganization>();
            mockDataAccessFactory.Setup(m => m.GetOrganizationInstance()).Returns(mockOrgDAO.Object);
            var sampleLoggedInSuperAdmin = new MlxUser 
            {  
                Id = 2,
                FirstName = "FirstName",
                LastName = "LastName",
                EmailAddress = TestConstants.TestEmail1, 
                RoleBitmask = 127,
                ProfilePicUrl = "http://profilepicurl.com",
                OrganizationId = 2
            };
            var orgAdminList = organizationAdminService.GetOrganizationsForUser(true, sampleLoggedInSuperAdmin.EmailAddress);
            mockOrgDAO.Verify(m => m.GetAllOrganizations(), Times.Once);
        }
    }
}

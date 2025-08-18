// <copyright file="ClaimsPrincipalExtensionsTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using Microsoft.Learning.Mlx.Auth.Extensions;

namespace MlxLearningWebSite.Tests.Auth;

using System;
using System.Security.Claims;

using Microsoft.Identity.Web;
using Microsoft.Learning.Mlx.Models;

using Xunit;

/// <summary>
/// Unit tests for <see cref="ClaimsPrincipalExtensions"/>.
/// </summary>
public class ClaimsPrincipalExtensionsTests
{
    private const string OldEmailClaimType = "emails";
    private const string TestEmail = "test@example.com";
    private const string TestUserName = "testuser";
    private const string TestUpn = "test@contoso.com";
    private const string TestOid = "12345678-1234-1234-1234-123456789012";
    private const string TestObjectId = "87654321-4321-4321-4321-210987654321";

    [Fact]
    public void GetUserContact_WithNullClaimsPrincipal_ThrowsArgumentNullException()
    {
        // Arrange
        ClaimsPrincipal claimsPrincipal = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => claimsPrincipal.GetUserContact(AuthenticationIdentity.Email));
    }

    [Fact]
    public void GetUserContact_WithUnsupportedIdentityType_ThrowsArgumentException()
    {
        // Arrange
        var claimsPrincipal = new ClaimsPrincipal();
        var unsupportedIdentityType = AuthenticationIdentity.Phone;

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => claimsPrincipal.GetUserContact(unsupportedIdentityType));
        Assert.Contains("Unsupported identity type: Phone", exception.Message);
        Assert.Equal("identityType", exception.ParamName);
    }

    [Fact]
    public void GetUserContact_EmailIdentity_WithOldEmailClaim_ReturnsEmail()
    {
        // Arrange
        var claims = new[]
        {
            new Claim(OldEmailClaimType, TestEmail),
            new Claim(ClaimConstants.PreferredUserName, TestUserName),
            new Claim(ClaimConstants.Oid, TestOid)
        };
        var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(claims));

        // Act
        var result = claimsPrincipal.GetUserContact(AuthenticationIdentity.Email);

        // Assert
        Assert.Equal(TestEmail, result);
    }

    [Fact]
    public void GetUserContact_EmailIdentity_WithoutOldEmailClaimButWithPreferredUserName_ReturnsPreferredUserName()
    {
        // Arrange
        var claims = new[]
        {
            new Claim(ClaimConstants.PreferredUserName, TestUserName),
            new Claim(ClaimConstants.Oid, TestOid)
        };
        var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(claims));

        // Act
        var result = claimsPrincipal.GetUserContact(AuthenticationIdentity.Email);

        // Assert
        Assert.Equal(TestUserName, result);
    }

    [Fact]
    public void GetUserContact_EmailIdentity_WithOnlyOid_ReturnsOid()
    {
        // Arrange
        var claims = new[]
        {
            new Claim(ClaimConstants.Oid, TestOid)
        };
        var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(claims));

        // Act
        var result = claimsPrincipal.GetUserContact(AuthenticationIdentity.Email);

        // Assert
        Assert.Equal(TestOid, result);
    }

    [Fact]
    public void GetUserContact_EmailIdentity_WithOnlyObjectId_ReturnsObjectId()
    {
        // Arrange
        var claims = new[]
        {
            new Claim(ClaimConstants.ObjectId, TestObjectId)
        };
        var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(claims));

        // Act
        var result = claimsPrincipal.GetUserContact(AuthenticationIdentity.Email);

        // Assert
        Assert.Equal(TestObjectId, result);
    }

    [Fact]
    public void GetUserContact_AzureADIdentity_WithAllClaims_ReturnsFirstPriorityClaim()
    {
        // Arrange
        var claims = new[]
        {
            new Claim(OldEmailClaimType, TestEmail),
            new Claim(ClaimConstants.PreferredUserName, TestUserName),
            new Claim(ClaimTypes.Upn, TestUpn),
            new Claim(ClaimTypes.Email, "another@example.com"),
            new Claim(ClaimConstants.Oid, TestOid),
            new Claim(ClaimConstants.ObjectId, TestObjectId)
        };
        var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(claims));

        // Act
        var result = claimsPrincipal.GetUserContact(AuthenticationIdentity.AzureAD);

        // Assert
        Assert.Equal(TestEmail, result);
    }

    [Fact]
    public void GetUserContact_AzureADIdentity_WithUpnClaim_ReturnsUpn()
    {
        // Arrange
        var claims = new[]
        {
            new Claim(ClaimTypes.Upn, TestUpn),
            new Claim(ClaimConstants.Oid, TestOid)
        };
        var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(claims));

        // Act
        var result = claimsPrincipal.GetUserContact(AuthenticationIdentity.AzureAD);

        // Assert
        Assert.Equal(TestUpn, result);
    }

    [Fact]
    public void GetUserContact_AzureADIdentity_WithEmailClaim_ReturnsEmail()
    {
        // Arrange
        var claims = new[]
        {
            new Claim(ClaimTypes.Email, TestEmail),
            new Claim(ClaimConstants.Oid, TestOid)
        };
        var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(claims));

        // Act
        var result = claimsPrincipal.GetUserContact(AuthenticationIdentity.AzureAD);

        // Assert
        Assert.Equal(TestEmail, result);
    }

    [Fact]
    public void GetUserContact_WithNoClaims_ReturnsNull()
    {
        // Arrange
        var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity());

        // Act
        var result = claimsPrincipal.GetUserContact(AuthenticationIdentity.Email);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void GetUserContact_WithEmptyClaimValues_SkipsToNextClaim()
    {
        // Arrange
        var claims = new[]
        {
            new Claim(OldEmailClaimType, string.Empty),
            new Claim(ClaimConstants.PreferredUserName, TestUserName)
        };
        var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(claims));

        // Act
        var result = claimsPrincipal.GetUserContact(AuthenticationIdentity.Email);

        // Assert
        Assert.Equal(TestUserName, result);
    }

    [Fact]
    public void GetUserContact_OfflineIdentity_ThrowsArgumentException()
    {
        // Arrange
        var claimsPrincipal = new ClaimsPrincipal();
        var offlineIdentityType = AuthenticationIdentity.Offline;

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => claimsPrincipal.GetUserContact(offlineIdentityType));
        Assert.Contains("Unsupported identity type: Offline", exception.Message);
        Assert.Equal("identityType", exception.ParamName);
    }

    [Fact]
    public void GetUserContact_WithMultipleIdentities_UsesFirstIdentityClaims()
    {
        // Arrange
        var identity1Claims = new[]
        {
            new Claim(ClaimConstants.PreferredUserName, TestUserName)
        };
        var identity2Claims = new[]
        {
            new Claim(OldEmailClaimType, TestEmail)
        };

        var claimsPrincipal = new ClaimsPrincipal();
        claimsPrincipal.AddIdentity(new ClaimsIdentity(identity1Claims));
        claimsPrincipal.AddIdentity(new ClaimsIdentity(identity2Claims));

        // Act
        var result = claimsPrincipal.GetUserContact(AuthenticationIdentity.Email);

        // Assert
        Assert.Equal(TestEmail, result);
    }
}
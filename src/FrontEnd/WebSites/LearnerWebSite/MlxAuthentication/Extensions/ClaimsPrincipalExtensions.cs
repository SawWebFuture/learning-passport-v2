// <copyright file="ClaimsPrincipalExtensions.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Auth.Extensions;

using System;
using System.Collections.Generic;
using System.Security.Claims;

using Microsoft.Identity.Web;

using Microsoft.Learning.Mlx.Models;

/// <summary>
/// Extensions for <see cref="ClaimsPrincipal"/> to retrieve claim values.
/// </summary>
public static class ClaimsPrincipalExtensions
{
    private const string OldEmailClaimType = "emails";
    private static readonly string[] SocialLoginUserContactClaimsPreference =
    [
        OldEmailClaimType,
        ClaimConstants.PreferredUserName,
        ClaimConstants.Oid,
        ClaimConstants.ObjectId
    ];

    private static readonly string[] EntraIdLoginUserContactClaimsPreference =
    [
        OldEmailClaimType,
        ClaimConstants.PreferredUserName,
        ClaimTypes.Upn,
        ClaimTypes.Email,
        ClaimConstants.Oid,
        ClaimConstants.ObjectId
    ];

    private static readonly Dictionary<AuthenticationIdentity, string[]> UserContactClaimsPreference = new ()
    {
        { AuthenticationIdentity.Email, SocialLoginUserContactClaimsPreference },
        { AuthenticationIdentity.AzureAD, EntraIdLoginUserContactClaimsPreference }
    };

    /// <summary>
    /// Retrieves the user's contact information from the specified <see cref="ClaimsPrincipal"/>.
    /// </summary>
    /// <remarks>This method attempts to retrieve the contact information by checking multiple claim
    /// types in the following order: OldEmailClaimType, PreferredUserName, Oid, and ObjectId.</remarks>
    /// <param name="claimsPrincipal">The <see cref="ClaimsPrincipal"/> from which to extract the contact information.</param>
    /// <param name="identityType">The OIDC identity type.</param>
    /// <returns>A <see cref="string"/> containing the user's contact information if available; otherwise, <see
    /// langword="null"/>.</returns>
    public static string GetUserContact(this ClaimsPrincipal claimsPrincipal, AuthenticationIdentity identityType)
    {
        // with Microsoft Entra External ID, preferred_username is sent by default in token claims.
        // for backward compatibility with ADB2C, we are checking for the old email claim type first.
        var contactClaims = UserContactClaimsPreference.TryGetValue(identityType, out var claims)
            ? claims
            : throw new ArgumentException($"Unsupported identity type: {identityType}", nameof(identityType));

        return GetClaimValue(claimsPrincipal, contactClaims);
    }

    private static string GetClaimValue(ClaimsPrincipal claimsPrincipal, params string[] claimNames)
    {
        ArgumentNullException.ThrowIfNull(claimsPrincipal);

        for (var i = 0; i < claimNames.Length; i++)
        {
            var currentValue = claimsPrincipal.FindFirstValue(claimNames[i]);
            if (!string.IsNullOrEmpty(currentValue))
            {
                return currentValue;
            }
        }

        return null;
    }

    private static string FindFirstValue(this ClaimsPrincipal claimsPrincipal, string type)
    {
        return claimsPrincipal.FindFirst(type)?.Value;
    }
}

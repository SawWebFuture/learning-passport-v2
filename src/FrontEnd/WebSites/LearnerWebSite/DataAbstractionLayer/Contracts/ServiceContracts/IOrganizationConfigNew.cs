// <copyright file="IOrganizationConfigNew.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.DAL
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using Microsoft.Learning.Mlx.Models.ProfileFields;

    /// <summary>
    /// IOrganizationConfig defines how to interact with stored OrganizationConfig object.
    /// </summary>
    public interface IOrganizationConfigNew
    {
        /// <summary>
        /// Get standard ProfileFields. Common ProfileFields across all deployments.
        /// </summary>
        /// <param name="identityProviderName">Unique ID column name</param>
        /// <returns>List of standard ProfileFields.</returns>
        List<ProfileField> GetStandardProfileFields(string identityProviderName);

        /// <summary>
        /// Get custom ProfileFields.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <returns>List of custom ProfileFields.</returns>
        Task<List<ProfileField>> GetCustomProfileFieldsAsync(int orgId);

        /// <summary>
        /// Get all the ProfileFields type. Standard + Custom for a organization.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <param name="identityProviderName">Identity provider name.</param>
        /// <returns>Information about ProfileFields</returns>
        Task<List<ProfileField>> GetProfileFieldsAsync(int orgId, string identityProviderName);

        /// <summary>
        /// Get all the ProfileFields type mapping. Standard + Custom for a organization.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <param name="identityProviderName">Identity provider name.</param>
        /// <returns>Map of ProfileField ID & types.</returns>
        Task<Dictionary<int, ProfileFieldTypes>> GetProfileFieldsTypeMappingAsync(int orgId, string identityProviderName);

        /// <summary>
        /// Gets list of custom profile fields names, in all the languages including localized names.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <param name="identityProviderName">Identity provider name.</param>
        /// <returns>List of default names.</returns>
        Task<List<string>> GetProfileFieldsNamesAsync(int orgId, string identityProviderName);

        /// <summary>
        /// Gets list of all profile fields default names.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <param name="identityProviderName">Identity provider name.</param>
        /// <returns>List of default names.</returns>
        Task<List<string>> GetProfileFieldsDefaultNamesAsync(int orgId, string identityProviderName);

        /// <summary>
        /// Gets list of custom profile fields default names.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <returns>List of default names.</returns>
        Task<List<string>> GetCustomProfileFieldsDefaultNamesAsync(int orgId);

        /// <summary>
        /// Update custom ProfileFields types.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <param name="customPFs">List of custom ProfileFields.</param>
        Task UpdateCustomProfileFieldsAsync(int orgId, List<ProfileField> customPFs);

        /// <summary>
        /// Update custom ProfileFields types.
        /// </summary>
        /// <param name="nextMappingId">Value of next mapping id.</param>
        void CreateCustomerProfileFieldMappingIdSequence(int nextMappingId);

        /// <summary>
        /// Returns value of next mapping id.
        /// </summary>
        int GetNextMappingId();
    }
}

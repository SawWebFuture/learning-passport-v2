// <copyright file="IProfileService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.ProfileFields;

    /// <summary>
    /// IProfileService defines how to interact with ProfileService object.
    /// </summary>
    public interface IProfileService
    {
        /// <summary>
        /// Gets user profile.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <param name="userId">The userId.</param>
        /// <param name="callingUser">Calling user</param>
        /// <param name="isSuperAdminOrGroupAdmin">A flag for whether the calling user is super admin or group admin</param>
        /// <param name="userContact">The user contact.</param>
        /// <returns>User profile.</returns>
        Task<List<ProfileField>> GetUserProfileAsync(int orgId, int userId, MlxUser callingUser, bool isSuperAdminOrGroupAdmin, string userContact = "");

        /// <summary>
        /// Updates user profile.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <param name="languageCode">Preferred local code..</param>
        /// <param name="userId">user Id</param>
        /// <param name="profileFieldUnits">Updated profile field units.</param>
        /// <param name="callingUser">Calling user</param>
        /// <param name="isSuperAdminOrGroupAdmin">A flag for whether the calling user is super admin or group admin</param>
        /// <returns>User profile.</returns>
        Task<List<ProfileField>> UpdateUserProfileAsync(int orgId, string languageCode, int userId, List<ProfileField> profileFieldUnits, MlxUser callingUser, bool isSuperAdminOrGroupAdmin);

        /// <summary>
        /// Gets the profile fields.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <returns>List of custom profile fields.</returns>
        Task<List<ProfileField>> GetCustomProfileFieldsAsync(int orgId);

        /// <summary>
        /// Creates/Updates custom profile field.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <param name="profileFieldsType">List of custom profile fields.</param>
        /// <param name="caller">The calling user.</param>
        /// <param name="userRoles">The calling user roles.</param>
        /// <returns>List of custom profile fields.</returns>
        Task<List<ProfileField>> UpsertCustomProfileFieldsAsync(int orgId, List<ProfileField> profileFieldsType, MlxUser caller, HashSet<string> userRoles);

        /// <summary>
        /// Paginated SelectType ProfileField options list.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <param name="mappingId">Mapping id of ProfileField.</param>
        /// <param name="skipToken">Number of element to skip.</param>
        /// <param name="pageSize">Number of elements to return.</param>
        /// <param name="associationValue">The value selected for top level profile field</param>
        /// <returns>ListOptions object.</returns>
        Task<ListOptions> ListCustomProfileFieldsOptionsAsync(int orgId, int mappingId, int skipToken = 0, int pageSize = 10, string associationValue = default);

        /// <summary>
        /// Return custom profile field options values in a csv file.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <param name="mappingId">Mapping id of ProfileField.</param>
        /// <returns>List of StandardFormat.</returns>
        Task<(string, byte[])> CustomProfileFieldsOptionsCsvFileAsync(int orgId, int mappingId);

        /// <summary>
        /// Do a prefix search for given string in options set of a SelectType ProfileField.
        /// </summary>
        /// <param name="orgId">Organization id.</param>
        /// <param name="mappingId">Mapping id of ProfileField.</param>
        /// <param name="searchString">Search string.</param>
        /// <param name="resultCount">Number of matching options to be returned.</param>
        /// <param name="associationValue">The value selected for top level profile field</param>
        /// <returns>List of matching options.</returns>
        Task<List<string>> SearchSelectTypeProfileFieldOptionsAsync(int orgId, int mappingId, string searchString, int resultCount = 10, string associationValue = default);

        /// <summary>
        /// Return list of standard formats and their validation regex for a DataType.
        /// </summary>
        /// <param name="dataType">Standard data type.</param>
        /// <returns>List of StandardFormat.</returns>
        List<StandardFormat> DataTypeStandardFormats(string dataType);
    }
}
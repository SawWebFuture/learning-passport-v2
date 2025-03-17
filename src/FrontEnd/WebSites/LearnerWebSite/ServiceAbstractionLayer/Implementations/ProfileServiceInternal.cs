// ***********************************************************************
// <copyright file="ProfileServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Http;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.SAL.API;
    using Microsoft.Learning.Mlx.SAL.API.Contracts;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Class ProfileServiceInternal
    /// </summary>
    /// <seealso cref="IProfileServiceInternal" />
    public class ProfileServiceInternal : IProfileServiceInternal
    {
        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of APIAccessFactory to fetch UserAPI in runtime.
        /// </summary>
        private readonly APIAccessFactory apiAccessFactory;

        /// <summary>
        /// Instance of CommonImageHelper class.
        /// </summary>
        private readonly CommonImageHelper imageHelper;

        /// <summary>
        /// Instance of SecureAccessHelper
        /// </summary>
        private readonly SecureAccessHelper secureAccessHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProfileServiceInternal" /> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of Data Access Factory injected via Dependency Injection</param>
        /// <param name="apiAccessFactory">Instance of APIAccessFactory to fetch UserAPI in runtime.</param>
        /// <param name="imageHelper">CommonImageHelper object.</param>
        /// <param name="secureAccessHelper"> Secure Access Helper</param>
        public ProfileServiceInternal(IDataAccessFactory dataAccessFactory, APIAccessFactory apiAccessFactory, CommonImageHelper imageHelper, SecureAccessHelper secureAccessHelper)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.apiAccessFactory = apiAccessFactory;
            this.imageHelper = imageHelper;
            this.secureAccessHelper = secureAccessHelper;
        }

        /// <summary>
        /// Updates user profile.
        /// </summary>
        /// <param name="callingUser">The calling user.</param>
        /// <param name="profileImage">The profile image.</param>
        /// <returns>Profile image url</returns>
        public string UpdateProfilePicture(MlxUser callingUser, IFormFile profileImage)
        {
            IUser user = dataAccessFactory.GetUserInstance();
            string profileImageFileExtension = Path.GetExtension(profileImage.FileName);
            string profileImageNameWithoutExtension = string.Format(CultureInfo.InvariantCulture, "Profile{0}", callingUser.FirstName);
            string profileImageFileName = string.Concat(profileImageNameWithoutExtension, profileImageFileExtension);

            string profilePicUrl = imageHelper.CompressImageAndUpload(profileImage.OpenReadStream(), profileImage.ContentType, profileImageFileName, Constants.Userimages, string.Empty, SAL.Constants.EntityTypeProfilePicture, false, 16);
            callingUser.ProfilePicUrl = !string.IsNullOrWhiteSpace(profilePicUrl) ? profilePicUrl : callingUser.ProfilePicUrl;
            user.Update(callingUser);

            return secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(profilePicUrl));
        }

        /// <inheritdoc/>
        public async Task<ProfileData> GetProfileFieldsValuesUserAsync(MlxUser callingUser, IProfileService profileServiceV2, bool isSuperAdminOrGroupAdmin)
        {
            // TODO: remove hard coded org once org have been introduced for custom profile fields.
            var newProfileFields = await profileServiceV2.GetUserProfileAsync(Constants.DefaultOrganizationId, callingUser.Id, callingUser, isSuperAdminOrGroupAdmin, callingUser.EmailAddress);

            return NewProfileFieldsToProfileData(newProfileFields);
        }

        /// <inheritdoc/>
        public async Task UpdateProfileUserAsync(MlxUser callingUser, JObject updatedProfileFields, IProfileService profileServiceV2, bool isSuperAdminOrGroupAdmin)
        {
            var userDataAccessor = dataAccessFactory.GetUserInstance();
            MLXUser user = userDataAccessor.Get(callingUser.Id);

            var orgConfigNew = dataAccessFactory.GetOrganizationConfigNewInstance();

            // TODO: remove hard coded org once org have been introduced for custom profile fields.
            List<ProfileField> customPFs = await orgConfigNew.GetCustomProfileFieldsAsync(Constants.DefaultOrganizationId);

            await profileServiceV2.UpdateUserProfileAsync(
                Constants.DefaultOrganizationId,
                Constants.DefaultLanguage,
                user.UserID,
                FindAndPopulateProfileField(user, updatedProfileFields, customPFs),
                callingUser,
                isSuperAdminOrGroupAdmin);
        }

        /// <summary>
        /// Get user role
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="userRole">User Roles</param>
        /// <returns>User role</returns>
        public UserRole GetUserRole(int userId, string userRole)
        {
            IUserAPI userInstance = apiAccessFactory.GetUserInstance(ConfigHelper.DeploymentType);
            return userInstance.GetUserRole(userId, userRole);
        }

        private static ProfileData NewProfileFieldsToProfileData(List<ProfileField> newProfileFields)
        {
            var profileData = new ProfileData()
            {
                ProfileFields = new List<UIProfileField>(),
            };

            foreach (var newPF in newProfileFields)
            {
                var uiPF = new UIProfileField();
                switch (newPF)
                {
                    case TextfieldUnit tfu:
                        uiPF.Type = "String";
                        uiPF.Value = tfu.Value;
                        break;
                    case DropdownUnit ddu:
                        uiPF.Type = "Dropdown";
                        uiPF.PossibleValues = ddu.PossibleValues.Select(x => x.Value).ToArray();
                        uiPF.Value = ddu.Value;
                        break;
                    case MultiselectUnit msu:
                        uiPF.Type = "Multiselect";
                        uiPF.PossibleValues = msu.PossibleValues.Select(x => x.Value).ToArray();
                        uiPF.Value = msu.Values;
                        break;
                }

                uiPF.DisplayOrder = newPF.DisplayOrder;
                uiPF.Name = GetName(newPF.Name);
                uiPF.Editable = newPF.Editable;
                uiPF.Mandatory = newPF.Mandatory;

                uiPF.ValidationLogic = string.Empty;
                uiPF.MappingId = newPF.MappingId;

                profileData.ProfileFields.Add(uiPF);
            }

            return profileData;
        }

        private static string GetName(List<Name> names)
        {
            foreach (var name in names)
            {
                if (name.IsDefault)
                {
                    return name.Value;
                }
            }

            return string.Empty;
        }

        // This function acts as adapter, to maintain the compatibility between the new api and the one used in mobile app.
        // New api operate on profile field unit object and old api on name value pairs.
        // There can be cases when hidden profile fields are not passed to the learner view.
        // For those cases profile fields object will only contain the 'name value pair' of the field user has access to not all of the profile fields.
        // Create a list of new profile fields objects. Add find out the profile fields updated by the user.
        // Populate the new list using the fields updated by the user.
        // Pass on the list to the new api.
        private static List<ProfileField> FindAndPopulateProfileField(MLXUser user, JObject userUpdatedPFsNameValuePairs, List<ProfileField> customPFs)
        {
            // Profile field name and mapping id
            var pfUnits = new List<ProfileField>();

            // Create default field objects.
            var firstNameUnit = new TextfieldUnit
            {
                MappingId = Constants.FirstNameMappingId,
                Mandatory = true,
            };

            userUpdatedPFsNameValuePairs.TryGetValue(Constants.FirstName, out JToken firstNameToken);

            if (firstNameToken != null && firstNameToken.Type != JTokenType.Null)
            {
                firstNameUnit.Value = firstNameToken.ToString();
            }
            else
            {
                firstNameUnit.Value = user.FirstName;
            }

            pfUnits.Add(firstNameUnit);

            var lastNameUnit = new TextfieldUnit
            {
                MappingId = Constants.LastNameMappingId,
                Mandatory = true,
            };

            userUpdatedPFsNameValuePairs.TryGetValue(Constants.LastName, out JToken lastNameToken);

            if (lastNameToken != null && lastNameToken.Type != JTokenType.Null)
            {
                lastNameUnit.Value = lastNameToken.ToString();
            }
            else
            {
                lastNameUnit.Value = user.LastName;
            }

            pfUnits.Add(lastNameUnit);

            var emailAddressUnit = new TextfieldUnit
            {
                MappingId = Constants.EmailAddressMappingId,
                Mandatory = true,
            };

            // Blocking email update.
            emailAddressUnit.Value = user.EmailAddress;
            pfUnits.Add(emailAddressUnit);

            // For each custom profile fields existing.
            // Fetch the ones populated by the user.
            // Add to the updated profile field list.
            foreach (var pf in customPFs)
            {
                // Get default name of custom profile field.
                var name = GetName(pf.Name);

                if (userUpdatedPFsNameValuePairs.ContainsKey(name))
                {
                    userUpdatedPFsNameValuePairs.TryGetValue(name, out JToken value);
                    switch (pf)
                    {
                        case TextfieldType _:
                            var tfu = new TextfieldUnit
                            {
                                Name = pf.Name,
                                MappingId = pf.MappingId,
                                Value = value != null && value.Type != JTokenType.Null ? value.ToString() : null,
                                TopLevelMappingId = pf.TopLevelMappingId
                            };
                            pfUnits.Add(tfu);

                            break;
                        case DropdownType _:
                            var ddu = new DropdownUnit
                            {
                                Name = pf.Name,
                                MappingId = pf.MappingId,
                                Value = value != null && value.Type != JTokenType.Null ? value.ToString() : null,
                                TopLevelMappingId = pf.TopLevelMappingId
                            };
                            pfUnits.Add(ddu);

                            break;
                        case MultiselectType _:
                            var msu = new MultiselectUnit
                            {
                                Name = pf.Name,
                                MappingId = pf.MappingId,
                                Values = value != null && value.Type != JTokenType.Null ? JsonConvert.DeserializeObject<List<string>>(value.ToString()) : null,
                                TopLevelMappingId = pf.TopLevelMappingId
                            };
                            pfUnits.Add(msu);

                            break;
                    }
                }
            }

            return pfUnits;
        }
    }
}

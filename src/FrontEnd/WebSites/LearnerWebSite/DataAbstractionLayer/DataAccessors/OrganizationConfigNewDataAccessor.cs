// <copyright file="OrganizationConfigNewDataAccessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.DAL.DataAccessors
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.Models.ProfileFields.Cache;

    using Newtonsoft.Json;

    using rm.Trie;

    /// <summary>
    /// OrganizationConfigNew Data Accessors.
    /// </summary>
    public class OrganizationConfigNewDataAccessor : IOrganizationConfigNew
    {
        /// <summary>
        /// Instance of Cache Organization service.
        /// </summary>
        private readonly ICOrganizationConfigNew cachedOrgConfig;

        /// <summary>
        /// Instance of database Organization service.
        /// </summary>
        private readonly IDBOrganizationConfigNew sqlOrgConfig;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationConfigDataAccessor"/> class.
        /// </summary>
        /// <param name="logger">Logger</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory.</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="type">Database type</param>
        public OrganizationConfigNewDataAccessor(ILogger logger, IDataAccessFactory dataAccessFactory, int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                this.sqlOrgConfig = new SqlOrganizationConfigNew(dataAccessFactory, connectionTimeout);
            }

            this.cachedOrgConfig = new Implementations.CacheImplementations.CacheOrganizationConfigNew(logger, CacheFactory.GetCacheInstance());
        }

        /// <inheritdoc/>
        public List<ProfileField> GetStandardProfileFields(string identityProviderName)
        {
            int currentDisplayOrder = 1;

            var standardProfileFields = new List<ProfileField>
            {
                new TextfieldType()
                {
                    MappingId = Constants.FirstNameMappingId,
                    Name = new List<Name>() { new Name { LanguageCode = Constants.DefaultLanguage, Value = Constants.FirstName, IsDefault = true } },
                    DisplayOrder = currentDisplayOrder++,
                    Editable = true,
                    Mandatory = true,
                },

                new TextfieldType()
                {
                    MappingId = Constants.LastNameMappingId,
                    Name = new List<Name>() { new Name { LanguageCode = Constants.DefaultLanguage, Value = Constants.LastName, IsDefault = true } },
                    DisplayOrder = currentDisplayOrder++,
                    Editable = true,
                    Mandatory = true,
                },

                new TextfieldType()
                {
                    MappingId = Constants.EmailAddressMappingId,
                    Name = new List<Name>() { new Name { LanguageCode = Constants.DefaultLanguage, Value = identityProviderName, IsDefault = true } },
                    DisplayOrder = currentDisplayOrder++,
                    Editable = false,
                    Mandatory = true,
                },

                new TextfieldType()
                {
                    MappingId = Constants.ProfilePicUrlMappingId,
                    Name = new List<Name>() { new Name { LanguageCode = Constants.DefaultLanguage, Value = Constants.ProfilePicUrlProfileField, IsDefault = true } },
                    DisplayOrder = currentDisplayOrder++,
                    Editable = true,
                    Mandatory = false,
                },

                new TextfieldType()
                {
                    MappingId = Constants.PrivacyTermsMappingId,
                    Name = new List<Name>() { new Name { LanguageCode = Constants.DefaultLanguage, Value = Constants.PrivacyTerms, IsDefault = true } },
                    DisplayOrder = currentDisplayOrder++,
                    Editable = false,
                    Mandatory = false,
                }
            };

            return standardProfileFields;
        }

        /// <inheritdoc/>
        public async Task<List<ProfileField>> GetCustomProfileFieldsAsync(int orgId)
        {
            var orgConfig = await this.GetCachedOrgConfigNewAsync(orgId);
            return orgConfig.CustomProfileFieldsV3;
        }

        /// <inheritdoc/>
        public async Task<List<ProfileField>> GetProfileFieldsAsync(int orgId, string identityProviderName)
        {
            var profileFields = this.GetStandardProfileFields(identityProviderName);
            var customPFs = await this.GetCustomProfileFieldsAsync(orgId);
            foreach (var cpf in customPFs)
            {
                profileFields.Add(cpf);
            }

            return profileFields;
        }

        /// <inheritdoc/>
        public async Task<Dictionary<int, ProfileFieldTypes>> GetProfileFieldsTypeMappingAsync(int orgId, string identityProviderName)
        {
            List<ProfileField> currentProfileFields = await this.GetProfileFieldsAsync(orgId, identityProviderName);
            Dictionary<int, ProfileFieldTypes> cpfMappingIdTypeDictionary = new Dictionary<int, ProfileFieldTypes>();

            currentProfileFields.Where(pf => pf.MappingId > 0).ToList().ForEach(cpf =>
            {
                cpfMappingIdTypeDictionary[cpf.MappingId] = cpf.Type;
            });

            return cpfMappingIdTypeDictionary;
        }

        /// <inheritdoc/>
        public async Task<List<string>> GetProfileFieldsDefaultNamesAsync(int orgId, string identityProviderName)
        {
            var names = new List<string>();
            var customPFs = await this.GetProfileFieldsAsync(orgId, identityProviderName);

            foreach (var cpf in customPFs)
            {
                foreach (var name in cpf.Name)
                {
                    if (name.IsDefault)
                    {
                        names.Add(name.Value);
                    }
                }
            }

            return names;
        }

        /// <inheritdoc/>
        public async Task<List<string>> GetCustomProfileFieldsDefaultNamesAsync(int orgId)
        {
            var names = new List<string>();
            var customPFs = await this.GetCustomProfileFieldsAsync(orgId);

            foreach (var cpf in customPFs)
            {
                foreach (var name in cpf.Name)
                {
                    if (name.IsDefault)
                    {
                        names.Add(name.Value);
                    }
                }
            }

            return names;
        }

        /// <inheritdoc/>
        public async Task<List<string>> GetProfileFieldsNamesAsync(int orgId, string identityProviderName)
        {
            var names = new List<string>();
            var customPFs = await this.GetProfileFieldsAsync(orgId, identityProviderName);

            foreach (var cpf in customPFs)
            {
                foreach (var name in cpf.Name)
                {
                    names.Add(name.Value);
                }
            }

            return names;
        }

        /// <inheritdoc/>
        public async Task UpdateCustomProfileFieldsAsync(int orgId, List<ProfileField> customPFs)
        {
            var customPFsJsonStr = JsonConvert.SerializeObject(customPFs);
            var dbOrgConfig = await this.sqlOrgConfig.UpdateCustomProfileFieldsAsync(orgId, customPFsJsonStr);

            var cachedOrgConfig = this.cachedOrgConfig.Get(orgId);
            if (cachedOrgConfig == null)
            {
                var orgConfig = OrgConfigToCachedOrgConfig(orgId, dbOrgConfig);
                this.cachedOrgConfig.Add(orgConfig);
            }
            else
            {
                cachedOrgConfig.CustomProfileFieldsV3 = customPFs;
            }
        }

        /// <inheritdoc/>
        public void CreateCustomerProfileFieldMappingIdSequence(int nextMappingId)
        {
            this.sqlOrgConfig.CreateCustomerProfileFieldMappingIdSequence(nextMappingId);
        }

        /// <inheritdoc/>
        public int GetNextMappingId()
        {
            return this.sqlOrgConfig.GetNextMappingId();
        }

        // Generates options file absolute url in case url is present.
        private string GetSelectTypeOptionsFileAbsoluteUrl(string optionsFileUrl)
        {
            if (string.IsNullOrEmpty(optionsFileUrl))
            {
                return optionsFileUrl;
            }

            return ContentDeliveryHelper.GetAbsoluteContentUrl(optionsFileUrl);
        }

        // Fetches CachedOrganizationConfig object from cache.
        // If object is not found. Pulls in from OrganizationConfigNew db. Converts it to corresponding CachedOrganizationConfigNew object.
        private async Task<CachedOrganizationConfigNew> GetCachedOrgConfigNewAsync(int orgId)
        {
            var orgConfig = this.cachedOrgConfig.Get(orgId);
            if (orgConfig == null)
            {
                var dbOrgConfig = await this.sqlOrgConfig.GetAsync(orgId);
                orgConfig = OrgConfigToCachedOrgConfig(orgId, dbOrgConfig);
                this.cachedOrgConfig.Add(orgConfig);
            }

            return orgConfig;
        }

        // Converts OrganizationConfigNew object to CachedOrganizationConfigNew.
        private CachedOrganizationConfigNew OrgConfigToCachedOrgConfig(int orgId, OrganizationConfigNew orgConfig)
        {
            var cachedOrgConfig = new CachedOrganizationConfigNew(orgId);

            if (orgConfig == null || string.IsNullOrEmpty(orgConfig.CustomProfileFieldsV3))
            {
                cachedOrgConfig.CustomProfileFieldsV3 = new List<ProfileField>();
                return cachedOrgConfig;
            }

            // Convert orgConfig.CustomProfileFields list of ProfileFields to be stored in CachedOrganizationConfigNew object.
            cachedOrgConfig.CustomProfileFieldsV3 = JsonConvert.DeserializeObject<List<ProfileField>>(orgConfig.CustomProfileFieldsV3);

            // Populate options TrieMap for all the SelectTypes.
            foreach (var cpf in cachedOrgConfig.CustomProfileFieldsV3)
            {
                if (cpf is SelectType selectTypeCPF)
                {
                    selectTypeCPF.OptionsTrieMap = GetSelectTypeOptionsTrieMap(selectTypeCPF.PossibleValues);
                    selectTypeCPF.PossibleValuesFileUri = GetSelectTypeOptionsFileAbsoluteUrl(selectTypeCPF.PossibleValuesFileUri);
                }
            }

            return cachedOrgConfig;
        }

        // Populates TrieMap using options of a SelectType ProfileField.
        private ITrieMap<Option> GetSelectTypeOptionsTrieMap(List<Option> options)
        {
            var optionsTrieMap = new TrieMap<Option>();
            foreach (var option in options)
            {
                optionsTrieMap.Add(option.Value.ToLower(), option);
            }

            return optionsTrieMap;
        }
    }
}

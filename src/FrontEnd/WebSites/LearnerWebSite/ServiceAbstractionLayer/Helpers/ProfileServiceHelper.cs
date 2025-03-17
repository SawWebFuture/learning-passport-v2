// <copyright file="ProfileServiceHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Text;
    using System.Threading.Tasks;

    using CsvHelper;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.Models.Users;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    using rm.Trie;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Contains ProfileService helper methods. 
    /// </summary>
    public class ProfileServiceHelper
    {
        /// <summary>
        /// Converts JToken type to string value.
        /// </summary>
        public static string JTokenToString(JToken token)
        {
            if (token == null || token.Type == JTokenType.Null || token.ToString() == string.Empty)
            {
                return string.Empty;
            }

            return token.ToString();
        }

        /// <summary>
        /// Converts JToken type to string value.
        /// </summary>
        public static List<string> JTokenToListOfString(JToken token)
        {
            if (token == null || token.Type == JTokenType.Null || token.ToString() == string.Empty)
            {
                return new List<string>();
            }

            return JsonConvert.DeserializeObject<List<string>>(token.ToString());
        }

        /// <summary>
        /// Removes hidden fields in case user is not admin.
        /// </summary>
        public static List<ProfileField> RemoveHiddenProfileFields(List<ProfileField> profileFields, bool isAdmin)
        {
            if (!isAdmin)
            {
                profileFields.RemoveAll(cpf => cpf.Hidden == true);
            }

            return profileFields;
        }

        /// <summary>
        /// Tracks profile field value update.
        /// </summary>
        public static void TrackProfileFieldValueChange(JObject updatedCustomPFValues, int mappingId, string existingValue, string newValue)
        {
            // If existingValue was null or empty
            //      If newValue is null or empty
            //          Return both the values are either null or empty.
            //      Track changes. Return.
            // Else existingValue was not null and empty.
            //      If newValue is not null or empty
            //          Track changes. Return.
            //      existingValue and newValue are not empty.
            //      Compare both the values.
            //      If equal return.
            //      Track changes. Return.
            if (string.IsNullOrWhiteSpace(existingValue))
            {
                if (string.IsNullOrWhiteSpace(newValue))
                {
                    return;
                }

                updatedCustomPFValues[mappingId.ToString()] = newValue;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(newValue))
                {
                    updatedCustomPFValues[mappingId.ToString()] = string.Empty;
                    return;
                }

                if (string.Equals(existingValue, newValue))
                {
                    return;
                }

                updatedCustomPFValues[mappingId.ToString()] = newValue;
            }
        }

        /// <summary>
        /// Tracks profile field value update.
        /// </summary>
        public static void TrackProfileFieldValuesChange(JObject updatedCustomPFValues, int mappingId, List<string> existingValues, List<string> newValues)
        {
            // If existingValues were null
            //      If newValues are null or empty
            //          Return both the values are either null or empty.
            //      Track changes. Return.
            // Else preViousValue was not null.
            //      If existingValues were empty
            //          If newValues are null or empty
            //              Return both the values are either null or empty.
            //          Track changes. Return.
            //      existingValues and newValues are not empty.
            //      Doing a sequenced comparison. Assuming sequence change as update.
            //      If equal return.
            //      Track changes. Return.
            if (existingValues == null || existingValues.Count == 0)
            {
                if (newValues == null || newValues.Count == 0)
                {
                    return;
                }

                updatedCustomPFValues[mappingId.ToString()] = JArray.FromObject(newValues);
            }
            else
            {
                if (newValues == null || newValues.Count == 0)
                {
                    updatedCustomPFValues[mappingId.ToString()] = JArray.FromObject(new List<string>());
                    return;
                }

                if (existingValues.SequenceEqual(newValues))
                {
                    return;
                }

                updatedCustomPFValues[mappingId.ToString()] = JArray.FromObject(newValues);
            }
        }

        /// <summary>
        /// Read possible values from a file and populate options trie.
        /// </summary>
        /// <param name="customPF">Custom profile field.</param>
        /// <param name="secureAccessHelper">Instance of secure Access Helper</param>
        /// <returns>Byte array containing the downloaded file.</returns>
        public static async Task ReadOptionsFromFileAsync(SelectType customPF, SecureAccessHelper secureAccessHelper)
        {
            var bytes = await DownloadFileAsync(customPF, secureAccessHelper);

            customPF.PossibleValues = new List<Option>();
            customPF.OptionsTrieMap = new TrieMap<Option>();

            try
            {
                using var reader = new StreamReader(new MemoryStream(bytes));
                using var csvReader = new CsvReader(reader, CultureInfo.InvariantCulture);
                csvReader.Context.RegisterClassMap(new OptionsCsvMap(customPF.TopLevelMappingId != 0));

                var records = csvReader.GetRecords<OptionsCSV>();

                foreach (var record in records)
                {
                    var value = record.Option;

                    // Ignoring null or empty strings.
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        if (customPF.OptionsTrieMap.HasKey(value.ToLower()))
                        {
                            var errMsg = string.Format(ErrorResource.ErrorCPFDuplicateOption, value, customPF.Name[0].Value);
                            throw new SangamException(errMsg, ErrorResourceCode.ErrorCPFDuplicateOption, HttpStatusCode.PreconditionFailed, Severity.Ordinary);
                        }

                        Option option = new Option(record);

                        customPF.PossibleValues.Add(option);
                        customPF.OptionsTrieMap.Add(option.Value.ToLower(), option);
                    }
                }

                if (customPF.PossibleValues.Count == 0)
                {
                    throw new SangamException(ErrorResource.ErrorCPFEmptyOptionsFile, ErrorResourceCode.ErrorCPFEmptyOptionsFile, HttpStatusCode.PreconditionFailed);
                }
            }
            catch (HeaderValidationException e)
            {
                throw new SangamException(ErrorResource.ErrorCPFEmptyOptionsFile, ErrorResourceCode.ErrorCPFEmptyOptionsFile, HttpStatusCode.PreconditionFailed, innerEx: e);
            }
        }

        /// <summary>
        /// Download file in memory.
        /// </summary>
        /// <param name="customPF">Custom profile field.</param>
        /// <param name="secureAccessHelper">Instance of secure Access Helper</param>
        /// <returns>Byte array containing the downloaded file.</returns>
        public static async Task<byte[]> DownloadFileAsync(SelectType customPF, SecureAccessHelper secureAccessHelper)
        {
            try
            {
                ServicePointManager.CheckCertificateRevocationList = true;    
                string absUri = ContentDeliveryHelper.GetAbsoluteContentUrl(customPF.PossibleValuesFileUri);            
                using var client = new WebClient();
                string secureBlobUrl = secureAccessHelper.GetBlobSasUri(absUri);

                if (ConfigHelper.HubDevice)
                {
                    secureBlobUrl = secureBlobUrl.Replace(ConfigHelper.ContentEndpoint, ConfigHelper.HubDeviceContentDownloadEndpoint);
                }

                return await client.DownloadDataTaskAsync(secureBlobUrl);
            }
            catch (Exception e)
            {
                var errMsg = string.Format(ErrorResource.ErrorCPFOptionsFileDownloadFailed, customPF.Name[0].Value, customPF.PossibleValuesFileUri);
                throw new SangamException(errMsg, ErrorResourceCode.ErrorCPFOptionsFileDownloadFailed, HttpStatusCode.PreconditionFailed, innerEx: e);
            }
        }

        /// <summary>
        /// Read possible values and populate options trie.
        /// </summary>
        public static void ReadOptions(SelectType customPF)
        {
            customPF.OptionsTrieMap = new TrieMap<Option>();

            foreach (var option in customPF.PossibleValues)
            {
                if (customPF.OptionsTrieMap.HasKey(option.Value.ToLower()))
                {
                    var errMsg = string.Format(ErrorResource.ErrorCPFDuplicateOption, option.Value, customPF.Name[0].Value);
                    throw new SangamException(errMsg, ErrorResourceCode.ErrorCPFDuplicateOption, HttpStatusCode.PreconditionFailed, Severity.Ordinary);
                }

                customPF.OptionsTrieMap.Add(option.Value.ToLower(), option);
            }
        }

        /// <summary>
        /// Create copies of ProfileField.
        /// Masks SelectType fields OptionsFile url.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="profileFields">Profile Fields.</param>
        public static List<ProfileField> ToDataLayerProfileField(ILogger logger, List<ProfileField> profileFields)
        {
            List<ProfileField> dbPFs = new List<ProfileField>();
            foreach (var pf in profileFields)
            {
                switch (pf)
                {
                    case TextfieldType tft:
                        dbPFs.Add(tft.Shallowcopy());

                        break;
                    case DropdownType ddt:
                        var ddtClone = ddt.Shallowcopy();
                        if (!string.IsNullOrWhiteSpace(ddtClone.PossibleValuesFileUri))
                        {
                            ddtClone.PossibleValuesFileUri = ContentDeliveryHelper.GetRelativeContentUrl(ddtClone.PossibleValuesFileUri);
                        }

                        dbPFs.Add(ddtClone);

                        break;
                    case MultiselectType mst:
                        var mstClone = mst.Shallowcopy();
                        if (!string.IsNullOrWhiteSpace(mstClone.PossibleValuesFileUri))
                        {
                            mstClone.PossibleValuesFileUri = ContentDeliveryHelper.GetRelativeContentUrl(mstClone.PossibleValuesFileUri);
                        }

                        dbPFs.Add(mstClone);

                        break;
                    default:
                        var errMsg = string.Format("Unknown profile type encountered. This should never happen. Type: {0}", pf.GetType());
                        logger.LogError(new Exception(errMsg), LoggerHelper.PrepareLogMessage(new Exception(errMsg), null, ScenarioTags.CustomProfileAdminUpdate));
                        break;
                }
            }

            return dbPFs;
        }

        /// <summary>
        /// Mask Profile fields
        /// </summary>
        public static List<ProfileField> MaskProfileFields(List<ProfileField> profileFields)
        {
            foreach (var profileField in profileFields)
            {
                string fieldName = profileField.Name.Where(pf => pf.IsDefault).Select(pf => pf.Value).FirstOrDefault();

                bool isFieldToMask = !string.IsNullOrWhiteSpace(fieldName) && ConfigHelper.MaskedProfileFields.Any(f => f == fieldName);
                if (isFieldToMask)
                {
                    profileField.Masked = true;

                    switch (profileField)
                    {
                        case TextfieldType tft:
                            ((TextfieldUnit)profileField).Value = SAL.Constants.MaskedValue;
                            break;
                        case DropdownType ddt:
                            ((DropdownUnit)profileField).Value = SAL.Constants.MaskedValue;
                            break;
                        case MultiselectType mst:
                            ((MultiselectUnit)profileField).Values = new List<string> { SAL.Constants.MaskedValue };
                            break;
                    }
                }
            }

            return profileFields;
        }

        /// <summary>
        /// Populate options based on change in file uri or directly from existing data
        /// </summary>
        public static async Task PopulateOptionsAsync(SelectType existingCPF, SelectType updatedCPF, SecureAccessHelper secureAccessHelper)
        {
            // If CustomProfileField.ValuesFileUrl is present and is not same as previous value.
            // Else populate possible values from existing cached object.
            if (!string.IsNullOrWhiteSpace(updatedCPF.PossibleValuesFileUri))
            {
                if (!updatedCPF.PossibleValuesFileUri.Equals(existingCPF.PossibleValuesFileUri))
                {
                    await ReadOptionsFromFileAsync(updatedCPF, secureAccessHelper);
                }
                else
                {
                    updatedCPF.PossibleValues = existingCPF.PossibleValues;
                    updatedCPF.OptionsTrieMap = existingCPF.OptionsTrieMap;
                }
            }

            // if non-bulk scenario, verify if options sent from client are valid and unique
            else if (updatedCPF.PossibleValues != null)
            {
                ReadOptions(updatedCPF);
            }
        }

        /// <summary>
        /// Parse Custom profile fields into JObject
        /// </summary>
        /// <param name="parsedCPF">Parsed custom profile fields.</param>
        /// <param name="customProfileFields">List of custom profile fields.</param>
        /// <param name="cpfMappingIdTypeDictionary">Dictionary of custom profile field ID & types.</param>
        public static void ParseCustomProfileFields(JObject parsedCPF, List<CustomProfileField> customProfileFields, Dictionary<int, ProfileFieldTypes> cpfMappingIdTypeDictionary)
        {
            foreach (var cpf in customProfileFields)
            {
                if (cpfMappingIdTypeDictionary.ContainsKey(cpf.MappingId) && cpfMappingIdTypeDictionary[cpf.MappingId] == ProfileFieldTypes.MultiselectType)
                {
                    parsedCPF[cpf.MappingId.ToString()] = JArray.Parse(cpf.Value);
                }
                else
                {
                    parsedCPF[cpf.MappingId.ToString()] = cpf.Value;
                }
            }
        }
    }
}
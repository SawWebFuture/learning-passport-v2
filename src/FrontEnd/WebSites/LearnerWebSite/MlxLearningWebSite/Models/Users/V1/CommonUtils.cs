// <copyright file="CommonUtils.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.Users.V1
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    
    using CsvHelper;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models.ProfileFields;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Common utility functions of User mapper.
    /// </summary>
    public static class CommonUtils
    {
        /// <summary>
        /// Validates custom profile field.
        /// </summary>
        /// <param name="logger">Logger</param>
        /// <param name="cpf">Custom profile field object</param>
        /// <param name="cpfValue">Custom profile field value to be validated.</param>
        /// <param name="associationValue">The value selected for top level profile field.</param>
        /// <param name="isCSVSource">flag indicating whether it has come from CSV or json flow</param>
        public static string ValidateCustomProfileField(ILogger logger, ProfileField cpf, string cpfValue, string associationValue = default, bool isCSVSource = false)
        {
            switch (cpf)
            {
                case TextfieldType tft:
                    tft.ValidateValue(cpfValue, associationValue);
                    break;
                case DropdownType ddt:
                    ddt.ValidateValue(cpfValue, associationValue);
                    break;
                case MultiselectType mst:
                    cpfValue = ToJsonFormattedString(cpfValue, isCSVSource);
                    mst.ValidateValues(cpfValue, associationValue);
                    break;
                default:
                    Exception ex = new Exception(string.Format("Unknown custom profile type encountered. This should never happen. Type: {0}", cpf.GetType()));
                    logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.BulkUploadUsers));
                    break;
            }

            return cpfValue;
        }

        /// <summary>
        /// Get association value for a dependent field option from csv reader
        /// </summary>        
        public static string GetAssociationValueFromCsvReader(CsvReader csv, int topLevelMappingId, List<ProfileField> customPFs)
        {
            // fetch top level field value specified in csv
            if (topLevelMappingId != 0)
            {
                var topLevelCpf = customPFs.FirstOrDefault(c => c.MappingId == topLevelMappingId);
                if (topLevelCpf == null)
                {
                    throw new Exception(string.Format("Top level profile field with mapping Id {0} not found", topLevelMappingId));
                }

                var topLevelFieldDefaultName = topLevelCpf.GetDefaultName();
                csv.TryGetField(topLevelFieldDefaultName, out string associationValue);

                return associationValue;
            }

            return null;
        }

        /// <summary>
        /// Get association value for a dependent field option from json
        /// </summary>
        public static string GetAssociationValueFromJsonObject(int topLevelMappingId, List<ProfileField> customPFs, JObject userCustomProfileFieldValues)
        {
            string associationValue = null;

            // fetch top level field value specified in json
            if (topLevelMappingId != 0)
            {
                var topLevelCpf = customPFs.FirstOrDefault(c => c.MappingId == topLevelMappingId);
                if (topLevelCpf == null)
                {
                    throw new Exception(string.Format("Top level profile field with mapping Id {0} not found", topLevelMappingId));
                }

                var topLevelFieldDefaultName = topLevelCpf.GetDefaultName();
                var associationValueToken = userCustomProfileFieldValues[topLevelFieldDefaultName];

                if (associationValueToken != null && associationValueToken.Type != JTokenType.Null && associationValueToken.ToString() != string.Empty)
                {
                    associationValue = associationValueToken.ToString();
                }
            }

            return associationValue;
        }

        /// <summary>
        /// Converts string to json formatted string.
        /// The values can originate from
        ///     1. CSV - values are semi-colon delimited
        ///     2. JSON - values are in JToken format (JArray) 
        /// </summary>
        /// <param name="value">Multiselect values as delimited or JArray string</param>
        /// <param name="isCSVSource">flag indicating whether it has come from CSV or json flow</param>
        private static string ToJsonFormattedString(string value, bool isCSVSource = false)
        {
            if (isCSVSource == true)
            {
                return JsonConvert.SerializeObject(new List<string>(value.Split(';')));
            }
            else
            {
                return value;
            }       
        }
    }
}

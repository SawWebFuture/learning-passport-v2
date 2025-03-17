// ***********************************************************************
// <copyright file="Utils.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Database Type</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Core.Objects;
    using System.Security.Cryptography;
    using Microsoft.Learning.Mlx.DAL.Validators;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Utility class for DAL layer
    /// </summary>
    public static class Utils
    {
        /// <summary>
        /// Cryptographically strong seed provider for thread local random instances
        /// </summary>
        private static RNGCryptoServiceProvider rngCryptoServiceProvider;

        /// <summary>
        /// Thread local random instance
        /// </summary>
        [ThreadStatic]
        private static Random threadLocalRandom;

        /// <summary>
        /// Initializes static members of the <see cref="Utils"/> class.
        /// </summary>
        static Utils()
        {
            rngCryptoServiceProvider = new RNGCryptoServiceProvider();
        }       

        /// <summary>
        /// Gets a Thread safe random instance
        /// </summary>
        public static Random ConcurrentRandom
        {
            get
            {
                if (threadLocalRandom == null)
                {
                    byte[] buffer = new byte[4];
                    rngCryptoServiceProvider.GetBytes(buffer);
                    threadLocalRandom = new Random(BitConverter.ToInt32(buffer, 0));
                }

                return threadLocalRandom;
            }
        }

        /// <summary>
        /// Validates list of Output Parameters of StoredProcedure.
        /// </summary>
        /// <param name="list">The list to be shuffled</param>
        /// <returns>True, if each output parameter in list is valid, false otherwise.</returns>
        public static bool ValidateOutputParameter(List<ObjectParameter> list)
        {
            foreach (var elem in list)
            {
                if (elem == null || Convert.IsDBNull(elem.Value))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Shuffles the list with high degree of randomeness using Fisher Yate Algorithm.
        /// </summary>
        /// <typeparam name="T">Type of the value to be returned</typeparam>
        /// <param name="list">The list to be shuffled</param>
        /// <returns>The shuffled list.</returns>
        public static List<T> ShuffleList<T>(List<T> list)
        {
            Random rnd = ConcurrentRandom;
            for (int i = list.Count - 1; i > 0; i--)
            {
                int index = rnd.Next(i + 1);
                T element = list[index];
                list[index] = list[i];
                list[i] = element;
            }

            return list;
        }

        /// <summary>
        /// Extension method to get default value if key doesn't exist in the dictionary
        /// </summary>
        /// <typeparam name="TKey">The key type of dictionary</typeparam>
        /// <typeparam name="TValue">The value type of dictionary</typeparam>
        /// <param name="dictionary">The dictionary instance</param>
        /// <param name="key">The key for which a value is required</param>
        /// <returns>The value for the key if it is present, otherwise default value for that type</returns>
        public static TValue GetValueOrDefault<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TKey key)
        {
            return dictionary.ContainsKey(key) ? dictionary[key] : default(TValue);
        }

        /// <summary>
        /// Decode OrganizationSetting object.
        /// </summary>
        /// <param name="settings">Organization settings</param>
        public static void HtmlDecodeSettings(OrganizationSetting settings)
        {
            if (settings != null)
            {
                if (!string.IsNullOrWhiteSpace(settings.AppTitle))
                {
                    settings.AppTitle = HtmlValidator.Decode(settings.AppTitle);
                }

                if (!string.IsNullOrWhiteSpace(settings.BannerTitle))
                {
                    settings.BannerTitle = HtmlValidator.Decode(settings.BannerTitle);
                }

                if (!string.IsNullOrWhiteSpace(settings.OrganizationName))
                {
                    settings.OrganizationName = HtmlValidator.Decode(settings.OrganizationName);
                }

                if (!string.IsNullOrWhiteSpace(settings.FooterTitle))
                {
                    settings.FooterTitle = HtmlValidator.Decode(settings.FooterTitle);
                }

                if (!string.IsNullOrWhiteSpace(settings.PrimaryColourTheme))
                {
                    settings.PrimaryColourTheme = HtmlValidator.Decode(settings.PrimaryColourTheme);
                }

                if (!string.IsNullOrWhiteSpace(settings.FooterText))
                {
                    settings.FooterText = HtmlValidator.Decode(settings.FooterText);
                }

                if (!string.IsNullOrWhiteSpace(settings.LanguagesEnabled))
                {
                    settings.LanguagesEnabled = HtmlValidator.Decode(settings.LanguagesEnabled);
                }
            }
        }
    }
}
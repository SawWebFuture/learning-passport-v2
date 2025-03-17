//-------------------------------------------------------------------------------------
// <copyright file="LocalizedStringHandler.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Internationalization
{
    using System;
    using System.Collections.Generic;    
    using System.Globalization;
    using System.Linq;
    using System.Reflection;
    using System.Resources;
    using System.Threading;

    /// <summary>
    /// Handles accessing localized resources for ASP.NET MVC application.
    /// </summary>
    public static class LocalizedStringHandler
    {
        /// <summary>
        /// The default culture.
        /// </summary>
        public const string DefaultLanguage = "en-US";

        /// <summary>
        /// The RESX file path
        /// </summary>
        private const string Resx = "Resources.LocalizedText";

        /// <summary>
        /// Instance of the ResourceManager
        /// </summary>
        private static ResourceManager rm;

        /// <summary>
        /// Gets or sets the resource assembly to use.
        /// </summary>
        public static Assembly ResourceAssembly { get; set; }

        /// <summary>
        /// Gets the current context's WH culture name, such as "FR-CA"
        /// </summary>
        public static string CultureName
        {
            get
            {
                CultureInfo ci = GetWhCultureInfo();
                return ci.Name;
            }
        }

        /// <summary>
        /// Gets the current context's WH LCID, such as "1033"
        /// </summary>        
        public static int LCID
        {
            get
            {
                CultureInfo ci = GetWhCultureInfo();
                return ci.LCID;
            }
        }

        /// <summary>
        /// Gets the current context's WH CultureInfo
        /// </summary>
        public static CultureInfo Culture
        {
            get { return GetWhCultureInfo(); }
        }

        /// <summary>
        /// Gets the current user default language
        /// </summary>
        public static string Language
        {
            get { return Thread.CurrentThread.CurrentUICulture.Name; }
        }

        /// <summary>
        /// Gets a value indicating whether the current culture's text is read right to left.
        /// </summary>
        public static bool RightToLeft
        {
            get
            {
                return Culture.TextInfo.IsRightToLeft;
            }
        }

        /// <summary>
        /// Gets the valid culture.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="supportedLanguages">List of suppoted languages</param>
        /// <returns>System String.</returns>
        public static string GetValidCulture(string name, List<string> supportedLanguages)
        {
            if (string.IsNullOrEmpty(name) || supportedLanguages.Count() == 0)
            {
                return DefaultLanguage;
            }

            if (supportedLanguages.Contains(name))
            {
                return name;
            }

            // Find a close match. For example, if you have "en-US" defined and the user requests "en-GB", 
            // the function will return closes match that is "en-US" because at least the language is the same (ie English)            
            foreach (var c in supportedLanguages)
            {
                if (c.StartsWith(name.Split('-')[0], StringComparison.Ordinal))
                {
                    return c;
                }
            }

            return DefaultLanguage;
        }

        /// <summary>
        /// Get localized resource set from a specified resource class
        /// </summary>
        /// <param name="resourceClassName">
        /// Resource class name (example: Resources.LocalizedText)
        /// </param>
        /// <returns>
        /// Resource set
        /// </returns>
        public static ResourceSet GetResourceSet(string resourceClassName)
        {
            ResourceManager rmgr = new ResourceManager(resourceClassName, ResourceAssembly);
            return rmgr.GetResourceSet(GetWhCultureInfo(), true, true);
        }

        /// <summary>
        /// Gets a string resource, defined in a resource file (defaults to LocalizedText.RESX), from satellite assembly
        /// </summary>
        /// <param name="resourceName">
        /// Name of the string resource to retrieve
        /// </param>
        /// <returns>
        /// String resource
        /// </returns>
        public static string GetResourceString(string resourceName)
        {
            return GetResourceString(resourceName, GetWhCultureInfo());
        }

        /// <summary>
        /// This overload should only be used by pages running in a domain
        /// that is different from the domain of the current site (e.g. 
        /// image uploader)
        /// </summary>
        /// <param name="resourceName">
        /// Name of the string resource to retrieve
        /// </param>
        /// <param name="ci">
        /// Culture Information
        /// </param>
        /// <returns>
        /// String resource
        /// </returns>
        public static string GetResourceString(string resourceName, CultureInfo ci)
        {
            if (rm == null)
            {
                rm = new ResourceManager(Resx, ResourceAssembly);
            }

            return GetResourceManagerString(rm, resourceName, ci);
        }

        /// <summary>
        /// Overload to get string from a specified resource class.
        /// </summary>
        /// <param name="resourceName">
        /// Name of the string resource to retrieve
        /// </param>
        /// <param name="resourceClassName">
        /// Resource class name (example: Resources.LocalizedText)
        /// </param>
        /// <returns>
        /// String resource
        /// </returns>
        public static string GetResourceString(string resourceName, string resourceClassName)
        {
            ResourceManager rmgr = new ResourceManager(resourceClassName, ResourceAssembly);
            return GetResourceManagerString(rmgr, resourceName, GetWhCultureInfo());
        }

        /// <summary>
        /// Get an optional string (may not have a value in all markets) from a specified resource class.
        /// </summary>
        /// <param name="resourceName">
        /// Name of the string resource to retrieve
        /// </param>
        /// <param name="resourceClassName">
        /// Resource class name (example: Resources.LocalizedText)
        /// </param>
        /// <returns>
        /// String resource
        /// </returns>
        public static string GetOptional(string resourceName, string resourceClassName)
        {
            ResourceManager rmgr = new ResourceManager(resourceClassName, ResourceAssembly);
            return GetResourceManagerString(rmgr, resourceName, GetWhCultureInfo());
        }

        /// <summary>
        /// This overload should only be used by pages running in a domain
        /// that is different from the domain of the current site (e.g. 
        /// image uploader)
        /// </summary>
        /// <param name="resourceName">
        /// Name of the string resource to retrieve
        /// </param>
        /// <param name="ci">
        /// Culture Information
        /// </param>
        /// <param name="resourceClassName">
        /// Resource class name, such as: Resource.LocalizedText
        /// </param>
        /// <returns>
        /// String resource
        /// </returns>
        public static string GetResourceString(string resourceName, CultureInfo ci, string resourceClassName)
        {
            ResourceManager rmgr = new ResourceManager(resourceClassName, ResourceAssembly);
            return GetResourceManagerString(rmgr, resourceName, ci);
        }

        /// <summary>
        /// Gets the resource manager string.
        /// </summary>
        /// <param name="manager">The manager.</param>
        /// <param name="resourceName">Name of the resource.</param>
        /// <param name="ci">The ci.</param>
        /// <returns>System String.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// manager or resourceName or CI
        /// </exception>
        public static string GetResourceManagerString(ResourceManager manager, string resourceName, CultureInfo ci)
        {
            if (manager == null)
            {
                throw new ArgumentNullException("manager");
            }

            if (string.IsNullOrWhiteSpace(resourceName))
            {
                throw new ArgumentNullException("resourceName");
            }

            if (ci == null)
            {
                throw new ArgumentNullException("ci");
            }

            string str = manager.GetString(resourceName, ci);
            return str;
        }

        /// <summary>
        /// Gets WH CultureInfo object from Context
        /// </summary>
        /// <returns>
        /// CultureInfo object
        /// </returns>
        private static CultureInfo GetWhCultureInfo()
        {
            CultureInfo culture;

            // If language is not a valid culture name, exception is thrown
            // and we will use the default languages
            try
            {
                culture = new CultureInfo(Language);
            }
            catch (ArgumentException)
            {
                culture = new CultureInfo(DefaultLanguage);
            }

            return culture;
        }
    }
}
// ***********************************************************************
// <copyright file="TranslateExtension.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Resource
{
    using System;
    using System.Globalization;
    using MEC_Mobile.LocResources;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;

    /// <summary>
    /// Class for TranslateExtension
    /// </summary>
    [ContentProperty("Text")]
    public class TranslateExtension : IMarkupExtension
    {
        /// <summary>
        /// Gets or sets the Text
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Returns the object created from the markup extension.
        /// </summary>
        /// <param name="serviceProvider">The service that provides the value.</param>
        /// <returns>The <see cref="object"/></returns>
        public object ProvideValue(IServiceProvider serviceProvider)
        {
            if (this.Text == null)
            {
                return null;
            }

            return AppResource.ResourceManager.GetString(this.Text, CultureInfo.CurrentCulture);
        }
    }
}

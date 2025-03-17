// <copyright file="OptionsCSV.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.ProfileFields
{
    using System.Globalization;

    using CsvHelper.Configuration;

    /// <summary>
    /// Class representing profile field options in csv format..
    /// </summary>
    public class OptionsCSV
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OptionsCSV"/> class.
        /// </summary>
        public OptionsCSV()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OptionsCSV"/> class.
        /// </summary>
        /// <param name="option">Option.</param>
        public OptionsCSV(Option option)
        {
            this.Option = option.Value;
            this.AssociationValue = option.AssociationValue;
        }

        /// <summary>
        /// Profile field options.
        /// </summary>
        public string Option { get; set; }

        /// <summary>
        /// The association value which is used to filter
        /// values when the field is a dependent field
        /// </summary>
        public string AssociationValue { get; set; }
    }

    /// <summary>
    /// Class to define csv writer mapping
    /// </summary>
    public sealed class OptionsCsvMap : ClassMap<OptionsCSV>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OptionsCsvMap"/> class.
        /// </summary>
        /// <param name="isDependentField">Boolean value used to set ignore attribute on association value</param>
        public OptionsCsvMap(bool isDependentField)
        {
            AutoMap(CultureInfo.InvariantCulture);
            Map(m => m.Option);
            Map(m => m.AssociationValue).Ignore(!isDependentField);
        }
    }
}

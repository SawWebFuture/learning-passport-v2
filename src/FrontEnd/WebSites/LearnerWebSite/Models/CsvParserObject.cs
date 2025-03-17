//-------------------------------------------------------------------------------------
// <copyright file="CsvParserObject.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Information associated to user in the imported CSV.
    /// </summary>
    public class CsvParserObject : CsvUserParsing
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CsvParserObject"/> class.
        /// </summary>
        /// <param name="assignNull"> Whether attributes should be assigned null.</param>
        public CsvParserObject(bool assignNull)
        {
            if (assignNull)
            {
                this.FirstName = null;
                this.LastName = null;
                this.Contact = null;
                this.CountryCode = null;
                this.Password = null;
                this.CustomProfileFields = null;
            }
        }

        /// <summary>
        /// Gets or sets row number in CSV.
        /// </summary>
        /// <value>Row number in CSV.</value>
        public int RowNumber { get; set; }

        /// <summary>
        /// Gets or sets country code in CSV.
        /// </summary>
        /// <value>Country Code in CSV.</value>
        public string CountryCode { get; set; }

        /// <summary>
        /// Gets or sets the Custom Profile Fields JObject.
        /// </summary>
        /// <value>The Custom Profile Fields JObject.</value>
        public JObject CustomProfileFields { get; set; }
    }
}
//-------------------------------------------------------------------------------------
// <copyright file="CsvUserParsing.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Information associated to user in the imported CSV.
    /// </summary>
    public class CsvUserParsing
    {
        /// <summary>
        /// Gets or sets the First Name.
        /// </summary>
        /// <value>The First Name.</value>
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the Last Name.
        /// </summary>
        /// <value>The Last Name.</value>
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the Contact.
        /// </summary>
        /// <value>The Contact.</value>
        public string Contact { get; set; }

        /// <summary>
        /// Gets or sets the password for the Contact.
        /// </summary>
        public string Password { get; set; }
    }
}

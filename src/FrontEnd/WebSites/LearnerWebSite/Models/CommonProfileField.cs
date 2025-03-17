// ***********************************************************************
// <copyright file="CommonProfileField.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Class CommonProfileField
    /// </summary>
    public class CommonProfileField
    {
        /// <summary>
        /// Gets or sets the Display order
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets the Name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this field is editable
        /// </summary>
        public bool Editable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this field is mandatory
        /// </summary>
        public bool Mandatory { get; set; }

        /// <summary>
        /// Gets or sets the Possible values
        /// </summary>
        public string[] PossibleValues { get; set; }

        /// <summary>
        /// Gets or sets the Validation logic
        /// </summary>
        public string ValidationLogic { get; set; }

        /// <summary>
        /// Gets or sets the Mapping Id
        /// The value of this field would be -1 for all the basic fields which are common across all the deployments. For custom fields,
        /// this value will be a positive integer. The corresponding value in the MLXUser table would only consist of these integers and
        /// not there actual name. Say, if there is a custom column "Location" which has a MappingId as 5, there will a corresponding value in
        /// the CustomProfileFields JSON column in the MLXUser table as {"5" : "ABC"} for the person having value of Location as ABC.
        /// This is done to have minimum impact on the MLXUser table. Say, if tomorrow we change the name from "Location" to "Place", there will be
        /// no change in MLXUser table
        /// The basic fields would go in their respective columns itself in the MLXUser table.
        /// </summary>
        public int MappingId { get; set; }

        /// <summary>
        /// Gets or sets the Value for a user.
        /// </summary>
        public object Value { get; set; }
    }
}
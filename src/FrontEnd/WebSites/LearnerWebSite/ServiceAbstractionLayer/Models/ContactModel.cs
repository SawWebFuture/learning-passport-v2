//-------------------------------------------------------------------------------------
// <copyright file="ContactModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.SAL.Models
{
    /// <summary>
    /// Contact Model
    /// </summary>
    public class ContactModel
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the LYNC identifier.
        /// </summary>
        /// <value>
        /// The LYNC identifier.
        /// </value>
        public string LyncId { get; set; }

        /// <summary>
        /// Gets or sets the skype identifier.
        /// </summary>
        /// <value>
        /// The skype identifier.
        /// </value>
        public string SkypeId { get; set; }
    }
}
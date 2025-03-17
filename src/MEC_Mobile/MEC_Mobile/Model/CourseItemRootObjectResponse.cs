// ***********************************************************************
// <copyright file="CourseItemRootObjectResponse.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    /// <summary>
    /// Defines the <see cref="CourseItemRootObjectResponse" />
    /// </summary>
    public class CourseItemRootObjectResponse
    {
        /// <summary>
        /// Gets or sets the ItemType
        /// </summary>
        public string ItemType { get; set; }

        /// <summary>
        /// Gets or sets the DisplayOrder
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets the Data
        /// </summary>
        public CourseItemDataResponse Data { get; set; }
    }
}

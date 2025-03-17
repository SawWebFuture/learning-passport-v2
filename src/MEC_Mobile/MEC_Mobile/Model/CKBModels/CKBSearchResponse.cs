// ***********************************************************************
// <copyright file="CKBSearchResponse.cs" 
//    company="Microsoft Corporation">
//    (c) © 2019 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model.CKBModels
{
    /// <summary>
    /// Defines the <see cref="CKBSearchResponse" />
    /// </summary>
    public class CKBSearchResponse
    {
        /// <summary>
        /// List of lesson search results
        /// </summary>
        public CKBSearchResults LessonSearchResults { get; set; }

        /// <summary>
        /// List of course search results
        /// </summary>
        public CKBSearchResults CourseSearchResults { get; set; }
    }
}

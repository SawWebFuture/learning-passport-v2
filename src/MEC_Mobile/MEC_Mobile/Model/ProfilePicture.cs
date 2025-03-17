// ***********************************************************************
// <copyright file="ProfilePicture.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System.IO;

    /// <summary>
    /// Profile picture model class
    /// </summary>
    public class ProfilePicture
    {
        /// <summary>
        /// Gets or sets the binary data.
        /// </summary>
        public Stream profileImage { get; set; }

        /// <summary>
        /// Gets or sets the extension
        /// </summary>
        public string extension { get; set; }
    }
}

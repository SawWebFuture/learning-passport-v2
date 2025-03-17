// ***********************************************************************
// <copyright file="Option.cs" 
//    company="Microsoft Corporation">
//    (c) © 2020 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{    
    /// <summary>
    /// Defines the <see cref="Option"/>
    /// </summary>
    public class Option
    {
        /// <summary>
        /// Gets or sets the textual content of the option
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets the imageUrl (if any) of the option
        /// </summary>
        public string ImageUrl { get; set; }
    }
}

// ***********************************************************************
// <copyright file="SourceType.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// The source type from which bulk content is imported
    /// </summary>
    public enum SourceType
    {
        /// <summary>
        /// The most generic source type, a Json schema containing all of the content accessible from their public $URLs$
        /// </summary>
        Json = 0,

        /// <summary>
        /// An archive file containing all content in a defined structure
        /// </summary>
        Zip = 1
    }
}
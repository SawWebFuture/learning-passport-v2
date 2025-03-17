// <copyright file="FileDto.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// File dto.
    /// </summary>
    public class FileDto
    {
        /// <summary>
        /// File name.
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// File data.
        /// </summary>
        public byte[] Bytes { get; set; }
    }
}

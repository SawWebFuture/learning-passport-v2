// ***********************************************************************
// <copyright file="ViewerEventArgs.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System;

    /// <summary>
    /// Defines the <see cref="ViewerEventArgs" />
    /// </summary>
    public class ViewerEventArgs : EventArgs
    {
        /// <summary>
        /// Defines the FileOptions
        /// </summary>
        public enum FileOptions
        {
            /// <summary>
            /// Defines the PDF
            /// </summary>
            PDF = 0,
            /// <summary>
            /// Defines the DOC
            /// </summary>
            DOC = 1,
            /// <summary>
            /// Defines the DOCX
            /// </summary>
            DOCX = 2,
            /// <summary>
            /// Defines the PPT
            /// </summary>
            PPT = 3,
            /// <summary>
            /// Defines the XLS
            /// </summary>
            XLS = 4,
            /// <summary>
            /// Defines the VIDEO
            /// </summary>
            VIDEO = 5
        }

        /// <summary>
        /// Gets or sets the FileType
        /// </summary>
        public string FileType { get; set; }

        /// <summary>
        /// Gets or sets the FileTypeEnum
        /// </summary>
        public FileOptions FileTypeEnum { get; set; }

        /// <summary>
        /// Gets or sets the LocalFilePath
        /// </summary>
        public string LocalFilePath { get; set; }

        /// <summary>
        /// Gets or sets the ServerUrl
        /// </summary>
        public string ServerUrl { get; set; }

        /// <summary>
        /// Gets or sets the Id
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the StatusCode
        /// </summary>
        public int StatusCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether IsLocal
        /// </summary>
        public bool IsLocal { get; set; }

        /// <summary>
        /// Gets or sets the Progress
        /// </summary>
        public int Progress { get; set; }

        /// <summary>
        /// Gets or sets the SubtitleLocalFilepath
        /// </summary>
        public string TextTracksLocalFilepath { get; set; }
    }
}

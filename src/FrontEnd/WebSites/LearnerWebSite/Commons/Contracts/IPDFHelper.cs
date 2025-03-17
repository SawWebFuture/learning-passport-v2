// ***********************************************************************
// <copyright file="IPDFHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Commons.Contracts
{
    using System.IO;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Common interface definition for interacting with different PDFHelper implementations.
    /// </summary>
    public interface IPDFHelper
    {
        /// <summary>
        /// Stamps html text on the provided PDF template with fixed relative location and dimensions.
        /// </summary>
        /// <param name="pdfTemplate">The PDF template byte array.</param>
        /// <param name="htmlStamp">The HTML stamp string.</param>
        /// <param name="blobName">The name of the certificate blob file to upload.</param>
        /// <param name="fontFamily">Font family of text</param>
        /// <returns>The URL of the final PDF file uploaded on configured storage.</returns>
        Task<string> StampHtmlOnCertificateTemplateAsync(byte[] pdfTemplate, string htmlStamp, string blobName, string fontFamily = "Segoe UI");

        /// <summary>
        /// Automatically initializes appropriate runtime dependencies for target platform.
        /// One-time idempotent operation during startup to ensure dependencies are installed for offline hub.
        /// Also ensures subsequent first-time PDF generation operations do not take extra time.
        /// </summary>
        void InitializeDependencies();

        /// <summary>
        /// Stamps html text on the provided PDF template with fixed relative location and dimensions.
        /// </summary>
        /// <param name="htmlStamp">The PDF template byte array.</param>
        /// <returns>Memory stream of the pdf file generates</returns>
        Task<MemoryStream> CreatePDFFromHtmlAsync(string htmlStamp);

        /// <summary>
        /// Stamps image on the pdf file
        /// </summary>
        /// <param name="pdfPath">pdf file path</param>
        /// <param name="imgPath">image path</param>
        /// <returns>byte array of stamped pdf</returns>
        Task<byte[]> StampImageOnPDFAsync(string pdfPath, string imgPath);
    }
}

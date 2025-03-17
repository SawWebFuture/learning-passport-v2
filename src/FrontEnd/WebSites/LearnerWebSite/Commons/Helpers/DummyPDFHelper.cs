// ***********************************************************************
// <copyright file="DummyPDFHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Commons.Helpers
{
    using System;
    using System.IO;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons.Contracts;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Dummy PDF Helper without any dependency on IronPDF
    /// </summary>
    public class DummyPDFHelper : IPDFHelper
    {
        /// <inheritdoc/>
        public Task<byte[]> GetCertificateTemplateBinaryDataAsync(CertificateTemplate template, CertificateDetailsModel certificate, bool isPreview = false)
        {
            return Task.FromResult(Array.Empty<byte>());
        }

        /// <inheritdoc/>
        public void InitializeDependencies()
        {
        }

        /// <inheritdoc/>
        public Task<string> StampHtmlOnCertificateTemplateAsync(byte[] pdfTemplate, string htmlStamp, string blobName, string fontFamily)
        {
            return Task.FromResult(string.Empty);
        }

        /// <inheritdoc/>
        public Task<MemoryStream> CreatePDFFromHtmlAsync(string htmlStamp)
        {
            return Task.FromResult(new MemoryStream());
        }

        /// <inheritdoc/>
        public async Task<byte[]> StampImageOnPDFAsync(string pdfPath, string imgPath)
        {
            return null;
        }
    }
}
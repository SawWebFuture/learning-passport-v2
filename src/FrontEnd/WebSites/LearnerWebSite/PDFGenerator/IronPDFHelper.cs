// ***********************************************************************
// <copyright file="IronPDFHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace PDFHelper
{
    using System;
    using System.Drawing;
    using System.Globalization;
    using System.IO;
    using System.Net.Mime;
    using System.Threading.Tasks;
    using IronPdf;
    using IronPdf.Editing;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Contracts;
    using Microsoft.Learning.Mlx.DAL.Storage;
    using static IronPdf.Imaging.ImageUtilities;

    public class IronPDFHelper : IPDFHelper
    {
        /// <summary>
        /// Private reference to the injected BlobStore instance.
        /// </summary>
        private readonly BlobStore blobStore;

        /// <summary>
        /// Certificate container name
        /// </summary>
        private const string ContainerName = "certificates";

        public IronPDFHelper(BlobStore blobStore)
        {
            this.blobStore = blobStore;

            // Enable these logs and deploy to instance where we see issues, and pull logs from the kudu portal
            if (ConfigHelper.IsIronPDFLoggingEnabled)
            {
                IronPdf.Logging.Logger.EnableDebugging = true;
                IronPdf.Logging.Logger.LogFilePath = "logs/ironpdf.log";
                IronPdf.Logging.Logger.LoggingMode = IronPdf.Logging.Logger.LoggingModes.All;
            }

            Installation.ChromeBrowserLimit = Environment.ProcessorCount * 32;
            
            //Uncomment this if you want to use an encrypted license key.
            //License.LicenseKey = EncryptionHelper.AesDecryptText(ConfigHelper.IronPdfLicenseKey, ConfigHelper.IronPdfLicenseEncryptionKey);

            License.LicenseKey = ConfigHelper.IronPdfLicenseKey;

            if (ConfigHelper.HubDevice)
            {
                Installation.LinuxAndDockerDependenciesAutoConfig = false;
                Installation.ChromeGpuMode = IronPdf.Engines.Chrome.ChromeGpuModes.Disabled;
            }
        }

        /// <inheritdoc />
        public void InitializeDependencies()
        {
            // This is the recommended function to use for initializing IronPDF rendering engines. Need to test once to see if it actually helps avoid long duration for FIRST TIME cert generation.
             Installation.Initialize();
        }

        public async Task<byte[]> StampImageOnPDFAsync(string pdfPath, string imgPath)
        {
            byte[] pdfTemplate;
            using (PdfDocument defaultPdf = new PdfDocument(pdfPath))
            {
                using Image image = Image.FromFile(imgPath);
                double scaleFactor = Convert.ToDouble(image.Height / 67.0, CultureInfo.InvariantCulture);
                IronPdf.Editing.HtmlStamper htmlStamp = new IronPdf.Editing.HtmlStamper()
                {
                    Html = string.Format("<img src='{0}' width='{1}' height='{2}'>", ImageToDataUri(image), image.Width / scaleFactor, image.Height / scaleFactor),
                    VerticalAlignment = VerticalAlignment.Top,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    HorizontalOffset = new Length(value: 12, unit: MeasurementUnit.Millimeter),
                    VerticalOffset = new Length(value: 7, unit: MeasurementUnit.Millimeter),
                };

                await defaultPdf.ApplyStampAsync(htmlStamp);
                pdfTemplate = defaultPdf.BinaryData;
            }

            return pdfTemplate;
        }

        /// <inheritdoc />
        public async Task<string> StampHtmlOnCertificateTemplateAsync(byte[] pdfTemplate, string htmlStamp, string blobName, string fontFamily = "Segoe UI")
        {
            using PdfDocument pdf = new PdfDocument(pdfTemplate);
            IronPdf.Pages.PdfPage page = pdf.Pages[0];
            IronPdf.Editing.HtmlStamper stamp = new IronPdf.Editing.HtmlStamper()
            {
                Html = htmlStamp,
                MaxWidth = new Length(Convert.ToInt32(page.Width)),
                MaxHeight = new Length(Convert.ToInt32(page.Height / 2)),
                VerticalOffset = new Length(Convert.ToInt32(page.Height / 2) - 3, unit: MeasurementUnit.Pixel),
            };

            await pdf.ApplyStampAsync(stamp);
            return await blobStore.UploadBlobAsync(blobName, MediaTypeNames.Application.Pdf, pdf.Stream, ContainerName, false, string.Empty, Constants.PdfExtension, true);
        }

        /// <inheritdoc />
        public async Task<MemoryStream> CreatePDFFromHtmlAsync(string htmlStamp)
        {
            var pdf = new ChromePdfRenderer();
            PdfDocument doc = await pdf.RenderHtmlAsPdfAsync(htmlStamp);
            return doc.Stream;
        }
    }
}
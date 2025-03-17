// ***********************************************************************
// <copyright file="QuestPDFHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>
// This class provides helper methods for generating and manipulating PDFs
// using QuestPDF and PdfSharp. It includes functionality to stamp images,
// overlay HTML-based content, and handle PDF storage operations.
// </summary>
// ***********************************************************************

namespace PDFHelper
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Net.Mime;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Contracts;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL.Storage;
    using Microsoft.Learning.Mlx.Models;
    using PdfSharp.Drawing;
    using PdfSharp.Pdf;
    using PdfSharp.Pdf.IO;
    using QuestPDF.Fluent;
    using QuestPDF.Helpers;
    using QuestPDF.Infrastructure;

    /// <summary>
    /// Provides helper methods for creating and modifying PDFs using QuestPDF.
    /// </summary>
    public class QuestPDFHelper : IPDFHelper
    {
        private readonly BlobStore _blobStore;
        private readonly HTMLParser _htmlParser;
        private const string ContainerName = "certificates";

        /// <summary>
        /// Initializes a new instance of the <see cref="QuestPDFHelper"/> class.
        /// </summary>
        /// <param name="blobStore">Blob storage instance for handling file uploads.</param>
        /// <param name="htmlParser">Parser for processing HTML content.</param>
        public QuestPDFHelper(BlobStore blobStore, HTMLParser htmlParser)
        {
            _blobStore = blobStore ?? throw new ArgumentNullException(nameof(blobStore));
            _htmlParser = htmlParser ?? throw new ArgumentNullException(nameof(htmlParser));
            QuestPDF.Settings.License = LicenseType.Community;
        }

        /// <summary>
        /// Stamps an image onto an existing PDF.
        /// </summary>
        /// <param name="pdfPath">Path of the PDF file.</param>
        /// <param name="imgPath">Path of the image file.</param>
        /// <returns>Byte array of the modified PDF.</returns>
        public async Task<byte[]> StampImageOnPDFAsync(string pdfPath, string imgPath)
        {
            return await Task.Run(() => ImageOverlay(pdfPath, imgPath));
        }

        /// <summary>
        /// Overlays image of PDF page.
        /// </summary>
        /// <param name="pdfPath"></param>
        /// <param name="imageLocation"></param>
        /// <returns>Return bytes of final pdf</returns>
        /// <exception cref="InvalidOperationException"></exception>
        private static byte[] ImageOverlay(string pdfPath, string imageLocation)
        {
            using var outputStream = new MemoryStream();
            using var pdfDocument = PdfReader.Open(pdfPath, PdfDocumentOpenMode.Import);

            if (pdfDocument.Pages.Count == 0)
            {
                throw new InvalidOperationException("The PDF file has no pages.");
            }

            PdfPage firstPage = pdfDocument.Pages[0];
            using var outputPdf = new PdfDocument();
            PdfPage outputPage = outputPdf.AddPage();
            outputPage.Width = firstPage.Width;
            outputPage.Height = firstPage.Height;

            using var gfx = XGraphics.FromPdfPage(outputPage);
            using var overlayImage = XImage.FromFile(imageLocation);

            // Convert millimeter offset to points (1 mm ≈ 2.8346 points)
            double xOffset = 12 * 2.8346;
            double yOffset = 7 * 2.8346;

            // Define scaling factor (match logic from IronPDF method)
            double scaleFactor = overlayImage.PixelHeight / 67.0;
            double scaledWidth = (overlayImage.PixelWidth / scaleFactor) * 0.75;
            double scaledHeight = (overlayImage.PixelHeight / scaleFactor) * 0.75;

            gfx.DrawImage(XImage.FromFile(pdfPath), 0, 0);
            gfx.DrawImage(overlayImage, xOffset, yOffset, scaledWidth, scaledHeight);

            outputPdf.Save(outputStream, false);
            return outputStream.ToArray();
        }

        /// <inheritdoc/>
        public async Task<string> StampHtmlOnCertificateTemplateAsync(
            byte[] pdfTemplate, string htmlStamp, string blobName, string fontFamily)
        {
            var elements = _htmlParser.ParseHtml(htmlStamp);
            using var htmlStream = await GenerateFromHTMLAsync(elements, fontFamily);
            using var finalCertStream = OverlayPDF(pdfTemplate, htmlStream);
            finalCertStream.Position = 0;

            return await _blobStore.UploadBlobAsync(
                blobName, MediaTypeNames.Application.Pdf, finalCertStream, ContainerName,
                false, string.Empty, Constants.PdfExtension, true);
        }

        /// <summary>
        /// Generates a PDF from parsed HTML content.
        /// </summary>
        /// <param name="parsedElements">List of parsed html elements</param>
        /// <param name="fontFamily">Font Family</param>
        /// <returns>HTML stamped pdf's memory stream</returns>
        private static async Task<MemoryStream> GenerateFromHTMLAsync(List<ParsedElement> parsedElements, string fontFamily = "Segoe UI")
        {
            if (parsedElements.Count == 0) return null;

            var stream = new MemoryStream();
            await Task.Run(() =>
            {
                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.Tabloid);
                        page.PageColor(Colors.Transparent);
                        page.MarginTop(100 + parsedElements[0].MarginTop);
                        var bgColor = parsedElements[0].BackgroundColor;

                        page.Content().AlignMiddle().AlignCenter().Column(column =>
                        {
                            foreach (var element in parsedElements)
                            {
                                var text = column.Item().Width(720)
                                    .Background(QuestPDF.Infrastructure.Color.FromARGB(bgColor.A, bgColor.R, bgColor.G, bgColor.B))
                                    .Text(element.Text)
                                    .FontSize(element.FontSize)
                                    .LineHeight(element.LineHeight)
                                    .FontColor(QuestPDF.Infrastructure.Color.FromARGB(element.TextColor.A, element.TextColor.R, element.TextColor.G, element.TextColor.B));

                                if (element.IsBold) text.ExtraBold();
                                if (element.BackgroundColor != System.Drawing.Color.Transparent)
                                    text.BackgroundColor(QuestPDF.Infrastructure.Color.FromARGB(bgColor.A, bgColor.R, bgColor.G, bgColor.B));

                                text.AlignCenter();
                            }
                        });
                    });
                }).GeneratePdf(stream);
            });

            stream.Position = 0;
            return stream;
        }

        /// <summary>
        /// Overlays one PDF onto another.
        /// </summary>
        /// <param name="pdfTemplate">The byte array representing the base PDF template.</param>
        /// <param name="htmlStream">The MemoryStream containing the overlay PDF.</param>
        /// <returns>A MemoryStream containing the resulting overlaid PDF.</returns>
        private static MemoryStream OverlayPDF(byte[] pdfTemplate, MemoryStream htmlStream)
        {
            using var templateStream = new MemoryStream(pdfTemplate);
            using var pdf1 = PdfReader.Open(templateStream, PdfDocumentOpenMode.Import);
            using var pdf2 = PdfReader.Open(htmlStream, PdfDocumentOpenMode.Import);
            using var outputPdf = new PdfDocument();

            PdfPage page1 = pdf1.Pages[0];
            PdfPage page2 = pdf2.Pages[0];

            PdfPage outputPage = outputPdf.AddPage();
            outputPage.Width = page1.Width;
            outputPage.Height = page1.Height;

            templateStream.Position = 0;
            htmlStream.Position = 0;

            using var gfx = XGraphics.FromPdfPage(outputPage);
            gfx.DrawImage(XImage.FromStream(templateStream), 0, 0);

            double overlayWidth = page2.Width.Point;
            double overlayHeight = page2.Height.Point;
            double centerX = (page1.Width.Point - overlayWidth) / 2;
            double centerY = (page1.Height.Point - overlayHeight) / 2;

            gfx.DrawImage(XImage.FromStream(htmlStream), centerX, centerY);

            var outputStream = new MemoryStream();
            outputPdf.Save(outputStream, false);
            outputStream.Position = 0;
            return outputStream;
        }

        /// <summary>
        /// Creates a PDF from HTML asynchronously.
        /// </summary>
        /// <param name="htmlStamp">The HTML content to be converted into a PDF.</param>
        /// <returns>A Task containing a MemoryStream of the generated PDF.</returns>
        public async Task<MemoryStream> CreatePDFFromHtmlAsync(string htmlStamp)
        {
            var elements = _htmlParser.ParseHtml(htmlStamp);
            return await GenerateFromHTMLAsync(elements);
        }

        /// <inheritdoc/>
        public void InitializeDependencies()
        {
            //Not Implemented
            return;
        }
    }
}

using Azure.Identity;
using Azure.Storage;
using Azure.Storage.Blobs;
using Azure.Storage.Files.Shares;
using Azure.Storage.Sas;
using Microsoft.Azure.Amqp.Framing;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace AMSMigrate
{
    public static class AzCopyHelper
    {
        public class AzCopyParams
        {
            public string sourceAccountName { get; set; }
            public string destinationAccountName { get; set; }
            public string sourceContainerName { get; set; }
            public string destinationContainerName { get; set; }
            public string fromTo { get; set; }
            public string sourceSASToken { get; set; }
            public string destinationSASToken { get; set; }
            public string baseWorkingDir { get; set; }
        }
        public static async Task ExecuteAzCopyAsync(
            AzCopyParams azCopyParams,
            string sourcePath,
            string destinationPath,
            CancellationToken cancellationToken)
        {
            var sourceType = azCopyParams.fromTo == "BlobFile" ? "blob" : "file";
            var destinationType = azCopyParams.fromTo == "FileBlob" ? "blob" : "file";
            string sourceUrl = $"https://{azCopyParams.sourceAccountName}.{sourceType}.core.windows.net/{azCopyParams.sourceContainerName}/{sourcePath}?{azCopyParams.sourceSASToken}";
            string destinationUrl = $"https://{azCopyParams.destinationAccountName}.{destinationType}.core.windows.net/{azCopyParams.destinationContainerName}/{destinationPath}?{azCopyParams.destinationSASToken}";

            string command = $"copy \"{sourceUrl.Replace("\\", "/")}\" \"{destinationUrl.Replace("\\", "/")}\" --overwrite=true --from-to={azCopyParams.fromTo} --recursive=true --preserve-smb-info=true --log-level=INFO --trailing-dot=Enable";


            // Remove SAS for log
            Console.WriteLine($"AzCopy command: {command.Replace(azCopyParams.sourceSASToken, "****").Replace(azCopyParams.destinationSASToken, "****")}");

            using (var process = new Process())
            {
                process.StartInfo.FileName = "azcopy";

                process.StartInfo.Arguments = command;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.CreateNoWindow = true;

                process.Start();

                using (cancellationToken.Register(() => process.Kill()))
                {
                    string output = await process.StandardOutput.ReadToEndAsync();
                    string error = await process.StandardError.ReadToEndAsync();

                    cancellationToken.ThrowIfCancellationRequested();

                    await process.WaitForExitAsync(cancellationToken);

                    if (process.ExitCode != 0)
                    {
                        Console.WriteLine(output);
                        Console.WriteLine(command);
                        throw new Exception($"AzCopy exited with code {process.ExitCode}. Error: {error}");
                    }
                    else
                    {
                        Console.WriteLine("AzCopy executed successfully.");
                        Console.WriteLine(output);
                    }
                }
            }
        }

        public static async Task DeleteAzCopyAsync(
            AzCopyParams azCopyParams,
            string sourcePath,
            CancellationToken cancellationToken)
        {
            var sourceType = azCopyParams.fromTo.StartsWith("Blob") ? "blob" : "file";
            string sourceUrl = $"https://{azCopyParams.sourceAccountName}.{sourceType}.core.windows.net/{azCopyParams.sourceContainerName}/{sourcePath}?{azCopyParams.sourceSASToken}";

            string command = $"rm \"{sourceUrl}\" --recursive=true --log-level=INFO --trailing-dot=Enable";

            // Remove SAS for log
            Console.WriteLine($"AzCopy command: {command.Replace(azCopyParams.sourceSASToken, "****")}");

            using (var process = new Process())
            {
                process.StartInfo.FileName = "azcopy";

                process.StartInfo.Arguments = command;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.CreateNoWindow = true;

                process.Start();

                using (cancellationToken.Register(() => process.Kill()))
                {
                    string output = await process.StandardOutput.ReadToEndAsync();
                    string error = await process.StandardError.ReadToEndAsync();

                    cancellationToken.ThrowIfCancellationRequested();

                    await process.WaitForExitAsync(cancellationToken);

                    if (process.ExitCode != 0)
                    {
                        Console.WriteLine(output);
                        throw new Exception($"AzCopy exited with code {process.ExitCode}. Error: {error}");
                    }
                    else
                    {
                        Console.WriteLine("AzCopy executed successfully.");
                        Console.WriteLine(output);
                    }
                }
            }
        }

        public static Task<string> GenerateBlobSasTokenAsync(BlobServiceClient blobServiceClient, string containerName, bool requireWrite = false)
        {
            var blobContainerClient = blobServiceClient.GetBlobContainerClient(containerName);
            if (blobContainerClient.CanGenerateSasUri)
            {
                BlobSasBuilder sasBuilder = new()
                {
                    BlobContainerName = containerName,
                    Resource = "c",
                    BlobName = string.Empty,
                    StartsOn = DateTimeOffset.UtcNow,
                    ExpiresOn = DateTimeOffset.UtcNow.AddHours(6),
                    Protocol = SasProtocol.Https
                };

                var permissions = BlobSasPermissions.Read | BlobSasPermissions.List;
                if (requireWrite)
                {
                    permissions |= BlobSasPermissions.Write;
                }

                sasBuilder.SetPermissions(permissions);
                var sasUri = blobContainerClient.GenerateSasUri(sasBuilder);

                return Task.FromResult(sasUri.Query[1..]);
            }

            return Task.FromResult(string.Empty);
        }

        public static string GenerateFileShareSasToken(string accountName, string accountKey, string shareName)
        {
            StorageSharedKeyCredential sharedKeyCredential = new StorageSharedKeyCredential(accountName, accountKey);

            ShareSasBuilder sasBuilder = new ShareSasBuilder
            {
                ShareName = shareName,
                StartsOn = DateTimeOffset.UtcNow,
                ExpiresOn = DateTimeOffset.UtcNow.AddDays(1),
                Protocol = SasProtocol.Https,
                Resource = "s",
                FilePath = string.Empty
            };

            sasBuilder.SetPermissions(ShareSasPermissions.All);

            string sasToken = sasBuilder.ToSasQueryParameters(sharedKeyCredential).ToString();

            return sasToken;
        }
    }
}

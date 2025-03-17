using AMSMigrate.Ams;
using AMSMigrate.Contracts;
using AMSMigrate.Decryption;
using AMSMigrate.Pipes;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Blobs.Specialized;
using Microsoft.Azure.Cosmos.Linq;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using shared.Models;
using System.Text.RegularExpressions;
using static AMSMigrate.AzCopyHelper;

namespace AMSMigrate.Transform
{
    internal class PackageTransform : StorageTransform
    {
        private readonly PackagerFactory _packagerFactory;
        private readonly ISecretUploader? _secretUploader = default;
        private readonly BlobServiceClient _blobServiceClient;

        public PackageTransform(
            GlobalOptions globalOptions,
            MigratorOptions options,
            ILogger<PackageTransform> logger,
            TemplateMapper templateMapper,
            ICloudProvider cloudProvider,
            PackagerFactory factory)
            : base(globalOptions, options, templateMapper, cloudProvider.GetStorageProvider(options), logger)
        {
            if (options.EncryptContent)
            {
                var vaultOptions = new KeyVaultOptions(options.KeyVaultUri!);
                _secretUploader = cloudProvider.GetSecretProvider(vaultOptions);
            }
            _packagerFactory = factory;
            _blobServiceClient = cloudProvider.GetBlobServiceClient();
        }

        // If manifest is present then we can package it.
        protected override bool IsSupported(AssetDetails details)
        {
            if (details.Manifest == null)
            {
                return false;
            }
            return details.Manifest.Format.StartsWith("mp4")
                || details.Manifest.Format.Equals("fmp4")
                || (details.Manifest.Format == "vod-fmp4")
                || (details.Manifest.Format == "vod-cmaf");
        }

        static string EscapeName(string name)
        {
            char[] specialCharacters = { ':', '/', '\\', '>', '<', '|', '&' };
            foreach (var c in specialCharacters)
            {
                name = name.Replace(c, '_');
            }
            return name;
        }


        protected override async Task<string> TransformAsync(
            AssetDetails details,
            (string Container, string Prefix) outputPath,
            List<shared.Models.AssetFile> assetFiles,
            CancellationToken cancellationToken = default)
        {
            var (assetName, container, manifest, clientManifest, outputManifest, decryptor) = details;
            if (manifest == null) throw new ArgumentNullException(nameof(manifest));

            // create a linked source which when disposed cancels all tasks.
            using var source = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cancellationToken = source.Token;

            if (_options.EncryptContent)
            {
                details.GetEncryptionDetails(_options, _templateMapper);
            }


            // temporary space for either pipes or files.
            var folderName = EscapeName(assetName);

            var workingDirectory = Path.Combine(_options.WorkingDirectory, folderName);
            Directory.CreateDirectory(workingDirectory);

            Directory.CreateDirectory(workingDirectory);
            var outputDirectory = Path.Combine(workingDirectory, "output");
            Directory.CreateDirectory(outputDirectory);

            // TODO: Don't assume implementation.
            var packager = _packagerFactory.GetPackager(details, cancellationToken);
            try
            {
                var allTasks = new List<Task>();
                var inputFiles = packager.Inputs;
                var inputPaths = inputFiles.Select(f => Path.Combine(workingDirectory, f))
                    .ToArray();

                // Anything not package and can be uploaded is uploaded directly.
                var blobs = await container.GetListOfBlobsRemainingAsync(manifest, cancellationToken);

                try
                {
                    var metadataBlob = blobs.Where(blob => blob.Name.EndsWith("manifest.json")).FirstOrDefault() ??
                        blobs.Where(blob => blob.Name.EndsWith("metadata.json")).FirstOrDefault();

                    if (metadataBlob != null)
                    {
                        var blockBlobClient = container.GetBlockBlobClient(metadataBlob.Name);
                        var downloadResponse = await blockBlobClient.DownloadContentAsync(cancellationToken);
                        var download = downloadResponse.Value;

                        var jsonString = download.Content.ToString();

                        assetFiles.AddRange(JsonConvert.DeserializeObject<JsonMetadata>(jsonString).AssetFiles);
                    }
                } 
                catch (Exception ex)
                {
                    _logger.LogWarning("Failed to get asset {name} metadata Error:{ex}", assetName, ex);
                }
                
                allTasks.Add(Task.WhenAll(blobs.Select(async blob =>
                {
                    using var aesTransform = AssetDecryptor.GetAesCtrTransform(details.DecryptInfo, blob.Name, false);
                    await UploadBlobAsync(blob, aesTransform, outputPath, cancellationToken);
                })));

                if (packager.UsePipeForInput)
                {
                    var inputPipes = packager.GetInputPipes(workingDirectory);
                    inputPaths = inputPipes.Select(p => p.PipePath).ToArray();
                    _logger.LogTrace("Created pipes to download blobs {pipes}", string.Join(",", inputPaths));
                    var download = Task.WhenAll(inputPipes.Select(async p =>
                    {
                        using (p)
                            await p.RunAsync(cancellationToken);
                    }));
                    allTasks.Add(download);
                }
                else
                {
                    var storageOptions = (StorageOptions)_options;

                    if (!string.IsNullOrEmpty(storageOptions.fileShareAccountName) && !string.IsNullOrEmpty(storageOptions.fileShareContainerName) && !string.IsNullOrEmpty(storageOptions.fileShareKey))
                    { 
                        var blobSasToken = await AzCopyHelper.GenerateBlobSasTokenAsync(_blobServiceClient, storageOptions.Prefix);

                        if (string.IsNullOrWhiteSpace(blobSasToken))
                        {
                            _logger.LogInformation("Unable to generate SAS token for target storage account");
                        }

                        var fileShareSasToken = AzCopyHelper.GenerateFileShareSasToken(storageOptions.fileShareAccountName, storageOptions.fileShareKey, storageOptions.fileShareContainerName);
                        var azCopyParams = new AzCopyHelper.AzCopyParams()
                        {
                            sourceAccountName = storageOptions.AccountName,
                            destinationAccountName = storageOptions.fileShareAccountName,
                            sourceContainerName = storageOptions.Prefix,
                            destinationContainerName = storageOptions.fileShareContainerName,
                            fromTo = "BlobFile",
                            sourceSASToken = blobSasToken,
                            destinationSASToken = fileShareSasToken,
                            baseWorkingDir = storageOptions.baseWorkingDir
                        };

                        await packager.DownloadInputsAsync(workingDirectory, cancellationToken, azCopyParams);
                    }
                    else
                    {
                        await packager.DownloadInputsAsync(workingDirectory, cancellationToken);
                    }
                }

                //wait to download files
                Thread.Sleep(5 * 1000);

                // Adjust the package files after the input files are all downloaded.
                packager.AdjustPackageFiles(workingDirectory);

                var outputFiles = packager.Outputs;
                var (outputContainerName, prefix) = outputPath;
                var uploadHelper = new UploadHelper(outputContainerName, prefix, _fileUploader);
                var uploadPaths = new List<string>();
                var outputPaths = outputFiles.Select(f => Path.Combine(outputDirectory, f)).ToArray();
                if (packager.UsePipeForOutput)
                {
                    var outputPipes = outputPaths.Select(file => CreateUpload(file, uploadHelper))
                        .ToList();
                    outputPaths = outputPipes.Select(p => p.PipePath).ToArray();
                    _logger.LogTrace("Created pipes to upload to blobs {pipes}", string.Join(",", outputPaths));
                    var uploads = outputPipes.Select(async p =>
                    {
                        using (p)
                        {
                            await p.RunAsync(cancellationToken);
                        }
                    });
                    allTasks.AddRange(uploads);
                }
                else
                {
                    uploadPaths.AddRange(outputPaths);
                }

                var manifests = packager.Manifests;
                var manifestPaths = manifests.Select(f => string.IsNullOrEmpty(f) ? "" : Path.Combine(outputDirectory, f)).ToArray();
                if (packager.UsePipeForManifests)
                {
                    var manifestPipes = manifestPaths.Select(file => CreateUpload(file, uploadHelper)).ToList();
                    manifestPaths = manifestPipes.Select(p => p.PipePath).ToArray();
                    allTasks.AddRange(manifestPipes.Select(async p =>
                    {
                        using (p)
                            await p.RunAsync(cancellationToken);
                    }));
                }
                else
                {
                    var manifestsForUpload = manifestPaths.Where(f => f != "");

                    uploadPaths.AddRange(manifestsForUpload);
                }

                var renamedInput = SanitizeFileNames(inputPaths, "i");
                var renamedOutput = SanitizeFileNames(outputPaths, "o");
                var renamedManifest = SanitizeFileNames(manifestPaths.SkipLast(2).ToArray(), "m");

                renamedManifest[0].Add(manifestPaths[manifestPaths.Length - 2]);
                renamedManifest[1].Add(manifestPaths[manifestPaths.Length - 2]);
                renamedManifest[0].Add(manifestPaths[manifestPaths.Length - 1]);
                renamedManifest[1].Add(manifestPaths[manifestPaths.Length - 1]);

                var zippedInput = renamedInput[0].Zip(renamedInput[1], (i1, i2) => new string[] { i1, i2 });

                foreach (string[] zip in zippedInput)
                {
                    System.IO.File.Move(zip[0], zip[1], true);
                }

                _logger.LogTrace("Starting static packaging for asset {name}...", assetName);
                var task = packager.RunAsync(outputDirectory, renamedInput[1].ToArray(), renamedOutput[1].ToArray(), renamedManifest[1].ToArray(), cancellationToken);
                allTasks.Add(task);

                while (allTasks.Count > 0)
                {
                    var currentTask = await Task.WhenAny(allTasks);
                    // throw if any tasks fails.
                    await currentTask;
                    allTasks.Remove(currentTask);
                }

                _logger.LogTrace("Packager task finished successfully!");
                // Upload any files pending to be uploaded.

                //wait to upload files
                Thread.Sleep(5 * 1000);

                if (_options.outputType == OutputType.Segments)
                {
                    var storageOptions = (StorageOptions)_options;

                    if (!string.IsNullOrEmpty(storageOptions.fileShareAccountName) && !string.IsNullOrEmpty(storageOptions.fileShareContainerName) && !string.IsNullOrEmpty(storageOptions.fileShareKey))
                    {
                        var blobSasToken = await AzCopyHelper.GenerateBlobSasTokenAsync(_blobServiceClient, storageOptions.TargetContainerName, true);

                        if (string.IsNullOrWhiteSpace(blobSasToken))
                        {
                            _logger.LogInformation("Unable to generate SAS token for target storage account");
                        }

                        var fileShareSasToken = AzCopyHelper.GenerateFileShareSasToken(storageOptions.fileShareAccountName, storageOptions.fileShareKey, storageOptions.fileShareContainerName);
                        var azCopyParams = new AzCopyHelper.AzCopyParams()
                        {
                            sourceAccountName = storageOptions.fileShareAccountName,
                            destinationAccountName = storageOptions.StoragePath,
                            sourceContainerName = storageOptions.fileShareContainerName,
                            destinationContainerName = storageOptions.TargetContainerName,
                            fromTo = "FileBlob",
                            sourceSASToken = fileShareSasToken,
                            destinationSASToken = blobSasToken,
                            baseWorkingDir = storageOptions.baseWorkingDir
                        };

                        var sourceDirectoryPath = Path.GetRelativePath(storageOptions.baseWorkingDir, outputDirectory);
                        var sourceFilesPath = Path.Combine(sourceDirectoryPath, "*");

                    
                        await AzCopyHelper.ExecuteAzCopyAsync(azCopyParams, sourceFilesPath, string.Empty, cancellationToken);

                        await AzCopyHelper.DeleteAzCopyAsync(azCopyParams, sourceDirectoryPath, cancellationToken);
                    }
                    else
                    {
                        var filesToUpload = System.IO.Directory.GetFiles(outputDirectory);
                        var batchSize = 20;

                        for (int i = 0; i < filesToUpload.Length; i += batchSize)
                        {
                            var currentBatchSize = Math.Min(filesToUpload.Length - i, batchSize);
                            var buffer = new string[currentBatchSize];
                            Array.Copy(filesToUpload, i, buffer, 0, currentBatchSize);

                            var uploadTasks = buffer.Select(file => UploadFile(file, uploadHelper, cancellationToken));
                            await Task.WhenAll(uploadTasks);
                        }
                    }
                }
                else
                {
                    await Task.WhenAll(
                    renamedOutput[1].Select(file => UploadFile(file, uploadHelper, cancellationToken)));
                }

                if (_options.EncryptContent)
                {
                    _logger.LogDebug("Saving key with id id: {keyId} for asset: {name} to key vault {vault}", details.KeyId, details.AssetName, _options.KeyVaultUri); ;
                    await _secretUploader!.UploadAsync(details.KeyId, details.EncryptionKey, cancellationToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to migrate asset {name} Error:{ex}", assetName, ex);
                throw;
            }
            finally
            {
                if (!_options.KeepWorkingFolder)
                {
                    Directory.Delete(workingDirectory, true);
                }
            }

            // Mark the output container appropriately so that it won't be used as an input asset in new run.
            await UpdateOutputStatus(outputPath.Container, cancellationToken);

            return outputPath.Prefix;
        }

        private List<string>[] SanitizeFileNames(string[] files, string prefix = "z")
        {
            var result = new List<string>[2];
            result[0] = new List<string>(); // old names
            result[1] = new List<string>(); // new names

            foreach (string file in files)
            {
                var fileDir = System.IO.Path.GetDirectoryName(file) ?? "./";
                var fileName = System.IO.Path.GetFileNameWithoutExtension(file);
                var fileExtension = System.IO.Path.GetExtension(file);

                _logger.LogDebug(string.Join("\n", System.IO.Directory.GetFiles(fileDir)));

                var replacedFileName = Regex.Replace(fileName, "[^-_ a-zA-Z0-9]", "");

                var replacedFile = System.IO.Path.Combine(fileDir, $"{prefix}-{replacedFileName}{fileExtension}");
                result[0].Add(file);
                result[1].Add(replacedFile);
            }

            return result;
        }

        private UploadPipe CreateUpload(string filePath, UploadHelper helper)
        {
            var file = Path.GetFileName(filePath);
            var progress = new Progress<long>(bytes => _logger.LogTrace("Uploaded {bytes} bytes to {name}", bytes, file));
            return new UploadPipe(filePath, helper, _logger, GetHeaders(file), progress);
        }

        private async Task UploadFile(string filePath, UploadHelper uploadHelper, CancellationToken cancellationToken)
        {
            var file = Path.GetFileName(filePath);
            // Report update for every 1MB.
            long update = 0;
            var progress = new Progress<long>(p =>
            {
                if (p >= update)
                {
                    lock (this)
                    {
                        if (p >= update)
                        {
                            _logger.LogTrace("Uploaded {byte} bytes to {file}", p, file);
                            update += 1024 * 1024;
                        }
                    }
                }
            });

            using var content = File.OpenRead(filePath);
            await uploadHelper.UploadAsync(Path.GetFileName(file), content, GetHeaders(file), progress, cancellationToken);
            content.Close();

            // Delete file after upload
            File.Delete(filePath);

        }
    }
}

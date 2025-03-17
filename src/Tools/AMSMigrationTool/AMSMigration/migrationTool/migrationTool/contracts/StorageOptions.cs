using AMSMigrate.Contracts;
using AMSMigrate;
using shared.Models;

namespace AMSMigrate.Contracts
{
    public record StorageOptions(
        string AccountName,
        string StoragePath,
        Packager Packager,
        string PathTemplate,
        string OutputManifest,
        string? Prefix,
        string? TargetContainerName,
        string WorkingDirectory,
        bool CopyNonStreamable,
        bool OverWrite,
        bool SkipMigrated,
        bool BreakOutputLease,
        bool KeepWorkingFolder,
        int SegmentDuration,
        int BatchSize,
        bool _encryptContent,
        Uri? _keyVaultUri,
        OutputType outputType,
        string fileShareKey,
        string fileShareAccountName,
        string fileShareContainerName,
        string baseWorkingDir
        )
        : MigratorOptions(
            AccountName,
            StoragePath,
            Packager,
            PathTemplate,
            OutputManifest,
            WorkingDirectory,
            CopyNonStreamable,
            OverWrite,
            SkipMigrated,
            BreakOutputLease,
            KeepWorkingFolder,
            SegmentDuration,
            BatchSize,
            TargetContainerName,
    outputType);
}
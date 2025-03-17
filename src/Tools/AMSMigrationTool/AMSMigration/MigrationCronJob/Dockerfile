FROM mcr.microsoft.com/dotnet/runtime:6.0-jammy AS base
WORKDIR /app

COPY /migrationcronjobapp .

ENTRYPOINT ["dotnet", "MigrationCronJob.dll"]

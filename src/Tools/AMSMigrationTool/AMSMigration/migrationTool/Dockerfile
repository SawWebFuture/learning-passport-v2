#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/runtime:6.0-jammy AS base
WORKDIR /app

RUN apt-get update && apt-get install -y libsecret-1-dev

# Install dependencies for AzCopy  
RUN apt-get update && apt-get install -y --no-install-recommends \  
    ca-certificates \  
    curl \  
    unzip \  
    && rm -rf /var/lib/apt/lists/*  
  
# Download and install AzCopy  
RUN curl -L https://aka.ms/downloadazcopy-v10-linux -o /tmp/azcopy.tgz && \
    export BIN_LOCATION=$(tar -tzf /tmp/azcopy.tgz | grep -m 1 "azcopy") && \
    tar -xzf /tmp/azcopy.tgz $BIN_LOCATION --strip-components=1 -C /usr/bin && \
    rm /tmp/azcopy.tgz && \
    mv azcopy /usr/bin

COPY /migrationtoolapp .

RUN chmod +x /app/packager-linux-x64

# ENV AZCOPY_LOG_LOCATION "/mnt/share"

ENTRYPOINT ["dotnet", "MigrateAsset.dll"]

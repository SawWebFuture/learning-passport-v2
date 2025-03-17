#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app

# Install dependencies: wget and tar
USER root
RUN apt-get update && \
    apt-get install -y wget tar xz-utils

# Install AzCopy
RUN wget https://aka.ms/downloadazcopy-v10-linux -O azcopy.tar.gz && \
    tar -xzvf azcopy.tar.gz && \
    mv azcopy_linux_amd64_*/azcopy /usr/local/bin/ && \
    rm -rf azcopy.tar.gz azcopy_linux_amd64_*

# Install FFMpeg
# RUN wget https://johnvansickle.com/ffmpeg/releases/ffmpeg-release-amd64-static.tar.xz && \

ARG ffmpegBinaryUrl

RUN wget $ffmpegBinaryUrl && \
    tar -xJf ffmpeg-release-amd64-static.tar.xz && \
    mv ffmpeg-*/ffmpeg /usr/local/bin/ && \
    mv ffmpeg-*/ffprobe /usr/local/bin/ && \
    rm -rf ffmpeg-release-amd64-static.tar.xz ffmpeg-*

# Add AzCopy and FFmpeg to PATH
ENV PATH="/usr/local/bin/azcopy:/usr/local/bin/ffmpeg:${PATH}"

COPY . .

ENTRYPOINT ["dotnet", "FFMpegEncoder.Job.dll"]
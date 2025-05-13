#!/bin/bash

# Usage: ./acr-build.sh <acrName> <imageName> <imageTag>

set -e

# Check for required parameters
if [ $# -ne 3 ]; then
  echo "Usage: $0 <acrName> <imageName> <imageTag>"
  exit 1
fi

ACR_NAME="$1"
IMAGE_NAME="$2"
IMAGE_TAG="$3"
WORK_DIR=$(mktemp -d)

echo "Working directory: $WORK_DIR"

# Download and extract context path
echo "Downloading build context from $CONTEXT_URL"
wget "$CONTEXT_URL" -O "$WORK_DIR/encoderjob.zip"
unzip -q "$WORK_DIR/encoderjob.zip" -d "$WORK_DIR/encoderjob"

# Perform the ACR build
echo "Building Docker image in ACR: $ACR_NAME"
az acr build \
  --registry "$ACR_NAME" \
  --image "$ACR_NAME.azurecr.io/$IMAGE_NAME:$IMAGE_TAG" \
  --secret-build-arg ffmpegBinaryUrl="'$BINARY_URL'" \
  --file "$WORK_DIR/encoderjob/Dockerfile" \
  "$WORK_DIR/encoderjob"

# Clean up
rm -rf "$WORK_DIR"

echo "Build complete."
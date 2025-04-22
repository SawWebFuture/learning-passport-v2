#!/bin/bash
# Script to install dependencies and compile FFmpeg statically

set -e  # Stop script on error

# Variables
INSTALL_DIR="/usr/local"
SRC_DIR="$HOME/ffmpeg_sources"
BUILD_DIR="$HOME/ffmpeg_build"
FFMPEG_VERSION="7.0"  # Use the latest version from Git

# Create a working directory
mkdir -p "$SRC_DIR"
cd "$SRC_DIR"

# Update system and install basic tools
echo "Updating system and installing basic tools..."
sudo apt update
sudo apt install -y build-essential git cmake yasm nasm pkg-config unzip wget autoconf libtool

# Function to clone or update a git repository
clone_or_update() {
    local repo_url="$1"
    local dir_name="$2"
    
    if [ -d "$dir_name" ]; then
        echo "Directory $dir_name already exists, updating..."
        cd "$dir_name"
        git pull
        cd ..
    else
        echo "Cloning $repo_url to $dir_name..."
        git clone "$repo_url" "$dir_name"
    fi
}

# Function to compile and install a static dependency
compile_static() {
    local name="$1"
    local url="$2"
    local configure_cmd="$3"
    local autoreconf_cmd="$4"
    echo "Compiling $name..."
    
    clone_or_update "$url" "$name"
    cd "$name"
    if [ -n "$autoreconf_cmd" ]; then
        $autoreconf_cmd
    fi
    $configure_cmd
    make -j$(nproc)
    sudo make install
    cd ..
}

# Install zlib, bzip2, lzma statically (often already present as .a)
echo "Installing compression libraries..."
sudo apt install -y zlib1g-dev libbz2-dev liblzma-dev

# Compile x264
compile_static "x264" "https://code.videolan.org/videolan/x264.git" \
    "./configure --enable-static --disable-shared --disable-opencl --prefix=$INSTALL_DIR" ""

# Compile AAC
compile_static "aac" "https://github.com/mstorsjo/fdk-aac" \
    "./configure --disable-shared --prefix=$INSTALL_DIR" "autoreconf -fiv"

# Update paths for pkg-config and ld
echo "Updating paths..."
sudo ldconfig
export PKG_CONFIG_PATH="$INSTALL_DIR/lib/pkgconfig:$INSTALL_DIR/lib64/pkgconfig:$PKG_CONFIG_PATH"

echo "Compiling FFmpeg..."
if [ "$FFMPEG_VERSION" = "git" ]; then
    clone_or_update "https://git.ffmpeg.org/ffmpeg.git" "ffmpeg"
else
    if [ ! -d "ffmpeg" ]; then
        wget -nc "https://ffmpeg.org/releases/ffmpeg-$FFMPEG_VERSION.tar.bz2"
        tar -xjf "ffmpeg-$FFMPEG_VERSION.tar.bz2"
        mv "ffmpeg-$FFMPEG_VERSION" ffmpeg
    fi
fi

# Build FFmpeg
cd ffmpeg

echo "Building FFMPEG"
./configure \
  --prefix="$BUILD_DIR" \
  --pkg-config-flags=--static \
  --disable-ffplay \
  --enable-libfdk-aac \
  --enable-libx264 \
  --enable-runtime-cpudetect \
  --enable-gpl \
  --enable-version3 \
  --enable-static \
  --disable-shared \
  --enable-nonfree \
  --extra-cflags="-I$INSTALL_DIR/include" \
  --extra-ldflags="-L$INSTALL_DIR/lib -static -static-libgcc -static-libstdc++" \
  --disable-xlib \
  --disable-libxcb

make -j$(nproc)
sudo make install

# Check if the binary is static
echo "Verifying binary..."
ldd ./ffmpeg || echo "The binary is static if 'not a dynamic executable' appears above."

# Reduce binary size
echo "Optimizing binary..."
strip ./ffmpeg
ls -lh ./ffmpeg

# Final test
echo "Testing FFmpeg..."
./ffmpeg -version

echo "Compilation complete! Binary is at $BUILD_DIR/"
cd $HOME
tar -czf ffmpeg_build.tar.xz ffmpeg_build
echo "Compressed build directory to ffmpeg_build.tar.xz"
echo "Done!"
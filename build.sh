#!/bin/bash
# Build script - builds the mod using Docker

set -e

echo "AnyLangMod - Docker Build"
echo "========================="
echo ""

# Check if lib directory exists
if [ ! -d "lib" ] || [ -z "$(ls -A lib)" ]; then
    echo "Error: lib/ directory is empty or missing."
    echo ""
    echo "Please run setup first:"
    echo "  ./setup.sh /path/to/Slime Rancher 2"
    echo ""
    exit 1
fi

# Check if Docker is available
if ! command -v docker &> /dev/null; then
    echo "Error: Docker is not installed."
    echo "Please install Docker from: https://docs.docker.com/get-docker/"
    exit 1
fi

echo "Building mod with Docker..."
echo ""

# Build Docker image
docker build -t anylangmod-builder .

# Create build directory
mkdir -p build

# Build the mod and extract DLL
docker run --rm -v "$(pwd)/build:/output" anylangmod-builder \
    sh -c "dotnet build -c Release -o /tmp/build && cp /tmp/build/AnyLangMod.dll /output/"

echo ""
if [ -f "build/AnyLangMod.dll" ]; then
    echo "✓ Build successful!"
    echo ""
    echo "Output: build/AnyLangMod.dll"
    echo ""
    echo "To install:"
    echo "  Copy build/AnyLangMod.dll to your game's Mods/ folder"
    echo ""
else
    echo "✗ Build failed - DLL not found"
    exit 1
fi

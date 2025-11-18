#!/bin/bash
# Setup script - copies required DLLs from your game installation to lib/

set -e

echo "AnyLangMod - Setup Script"
echo "========================="
echo ""

# Check if GAME_PATH is provided
if [ -z "$1" ]; then
    echo "Usage: ./setup.sh /path/to/Slime Rancher 2"
    echo ""
    echo "Example (Windows):"
    echo "  ./setup.sh \"/c/Program Files (x86)/Steam/steamapps/common/Slime Rancher 2\""
    echo ""
    echo "Example (Linux):"
    echo "  ./setup.sh \"$HOME/.local/share/Steam/steamapps/common/Slime Rancher 2\""
    echo ""
    echo "Example (macOS):"
    echo "  ./setup.sh \"$HOME/Library/Application Support/Steam/steamapps/common/Slime Rancher 2\""
    exit 1
fi

GAME_PATH="$1"

# Verify game path exists
if [ ! -d "$GAME_PATH" ]; then
    echo "Error: Game path does not exist: $GAME_PATH"
    exit 1
fi

# Verify MelonLoader exists
if [ ! -d "$GAME_PATH/MelonLoader" ]; then
    echo "Error: MelonLoader not found. Please install MelonLoader first."
    exit 1
fi

echo "Game found at: $GAME_PATH"
echo ""

# Create lib directory
mkdir -p lib

# Copy required DLLs
echo "Copying required DLLs..."

cp "$GAME_PATH/MelonLoader/net6/0Harmony.dll" lib/
cp "$GAME_PATH/MelonLoader/Il2CppAssemblies/Assembly-CSharp.dll" lib/
cp "$GAME_PATH/MelonLoader/net6/Il2CppInterop.Common.dll" lib/
cp "$GAME_PATH/MelonLoader/net6/Il2CppInterop.Generator.dll" lib/
cp "$GAME_PATH/MelonLoader/net6/Il2CppInterop.Runtime.dll" lib/
cp "$GAME_PATH/MelonLoader/Il2CppAssemblies/Il2Cppmscorlib.dll" lib/
cp "$GAME_PATH/MelonLoader/net6/MelonLoader.dll" lib/
cp "$GAME_PATH/MelonLoader/Il2CppAssemblies/Unity.Addressables.dll" lib/
cp "$GAME_PATH/MelonLoader/Il2CppAssemblies/Unity.Localization.dll" lib/
cp "$GAME_PATH/MelonLoader/Il2CppAssemblies/Unity.ResourceManager.dll" lib/
cp "$GAME_PATH/MelonLoader/Il2CppAssemblies/Unity.TextMeshPro.dll" lib/
cp "$GAME_PATH/MelonLoader/Il2CppAssemblies/UnityEngine.AssetBundleModule.dll" lib/
cp "$GAME_PATH/MelonLoader/Il2CppAssemblies/UnityEngine.CoreModule.dll" lib/
cp "$GAME_PATH/MelonLoader/Il2CppAssemblies/UnityEngine.TextRenderingModule.dll" lib/
cp "$GAME_PATH/MelonLoader/Il2CppAssemblies/UnityEngine.UI.dll" lib/

echo ""
echo "✓ Setup complete!"
echo ""
echo "DLLs copied to lib/ directory."
echo ""
echo "Next steps:"
echo "  1. Configure your language in LanguageConfig.cs"
echo "  2. Add translation files to LangFiles/{language_code}/"
echo "  3. Run: ./build.sh"
echo ""

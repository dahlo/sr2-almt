# AnyLangMod - Language Mod for Slime Rancher 2

A simple, configurable translation mod framework for Slime Rancher 2.

## Quick Start

### 1. Setup (One Time)

Copy required DLLs from your game installation:

```bash
./setup.sh "/path/to/Slime Rancher 2"
```

**Example paths:**
- Windows: `./setup.sh "/c/Program Files (x86)/Steam/steamapps/common/Slime Rancher 2"`
- Linux: `./setup.sh "$HOME/.local/share/Steam/steamapps/common/Slime Rancher 2"`
- macOS: `./setup.sh "$HOME/Library/Application Support/Steam/steamapps/common/Slime Rancher 2"`

This copies game DLLs to the `lib/` directory (needed for building).

### 2. Configure Your Language

Edit `LanguageConfig.cs`:

```csharp
public static readonly SystemLanguage TargetLanguage = SystemLanguage.Swedish;
public static readonly string LanguageCode = "sv";
public static readonly string LanguageDisplayName = "Swedish";
public static readonly string ModAuthor = "YourName";
```

**Common languages:**
- Swedish: `SystemLanguage.Swedish`, code `"sv"`
- German: `SystemLanguage.German`, code `"de"`
- French: `SystemLanguage.French`, code `"fr"`
- Spanish: `SystemLanguage.Spanish`, code `"es"`

See [Unity docs](https://docs.unity3d.com/ScriptReference/SystemLanguage.html) for all languages.

### 3. Add Translations

Create 13 JSON files in `LangFiles/{LanguageCode}/`:

- Actor.json
- BootUp.json
- Build.json
- CommStation.json
- Global.json
- Keys.json
- Options.json
- Pedia.json
- PediaPage.json
- Rancher.json
- ResearchDrone.json
- Tutorial.json
- UI.json

**JSON format:**
```json
{
  "b.save": "Spara",
  "b.load": "Ladda",
  "m.intro.name": "Beatrix LeBeau"
}
```

**To get translation keys:** Use the extraction utility (see below).

### 4. Build

```bash
./build.sh
```

Output: `build/AnyLangMod.dll`

### 5. Install

Copy the DLL to your game's Mods folder:

**Windows:**
```batch
copy build\AnyLangMod.dll "C:\Program Files (x86)\Steam\steamapps\common\Slime Rancher 2\Mods\"
```

**Linux:**
```bash
cp build/AnyLangMod.dll "$HOME/.local/share/Steam/steamapps/common/Slime Rancher 2/Mods/"
```

**macOS:**
```bash
cp build/AnyLangMod.dll "$HOME/Library/Application Support/Steam/steamapps/common/Slime Rancher 2/Mods/"
```

### 6. Test

1. Launch Slime Rancher 2
2. Go to Options → Language
3. Select your language
4. Verify translations appear!

## Extracting Translation Keys

To get all translation keys from the game:

1. Edit `RegenerateTranslationsUtils.cs`, line 10:
   ```csharp
   internal static bool ifRegenerate = true;
   ```

2. Build and install the mod

3. Run the game (load to main menu)

4. Find extracted files at:
   ```
   {Game}/MelonLoader/MoreLanguages/enNew/*.json
   ```

5. Copy them to your language folder:
   ```bash
   cp "{Game}/MelonLoader/MoreLanguages/enNew/"*.json LangFiles/sv/
   ```

6. Translate the English values to your language

7. Disable extraction (set `ifRegenerate = false`)

8. Rebuild and test

## Project Structure

```
AnyLangMod/
├── setup.sh                    # Setup: Copy game DLLs to lib/
├── build.sh                    # Build: Build mod with Docker
├── LanguageConfig.cs           # Configure your language here
├── EntryPoint.cs               # Mod entry point
├── LanguageController.cs       # Core logic
├── RegenerateTranslationsUtils.cs  # Translation extraction
├── Patches/                    # Harmony patches
├── LangFiles/                  # Your translation files
│   └── {language_code}/        # e.g., sv/ for Swedish
│       ├── Actor.json
│       ├── Global.json
│       └── ... (13 files total)
├── lib/                        # Game DLLs (created by setup.sh)
└── build/                      # Build output
    └── AnyLangMod.dll
```

## Requirements

- Docker
- Slime Rancher 2 with MelonLoader installed

## Troubleshooting

**"Missing å character (but ä and ö work)"**
→ Check your JSON files are UTF-8 encoded:
```bash
./check-encoding.sh
```
If not UTF-8, convert them:
```bash
iconv -f ISO-8859-1 -t UTF-8 input.json -o output.json
```

**"Intro is translated but game is in English"**
→ You must manually select Swedish in Options:
1. Launch game
2. Press ESC → Options → Language
3. Select "Swedish" from dropdown
4. The game will reload with Swedish text

**"Translations not appearing"**
→ Check MelonLoader logs for errors
→ Verify language code matches folder name
→ Ensure JSON files are valid

## License

MIT License - See LICENSE file

## Credits

Based on the MoreLanguages mod framework for Slime Rancher 2.

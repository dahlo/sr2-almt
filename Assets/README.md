# Assets Directory

## Font Asset Bundle (Optional)

For Swedish, the default game fonts should work fine for å, ä, ö.

If you need custom fonts (for languages with special characters), place the `morelanguages` asset bundle here.

### How to get it:

**Option 1: From NexusMods release**
1. Download the MoreLanguages mod DLL from [NexusMods](https://www.nexusmods.com/slimerancher2/mods/31)
2. Use a tool like [AssetRipper](https://github.com/AssetRipper/AssetRipper) or [UABE](https://github.com/SeriousCache/UABE) to extract the embedded `morelanguages` asset bundle from the DLL
3. Copy it here: `Assets/morelanguages`

**Option 2: Use without custom fonts**
Swedish works fine without custom fonts! The game's default fonts support å, ä, ö.

**Option 3: Create your own (Advanced)**
Requires Unity Editor:
1. Create Unity project matching game version
2. Import KatahdinRound and Lexend fonts
3. Build AssetBundle
4. Export to `Assets/morelanguages`

### Once you have it:

The .csproj is already configured to include it as an embedded resource if it exists.

Just rebuild:
```bash
./build.sh
```

The mod will automatically load custom fonts from the asset bundle.

### Do I need it for Swedish?

**No!** Swedish uses å, ä, ö which are supported by the game's default Latin fonts. The mod will work perfectly without it.

You only need custom fonts for:
- Languages with non-Latin scripts (Chinese, Japanese, Korean, Arabic, etc.)
- Special extended Latin characters not in the base game font
- Turkish (for the dotless İ/i character handling)

### Note about distribution:

If you do extract the `morelanguages` bundle from the original mod, check the licensing before redistributing it. The fonts may have licensing restrictions.

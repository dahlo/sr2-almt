using UnityEngine;

namespace AnyLangMod
{
    /// <summary>
    /// Configuration for the language mod.
    /// Modify these values to add your desired language.
    /// </summary>
    public static class LanguageConfig
    {
        /// <summary>
        /// The Unity SystemLanguage enum value for your target language.
        /// Common values: Swedish, English, German, French, Spanish, Italian, Japanese, Korean, etc.
        /// See: https://docs.unity3d.com/ScriptReference/SystemLanguage.html
        /// </summary>
        public static readonly SystemLanguage TargetLanguage = SystemLanguage.Swedish;
        
        /// <summary>
        /// The two-letter ISO 639-1 language code (lowercase).
        /// Examples: "sv" for Swedish, "de" for German, "fr" for French, "es" for Spanish
        /// This MUST match your LangFiles folder name.
        /// </summary>
        public const string LanguageCode = "sv";
        
        /// <summary>
        /// Display name for your language (used in logs and mod info).
        /// </summary>
        public const string LanguageDisplayName = "Swedish";
        
        /// <summary>
        /// Mod author name (will appear in the mod information).
        /// </summary>
        public const string ModAuthor = "YourName";
        
        /// <summary>
        /// Mod version.
        /// </summary>
        public const string ModVersion = "1.0.0";
        
        /// <summary>
        /// Optional: Download link for your mod (e.g., NexusMods page).
        /// </summary>
        public const string ModDownloadLink = "";
    }
}

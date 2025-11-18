using System.Text.Json;
using MelonLoader.TinyJSON;
using MelonLoader.Utils;
using MelonLoader;
using UnityEngine.Localization.Tables;

namespace AnyLangMod
{
  internal static class RegenerateTranslationsUtils
  {
    internal static bool ifRegenerate = true;
    private static System.Collections.Generic.List<string> catchedLists = new System.Collections.Generic.List<string>();
    private static System.Collections.Generic.Dictionary<string, System.Collections.Generic.Dictionary<string, string>> translations = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.Dictionary<string, string>>();

    internal static void AddItToList(StringTable table)
    {
      if (catchedLists.Contains(table.name))
        return;
      catchedLists.Add(table.name);
      foreach (Il2CppSystem.Collections.Generic.KeyValuePair<long, StringTableEntry> mTableEntry in table.m_TableEntries)
      {
        if (!string.IsNullOrEmpty(mTableEntry.Value.Key))
        {
          string key = table.SharedData.name.Replace(" Shared Data", string.Empty);
          if (!translations.ContainsKey(key))
            translations.Add(key, new System.Collections.Generic.Dictionary<string, string>());
          translations[key].Add(mTableEntry.Value.Key ?? "", mTableEntry.Value.Value);
        }
      }
    }

    internal static void ConvertDirectoryIntoFiles()
    {
      var outputDir = Path.Combine(MelonEnvironment.MelonBaseDirectory, "AnyLangMod", "enLatest");
      Directory.CreateDirectory(outputDir);
      
      foreach (System.Collections.Generic.KeyValuePair<string, System.Collections.Generic.Dictionary<string, string>>
                 translation in translations)
      {
        var filePath = Path.Combine(outputDir, translation.Key + ".json");
        
        File.WriteAllText(filePath, JsonSerializer.Serialize(translations[translation.Key], new JsonSerializerOptions()
        {
          WriteIndented = true
        }));
      }
      MelonLogger.Msg($"Dumped current English translation to {outputDir}");
    }
  }
}

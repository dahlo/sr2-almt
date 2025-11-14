using System.Collections;
using HarmonyLib;
using Il2CppInterop.Runtime;
using MelonLoader;
using AnyLangMod;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.ResourceManagement;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using Locale = UnityEngine.Localization.Locale;
using Object = UnityEngine.Object;

[assembly: MelonInfo(
    typeof(EntryPoint), 
    $"{LanguageConfig.LanguageDisplayName} Language Mod", 
    LanguageConfig.ModVersion, 
    LanguageConfig.ModAuthor, 
    LanguageConfig.ModDownloadLink
)]

namespace AnyLangMod
{
    [HarmonyPatch]
    internal class EntryPoint : MelonMod
    {
        public static List<StringTable> copyTables = new List<StringTable>();

        public static IEnumerator GetAllTables(Locale locale)
        {
            AsyncOperationHandle<Il2CppSystem.Collections.Generic.IList<StringTable>> asyncOperationHandle = 
                LocalizationSettings.StringDatabase.GetAllTables(locale);
            yield return asyncOperationHandle;
            
            Il2CppSystem.Collections.Generic.List<StringTable> list = 
                new Il2CppSystem.Collections.Generic.List<StringTable>(
                    asyncOperationHandle.Result.Cast<Il2CppSystem.Collections.Generic.IEnumerable<StringTable>>()
                );
            
            foreach (StringTable stringTable1 in list)
            {
                if (RegenerateTranslationsUtils.ifRegenerate)
                    RegenerateTranslationsUtils.AddItToList(stringTable1);
                    
                StringTable instantiate = Object.Instantiate(stringTable1);
                instantiate.hideFlags |= HideFlags.HideAndDontSave;
                instantiate.SharedData = Object.Instantiate(instantiate.SharedData);
                copyTables.Add(instantiate);
            }
            
            if (RegenerateTranslationsUtils.ifRegenerate)
                RegenerateTranslationsUtils.ConvertDirectoryIntoFiles();
                
            try
            {
                foreach (var localeAdded in LanguageController.AddedLocales)
                {
                    foreach (var cloned in copyTables.Select(original => 
                        LanguageController.CreateClonedTable(original, localeAdded.Key, localeAdded.Value)))
                    {
                        LanguageController.CachedStringTables.Add(cloned.name, cloned);
                    }
                    LanguageController.AddResourceLocationsForLocale(localeAdded.Key);
                    MelonLogger.Msg($"Swedish language tables cached and ready!");
                }
            }
            catch (Exception e)
            {
                MelonLogger.Error($"Error adding locale: {e}");
            }
        }
        
        [HarmonyPatch(typeof(ResourceManager), nameof(ResourceManager.ProvideResource), 
            typeof(IResourceLocation), typeof(Il2CppSystem.Type), typeof(bool))]
            [HarmonyPrefix]
            public static bool Patch_ProvideResource(
                ResourceManager __instance,
                IResourceLocation location,
                Type desiredType,
                ref AsyncOperationHandle __result)
            {
                if (location != null && location.PrimaryKey.Contains("_sv"))
                {
                    MelonLogger.Msg($"Request for Swedish resource: {location.PrimaryKey}");
                }

                if (location == null || !location.PrimaryKey.Contains("MODDEDLanguage/"))
                    return true;

                string lookupKey = location.PrimaryKey.Replace("MODDEDLanguage/", string.Empty);

                if (LanguageController.CachedStringTables.TryGetValue(lookupKey, out var value))
                {
                    __result = __instance.CreateCompletedOperation(value, string.Empty);
                    return false;
                }

                MelonLogger.Warning($"Cache MISS: '{lookupKey}'");
                return true;
            }
        
        [HarmonyPatch(typeof(Addressables), nameof(Addressables.LoadResourceLocationsAsync), 
            typeof(Il2CppSystem.Object), typeof(Il2CppSystem.Type))]
        [HarmonyPrefix]
        public static bool LoadResourceLocationsAsync(
            Il2CppSystem.Object key, 
            Il2CppSystem.Type type, 
            ref AsyncOperationHandle<Il2CppSystem.Collections.Generic.IList<IResourceLocation>> __result)
        {
            if (key == null)
                return true;
                
            foreach (var locale in LanguageController.AddedLocales.Keys)
            {
                if (key.ToString().Contains($"_{locale.Identifier.Code}") && 
                    LanguageController.ResourceLocationBases.TryGetValue("MODDEDLanguage/" + key.ToString(), out var value))
                {
                    __result = Addressables.ResourceManager.CreateCompletedOperation(value, string.Empty);
                    return false;
                }
            }
            return true;
        }
        
        public override void OnInitializeMelon()
        {
            MelonLogger.Msg($"Initializing {LanguageConfig.LanguageDisplayName} Language Mod v{LanguageConfig.ModVersion}");
            MelonLogger.Msg($"Language Code: {LanguageConfig.LanguageCode}");
            
            LanguageController.Setup();
            
            // Install the configured language
            LanguageController.InstallLocale(
                Locale.CreateLocale(LanguageConfig.TargetLanguage), 
                typeof(EntryPoint).Assembly
            );
            
            MelonLogger.Msg($"{LanguageConfig.LanguageDisplayName} language successfully installed!");
        }
    }
}

using AnyLangMod;
using HarmonyLib;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using MelonLoader;
using System.Diagnostics;
using UnityEngine.Localization.Components;
using Il2CppTMPro;

namespace AnyLangMod.Patches;

[HarmonyPatch(typeof(LocalizedStringDatabase))]
public static class Patch_LocalizedStringDatabase
{
    [HarmonyPatch("GenerateLocalizedString"), HarmonyPrefix]
    public static void GenerateLocalizedString_Pre(ref StringTable table, ref StringTableEntry entry, TableEntryReference tableEntryReference)
    {
        if (entry == null && table != null)
        {
            entry = table.GetEntryOrAddEntry(tableEntryReference.KeyId, tableEntryReference.Key);
        }
    }
    
    [HarmonyPatch("GenerateLocalizedString"), HarmonyPostfix]
    public static void GenerateLocalizedString_Post(ref string __result)
    {
        if (string.IsNullOrEmpty(__result))
        {
            MelonLogger.Warning("Result is NULL or EMPTY");
        }
    }
}

[HarmonyPatch(typeof(LocalizeStringEvent))]
public static class Patch_LocalizeStringEvent
{
    [HarmonyPatch("UpdateString"), HarmonyPostfix]
    public static void UpdateString_Post(LocalizeStringEvent __instance, string value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            var textComponent = __instance.GetComponent<TMP_Text>();
            if (textComponent != null && textComponent.text != value)
            {
                textComponent.text = value;
            }
        }
    }
}

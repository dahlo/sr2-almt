using AnyLangMod;
﻿using HarmonyLib;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;

namespace AnyLangMod.Patches;

[HarmonyPatch(typeof(LocalizedStringDatabase))]
public static class Patch_LocalizedStringDatabase
{
    [HarmonyPatch(nameof(GenerateLocalizedString)), HarmonyPrefix]
    public static void GenerateLocalizedString(ref StringTable table, ref StringTableEntry entry, TableEntryReference tableEntryReference)
    {
        if (entry == null && table)
        {
            // First try direct GetEntry
            if (tableEntryReference.KeyId != 0)
                entry = table.GetEntry(tableEntryReference.KeyId);
            else if (!string.IsNullOrEmpty(tableEntryReference.Key))
                entry = table.GetEntry(tableEntryReference.Key);
            
            // If still null, try the extension method
            if (entry == null)
            {
                entry = table.GetEntryOrAddEntry(tableEntryReference.KeyId, tableEntryReference.Key);
            }
        }
    }
}
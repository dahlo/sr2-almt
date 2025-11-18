using AnyLangMod;
using System.Globalization;
using HarmonyLib;
using Il2Cpp;
using Il2CppTMPro;
using MelonLoader;

namespace AnyLangMod.Patches;

[HarmonyPatch(typeof(TextMeshProUGUI))]
public class Patch_TextMeshProUGUI
{
    [HarmonyPatch(nameof(Awake)), HarmonyPrefix]
    public static void Awake(TextMeshProUGUI __instance)
    {
        if (!__instance.font)
            return;

        // Remove the HasFonts check - always try to install
        if (__instance.font.name.Contains("Runsell Type - HemispheresCaps"))
        {
            LanguageController.InstallHemispheres(__instance);
        }
        else
        {
            LanguageController.InstallLexend(__instance);
        }
    }
}

[HarmonyPatch(typeof(TMP_Text), nameof(TMP_Text.text), MethodType.Setter)]
public static class Patch_TMP_Text_Setter
{
    public static void Prefix(TMP_Text __instance, ref string value)
    {
        // If value is empty/null in Swedish mode, log it
        if (string.IsNullOrEmpty(value))
        {
            var ctx = SRSingleton<SystemContext>.Instance;
            if (ctx?.LocalizationDirector?.GetCurrentLocaleCode() == "sv")
            {
                MelonLogger.Warning($"Trying to set EMPTY text in Swedish mode");
            }
        }
        else if (value.Length < 100)
        {
            MelonLogger.Msg($"Setting text: '{value}'");
        }
    }
}

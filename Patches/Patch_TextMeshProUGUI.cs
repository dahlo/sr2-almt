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

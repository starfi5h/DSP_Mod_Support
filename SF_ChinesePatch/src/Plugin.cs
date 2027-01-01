using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

[assembly: AssemblyTitle(SF_ChinesePatch.Plugin.NAME)]
[assembly: AssemblyVersion(SF_ChinesePatch.Plugin.VERSION)]

namespace SF_ChinesePatch
{
    [BepInPlugin(GUID, NAME, VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        public const string GUID = "starfi5h.plugin.SF_ChinesePatch";
        public const string NAME = "SF_ChinesePatch";
        public const string VERSION = "1.3.4";

        public static ManualLogSource Log;
        public static Plugin Instance;
        Harmony harmony;

        public void Awake()
        {
            Log = Logger;
            Instance = this;
            harmony = new(GUID);

            LoadConfigStrings();
            NebulaMultiplayer_Patch.OnAwake(harmony);
            GalacticScale_Patch.OnAwake(harmony);
            BulletTime_Patch.OnAwake(harmony);
            DSPStarMapMemo_Patch.OnAwake();
            LSTM_Patch.OnAwake(harmony);
            PlanetFinder_Patch.OnAwake(harmony);

            harmony.PatchAll(typeof(StringManager));
        }

        public void OnDestroy()
        {
            harmony.UnpatchSelf();
        }

        public void LoadConfigStrings()
        {            
            try
            {
                var importString = Config.Bind("自定义", "字典", "", "增加或覆盖翻译。格式範例:\n" + @"""Yes"":""是"",""No"":""否""").Value;
                if (!string.IsNullOrEmpty(importString)) 
                {
                    var dict = SimpleParser.Parse(importString);
                    if (dict != null)
                    {
                        Log.LogDebug($"Import {dict.Count} strings from config file");
                        foreach (var item in dict)
                        {
                            StringManager.RegisterString(item.Key, (string)item.Value);
                        }
                    }
                    else
                    {
                        Log.LogError("Import strings from config file fail Format is not correct");
                    }
                }
            }
            catch (Exception e)
            {
                Log.LogError("Import strings from config file fail!");
                Log.LogError(e);
            }
        }

        internal static void PatchTranslations(Harmony harmony, string typeName, params string[] methods)
        {
            var type = AccessTools.TypeByName(typeName);
            if (type == null) return;
            var transpiler = new HarmonyMethod(typeof(Plugin), nameof(TranslateStrings));
            foreach (var name in methods)
            {
                try
                {
                    var method = AccessTools.DeclaredMethod(type, name);
                    if (method != null) harmony.Patch(method, transpiler: transpiler);
                }
                catch (Exception e)
                {
                    Log.LogWarning($"Could not translate {typeName}.{name}: {e}");
                }
            }
        }

        public static IEnumerable<CodeInstruction> TranslateStrings(IEnumerable<CodeInstruction> instructions)
        {
            var translate = AccessTools.Method(typeof(Localization), nameof(Localization.Translate));
            var codes = new List<CodeInstruction>(instructions);
            for (int i = 0; i < codes.Count; i++)
            {
                var code = codes[i];
                yield return code;
                // Leave UI paths, field names and already translated labels alone.
                if (code.opcode == OpCodes.Ldstr && StringManager.IsRegistered((string)code.operand)
                    && (i + 1 == codes.Count || !codes[i + 1].Calls(translate)))
                    yield return new CodeInstruction(OpCodes.Call, translate);
            }
        }
    }
}

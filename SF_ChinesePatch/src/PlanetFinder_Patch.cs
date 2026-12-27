using HarmonyLib;

namespace SF_ChinesePatch
{
    public class PlanetFinder_Patch
    {
        public const string NAME = "PlanetFinder";
        public const string GUID = "com.hetima.dsp.PlanetFinder";

        public static void OnAwake(Harmony harmony)
        {
            if (!BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey(GUID)) return;
            if (!Plugin.Instance.Config.Bind("Enable", NAME, true).Value) return;
            // Recent PlanetFinder versions localize the settings themselves via L(en, zh).
            var config = AccessTools.TypeByName("PlanetFinderMod.UIConfigWindow");
            bool nativeConfig = config != null && AccessTools.DeclaredMethod(config, "L", new[] { typeof(string), typeof(string) }) != null;
            RegisterStrings(nativeConfig);

            Plugin.PatchTranslations(harmony, "PlanetFinderMod.PLFN", "CreateUI", "UniverseExplorationRequired");
            Plugin.PatchTranslations(harmony, "PlanetFinderMod.UIConfigWindow", "CreateWindow");
            if (!nativeConfig)
                Plugin.PatchTranslations(harmony, "PlanetFinderMod.UIConfigWindow", "CreateUI");
            Plugin.PatchTranslations(harmony, "PlanetFinderMod.UIPlanetFinderWindow", "_OnCreate", "CreateInstance",
                "PlanetCalculateThreadMain", "EndGame", "SetUpItemList", "CreateMenuBox");
            Plugin.PatchTranslations(harmony, "PlanetFinderMod.UIPlanetFinderListItem", "CreateListViewPrefab");
        }

        private static void RegisterStrings(bool nativeConfig)
        {
            StringManager.RegisterString("Planet Finder", "行星搜索器");
            StringManager.RegisterString("PlanetFinder Config", "行星搜索器设置");
            StringManager.RegisterString("Init... (", "正在加载… (");
            StringManager.RegisterString("Result: ", "结果： ");
            StringManager.RegisterString("GAS: ", "巨行星： ");
            StringManager.RegisterString("Others: ", "其他： ");
            StringManager.RegisterString("Locate", "定位");
            StringManager.RegisterString("Upgrades Required", "需要升级");
            StringManager.RegisterString("To use this feature, Universe Exploration 4 is required.", "使用此功能需要解锁宇宙探索 4 级。");
            StringManager.RegisterString("OK", "确认");

            // PLFN.CreateUI
            StringManager.RegisterString("open/close Planet Finder Window", "打开/关闭行星搜索器Planet Finder");

            // UIPlanetFinderWindow._OnCreate
            StringManager.RegisterString("Sys", "星系");
            StringManager.RegisterString("All Planet", "行星");
            StringManager.RegisterString("Current Star", "当前星系");
            StringManager.RegisterString("Has Factory", "存在工厂");
            StringManager.RegisterString("★", "★"); // 收藏
            StringManager.RegisterString("Recent", "最近造访");

            StringManager.RegisterString("Always On Top", "窗口置顶");
            StringManager.RegisterString("Pin the window: it will not be closed by ESC or covered by other panels.", "置顶后，按 Esc 不会关闭此窗口，其他面板也不会遮挡它。");

            // UIPlanetFinderListItem.CreateListViewPrefab
            StringManager.RegisterString("View Planet", "查看行星");
            StringManager.RegisterString("Show the planet on the starmap.", "在星图上查看行星。");
            StringManager.RegisterString("Locate the planet.", "定位该行星。");
            StringManager.RegisterString("Locate Planet", "定位行星"); 
            StringManager.RegisterString("Show the planet on the starmap", "在星图上查看行星");

            if (nativeConfig) return;
            #region UIConfigWindow
            StringManager.RegisterString("Main Hotkey", "快捷键");
            StringManager.RegisterString("Show Button In Main Panel", "在主面板中显示模组按钮");
            StringManager.RegisterString("Show Button In Starmap", "在星图中显示按钮");
            StringManager.RegisterString("Window Size", "窗口尺寸");
            StringManager.RegisterString("Show Power State In List", "列表中显示电力状态");
            StringManager.RegisterString("Show [GAS] [TL] Prefix", "显示巨行星[GAS]和潮汐锁定[TL]标志");
            StringManager.RegisterString("Show Fav Button In Starmap", "星图中显示收藏标志★");
            StringManager.RegisterString("Integration With DSPStarMapMemo", "兼容DSPStarMapMemo");
            StringManager.RegisterString("Display Icons / Search Memo", "显示图标/搜索备注");
            StringManager.RegisterString("Integration With LSTM", "兼容LSTM");
            StringManager.RegisterString("Open LSTM From Context Panel", "从关联按钮打开LSTM");
            StringManager.RegisterString("Integration With CruiseAssist", "兼容CruiseAssist");
            StringManager.RegisterString("Set CruiseAssist From Context Panel", "从关联按钮设置CruiseAssist");
            #endregion
        }
    }
}

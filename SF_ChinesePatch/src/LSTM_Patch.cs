using HarmonyLib;

namespace SF_ChinesePatch
{
    public class LSTM_Patch
    {
        public const string NAME = "LSTM";
        public const string GUID = "com.hetima.dsp.LSTM";

        public static void OnAwake(Harmony harmony)
        {
            if (!BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey(GUID)) return;
            if (!Plugin.Instance.Config.Bind("Enable", NAME, true).Value) return;
            RegisterStrings();

            Plugin.PatchTranslations(harmony, "LSTMMod.UIConfigWindow", "CreateUI", "CreateInstance");
            Plugin.PatchTranslations(harmony, "LSTMMod.LSTM", "LocateStation");
            Plugin.PatchTranslations(harmony, "LSTMMod.LSTM+Patch", "AddButtonToStationWindow");
            Plugin.PatchTranslations(harmony, "LSTMMod.UIBalanceWindow", "CreateUI", "RefreshMenuBox");
            Plugin.PatchTranslations(harmony, "LSTMMod.UIBalanceListEntry", "SetUpNameText", "RefreshValues");
            Plugin.PatchTranslations(harmony, "LSTMMod.UILogWindow", "CreateInstance", "_OnCreate", "SetUpItemUI",
                "RefleshCountText", "CreateMenuBox");
            Plugin.PatchTranslations(harmony, "LSTMMod.UILogListItem", "DisplayNameForPlanet");
            // LSTM 0.9.6 uses a full-width f.
            Plugin.PatchTranslations(harmony, "LSTMMod.UIStatBalance", "CreatePreｆab");
        }

        private static void RegisterStrings()
        {
            StringManager.RegisterString("Select Item", "选择物品");
            StringManager.RegisterString("Select item to display", "选择要显示的物品");
            StringManager.RegisterString("Click here to clear navi", "清除导航");
            StringManager.RegisterString("Upgrades Required", "需要升级");
            StringManager.RegisterString("Click: select item\nRight-click: select and update this list", "点击：选择物品\n右键点击：选择并更新列表");
            StringManager.RegisterString("Material Selector", "原料选择器");
            StringManager.RegisterString("ILS Stock Ratio", "星際物流塔库存比例");
            StringManager.RegisterString("Click to show / hide ILS stock ratio\nby LSTM", "点击显示/隐藏LSTM的星際物流塔库存比例");
            StringManager.RegisterString("Locate Station", "定位站点");
            StringManager.RegisterString("Show the star to which the station belongs or navigation to this station", "显示该站点所属的星球或导航至该站点");
            StringManager.RegisterString("Item Filter", "物品筛选");
            StringManager.RegisterString("Filter list with this item", "使用该物品筛选列表");
            StringManager.RegisterString("(All Planets)", "(所有星球)");
            StringManager.RegisterString("Supply", "供应");
            StringManager.RegisterString("Demand", "需求");
            StringManager.RegisterString("Log", "日志");
            StringManager.RegisterString("Open Log with current state", "使用当前状态打开日志");

            StringManager.RegisterString("LSTM Config", "LSTM 设置");
            StringManager.RegisterString("To use this feature, Universe Exploration 4 is required.", "使用此功能需要解锁宇宙探索 4 级。");
            StringManager.RegisterString("OK", "确认");
            StringManager.RegisterString("Show navigation to this station", "显示前往该站点的导航线。");
            StringManager.RegisterString("   (near)", "   (附近)");
            StringManager.RegisterString("[GS]", "[轨采]");
            StringManager.RegisterString("[GS] ", "[轨采] ");
            StringManager.RegisterString("[AM]", "[大矿机]");
            StringManager.RegisterString("Local", "本地");
            StringManager.RegisterString("Sys", "星系");
            StringManager.RegisterString("Global", "全局");
            StringManager.RegisterString("LOG", "日志");

            // Traffic log
            StringManager.RegisterString("Traffic Log", "运输日志");
            StringManager.RegisterString("All Traffic Log", "全部运输日志");
            StringManager.RegisterString("Reload", "重载");
            StringManager.RegisterString("Click to reload data", "点击重新加载数据。");
            StringManager.RegisterString("Open LSTM with current state", "按当前筛选条件打开 LSTM。");
            StringManager.RegisterString("[GAS]", "[巨行星]");
            StringManager.RegisterString("Result: ", "结果： ");
            StringManager.RegisterString(" per min)", " 条/分钟)");
            StringManager.RegisterString("Locate", "定位");
            StringManager.RegisterString("Filter Slot", "筛选槽位");
            StringManager.RegisterString("Filter Item", "筛选物品");

            #region UIConfigWindow
            StringManager.RegisterString("General", "常规");
            StringManager.RegisterString("Main Hotkey", "快捷键");
            StringManager.RegisterString("Show Material Picker", "显示原料选择器");
            StringManager.RegisterString("Indicates Warper Sign", "以*标记有翘曲器的站点");
            StringManager.RegisterString("Close Panel With E Key", "使用E键关闭面板");
            StringManager.RegisterString("Act As Standard Panel", "单击Esc关闭面板");
            StringManager.RegisterString("Suppress Open Inventory Window", "阻止打开背包窗口");
            StringManager.RegisterString("Show Station Info Icon", "显示站点信息图标");
            StringManager.RegisterString("Only In Planet View", "仅在行星视图中");
            StringManager.RegisterString("Show Stat On Statistics Window", "在统计窗口中显示统计信息");
            StringManager.RegisterString("Show Open LSTM Button On", "在以下介面增加LSTM按钮");
            StringManager.RegisterString("Station Window", "物流站窗口");
            StringManager.RegisterString(" Statistics Window", "统计窗口");
            StringManager.RegisterString("Starmap Detail Panel", "星球详细信息面板");
            StringManager.RegisterString("Set Construction Point To Ground", "将建设点设置到地面");  
            StringManager.RegisterString("Double-Click To Navi Everywhere", "双击地面以产生导航线");
            StringManager.RegisterString("On Planet View", "在行星视图中");
            StringManager.RegisterString("Enable Traffic Log (needs restart game)", "启用运输日志（需重启游戏）");
            StringManager.RegisterString("Hide Storaged Slot", "隐藏仓储槽位");

            StringManager.RegisterString("Traffic Logic", "运输逻辑");
            StringManager.RegisterString("One-time demand", "一次性需求");
            StringManager.RegisterString("Ignore Supply Range", "忽略最大距离限制");
            StringManager.RegisterString("Smart Transport", "智能运输");
            StringManager.RegisterString("Consider Opposite Range", "考虑对向站点的距离限制");
            StringManager.RegisterString("Remote Demand Delay (96%)", "远程需求延迟 (96%)");
            StringManager.RegisterString("Local Demand Delay (98%)", "本地需求延迟 (98%)");
            StringManager.RegisterString("Remote Cluster [C:]", "远程群集 [C:]");
            StringManager.RegisterString("Local Cluster [c:]", "本地群集 [c:]");
            StringManager.RegisterString("Remote Distance/Capacity Balance *", "远程距离/容量平衡 *");
            StringManager.RegisterString("Supply 70%-100% Multiplier", "当供应 70%-100% 时, 距离增长倍率");
            StringManager.RegisterString("Demand 0%-30% Multiplier", "当需求 0%-30% 时, 距离增长倍率");
            StringManager.RegisterString("Supply 0%-30% Denominator", "当供应 0%-30% 时, 距离缩减倍率");
            StringManager.RegisterString("* Distance/Capacity Balance will be forced off when Smart Transport is on", "* 当启用智能运输时将强制关闭距离/容量平衡");
            #endregion
        }
    }
}

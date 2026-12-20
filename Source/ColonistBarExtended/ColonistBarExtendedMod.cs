using HarmonyLib;
using ColonistBarExtended.Options;
using Verse;

namespace ColonistBarExtended
{
    public class ColonistBarExtendedMod : Mod
    {
        public static ColonistBarExtendedMod Instance;
        public static ColonistBarExtendedSettings Settings;

        public ColonistBarExtendedMod(ModContentPack content) : base(content)
        {
            Instance = this;
            Settings = GetSettings<ColonistBarExtendedSettings>();
            new Harmony("evankirsch.colonistbarextended").PatchAll(typeof(ColonistBarExtendedMod).Assembly);
            Log.Message("[Colonist Bar Extended] Patches applied. Options: "
                + string.Join(", ", PawnBarOptions.All.ConvertAll(o => o.Key)));
        }

        public static void Toggle(IPawnBarOption option)
        {
            Settings.SetEnabled(option, !Settings.IsEnabled(option));
            Instance.WriteSettings();
        }
    }
}

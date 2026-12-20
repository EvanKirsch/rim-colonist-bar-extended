using HarmonyLib;
using PawnBarRelations.Options;
using Verse;

namespace PawnBarRelations
{
    public class PawnBarRelationsMod : Mod
    {
        public static PawnBarRelationsMod Instance;
        public static PawnBarRelationsSettings Settings;

        public PawnBarRelationsMod(ModContentPack content) : base(content)
        {
            Instance = this;
            Settings = GetSettings<PawnBarRelationsSettings>();
            new Harmony("evankirsch.pawnbarrelations").PatchAll(typeof(PawnBarRelationsMod).Assembly);
            Log.Message("[Pawn Bar Relations] Patches applied. Options: "
                + string.Join(", ", PawnBarOptions.All.ConvertAll(o => o.Key)));
        }

        public static void Toggle(IPawnBarOption option)
        {
            Settings.SetEnabled(option, !Settings.IsEnabled(option));
            Instance.WriteSettings();
        }
    }
}

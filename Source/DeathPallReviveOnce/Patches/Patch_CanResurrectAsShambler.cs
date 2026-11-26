using HarmonyLib;
using RimWorld;
using Verse;

namespace DeathPallReviveOnce.Patches
{
    [HarmonyPatch(typeof(MutantUtility), nameof(MutantUtility.CanResurrectAsShambler))]
    public static class Patch_CanResurrectAsShambler
    {
        public static void Postfix(Corpse corpse, ref bool __result)
        {
            if (!__result)
            {
                return;
            }

            var settings = DeathPallReviveOnceMod.Settings;
            if (settings == null || !settings.preventShamblerCorpseRevive)
            {
                return;
            }

            var pawn = corpse?.InnerPawn;
            if (pawn?.health?.hediffSet == null)
            {
                return;
            }

            if (pawn.health.hediffSet.HasHediff(HediffDefOf.ShamblerCorpse))
            {
                __result = false;
            }
        }
    }
}

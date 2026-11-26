using HarmonyLib;
using UnityEngine;
using Verse;

namespace DeathPallReviveOnce
{
    public class DeathPallReviveOnceMod : Mod
    {
        public static DeathPallReviveOnceSettings Settings { get; private set; }

        public DeathPallReviveOnceMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<DeathPallReviveOnceSettings>();
            new Harmony("joed.deathpallreviveonce").PatchAll();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            var listing = new Listing_Standard();
            listing.Begin(inRect);
            listing.CheckboxLabeled(
                "DeathPallReviveOnce_PreventLabel".Translate(),
                ref Settings.preventShamblerCorpseRevive,
                "DeathPallReviveOnce_PreventTooltip".Translate());
            listing.End();
        }

        public override string SettingsCategory()
        {
            return "DeathPallReviveOnce_ModName".Translate();
        }
    }
}

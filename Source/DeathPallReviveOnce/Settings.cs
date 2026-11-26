using Verse;

namespace DeathPallReviveOnce
{
    public class DeathPallReviveOnceSettings : ModSettings
    {
        public bool preventShamblerCorpseRevive = true;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref preventShamblerCorpseRevive, "preventShamblerCorpseRevive", true);
            base.ExposeData();
        }
    }
}

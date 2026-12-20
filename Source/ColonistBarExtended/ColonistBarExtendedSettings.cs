using System.Collections.Generic;
using ColonistBarExtended.Options;
using Verse;

namespace ColonistBarExtended
{
    // Saved on/off state for every pawn bar option, keyed by IPawnBarOption.Key.
    // Options without a saved state fall back to IPawnBarOption.EnabledByDefault.
    public class ColonistBarExtendedSettings : ModSettings
    {
        private Dictionary<string, bool> optionStates = new Dictionary<string, bool>();

        public bool IsEnabled(IPawnBarOption option)
        {
            return optionStates.TryGetValue(option.Key, out bool enabled) ? enabled : option.EnabledByDefault;
        }

        public void SetEnabled(IPawnBarOption option, bool enabled)
        {
            optionStates[option.Key] = enabled;
        }

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref optionStates, "optionStates", LookMode.Value, LookMode.Value);
            if (optionStates == null) optionStates = new Dictionary<string, bool>();
        }
    }
}

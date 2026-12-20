using UnityEngine;
using Verse;

namespace ColonistBarExtended.Options
{
    /// <summary>
    /// A toggleable feature drawn on colonist bar portraits (one Strategy per option).
    ///
    /// To add an option:
    ///   1. Create a class in this folder that implements IPawnBarOption and has a public parameterless constructor.
    ///   2. Build. PawnBarOptions finds it automatically; it gets a row in the gear menu and its on/off state is saved.
    /// See RelationsOption for a complete example.
    /// </summary>
    public interface IPawnBarOption
    {
        /// <summary>Stable settings id. Don't change it after release, or players lose their saved toggle.</summary>
        string Key { get; }

        /// <summary>Row label in the gear menu.</summary>
        string Label { get; }

        /// <summary>On/off state used until the player toggles it.</summary>
        bool EnabledByDefault { get; }

        /// <summary>
        /// Called for every colonist portrait each frame while the option is enabled.
        /// Restore any Text.* or GUI.color state you change.
        /// </summary>
        void DrawOnColonist(Rect rect, Pawn colonist);
    }
}

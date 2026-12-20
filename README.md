# :busts_in_silhouette: Colonist Bar Extended
![Colonist Bar Extended preview](About/Preview.png)

Colonist Bar Extended shows the selected pawn's opinion of each colonist directly on the RimWorld colonist bar.

## :spiral_notepad: Implementation Details
When exactly one humanlike pawn is selected, each other living colonist's portrait on the colonist bar gets a small opinion label at the top, with the relationship to that colonist underneath.

### Opinion Label
- **Value** : The selected pawn's opinion of that colonist, as shown on the Social tab (e.g. `+25`, `-12`)
- **Green** : Positive opinion
- **Red** : Negative opinion
- **Grey** : Neutral (`0`)

### Relationship Label
- **Family / Romance** : The most important relation, gender-specific (e.g. `Wife`, `Brother`, `Ex-lover`)
- **Friend / Rival** : Shown when there is no family or romantic relation and the opinion crosses the game's friend/rival threshold
- **None** : No second line when neither applies

With no pawns or multiple pawns selected, the colonist bar uses default behavior. The selected pawn's own portrait is not labeled.

### Requirements
- **RimWorld** : 1.7
- **Harmony** : [brrainz.harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077), loaded before this mod

## :gear: Manual Install Instructions
1. Build the mod (see below)
2. Copy or symlink the repository folder into `RimWorld/Mods/` (e.g. `RimWorld/Mods/ColonistBarExtended`)
3. Enable Harmony and Colonist Bar Extended in the in-game mod list, with Harmony loaded first

## :hammer_and_wrench: Manual Build Instructions
Requires the .NET 10 SDK and the Harmony mod. The project compiles against Harmony's `0Harmony.dll`, which defaults to the Steam Workshop path on Linux; override it with `-p:HarmonyDir=<path to Harmony/1.7/Assemblies>` if it lives elsewhere.

```bash
dotnet build Source/ColonistBarExtended
```

Output: `1.7/Assemblies/ColonistBarExtended.dll`

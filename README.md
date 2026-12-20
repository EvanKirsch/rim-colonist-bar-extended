# :busts_in_silhouette: Colonist Bar Extended
![Colonist Bar Extended preview](About/Preview.png)

Colonist Bar Extended adds extra information to the RimWorld colonist bar, with a small gear button to toggle each feature.

## :spiral_notepad: Implementation Details

### Gear Menu
A small gear button sits just right of the last portrait on the colonist bar. Clicking it opens a menu with one checkbox per feature; choices are saved with the mod settings.

- **Relations** : Opinion and relationship labels (on by default)
- **Gender** : Gender icons (off by default)
- **Vanilla settings** : The game's own colonist bar settings (mood display, weapons under portraits), kept in sync with Options > Interface

### Relations
When exactly one humanlike pawn is selected, each other living colonist's portrait gets a small opinion label at the top, with the relationship to that colonist underneath.

#### Opinion Label
- **Value** : The selected pawn's opinion of that colonist, as shown on the Social tab (e.g. `+25`, `-12`)
- **Green** : Positive opinion
- **Red** : Negative opinion
- **Grey** : Neutral (`0`)

#### Relationship Label
- **Family / Romance** : The most important relation, gender-specific (e.g. `Wife`, `Brother`, `Ex-lover`)
- **None** : No second line when there is no family or romantic relation

With no pawns or multiple pawns selected, no labels are drawn. The selected pawn's own portrait is not labeled.

### Gender
A small gender icon (the same one as on the character card) in the top-right corner of each colonist's portrait. Pawns without a gender get no icon.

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

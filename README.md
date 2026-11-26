# Death Pall Revive Once

A RimWorld 1.6 mod for the Anomaly DLC. The dead rise once as shamblers. Kill the shambler, and it stays dead for good.

Made for permanent Death Pall playthroughs: a Walking Dead-style world where everyone turns when they die, without having to kill the same zombies over and over.

In vanilla, Death Pall raises every outdoor corpse as a shambler, and once you kill that shambler its corpse can be raised again, forever. With this mod:

- A normal corpse (colonist, raider, animal) is still raised once as a shambler, exactly like vanilla.
- Once that shambler is killed, its corpse stays dead.
- Creatures that were already shamblers are ignored by Death Pall.

Other shambler sources (deadlife dust, deadlife packs, shambler swarms) are unaffected.

## How it works

The mod uses a [Harmony](https://github.com/pardeike/Harmony) postfix on `MutantUtility.CanResurrectAsShambler`, the game's check for whether a corpse may rise. If the corpse already has the vanilla `ShamblerCorpse` hediff, which RimWorld adds to anyone who has been a shambler, the postfix changes the answer to `false`.

An in-game toggle under **Options > Mod Settings** restores vanilla behavior.

## Requirements

- RimWorld 1.6
- Anomaly DLC
- [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)

Safe to add to or remove from an existing save.

## Installing

Subscribe on the [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3846219780), or copy this folder into `RimWorld/Mods`. Then enable **Death Pall Revive Once** in the in-game Mods menu, below Harmony and Anomaly.

## Building from source

The project in `Source/DeathPallReviveOnce` targets .NET Framework 4.8 and pulls the RimWorld and Harmony references from NuGet:

```
dotnet build Source/DeathPallReviveOnce -c Release
```

The compiled DLL is written to `1.6/Assemblies`.

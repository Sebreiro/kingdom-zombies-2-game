# Models

Every model is a `.glb` file below [Models](../../src/KingdomZombies.Game/Models) in the game project, written by a script in [tools/blender/models](../../tools/blender/models). The game finds a model by its path and a part of it by its node name, so the names below are a contract between the scripts and the code. [Blender](../workflow/blender.md#model-scripts) says how to run a script.

## Rules for every model

- One unit is one metre. The origin is on the ground at the centre of the model. The front faces -Y in Blender, which is +Z in the game.
- Low-poly, flat shaded, one flat-colour material per colour. No textures.
- The parts of a model that never move are joined into one mesh. A part the game moves or looks up keeps its own node with the name given here.
- A building stays inside its footprint, less 0.2 m on each side. One grid cell is 2 m.

## Buildings: `buildings/<name>_<level>.glb`, levels 1 to 3

| Name | Footprint in metres | Notes |
| --- | --- | --- |
| `camp_center` | 6 x 6 | Level 1 is the campfire with the stash crate. The crate is a node named `stash`, and the fire a node named `flame` |
| `tent`, `lumber_camp`, `scavenger_post`, `workshop`, `kitchen`, `infirmary`, `armory` | 4 x 4 | The door is at the front |
| `farm` | 6 x 6 | |
| `water_collector`, `radio_tower`, `spike_trap` | 2 x 2 | |
| `watchtower` | 2 x 2 | An empty named `guard_point` on the platform, where a guard stands |
| `gate` | 2 x 2 | Posts at the left and right edge, the passage runs front to back. The leaf is one object named `door` |
| `wall_<level>_post`, `wall_<level>_arm` | 2 x 2 | The post stands at the centre. The arm reaches from the centre to the front edge; the game turns one arm toward each neighbouring wall |

`buildings/construction_site.glb` is a scaffold of 2 x 2 m that the game scales to a footprint.

## Nature: `nature/`

| File | Notes |
| --- | --- |
| `pine_a`, `pine_b`, `birch_a` | The trunk is one object named `trunk`, about 0.25 m in radius at chest height. Crown objects are named `crown...` |
| `stump`, `log` | The log is 2 m long along Y and lies on the ground |
| `chop_mark` | The cut an axe leaves: a pale wedge about 0.2 m wide, with its origin on the trunk surface and its opening to the front |
| `rock_a`, `rock_b`, `bush_a` | |

## Ruins and containers: `ruins/`, `containers/`

A ruin is walked into, and the game builds its collision from its meshes: a door opening is at least 1.2 m wide and 2.2 m high.

Ruins: `house_a`, `house_b`, `fuel_station`, `checkpoint`, `clinic`, `warehouse`, `hunter_cabin`, `heli_crash`, `car_wreck_a`, `car_wreck_b`, `bus_wreck`.

Containers: `crate_wood`, `weapon_box`, `toolbox`, `medbag`, `duffle_bag`, `cabinet`, `safe`, `ground_bag`.

## Characters: `characters/survivor.glb`, `characters/zombie.glb`

- 1.78 m tall, built from rigid parts on an armature. Bones: `hips`, `spine`, `chest`, `head`, and left and right `upper_arm`, `lower_arm`, `hand`, `upper_leg`, `lower_leg`, `foot`, written `hand.R`.
- The `chest` bone starts 1.15 m above the ground and the `head` bone 1.50 m.
- Materials named `skin`, `shirt`, `pants`, `shoes`, `hair`: the game tints them per character.
- Survivor animations: `idle-loop`, `walk-loop`, `run-loop`, `aim-loop`, `carry-loop`, `work-loop`, `melee`, `die`. Zombie animations: `idle-loop`, `walk-loop`, `run-loop`, `attack`, `die`. Godot reads `-loop` as "this animation repeats" and drops it from the name: the game plays `idle`, `walk` and so on.
- In the game the skeleton is below the node `character`, and the one mesh, `character_body`, below the skeleton.

## The player's arms: `characters/arms.glb`

What a player sees of their own body. The nodes are `right_fist` and `left_fist`, closed around a grip along the vertical axis, `left_cradle`, open under a handguard, and `forearm` and `upper_arm`, which the game stretches between the joints. Each hand has a child empty such as `right_fist_wrist` where the forearm ends. The game tints the material `shirt` like the shirt of the survivor.

## Worn gear: `gear/`

`helmet`, `cap`, `soft_vest`, `plate_vest`, `plate_carrier`, `chest_rig`, `backpack_small`, `backpack_medium`, `backpack_large`. Each is modelled on a standing character and exported with the start of its bone as the origin: the `head` bone for headwear, the `chest` bone for the rest.

## Weapons: `weapons/`

A weapon points to the front. Its origin is where the hand meets the top of the pistol grip. A rifle family is one file, and each part is a node the game shows when that part is fitted. A barrel node such as `barrel_415` has a child empty named `barrel_415_muzzle` at its muzzle, and a muzzle device is modelled with its rear face at the origin of its own node so the game can move it there.

The part nodes of `ak.glb`, `ar.glb` and `pistol.glb` are the `Model` values of the parts in the item catalogs in Core. The node `bolt` of a rifle and `slide` of the pistol run back with every shot, and `charging_handle` when a hand draws it: [MechanismSpec](../../src/KingdomZombies.Game/Guns/MechanismSpec.cs) says how far, and where the hands take hold.

The glass of an optic is the material `wpn_lens` on the side of the eye and `wpn_lens_red` on the other. The game makes both clear on a sight without magnification, whose body is therefore an open tube or frame, and shows an eyepiece in place of a scope.

`axe.glb`, `knife.glb`, `hammer.glb` and `bat.glb` are single models held by the handle at the origin.

## Items: `items/`

Small models for the things that lie in cells. The file name is the `Model` value of the item in the catalog.

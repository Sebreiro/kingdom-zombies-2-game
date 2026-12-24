# Roadmap

This is the one page that records progress. The owner asked for a plan that a later session can pick up, so it lists what is done and what is next. The other pages describe the game as it is.

## Continue the work

1. Read this page and [the host runs the world](../architecture/decisions/0005-host-runs-the-world.md).
2. Look at `git log` and `git status`.
3. Run the [gate](../workflow/checks.md#the-gate). Fix what fails before anything new.
4. Take the first step below that is not ticked. Tick it in the commit that finishes it.

A step is done when its tests pass in the gate and it is committed. To look at the game without playing it, use the [run arguments](../testing/engine-tests.md#run-the-game-for-a-check): they take a picture of any place, screen or moment.

## Done

### 1. Foundation

- [x] The design pages in this folder and the decision about the host
- [x] The bridge to Blender and the helpers for model scripts in `tools/blender`
- [x] Core: points and cells, the seeded random source
- [x] Core: item templates, items, grids of cells, slots, the stash with tabs

### 2. The camp

- [x] Core: the map, its cells, finding a path, generating trees, ruins and crates
- [x] Core: the building catalog, placing, building, upgrading, demolishing, damage
- [x] Core: survivors, their work in each building, carrying to the stash, food and beds
- [x] Core: trees with cuts, falling, logs
- [x] Core: the clock with day and night

### 3. Combat

- [x] Core: health by body part, bleeding, fractures, medicine, energy and water
- [x] Core: ammunition against armor
- [x] Core: rifles as trees of parts, their numbers, magazines, firing, wear and jams
- [x] Core: zombies, how they choose a target and break walls, the waves
- [x] Core: survivors defending, players taking over a survivor after death
- [x] Core: the catalogs of rifles, parts, ammunition, armor, rigs, backpacks, pouches, medicine, food

### 4. The session

- [x] Application: the session, commands, the four kinds of message, writing and reading them
- [x] Application: a player's copy of the world, and what it tells a screen: build options, whether a place is free

### 5. The game in Godot

- [x] The world: ground, sky and light by the clock, buildings, trees, survivors, zombies from the messages
- [x] The player: moving, stances, leaning, stamina, the weapon in the hands, firing, recoil, the torch
- [x] Using things: axe and trees, logs, crates, the build menu with a ghost on the grid
- [x] The heads-up display, the inventory, the stash, the modify screen, the building and survivor screens
- [x] Sounds made by code

### 6. Playing together

- [x] The main menu: host, join by address, the list of games on the network
- [x] Sending the messages and the commands over Godot's network layer; other players' bodies

### 7. Models

- [x] Buildings, three levels each
- [x] Trees, rocks, ruins, containers, items
- [x] Characters with animations, worn gear
- [x] Rifles with their parts, pistol, melee weapons
- [x] Models loaded by the game in place of the stand-in boxes

### 8. Finish

- [x] Engine tests for hosting, the second night and a guest joining
- [x] The pages made true: this folder, the layers page, the project READMEs
- [x] The gate green, the pull request ready for review

### 9. After the first version

- [x] Bullets that fly: speed, drag, drop, sights set to a distance, tracers, harm by the speed that is left
- [x] The end of the game: the camp is lost with its last survivor, and a screen says what it went through
- [x] An export preset for Windows and the page on [making a build](../workflow/export.md), so a friend gets a folder to start instead of the tools
- [x] Recoil on springs, moving bolts and slides, arms that reload and draw, empty cases, optics to look through
- [x] A stash that starts with some of every item

## Next

Nothing here is started. The order is a suggestion.

- [ ] Play a few nights with people and balance what they find: wave sizes, costs, how much the ruins hold, how hard a zombie hits.
- [ ] Saving a game and loading it again. The world is plain state in Core, and [layers](../architecture/layers.md#when-a-new-project-is-needed) says where the file code goes.
- [ ] Survivors that feel the weight they carry, and the armor's own speed penalty. Only players do today.
- [ ] Footsteps, voices and music. Every sound is made by code today.
- [ ] Zombies and survivors that show where they were hit.

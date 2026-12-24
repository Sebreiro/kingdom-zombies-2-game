# Roadmap

This is the one page that records progress. The owner asked for a plan that a later session can pick up, so it lists what is done and what is next. The other pages describe the game as it is.

## Continue the work

1. Read this page and [the host runs the world](../architecture/decisions/0005-host-runs-the-world.md).
2. Look at `git log` and `git status` on the branch `feature/camp-survival-game`.
3. Run the [gate](../workflow/checks.md#the-gate). Fix what fails before anything new.
4. Take the first step below that is not ticked. Tick it in the commit that finishes it.

A step is done when its tests pass in the gate and it is committed.

## Steps

### 1. Foundation

- [x] The design pages in this folder and the decision about the host
- [x] The bridge to Blender and the helpers for model scripts in `tools/blender`
- [ ] Core: points and cells, the seeded random source
- [ ] Core: item templates, items, grids of cells, slots, the stash with tabs

### 2. The camp

- [ ] Core: the map, its cells, finding a path, generating trees, ruins and crates
- [ ] Core: the building catalog, placing, building, upgrading, demolishing, damage
- [ ] Core: survivors, their work in each building, carrying to the stash, food and beds
- [ ] Core: trees with cuts, falling, logs
- [ ] Core: the clock with day and night

### 3. Combat

- [ ] Core: health by body part, bleeding, fractures, medicine, energy and water
- [ ] Core: ammunition against armor
- [ ] Core: rifles as trees of parts, their numbers, magazines, firing, wear and jams
- [ ] Core: zombies, how they choose a target and break walls, the waves
- [ ] Core: survivors defending, players taking over a survivor after death
- [ ] Core: the catalogs of rifles, parts, ammunition, armor, rigs, backpacks, pouches, medicine, food

### 4. The session

- [ ] Application: the session, commands, the four kinds of message, writing and reading them
- [ ] Application: what the screens show: build options, a weapon's numbers, an item's actions

### 5. The game in Godot

- [ ] The world: ground, sky and light by the clock, buildings, trees, survivors, zombies from the messages
- [ ] The player: moving, stances, leaning, stamina, the weapon in the hands, firing with traced bullets, recoil
- [ ] Using things: axe and trees, logs, crates, building sites, the build menu with a ghost on the grid
- [ ] The heads-up display, the inventory with dragging, the stash, the modify screen, the building and survivor screens
- [ ] Sounds made by code

### 6. Playing together

- [ ] The main menu: host, join by address, the list of games on the network
- [ ] Sending the messages and the commands over Godot's network layer; other players' bodies

### 7. Models

- [ ] Buildings, three levels each
- [ ] Trees, rocks, ruins, containers, items
- [ ] Characters with animations, worn gear
- [ ] Rifles with their parts, pistol, melee weapons
- [ ] Models loaded by the game in place of the stand-in boxes

### 8. Finish

- [ ] Balance over a few played nights; engine tests for hosting and joining
- [ ] The pages made true: this folder, the layers page, the project READMEs
- [ ] The gate green, the pull request ready for review

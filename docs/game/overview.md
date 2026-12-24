# Overview

KingdomZombies 2 is a first-person survival game for a few friends on one local network. It joins two kinds of game: a tactical shooter with a grid inventory, modular rifles, armor and body-part health, and a settlement builder where workers carry what they make to one stash.

Everything in it is original: the name, the rules, the numbers, the models and the code. The rifles are modelled on two real-world families, the AK pattern and the AR-15 pattern.

## The camp

A game starts at a campfire with three tents. Six survivors live there: each player controls one, and the rest work for the camp. The campfire is the main building. It has three levels, and each level opens new buildings, lets the other buildings reach that level and adds a feature of its own: see [camp and economy](camp.md).

The main building holds the stash: tabs of item cells, as many as are needed. Everything the camp owns is an item in it, wood and food as much as rifles. A building is paid for out of the stash.

## The day

- Survivors without a player work: lumberjacks fell trees, farmers grow food, scavengers search the ruins, craftsmen turn scrap into parts. Each carries the result to the stash.
- A player assigns survivors to buildings, places and upgrades buildings, and walls the camp in.
- A player can do the work too. An axe leaves a cut in the trunk where it lands; the tree falls after enough cuts and breaks into three logs, which are carried to the camp.
- The map holds ruins: houses, a fuel station, a checkpoint, wrecks. Their crates and cabinets hold gear, and the dead wander around them.

## The night

The first night is quiet. From the second night on, zombies come out of the dark at the edge of the map, more of them each night. They go for the camp, and where a wall or a tower stands in the way they tear it down. Every survivor defends: guards shoot from the towers, the others fight at the fire with what they carry.

## Death

A player who dies takes over one of the remaining survivors, chosen at random, with what that survivor carries. With no survivor left the camp is lost.

## Playing together

One player hosts and the others join over the local network, by a list of games found on the network or by address. A player who joins takes over a survivor. Everyone shares the camp and the stash; each has their own gear.

## Where the rules live

| Area | Code |
| --- | --- |
| Items, cells, stash | `Items/`, `Inventory/` in Core |
| Rifles, parts, ammunition, armor, health | `Weapons/`, `Ballistics/`, `Health/` in Core |
| Buildings, workers, trees | `Camp/`, `Survivors/`, `Forestry/` in Core |
| Zombies, waves, the clock | `Zombies/`, `DayCycle/` in Core |
| Commands, what a screen shows, what is sent to the other players | Application |
| What a player sees, hears and presses | Game |

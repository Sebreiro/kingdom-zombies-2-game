# 0005: The host runs the world

## Context

The game is played by a few friends on one local network. Its world is large for a shooter: a camp with an economy, workers who walk and carry, and a horde at night. [Decision 0001](0001-engine-free-layers.md) keeps the rules out of the engine, so they can be tested without it.

## Decision

- **The world is simulated in Core, on the host only**, in fixed ticks. That covers the camp, the survivors without a player, the zombies, every item and every health value.
- **The map is flat and positions are two numbers.** Buildings stand on a grid, and survivors and zombies find their way over that grid in Core. Engine physics moves only the body of the local player and flies their bullets.
- **A player sends commands** ("place this building", "I fired round 12", "round 12 hit that zombie's head after 80 metres") and the host applies them through the session. The machine of a player decides where that player stands and what a shot hits. The host believes it: the game is for friends, and it keeps aiming free of delay. It still works out the harm itself, from the round it saw fired and the distance flown, and lands a round only once.
- **The host sends the world back in four kinds of message**: the whole world once when a player joins, changes to buildings, trees and crates as they happen, the moving things many times a second, and to each player their own gear and health.
- **The host's own screen reads the same messages**, without the network in between. A world drawn wrong shows up when playing alone.
- **Messages are records in Application, written as JSON.** Game moves the bytes with Godot's network layer and nothing more.

## Consequences

- A rule is tested in Core without Godot and without a network. A message is tested in Application by writing and reading it.
- Game needs no project for networking: the transport is Godot's, and no rule is in it.
- A player's machine can lie about a position or a hit. That is accepted for a game among friends.
- Zombies and workers do not use engine physics or engine navigation. They cannot climb or be pushed, and the ground must stay flat.

## Alternatives turned down

- **Godot's synchronized nodes as the world state.** The rules would live in nodes, where no fast test reaches them.
- **Every machine simulates the same world from the same inputs.** One difference in physics between two machines breaks the game, and a late joiner needs the whole history.
- **A networking project of its own with sockets.** Godot already carries bytes between machines reliably.

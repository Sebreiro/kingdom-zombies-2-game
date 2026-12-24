# KingdomZombies.Application

Everything between the rules and the engine: play sessions, and the data a screen shows. No engine types.

## Belongs here

- A play session: creating the world, letting players join and leave, stepping it.
- Turning what the player wants into a change of the game state: the commands a player sends, and the router that applies them.
- What the host tells the players: the four kinds of message, and writing and reading them as bytes.
- A player's copy of the world, built from those messages, and what it lets a screen ask: what can be built, whether a place is free, which stores of items are in reach and where an item would fit.
- Screen data that has to be worked out from the game state, as plain values: the seconds until the next wave, the list of things the player can build. A Godot node formats, translates and draws it. A value Core already holds is passed on as it is, without a second type here.
- Interfaces for what the game needs from outside, such as storage. [Layers](../../docs/architecture/layers.md#when-a-new-project-is-needed) says where the implementation goes.

## Does not belong here

- Anything from Godot. If the code needs a node, a vector type or an input event, it is [Game](../KingdomZombies.Game/README.md).
- A rule of the game itself. That is [Core](../KingdomZombies.Core/README.md).

## References

`KingdomZombies.Core` only.

## Tests

[KingdomZombies.Application.Tests](../../tests/KingdomZombies.Application.Tests), one test file per type: see [writing tests](../../docs/testing/writing-tests.md).

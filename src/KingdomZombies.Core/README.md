# KingdomZombies.Core

The rules and the state of the game, with no engine. Given the same inputs, Core always produces the same world.

## Belongs here

- The state of the game world and the types it is made of.
- The rules that change that state: what happens in one simulation step.

## Does not belong here

- Anything from Godot.
- Files, the network, the system clock, random values without a seed. They arrive as inputs: time as simulation ticks, randomness as a seeded source, data as values.
- Starting or ending a session, and what a screen shows. That is [Application](../KingdomZombies.Application/README.md).

## References

No project and no package. [Layers](../../docs/architecture/layers.md#how-the-rules-are-enforced) lists the test and the banned API list that keep it so.

## Tests

[KingdomZombies.Core.Tests](../../tests/KingdomZombies.Core.Tests), one test file per type: see [writing tests](../../docs/testing/writing-tests.md).

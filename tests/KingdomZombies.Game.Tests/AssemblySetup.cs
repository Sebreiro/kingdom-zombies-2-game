using KingdomZombies.Game.Tests.Engine;
using Xunit;
using Xunit.Sdk;
using Xunit.v3;

// Every test here starts Godot on the same project folder, so they run one at a time, after one import.
[assembly: Parallelization(Mode = ParallelMode.None)]
[assembly: AssemblyFixture(typeof(GameProjectImport))]

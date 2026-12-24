using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Survivors;

namespace KingdomZombies.Core.Tests;

/// <summary>Small worlds for tests: an empty map with only the main building, and helpers to put things on it.</summary>
internal static class TestWorlds
{
    public static GameWorld Empty(ulong seed = 1)
    {
        GameWorld world = new(seed);
        world.Changes.Clear();
        return world;
    }

    public static Survivor AddSurvivor(GameWorld world, float x, float z, string? melee = null)
    {
        Survivor survivor = world.Survivors.Add(world.Camp.Main.Center + new MapPoint(x, z));
        if (melee is not null)
        {
            survivor.Equipment.TryEquip(world.Items.Create(melee), EquipmentSlot.Melee);
        }

        return survivor;
    }

    public static Building AddWorkplace(GameWorld world, BuildingKind kind, int cellX, int cellZ, Survivor worker)
    {
        Building building = world.Camp.PlaceFinished(kind, GameWorld.MainOrigin.Offset(cellX, cellZ), 0);
        building.AddWorker(worker.Id);
        worker.WorkplaceId = building.Id;
        return building;
    }

    public static void Run(GameSimulation simulation, float seconds)
    {
        int ticks = (int)(seconds / GameSimulation.TickSeconds);
        for (int tick = 0; tick < ticks; tick++)
        {
            simulation.Step();
        }
    }
}

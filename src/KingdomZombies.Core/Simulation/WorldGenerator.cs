using System;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Horde;
using KingdomZombies.Core.Loot;
using KingdomZombies.Core.Randomness;
using KingdomZombies.Core.Terrain;

namespace KingdomZombies.Core.Simulation;

/// <summary>
/// Makes the world of a new game from a seed: the camp in the middle, ruins with their containers and the zombies
/// that live in them, rocks, and forest around it all.
/// </summary>
public static class WorldGenerator
{
    private const float ClearingRadius = 22f;
    private const int Rocks = 140;
    private const int Border = 3;
    private const int NoiseBlock = 8;
    private const int NoiseSize = (WorldMap.Size / NoiseBlock) + 2;

    public static GameWorld Generate(ulong seed)
    {
        GameWorld world = new(seed);
        CampStart.Build(world);
        PlaceSites(world);
        PlaceRocks(world);
        PlantTrees(world);
        world.Changes.Clear();
        return world;
    }

    private static void PlaceSites(GameWorld world)
    {
        SeededRandom random = world.Random;
        foreach (SiteDefinition definition in SiteCatalog.Layout)
        {
            for (int attempt = 0; attempt < 80; attempt++)
            {
                int turns = random.NextInt(4);
                int width = turns % 2 == 0 ? definition.Width : definition.Depth;
                int depth = turns % 2 == 0 ? definition.Depth : definition.Width;
                MapPoint center = world.Camp.Main.Center + (MapPoint.FromAngle(random.Range(0f, MathF.Tau))
                    * random.Range(definition.Nearest, definition.Furthest));
                GridCell origin = new(
                    (int)MathF.Round((center.X / GridCell.Size) - (width / 2f)),
                    (int)MathF.Round((center.Z / GridCell.Size) - (depth / 2f)));
                if (IsFree(world.Map, origin, width, depth))
                {
                    PlaceSite(world, definition, origin, width, depth, turns);
                    break;
                }
            }
        }
    }

    private static bool IsFree(WorldMap map, GridCell origin, int width, int depth)
    {
        const int Margin = 2;
        for (int x = -Margin; x < width + Margin; x++)
        {
            for (int z = -Margin; z < depth + Margin; z++)
            {
                GridCell cell = origin.Offset(x, z);
                bool isInside = cell.X >= Border && cell.Z >= Border
                    && cell.X < WorldMap.Size - Border && cell.Z < WorldMap.Size - Border;
                if (!isInside || map.UseAt(cell) != CellUse.Free)
                {
                    return false;
                }
            }
        }

        return true;
    }

    private static void PlaceSite(GameWorld world, SiteDefinition definition, GridCell origin, int width, int depth, int turns)
    {
        RuinSite site = new(world.Ids.Next(), definition.Kind, origin, width, depth, turns, definition.Searches);
        world.Loot.AddSite(site);
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < depth; z++)
            {
                world.Map.Set(origin.Offset(x, z), CellUse.Ruin, site.Id);
            }
        }

        foreach (LootSpot spot in definition.Spots)
        {
            ContainerKind kind = Containers.Of(spot.Container);
            float angle = spot.Angle + (turns * MathF.PI / 2f);
            LootBox box = world.Loot.Add(kind.Model, site.ToMap(spot.X, spot.Z), angle, kind.Width, kind.Height);
            LootFiller.Fill(box, world.Items, world.Random);
        }

        Settle(world, definition, site);
    }

    // Puts the zombies that live in a ruin around it.
    private static void Settle(GameWorld world, SiteDefinition definition, RuinSite site)
    {
        SeededRandom random = world.Random;
        int count = random.NextInt(definition.MinimumZombies, definition.MaximumZombies + 1);
        float radius = Math.Max(site.Width, site.Depth);
        for (int index = 0; index < count; index++)
        {
            MapPoint place = site.Center
                + (MapPoint.FromAngle(random.Range(0f, MathF.Tau)) * random.Range(radius + 2f, radius + 9f));
            if (!world.Map.IsOpenTo(GridCell.At(place), Walker.Zombie))
            {
                continue;
            }

            ZombieKind kind = index == 0 && definition.Guardian is ZombieKind guardian
                ? guardian
                : random.Chance(0.15f) ? ZombieKind.Runner : ZombieKind.Walker;
            world.Horde.Spawn(world.Ids, kind, place, isWaveBorn: false).SiteId = site.Id;
        }
    }

    private static void PlaceRocks(GameWorld world)
    {
        SeededRandom random = world.Random;
        for (int index = 0; index < Rocks; index++)
        {
            GridCell cell = new(random.NextInt(Border, WorldMap.Size - Border), random.NextInt(Border, WorldMap.Size - Border));
            if (world.Map.UseAt(cell) == CellUse.Free && cell.Center.DistanceTo(world.Camp.Main.Center) > ClearingRadius)
            {
                world.Map.Set(cell, CellUse.Rock);
                world.AddRock(new RockSpot(cell.Center, random.NextInt(2), random.Range(0.7f, 1.4f), random.Range(0f, MathF.Tau)));
            }
        }
    }

    // Trees grow in patches: a coarse field of random numbers, smoothed, says how dense the forest is at each cell.
    private static void PlantTrees(GameWorld world)
    {
        SeededRandom random = world.Random;
        float[] noise = new float[NoiseSize * NoiseSize];
        for (int index = 0; index < noise.Length; index++)
        {
            noise[index] = random.NextFloat();
        }

        for (int x = 1; x < WorldMap.Size - 1; x++)
        {
            for (int z = 1; z < WorldMap.Size - 1; z++)
            {
                GridCell cell = new(x, z);
                float density = Density(noise, x, z);
                if (world.Map.UseAt(cell) != CellUse.Free || !random.Chance(0.01f + (0.15f * density * density))
                    || cell.Center.DistanceTo(world.Camp.Main.Center) < ClearingRadius || IsBesideRuin(world.Map, cell))
                {
                    continue;
                }

                MapPoint position = cell.Center + new MapPoint(random.Range(-0.5f, 0.5f), random.Range(-0.5f, 0.5f));
                int variant = density < 0.35f && random.Chance(0.6f) ? 2 : random.NextInt(2);
                world.Woods.Plant(cell, position, variant, random.Range(0.8f, 1.25f));
            }
        }
    }

    private static float Density(float[] noise, int x, int z)
    {
        float fx = x / (float)NoiseBlock;
        float fz = z / (float)NoiseBlock;
        int x0 = (int)fx;
        int z0 = (int)fz;
        float tx = fx - x0;
        float tz = fz - z0;
        float near = float.Lerp(noise[(z0 * NoiseSize) + x0], noise[(z0 * NoiseSize) + x0 + 1], tx);
        float far = float.Lerp(noise[((z0 + 1) * NoiseSize) + x0], noise[((z0 + 1) * NoiseSize) + x0 + 1], tx);
        return float.Lerp(near, far, tz);
    }

    private static bool IsBesideRuin(WorldMap map, GridCell cell)
    {
        for (int x = -1; x <= 1; x++)
        {
            for (int z = -1; z <= 1; z++)
            {
                if (map.UseAt(cell.Offset(x, z)) == CellUse.Ruin)
                {
                    return true;
                }
            }
        }

        return false;
    }
}

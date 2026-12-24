using System.Collections.Generic;

namespace KingdomZombies.Application.Messages;

/// <summary>
/// What is no longer as the players were told: buildings, trees, logs, loot boxes, stash tabs and survivors that
/// changed or went away, and what happened.
/// </summary>
public sealed record ChangesMessage : HostMessage
{
    public IReadOnlyList<BuildingData> Buildings { get; init; } = [];

    public IReadOnlyList<int> RemovedBuildings { get; init; } = [];

    public IReadOnlyList<TreeData> Trees { get; init; } = [];

    public IReadOnlyList<int> RemovedTrees { get; init; } = [];

    public IReadOnlyList<LogData> Logs { get; init; } = [];

    public IReadOnlyList<int> RemovedLogs { get; init; } = [];

    public IReadOnlyList<LootBoxData> Boxes { get; init; } = [];

    public IReadOnlyList<int> RemovedBoxes { get; init; } = [];

    public IReadOnlyList<StashTabData> StashTabs { get; init; } = [];

    public IReadOnlyList<SurvivorData> Survivors { get; init; } = [];

    public IReadOnlyList<int> RemovedSurvivors { get; init; } = [];

    public IReadOnlyList<EventData> Events { get; init; } = [];

    public IReadOnlyList<PlayerData>? Players { get; init; }

    public CampData? Camp { get; init; }

    [System.Text.Json.Serialization.JsonIgnore]
    public bool IsEmpty => Buildings.Count + RemovedBuildings.Count + Trees.Count + RemovedTrees.Count + Logs.Count
        + RemovedLogs.Count + Boxes.Count + RemovedBoxes.Count + StashTabs.Count + Survivors.Count
        + RemovedSurvivors.Count + Events.Count == 0 && Players is null && Camp is null;
}

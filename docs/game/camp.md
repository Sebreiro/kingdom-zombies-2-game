# Camp and economy

The exact costs, times and yields are data in `Camp/` in Core, in the building catalog. This page says what each building is for.

## The stash

The main building holds the stash. It is made of tabs of item cells, and a new tab appears when the others are full. Everything the camp owns lies in it as items: wood, scrap and food beside rifles and bandages. Workers put what they produce there, and a building or an upgrade is paid for from it.

A new camp starts with at least five of every item in the game, sorted into tabs by kind: supplies and tools, complete and loaded firearms, ammunition and magazines, weapon parts, armor and bags. Each round comes as five full stacks, and there is more of the wood, scrap, cloth, food and water that the first days use up ([CampStock](../../src/KingdomZombies.Core/Simulation/CampStock.cs)).

## The main building

The game calls it the camp center. It cannot be demolished.

| Level | Looks like | Opens | Adds |
| --- | --- | --- | --- |
| 1 | A campfire | Tent, lumber camp, farm, water collector, wall, gate, spike trap | The stash |
| 2 | A command post | Scavenger post, workshop, kitchen, infirmary, watchtower, radio tower | The alarm bell, which calls every survivor to arms at any hour. A survivor called to arms without a gun that fires takes one from the stash, and refills rounds from it |
| 3 | A stronghold | Armory | Two guard places on the building, with a longer range. A floodlight at night |

No building can be above the level of the main building.

## Buildings

Every building has three levels. A higher level works faster or holds more, and has more health.

| Building | Workers | What it does |
| --- | --- | --- |
| Tent | none | Beds: two, three and four by level |
| Lumber camp | Lumberjacks | Fell the trees around it and carry the logs to the stash as wood |
| Farm | Farmers | Grow food |
| Water collector | none | Puts water into the stash by itself |
| Scavenger post | Scavengers | Walk to ruins that are clear of zombies and bring back scrap and cloth, and by chance parts, gunpowder, canned food or loose rounds |
| Workshop | Craftsmen | Turn scrap and wood into parts, which higher levels cost, and make tools, vests and a chest rig |
| Kitchen | A cook | Saves a share of the food the camp eats at dawn |
| Infirmary | A medic | Makes bandages, and from level 2 splints and first-aid kits. Heals everyone near the main building while a medic works |
| Armory | A gunsmith | Makes ammunition from scrap and gunpowder |
| Watchtower | Guards | A guard on it shoots further and over the walls. A guard needs a gun. Zombies cannot reach who stands up there, a guard or a player who climbed up |
| Radio tower | none | Shortens the wait for new survivors |
| Wall | none | Stops zombies until they break it |
| Gate | none | A wall that survivors walk through |
| Spike trap | none | Hurts zombies that stand on it, and wears out |

A workshop, an infirmary and an armory make one recipe at a time, chosen on the building.

## Building

A player picks a building, turns it and puts it on the grid of two-metre cells. The cost leaves the stash at once. Survivors without other work build it, and a player can hammer at it too. An upgrade works the same way, and the building keeps working during it.

Demolishing returns half of what the current level cost.

## Survivors

- At dawn every survivor without a player eats two food and drinks one water from the stash. What is missing costs each of them health that dawn. A player eats and drinks what they carry.
- A new survivor arrives at dawn every four days, while a bed is free and the camp was fed. A radio tower shortens the wait to three, two and one day by its level.
- A survivor without a building to work in builds, mends damaged buildings, or waits at the fire.
- At night, and when the alarm bell rings, every survivor defends the camp: guards from their towers, the others near the main building. A survivor shoots when the weapon they carry has ammunition, and fights by hand otherwise.
- A player gives a survivor gear by putting it into the survivor's slots, the same slots a player has.

## Trees

An axe blow leaves a cut on the trunk at the place and height where it landed. A tree falls away from the last blow when its wood is cut through, and becomes three logs. A log is carried to the stash and counts as wood. A stump grows back into a tree after three days.

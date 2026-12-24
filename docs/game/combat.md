# Combat and gear

The numbers are data in Core: the item catalogs in `Items/Catalog/` and the rules in `Weapons/`, `Ballistics/` and `Health/`.

## Items and cells

Every item has a size in cells and a weight. A survivor wears and carries items in slots:

| Slot | Holds |
| --- | --- |
| Headwear | A helmet or a cap |
| Body armor | A soft vest or a plate vest |
| Rig | A chest rig, with pockets for magazines. A plate carrier is a rig with armor: it and body armor cannot be worn together |
| Backpack | The largest space |
| Pouch | A small case that stays with a player: when they die it moves to the survivor they take over |
| Pockets | Four cells |
| Two long weapons, a sidearm, a melee weapon | Rifles on the sling and the back, a pistol, an axe or a knife |

A rig, a backpack and a pouch have cells of their own, and items can be put inside items. Weight above 18 kg slows a player down and makes a sprint and a jump cost more stamina.

## Rifles and their parts

A rifle is a receiver with slots, and a part can have slots of its own: a handguard carries a foregrip and a light. The two families are the AK pattern and the AR-15 pattern, each with its variants in several calibres and barrel lengths.

Slots: barrel, handguard, muzzle, stock, pistol grip, magazine, rear sight, front sight, optic, side optic, foregrip, tactical device; the receiver cover on an AK; the upper and the charging handle on an AR.

Each part changes the numbers of the rifle: recoil, accuracy, muzzle velocity, how loud it is, weight, and ergonomics, which decide how fast the rifle comes up to the eye. A rifle fires only with its required parts in place.

A magazine is filled from loose rounds, and it fires the last round put in first, after the round in the chamber. A reload swaps the magazine for the fullest one that fits among everything carried; without one, loose rounds top up the magazine in the rifle. A rifle wears with use; a worn one jams, and the jam is cleared by hand.

## Ammunition and armor

A round has damage, penetration, damage to armor, speed and a chance to fragment in flesh. Each calibre has several rounds, from soft points that hurt flesh to armor-piercing ones.

A shot is a straight line from the muzzle, turned aside by the spread of the weapon. A round loses damage and penetration with distance, sooner when it leaves the barrel slowly.

Armor has a class up to 6, the body parts it covers and durability. Against a round, penetration well above the class goes through, one well below is stopped and bruises, and in between it is a matter of chance; each hit wears the armor, and worn armor stops less. Against a zombie's blow, the armor over the part takes a share of the harm, more for a higher class, and wears a little.

## Health

A survivor has seven body parts with health of their own: head, thorax, stomach, both arms and both legs. Losing the head or the thorax is death. Another part that is lost passes further damage on to the rest.

- **Bleeding**, light or heavy, drains health. A bandage stops a light bleed; a heavy one needs a stronger dressing.
- **A fracture** comes from a blow on an arm or a leg now and then. It slows the legs or shakes the aim until it is splinted.
- **Pain** from a fracture or a lost part reddens the view until a painkiller dulls it for a while.
- **Energy and water** of a player run down, and are restored by food and drink.
- A first-aid kit restores health, a surgical kit brings a lost part back with less health than before.

## Zombies

| Kind | What it is |
| --- | --- |
| Walker | Slow, and the most common |
| Runner | Fast and frail. From the third night |
| Brute | Huge, slow, and breaks walls quickly. From the fifth night |
| Armored | A dead soldier in a vest that stops weak rounds: aim for the head or bring rounds that pierce. From the sixth night |

A hit to the head counts several times. Zombies hear shots, and a suppressor shortens the distance at which they do. By day they stand around the ruins. At night they come for the camp in waves that grow each night.

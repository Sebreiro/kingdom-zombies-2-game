# Controls

The keys are input actions of the Godot project: [project.godot](../../src/KingdomZombies.Game/project.godot) holds them.

## Moving

| Key | Action |
| --- | --- |
| W A S D | Move |
| Mouse | Look |
| Shift | Sprint, while stamina lasts |
| Space | Jump |
| C | Crouch |
| X | Lie down |
| Q, E | Lean left, lean right |

## Fighting

| Key | Action |
| --- | --- |
| Left mouse button | Fire, or swing the melee weapon |
| Right mouse button | Aim |
| R | Reload with the fullest magazine in the rig or the pockets. A line says so when there is nothing to load |
| B | Change the fire mode |
| T | Clear a jam |
| Page Up, Page Down | Set the sights to a further or a nearer distance |
| 1, 2, 3, 4 | First long weapon, second long weapon, sidearm, melee weapon |
| L | Switch the light or laser on the weapon. Without one on the weapon, the torch from the pocket |

## The camp and the world

| Key | Action |
| --- | --- |
| F | Use what is in front: search a crate, pick up a log, open the screen of a building or of a survivor |
| Tab | The inventory. Near the camp center it shows the stash too |
| N | The build menu. Left button places, R turns, right button cancels |
| G | Put down the log being carried. Near the camp center it goes into the stash as wood |
| H | Ring or stop the alarm bell, from camp level 2 on |
| Esc | Close a screen or end placing a building; otherwise the pause screen, with the keys and the address friends join at |

## Screens

- **Inventory**: your gear on the left: the nine slots, the pockets, the cells of every container you wear, and the weight you carry. On the right is the one store in reach: the stash at the camp center with a button for each tab, a crate or a pile on the ground you opened with F, or the gear of a survivor you manage. A click takes an item and a click puts it down: on a cell, on a gear slot to wear it, or beside the panels to drop it on the ground. R or a right click turns the item in the hand, and the cells show green where it fits and red where it does not. Ctrl and a click sends an item to the other side at once. Pointing at an item shows what it is.
- **Item menu**: a right click on an item lists what can be done with it there. Medicine is used on a body part, food and water are eaten and drunk, a stack is split, a magazine is loaded from rounds or unloaded, a weapon or a tool is taken into the hands, a weapon is modified, and anything is dropped.
- **Modify**: the weapon turning, its numbers, whether it can fire, and its slots as a tree. A click on a slot lists the parts in reach that fit it. Choosing one fits it or swaps it for the part that is there, and Remove takes a part off. A part that comes off goes to the stash when you stand at it, otherwise into your gear.
- **Building**: opens with F on a building: its level, its health, its workers, its recipe, upgrade, demolish, and for a watchtower the way up.
- **Survivor**: opens with F on a survivor: who they are, their work, the buildings to send them to, and Manage gear, which opens the inventory with their gear on the right.
- **Build menu**: every building with its cost. One that the camp level does not allow yet is grey.

Esc takes one step back on every screen: it closes a menu, then puts back the item in the hand, then leaves Modify, then closes the screen.

## The end

A player who dies with nobody left to take over sees the camp from above, with a line that says so and a button to leave. They play again when a new survivor reaches the camp. When the last survivor dies the game is over for everyone: the screen shows the day, the zombies killed, the survivors buried and what each player killed, with the way back to the menu.

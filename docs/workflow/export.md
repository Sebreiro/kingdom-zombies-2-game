# Make a build

A build is the game as a folder that runs without Godot, the .NET SDK or this repository. It is for a friend who only wants to play.

## Once on a machine

Godot needs its export templates, for exactly the version of the editor. In the editor: Editor, then Manage Export Templates. Godot downloads them, or installs them from a `.tpz` file that is already on the machine. A Windows build needs only the four `windows_*_x86_64` files and `version.txt`.

## Export

From the repository root:

```sh
mkdir -p build/windows
godot-4 --headless --path src/KingdomZombies.Game --export-release "Windows Desktop"
```

Godot publishes the C# projects and packs the scenes and models. The preset is in [export_presets.cfg](../../src/KingdomZombies.Game/export_presets.cfg). Change it in the editor (Project, then Export), which writes the file in its own format.

The build lands in `build/windows`, which Git ignores:

- `KingdomZombies2.exe`: the engine with the scenes, models and settings inside.
- `data_KingdomZombies.Game_windows_x86_64`: the C# code and the .NET runtime. The exe does not start without this folder beside it.

## Check it

Start the build as a host and join it with a second copy, with the [run arguments](../testing/engine-tests.md#run-the-game-for-a-check):

```sh
build/windows/KingdomZombies2.exe -- --host --snap=host.png --snap-after=16 &
sleep 7
build/windows/KingdomZombies2.exe -- --join=127.0.0.1 --quit-on-world
```

The guest prints that the world is shown and ends. The host saves `host.png` beside the exe and ends: look at the picture, then delete it so it does not go to the friend.

## Give it to a friend

Zip what is in `build/windows` and send the file. The friend unpacks it anywhere and starts the exe.

- The exe is not signed. Windows can warn about an unknown publisher the first time: "More info", then "Run anyway".
- Windows asks about the firewall on the first start. The game needs the local network: the [README](../../README.md#play-with-friends) says how to host and join.
- Every player needs a build of the same commit. The messages between the machines change with the code, and the game does not check that two builds match.

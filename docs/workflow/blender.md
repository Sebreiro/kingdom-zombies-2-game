# Blender

An AI agent can work in a running Blender through [Blender MCP](https://projects.blender.org/lab/blender_mcp), the MCP server of Blender Lab. The agent reads the scene, runs Python in it, renders, takes screenshots and searches the Blender manual and the Python API. Use it to make and check the 3D models of the game.

The build, the tests and the gate do not use Blender. Skip this page unless you model.

## How it connects

```text
agent  <- MCP ->  blender-mcp  <- TCP on this machine ->  MCP add-on in Blender
```

- The **add-on** runs inside Blender and executes what it receives.
- **`blender-mcp`** is a Python program that the agent starts and stops. [.mcp.json](../../.mcp.json) holds the command and the release it is pinned to. Claude Code reads that file and asks once whether to trust the server. Another MCP client takes the same command in its own configuration.

Blender must be open, with the add-on's server running, before the agent calls a tool.

## Set up a machine

| Tool | Version | Notes |
| --- | --- | --- |
| [Blender](https://www.blender.org/download/) | 5.1 or newer | The add-on does not load in an older one |
| [uv](https://docs.astral.sh/uv/getting-started/installation/) | Current | Starts `blender-mcp` and supplies its Python. No Python is installed by hand |
| Git | Any | uv fetches `blender-mcp` from its Git repository |

1. Install uv. On Windows: `winget install --id astral-sh.uv -e --source winget`. Then open a new terminal and restart the agent's app, so that both find `uvx`.
2. Install the Python that uv runs, from a terminal of the operating system:

   ```sh
   uv python install
   ```

   On Windows, do not leave this to the first start of the server: see [Claude desktop app on Windows](#claude-desktop-app-on-windows).
3. In Blender, add the extensions repository `https://lab.blender.org/`, then install and enable the add-on named MCP. The Blender manual says [how to add a repository](https://docs.blender.org/manual/en/latest/editors/preferences/extensions.html#repositories), and [Blender Lab](https://www.blender.org/lab/mcp-server/) shows the whole installation.
4. Open the preferences of the add-on. It must say "Server is running". Auto Start is on by default; the button Start MCP Bridge Server starts the server by hand. Keep Host and Port at their defaults, because `blender-mcp` connects to those.
5. Start a new agent session in the repository and approve the server named `blender`.

## Check the setup

With Blender open, ask the agent: "List the objects in the open Blender scene." The answer names the objects in Blender's outliner.

## Things to know

- **The agent runs code in your Blender.** The tool `execute_blender_code` runs any Python with your rights, so it can change or delete anything in the open file. Save your work first. The add-on listens only on this machine, and it accepts code from every program on it.
- **The first start is slow.** uv downloads `blender-mcp` and its packages, which takes about half a minute. Later starts take a few seconds. If the agent reports that the server did not start in time, start the session again: the download is kept.
- **A minimized Blender does not redraw.** The screenshot tools then return the last frame Blender drew, not the scene as it is. Keep the window visible, or ask for a render, which works off-screen.
- **"Cannot connect to Blender".** Blender is closed, or the add-on's server is stopped: see step 4.

## From Blender to the game

A model goes into the game project as a binary glTF file (`.glb`), next to the scene that uses it. Godot imports that file by itself, so only the export needs Blender.

The game holds no model yet. The way below was tried from start to end with a model that does not move and with an animated character.

- **Scale and direction.** One unit is one metre, and the origin of a model is on the ground. A model faces -Y in Blender, which is +Z in Godot.
- **Export.** Build the model in its own collection and export that collection with Blender's glTF exporter, `bpy.ops.export_scene.gltf`: format `GLB`, Y up, and the model's own object as the origin of the file (`collection_center_mode="OBJECT_POSITION"`). Where the model stands in the Blender scene then does not matter.
- **Animations.** An animation is a Blender action on the armature. The exporter writes the active action and each action that is stashed on an NLA track, one animation per action.
- **Loops.** An action whose name ends in `-loop` loops in Godot, and Godot drops the ending: `walk-loop` plays as `walk`.
- **Check the options.** The API pages the MCP server searches can describe another Blender version. Ask the running Blender which options an operator has: `bpy.ops.export_scene.gltf.get_rna_type().properties`.
- **Import.** A test run imports a new model and writes its `.import` file: the [game project](../../src/KingdomZombies.Game/README.md#working-in-this-project) says what to commit.

## Claude desktop app on Windows

The Claude desktop app is a packaged Windows app. Windows redirects what the app and the programs it starts write under `AppData` into storage that belongs to the app. uv keeps its Python under `AppData` and links to it by its path, and that link points nowhere when the download happens inside the app. Step 2 downloads the Python from outside the app, into the real folder, where the app can read it.

If the server fails with "Missing expected target directory for Python minor version link", the download happened inside the app. Ask the agent to run `uv python uninstall --all`, which removes the redirected copy, then do step 2.

## Upgrade

Change the release tag in [.mcp.json](../../.mcp.json) to a newer [release of Blender MCP](https://projects.blender.org/lab/blender_mcp/releases), and update the add-on in Blender to the same release.

## Model scripts

The models of the game are made by Python scripts in [tools/blender/models](../../tools/blender/models), so a model can be made again or changed in a review. [Models](../game/models.md) lists the files and the names the game relies on.

```sh
uv run tools/blender/run_in_blender.py tools/blender/models/<script>.py
```

- [run_in_blender.py](../../tools/blender/run_in_blender.py) sends the script to the open Blender over the bridge of the add-on, the same one the MCP server uses. It needs Blender open and no agent.
- [kz.py](../../tools/blender/kz.py) holds what the scripts share: boxes, cylinders and roofs, flat-colour materials, `export`, which writes one collection as a `.glb` into the game project, and `preview`, which renders one collection to a picture outside the repository.
- A script builds each model in a collection of its own and leaves the rest of the scene alone, so scripts can run one after another in the same Blender.

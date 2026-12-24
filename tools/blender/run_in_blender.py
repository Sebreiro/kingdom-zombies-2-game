"""Runs Python files inside the open Blender, through the bridge of the MCP add-on.

Usage, from the repository root:

    uv run tools/blender/run_in_blender.py tools/blender/models/buildings.py [more.py ...]

Each file runs in the Blender that is open, with `REPO` set to the repository root and
`kz` (tools/blender/kz.py) importable. What a file stores in `result` is printed.
docs/workflow/blender.md describes the add-on and the bridge.
"""

import json
import os
import pathlib
import socket
import sys
import tempfile

HOST = "127.0.0.1"
PORT = 9876
TIMEOUT_SECONDS = 900.0
REPO = pathlib.Path(__file__).resolve().parents[2]
# Preview pictures are throwaway: they go to KZ_PREVIEW_DIR, or to a folder in the temp directory.
PREVIEW_DIR = pathlib.Path(
    os.environ.get("KZ_PREVIEW_DIR", pathlib.Path(tempfile.gettempdir()) / "kz_previews")).as_posix()

PRELUDE = """
import sys
import tempfile
REPO = {repo!r}
_tools = REPO + "/tools/blender"
if _tools not in sys.path:
    sys.path.insert(0, _tools)
import importlib, kz
importlib.reload(kz)
kz.REPO = REPO
kz.PREVIEW_DIR = {preview!r}
"""


def send(code: str) -> dict:
    """Sends code to the add-on and returns its answer: status, result, stdout and stderr."""
    request = json.dumps({"type": "execute", "code": code, "strict_json": False}) + "\0"
    with socket.create_connection((HOST, PORT), timeout=TIMEOUT_SECONDS) as connection:
        connection.sendall(request.encode("utf-8"))
        received = bytearray()
        while b"\0" not in received:
            chunk = connection.recv(65536)
            if not chunk:
                break
            received.extend(chunk)
    answer, _, _ = bytes(received).partition(b"\0")
    return json.loads(answer.decode("utf-8"))


def run_file(path: pathlib.Path) -> bool:
    code = PRELUDE.format(repo=REPO.as_posix(), preview=PREVIEW_DIR) + path.read_text(encoding="utf-8")
    answer = send(code)
    for stream in ("stdout", "stderr"):
        if answer.get(stream):
            print(answer[stream].rstrip())
    if answer.get("status") != "ok":
        print(f"FAILED {path.name}\n{answer.get('message', answer)}")
        return False
    print(f"ok {path.name}: {json.dumps(answer.get('result', {}))[:2000]}")
    return True


def main() -> int:
    if len(sys.argv) < 2:
        print(__doc__)
        return 2
    return 0 if all(run_file(pathlib.Path(argument)) for argument in sys.argv[1:]) else 1


if __name__ == "__main__":
    sys.exit(main())

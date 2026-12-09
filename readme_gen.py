"""Generated blocks for README.src.md (called by libs-Tools/readme-forge/forge_readme.py).

The ledger is read from the code (Settings.cs), so the store page always shows the defaults and ranges the DLL ships with.
"""
import os
import re

HERE = os.path.dirname(os.path.abspath(__file__))

RUNE_SEALS = {
    "ᛉ": "the name: the server's own restarter",
    "ᛞ": "what is new",
    "ᚾ": "what you need to know first",
    "ᛇ": "the restart",
    "ᚱ": "the warnings and the words",
    "ᚨ": "the status for the widget",
    "ᚹ": "Discord",
    "ᛃ": "the ledger of defaults",
    "ᚠ": "the toolbox",
    "ᚷ": "multiplayer",
    "ᛚ": "the settings",
    "ᛟ": "the credits",
}

LEDGER = [
    ("RestarterEnabled", "restarter on"),
    ("MaxUptimeHours", "restart after, hours up (0 = never)"),
    ("MaxMemoryGB", "restart at, GB of memory (0 = never)"),
    ("MemoryMinUptimeHours", "memory rule waits, hours up"),
    ("OnlyWhenEmpty", "wait for an empty server"),
    ("EmptyMinutes", "empty for, minutes"),
    ("MaxWaitHours", "stop waiting after, hours (0 = wait for ever)"),
    ("WarnMinutes", "warn at, minutes before"),
    ("MinUptimeMinutes", "never restart before, minutes up"),
    ("ExitCode", "exit code for the host"),
    ("WarningLanguage", "language of the warnings"),
]


def _binds():
    """key -> (default, min, max) for every setting bound in Settings.cs."""
    src = open(os.path.join(HERE, "Settings.cs"), encoding="utf-8-sig").read()
    out = {}
    for m in re.finditer(r'(?:S|F)\(cfg, sync, "[^"]+", "(\w+)", ("[^"]*"|[^,]+),(.*?)\);', src, re.S):
        rng = re.search(r',\s*([-0-9.]+)f,\s*([-0-9.]+)f\s*$', m.group(3))
        out[m.group(1)] = (m.group(2).strip(), rng.group(1) if rng else "", rng.group(2) if rng else "")
    for m in re.finditer(r'cfg\.Bind\("[^"]+", "(\w+)", ([^,]+),(.*?)\);', src, re.S):
        rng = re.search(r'AcceptableValueRange<\w+>\(([-0-9.]+)f?, ([-0-9.]+)f?\)', m.group(3))
        out.setdefault(m.group(1), (m.group(2).strip(), rng.group(1) if rng else "", rng.group(2) if rng else ""))
    return out


def _num(v):
    v = v.rstrip("f")
    try:
        f = float(v)
    except ValueError:
        return v.strip('"').replace("Words.Language.", "")
    return f"{int(f):,}" if f == int(f) else f"{f:g}"


def ledger(forge=None):
    binds = _binds()
    rows = ["| Dial | Setting | Default | Range |", "|---|---|---|---|"]
    for key, label in LEDGER:
        if key not in binds:
            raise SystemExit(f"readme_gen: {key} is not bound in Settings.cs")
        default, lo, hi = binds[key]
        shown = default if default in ("true", "false") else _num(default)
        rng = f"{_num(lo)} to {_num(hi)}" if lo else ("on / off" if default in ("true", "false") else "see the config")
        rows.append(f"| {label} | `{key}` | **{shown}** | {rng} |")
    return "\n".join(rows)

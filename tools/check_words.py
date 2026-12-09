r"""check_words.py: the 9L offline check for RebootyMcRealmface (gate step 2b).

The mod keeps its in-game words in Words.cs (a server-only mod: the admin picks one language, see 9L-LOCALIZATION.md and the
owner's 2026-12-08 choice). This reads that table and checks, per language and per message:
  - all ten languages are there (English plus the studio's nine) and no other;
  - every message is present and not empty, and not left in English in another language;
  - the minutes message carries exactly one {0}; the others carry no {0}; no stray braces anywhere (string.Format would throw).
Prints one line per failure, then "RESULT: PASS|FAIL, 0 failed of N checks". Exit 0 PASS, 1 FAIL.
"""
import os
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
SRC = os.path.join(HERE, "..", "Words.cs")
WANT = ["English", "German", "French", "Spanish", "Portuguese_Brazilian", "Russian", "Polish", "Chinese", "Korean", "Japanese"]
KEYS = ["WarnMinutes", "WarnOneMinute", "RestartingNow", "ShutdownMinutes", "ShutdownOneMinute", "ShuttingDownNow"]
POSTS = ["RestartPlanned", "RestartNow", "ShutdownPlanned", "ShutdownNow", "CalledOff", "Online", "SettingsChanged", "Test"]


def main():
    text = open(SRC, encoding="utf-8").read()
    cut = text.index("DiscordTable = new")
    row = r"\[Language\.(\w+)\] = new\[\] \{ (.*?) \},\n"
    rows, posts = dict(re.findall(row, text[:cut])), dict(re.findall(row, text[cut:]))
    checks, fails = 0, []

    def check(ok, what):
        nonlocal checks
        checks += 1
        if not ok:
            fails.append(what)

    check(sorted(rows) == sorted(WANT), f"languages: found {sorted(rows)}, want {sorted(WANT)}")
    english = None
    for lang in WANT:
        cells = re.findall(r'"((?:[^"\\]|\\.)*)"', rows.get(lang, ""))
        check(len(cells) == len(KEYS), f"{lang}: {len(cells)} messages, want {len(KEYS)}")
        if lang == "English":
            english = cells
        for i, key in enumerate(KEYS):
            s = cells[i] if i < len(cells) else ""
            check(s.strip() != "", f"{lang}.{key}: empty")
            check(lang == "English" or english is None or s != english[i], f"{lang}.{key}: still the English text")
            holes = s.count("{0}")
            check(holes == (1 if key.endswith("Minutes") else 0), f"{lang}.{key}: {holes} '{{0}}', want {1 if key.endswith('Minutes') else 0}")
            check(s.replace("{0}", "").count("{") == 0 and s.replace("{0}", "").count("}") == 0, f"{lang}.{key}: a stray brace")
    # the Discord posts: {0} the realm exactly once, {1} the time exactly once in the two 'planned' ones and nowhere else
    check(sorted(posts) == sorted(WANT), f"Discord languages: found {sorted(posts)}, want {sorted(WANT)}")
    english = re.findall(r'"((?:[^"\\]|\\.)*)"', posts.get("English", ""))
    for lang in WANT:
        cells = re.findall(r'"((?:[^"\\]|\\.)*)"', posts.get(lang, ""))
        check(len(cells) == len(POSTS), f"{lang}: {len(cells)} Discord posts, want {len(POSTS)}")
        for i, key in enumerate(POSTS):
            s = cells[i] if i < len(cells) else ""
            check(s.count("{0}") == 1, f"{lang}.{key}: the realm's name must be there once")
            check(s.count("{1}") == (1 if key.endswith("Planned") else 0), f"{lang}.{key}: wrong number of times")
            check(lang == "English" or i >= len(english) or s != english[i], f"{lang}.{key}: still the English text")
            rest = s.replace("{0}", "").replace("{1}", "")
            check("{" not in rest and "}" not in rest, f"{lang}.{key}: a stray brace")
    for f in fails:
        print("FAIL  " + f)
    line = f"{len(fails)} failed of {checks} checks ({len(WANT)} languages x {len(KEYS)} messages + {len(POSTS)} Discord posts)"
    print(f"{'PASS' if not fails else 'FAIL'}  9L words: {line}")   # a results line the design check can cite
    print(f"RESULT: {'PASS' if not fails else 'FAIL'}, {line}")
    return 0 if not fails else 1


if __name__ == "__main__":
    sys.exit(main())

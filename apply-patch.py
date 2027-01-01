#!/usr/bin/env python3
"""Apply (or undo) unified diff patch files, quickly and safely.

Examples:
    ./apply-patch.py fix.patch               # apply a patch
    ./apply-patch.py -R fix.patch            # undo a patch
    ./apply-patch.py -n fix.patch            # dry run (check only)
    ./apply-patch.py -b a.patch b.patch      # apply several, keeping .orig backups
    ./apply-patch.py -C /path/to/game x.patch

The whole patch is applied atomically: if any file or hunk fails, nothing is
changed. Hunks are matched by context, so they still apply if line numbers
have drifted a little. No external tools (git, patch) are required.
"""

import argparse
import ast
import os
import re
import shutil
import sys

HUNK_RE = re.compile(r"^@@ -(\d+)(?:,(\d+))? \+(\d+)(?:,(\d+))? @@")


def split_lines(text):
    """Split text into lines, keeping line endings."""
    if not text:
        return []
    parts = text.split("\n")
    lines = [p + "\n" for p in parts[:-1]]
    if parts[-1] != "":
        lines.append(parts[-1])
    return lines


def line_content(line):
    """Line without its trailing newline (and without CR of CRLF)."""
    if line.endswith("\r\n"):
        return line[:-2]
    if line.endswith("\n") or line.endswith("\r"):
        return line[:-1]
    return line


def newline_style(lines):
    for line in lines:
        if line.endswith("\r\n"):
            return "\r\n"
    return "\n"


def parse_path(raw, strip):
    raw = raw.rstrip("\r\n")
    if "\t" in raw:
        raw = raw.split("\t", 1)[0]
    raw = raw.strip()
    if raw.startswith('"') and raw.endswith('"'):
        try:
            raw = ast.literal_eval(raw)
        except Exception:
            pass
    if raw == "/dev/null":
        return None
    parts = [p for p in raw.split("/") if p not in ("", ".")]
    if strip is None:
        strip = 1 if parts and parts[0] in ("a", "b") else 0
    if strip > 0:
        if len(parts) <= strip:
            return raw
        parts = parts[strip:]
    return "/".join(parts)


def parse_patch(text, strip=None):
    """Return list of {old, new, hunks}"""
    lines = text.splitlines(keepends=True)
    files = []
    i = 0
    n = len(lines)
    while i < n:
        line = lines[i]
        if line.startswith("--- ") and i + 1 < n and lines[i + 1].startswith("+++ "):
            old_path = parse_path(line[4:], strip)
            new_path = parse_path(lines[i + 1][4:], strip)
            i += 2
            hunks = []
            while i < n:
                m = HUNK_RE.match(lines[i])
                if m:
                    old_start = int(m.group(1))
                    old_count = int(m.group(2)) if m.group(2) is not None else 1
                    new_start = int(m.group(3))
                    new_count = int(m.group(4)) if m.group(4) is not None else 1
                    i += 1
                    entries = []  # [tag, content, no_newline]
                    old_left, new_left = old_count, new_count
                    while i < n and (old_left > 0 or new_left > 0):
                        body = lines[i]
                        tag = body[:1]
                        content = line_content(body[1:])
                        if tag == " ":
                            entries.append([" ", content, False])
                            old_left -= 1
                            new_left -= 1
                        elif tag == "-":
                            entries.append(["-", content, False])
                            old_left -= 1
                        elif tag == "+":
                            entries.append(["+", content, False])
                            new_left -= 1
                        elif tag == "\n" or body.rstrip("\r\n") == "":
                            # Tolerate blank context lines missing their leading space.
                            entries.append([" ", "", False])
                            old_left -= 1
                            new_left -= 1
                        elif tag == "\\":
                            if entries:
                                entries[-1][2] = True
                        else:
                            raise ValueError("unexpected diff line: %r" % body)
                        i += 1
                    while i < n and lines[i].startswith("\\"):
                        if entries:
                            entries[-1][2] = True
                        i += 1
                    hunks.append((old_start, old_count, new_start, new_count, entries))
                    continue
                if lines[i].startswith("--- ") and i + 1 < n and lines[i + 1].startswith("+++ "):
                    break
                if lines[i].startswith("diff --git "):
                    break
                i += 1
            if hunks or old_path is None or new_path is None:
                files.append({"old": old_path, "new": new_path, "hunks": hunks})
        else:
            i += 1
    return files


def find_block(file_contents, pattern, expected, normalize):
    """Find pattern in file_contents; returns index or None."""
    m = len(pattern)
    total = len(file_contents)
    if m == 0:
        return max(0, min(expected, total))
    if m > total:
        return None
    if normalize:
        hay = [c.rstrip() for c in file_contents]
        needle = [c.rstrip() for c in pattern]
    else:
        hay = file_contents
        needle = pattern

    def matches(pos):
        if pos < 0 or pos + m > total:
            return False
        return hay[pos:pos + m] == needle

    expected = max(0, min(expected, total - m))
    if matches(expected):
        return expected
    for d in range(1, total + 1):
        if matches(expected + d):
            return expected + d
        if matches(expected - d):
            return expected - d
    return None


def apply_hunks(original, hunks, reverse=False):
    """Apply hunks to original text. Raises ValueError on mismatch."""
    file_lines = split_lines(original)
    contents = [line_content(l) for l in file_lines]
    eol = newline_style(file_lines)
    delta = 0

    for hunk_no, (os_, oc, ns, nc, entries) in enumerate(hunks, 1):
        if reverse:
            old_start, old_count, new_start, new_count = ns, nc, os_, oc
            swap = {"+": "-", "-": "+", " ": " "}
            entries = [[swap[tag], content, nonl] for tag, content, nonl in entries]
        else:
            old_start, old_count, new_start, new_count = os_, oc, ns, nc

        old_pat = [content for tag, content, _ in entries if tag in (" ", "-")]
        if len(old_pat) != old_count:
            raise ValueError("hunk %d: malformed (old line count mismatch)" % hunk_no)

        expected = (old_start - 1 if old_count > 0 else old_start) + delta
        idx = find_block(contents, old_pat, expected, normalize=False)
        if idx is None:
            idx = find_block(contents, old_pat, expected, normalize=True)
        if idx is None:
            raise ValueError(
                "hunk %d does not match (expected near line %d)"
                % (hunk_no, old_start)
            )

        replacement = []
        src_pos = idx
        for tag, content, nonl in entries:
            if tag == " ":
                replacement.append(file_lines[src_pos])
                src_pos += 1
            elif tag == "-":
                src_pos += 1
            elif tag == "+":
                replacement.append(content if nonl else content + eol)

        file_lines[idx:idx + old_count] = replacement
        contents[idx:idx + old_count] = [line_content(l) for l in replacement]
        delta += len(replacement) - old_count

    return "".join(file_lines)


def resolve_under(root, rel):
    full = os.path.realpath(os.path.join(root, rel))
    root_real = os.path.realpath(root)
    if full != root_real and not full.startswith(root_real + os.sep):
        raise ValueError("path escapes project root: %s" % rel)
    return full


def main(argv=None):
    ap = argparse.ArgumentParser(
        description="Apply/undo unified diff patch files without needing git or patch."
    )
    ap.add_argument("patches", nargs="+", help="patch file(s) to apply")
    ap.add_argument("-C", "--root", default=".", help="project root (default: current directory)")
    ap.add_argument("-n", "--dry-run", "--check", action="store_true",
                    help="check whether patches apply, without writing anything")
    ap.add_argument("-R", "--reverse", action="store_true",
                    help="undo the patch instead of applying it")
    ap.add_argument("-b", "--backup", action="store_true",
                    help="save a .orig copy of each changed file")
    ap.add_argument("-p", "--strip", type=int, default=None,
                    help="strip N leading path components (default: auto, 1 for a/ b/ diffs)")
    ap.add_argument("-q", "--quiet", action="store_true", help="only print errors and the final summary")
    args = ap.parse_args(argv)

    root = os.path.abspath(args.root)
    if not os.path.isdir(root):
        print("error: project root not found: %s" % root, file=sys.stderr)
        return 2

    # Virtual filesystem: relpath -> new content (None = delete).
    vfs = {}
    existed = {}

    def read_current(rel):
        if rel in vfs:
            return vfs[rel]
        full = resolve_under(root, rel)
        if os.path.isfile(full):
            with open(full, "r", encoding="utf-8", newline="") as f:
                return f.read()
        return None

    for patch_path in args.patches:
        if not os.path.isfile(patch_path):
            print("error: patch file not found: %s" % patch_path, file=sys.stderr)
            return 2
        with open(patch_path, "r", encoding="utf-8", errors="replace", newline="") as f:
            patch_text = f.read()
        try:
            entries = parse_patch(patch_text, args.strip)
        except ValueError as e:
            print("error: %s: %s" % (patch_path, e), file=sys.stderr)
            return 1
        if not entries:
            print("error: %s: no unified diff found" % patch_path, file=sys.stderr)
            return 1

        patch_ok = True
        pending = {}
        for ent in entries:
            old_rel, new_rel = ent["old"], ent["new"]
            if args.reverse:
                old_rel, new_rel = new_rel, old_rel
            target_rel = new_rel if new_rel is not None else old_rel
            try:
                target_full = resolve_under(root, target_rel)
            except ValueError as e:
                print("error: %s: %s" % (patch_path, e), file=sys.stderr)
                return 1

            if old_rel is None:
                original = ""
                action = "create"
            else:
                original = read_current(old_rel)
                if original is None:
                    print("error: %s: file not found: %s" % (patch_path, old_rel),
                          file=sys.stderr)
                    patch_ok = False
                    break
                action = "delete" if new_rel is None else "modify"

            try:
                result = apply_hunks(original, ent["hunks"], reverse=args.reverse)
            except ValueError as e:
                print("error: %s: %s: %s" % (patch_path, old_rel or new_rel, e),
                      file=sys.stderr)
                patch_ok = False
                break

            if new_rel is None and result != "":
                print("error: %s: %s: file is not empty after removal" % (patch_path, old_rel),
                      file=sys.stderr)
                patch_ok = False
                break

            rel_key = os.path.normpath(target_rel)
            pending[rel_key] = (new_rel is None, result, action)

        if not patch_ok:
            print("Aborted: no changes were written.", file=sys.stderr)
            return 1

        for rel_key, (is_delete, result, action) in pending.items():
            if rel_key not in existed:
                existed[rel_key] = os.path.isfile(resolve_under(root, rel_key))
            vfs[rel_key] = None if is_delete else result
            label = "delete" if is_delete else ("create" if action == "create" else "modify")
            if not args.quiet:
                print("%-9s %s" % (label, rel_key))

    if not vfs:
        print("Nothing to do (already applied or patch has no file changes).")
        return 0

    total_files = len(vfs)
    if args.dry_run:
        print("Dry run OK: %d file(s) would be %s." %
              (total_files, "reverted" if args.reverse else "patched"))
        return 0

    # Write phase.
    backup_paths = []
    try:
        for rel_key, result in vfs.items():
            full = resolve_under(root, rel_key)
            if args.backup and existed.get(rel_key) and full not in backup_paths:
                shutil.copy2(full, full + ".orig")
                backup_paths.append(full)
        for rel_key, result in vfs.items():
            full = resolve_under(root, rel_key)
            if result is None:
                if os.path.exists(full):
                    os.remove(full)
            else:
                os.makedirs(os.path.dirname(full), exist_ok=True)
                with open(full, "w", encoding="utf-8", newline="") as f:
                    f.write(result)
    except OSError as e:
        print("error while writing: %s" % e, file=sys.stderr)
        return 1

    print("%s %d file(s) from %d patch(es)%s." % (
        "Reverted" if args.reverse else "Applied",
        total_files,
        len(args.patches),
        " (backups saved as .orig)" if args.backup else "",
    ))
    return 0


if __name__ == "__main__":
    sys.exit(main())

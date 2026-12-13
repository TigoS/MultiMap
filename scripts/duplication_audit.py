import os
import re
from collections import defaultdict

ROOT = r'C:\Users\tigra\source\repos\TigoS\MultiMap'
EXCLUDED_DIRS = {'bin', 'obj', '.git'}


def scan(root, name):
    files = []
    for dirpath, dirnames, filenames in os.walk(root):
        dirnames[:] = [d for d in dirnames if d not in EXCLUDED_DIRS]
        for filename in filenames:
            if filename.endswith('.cs'):
                files.append(os.path.join(dirpath, filename))
    files.sort()

    line_counts = []
    normalized_by_file = {}
    for path in files:
        text = open(path, 'r', encoding='utf-8-sig').read()
        # Strip line/block comments while preserving line structure.
        text = re.sub(r'/\*.*?\*/', lambda m: '\n' * m.group(0).count('\n'), text, flags=re.S)
        lines = []
        for raw in text.splitlines():
            line = re.sub(r'//.*$', '', raw)
            line = re.sub(r'"(?:\\.|[^"\\])*"', '"<STRING>"', line)
            line = re.sub(r"'(?:\\.|[^'\\])*'", "'<CHAR>'", line)
            line = line.strip()
            if line:
                lines.append(line)
        normalized_by_file[path] = lines
        line_counts.append(len(lines))

    print(f'{name}: {len(files)} C# files, {sum(line_counts)} normalized nonblank lines')

    for window in (6, 8, 12):
        positions = defaultdict(list)
        for path, lines in normalized_by_file.items():
            if len(lines) < window:
                continue
            for i in range(len(lines) - window + 1):
                block = tuple(lines[i:i + window])
                positions[block].append((path, i))

        repeated = {}
        covered = set()
        for block, locs in positions.items():
            unique_locations = set(locs)
            locations_across_files = {(os.path.relpath(p, ROOT), i) for p, i in unique_locations}
            if len(unique_locations) < 2:
                continue
            covered.update(locs)
            repeated[block] = sorted(locations_across_files)

        duplicated_lines = len(covered)
        total_lines = sum(line_counts)
        print(f'  >= {window}-line exact normalized window: {len(repeated)} repeated blocks, {duplicated_lines}/{total_lines} normalized lines covered ({duplicated_lines / total_lines * 100:.2f}% window coverage)')

        top = sorted(repeated.items(), key=lambda item: len(item[1]), reverse=True)[:10]
        for block, locs in top:
            preview = ' '.join(block[:3])
            print(f'    {len(locs)} locations: {preview[:100]}')

scan(os.path.join(ROOT, 'MultiMap'), 'MultiMap production library')
scan(ROOT, 'Repository C# sources')

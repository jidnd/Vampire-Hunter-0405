"""Restore main-project LFS pointers, verifying original SHA-256 and size before replacement."""
from pathlib import Path
import argparse
import concurrent.futures
import hashlib
import json
import os
import re
import shutil
import time
import urllib.parse
import urllib.request

ROOT = Path(__file__).resolve().parents[1]
ASSETS = ROOT / 'VampireHunter_Demo_Independent/Assets'
OUT = ROOT / 'VampireHunter_Demo_Independent/Evidence/six-fixes-20261116'
HEADER = b'version https://git-lfs.github.com/spec/v1'


def sha(path):
    h = hashlib.sha256()
    with path.open('rb') as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b''):
            h.update(block)
    return h.hexdigest()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--all-assets', action='store_true', help='Explicitly restore the entire main Assets tree, beyond 04/05 dependencies')
    args = parser.parse_args()
    stage_assets = ROOT / 'Validation/Crypt/Assets'
    required = {p.relative_to(stage_assets) for p in stage_assets.rglob('*') if p.is_file()}
    OUT.mkdir(parents=True, exist_ok=True)
    groups = {}
    for path in ASSETS.rglob('*'):
        if not path.is_file() or path.is_symlink() or path.stat().st_size > 1024:
            continue
        if not args.all_assets and path.relative_to(ASSETS) not in required:
            continue
        pointer = path.read_bytes()
        if not pointer.startswith(HEADER):
            continue
        oid = re.search(rb'oid sha256:([0-9a-f]{64})', pointer)[1].decode()
        size = int(re.search(rb'size (\d+)', pointer)[1])
        groups.setdefault((oid, size), []).append((path, pointer))
    if not groups:
        print('No unresolved LFS pointers in the selected scope; previous evidence preserved.', flush=True)
        return 0
    (OUT / 'pending-lfs.json').write_text(json.dumps([
        {'sha256': oid, 'bytes': size, 'paths': [p.relative_to(ROOT).as_posix() for p, _ in rows]}
        for (oid, size), rows in groups.items()], indent=2), encoding='utf-8')
    # Existing restored copies are preferable to another download. Skip caches and backups.
    sizes = {size for _, size in groups}
    local = {}
    for folder in ['Validation', 'Assets', 'Archive', 'VampireHunter_Demo_Independent/Assets']:
        for base, dirs, files in os.walk(ROOT / folder):
            dirs[:] = [d for d in dirs if d not in ['Library', 'Temp', 'Logs', '.git', 'Builds']]
            for name in files:
                p = Path(base) / name
                if p.is_symlink() or p.stat().st_size not in sizes:
                    continue
                digest = sha(p)
                if (digest, p.stat().st_size) in groups:
                    local[digest] = p
    print('Pending pointers:', sum(map(len, groups.values())), 'unique objects:', len(groups),
          'available locally:', len(local), flush=True)

    def restore(item):
        (oid, size), rows = item
        primary, pointer = rows[0]
        temporary = primary.with_name(primary.name + '.restore.part')
        try:
            if oid in local:
                shutil.copyfile(local[oid], temporary)
                origin = 'local verified copy'
            else:
                rel = primary.relative_to(ROOT).as_posix()
                url = 'https://media.githubusercontent.com/media/JeremiahTaorong/Vampire-Hunter/main/' + urllib.parse.quote(rel, safe='/')
                for attempt in range(3):
                    try:
                        with urllib.request.urlopen(url, timeout=45) as source, temporary.open('wb') as target:
                            shutil.copyfileobj(source, target, 1024 * 1024)
                        break
                    except Exception:
                        if attempt == 2:
                            raise
                        time.sleep(attempt + 1)
                origin = 'existing GitHub repository'
            if temporary.stat().st_size != size or sha(temporary) != oid:
                raise ValueError('Original LFS size / SHA-256 mismatch')
            for path, original in rows:
                if path.read_bytes() != original:
                    raise ValueError('Pointer changed during restoration: ' + str(path))
                backup = OUT / 'lfs-pointers' / (path.relative_to(ASSETS).as_posix() + '.txt')
                backup.parent.mkdir(parents=True, exist_ok=True)
                backup.write_bytes(original)
                if path == primary:
                    os.replace(temporary, path)
                else:
                    shutil.copyfile(primary, path)
                if path.stat().st_size != size or sha(path) != oid:
                    raise ValueError('Restored file verification failed')
            return {'sha256': oid, 'bytes': size, 'status': 'restored', 'origin': origin,
                    'paths': [p.relative_to(ROOT).as_posix() for p, _ in rows]}
        except Exception as error:
            return {'sha256': oid, 'status': 'failed', 'error': str(error),
                    'paths': [p.relative_to(ROOT).as_posix() for p, _ in rows]}
        finally:
            if temporary.exists():
                temporary.unlink()

    results = []
    with concurrent.futures.ThreadPoolExecutor(max_workers=6) as pool:
        for result in pool.map(restore, groups.items()):
            results.append(result)
            (OUT / 'restored-lfs.json').write_text(json.dumps(results, indent=2), encoding='utf-8')
            if len(results) % 20 == 0 or result['status'] == 'failed':
                print('Processed', len(results), '/', len(groups), result['status'], flush=True)
    failures = sum(r['status'] == 'failed' for r in results)
    print('Finished:', len(results) - failures, 'verified objects;', failures, 'failures', flush=True)
    return 1 if failures else 0


if __name__ == '__main__':
    raise SystemExit(main())

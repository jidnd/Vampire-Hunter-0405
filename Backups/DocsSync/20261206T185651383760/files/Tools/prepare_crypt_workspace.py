"""Restore only verified existing LFS dependencies; stage the Crypt validation project."""
from pathlib import Path
import concurrent.futures, hashlib, json, re, shutil, urllib.request, urllib.parse

ROOT = Path(__file__).resolve().parents[1]
SOURCE = ROOT / 'VampireHunter_Demo_Independent'
STAGE = ROOT / 'Validation/Crypt'
EVIDENCE = SOURCE / 'Evidence/crypt-20261108'

def restore(rel):
    path = ROOT / rel
    data = path.read_bytes()
    if not data.startswith(b'version https://git-lfs.github.com/spec/v1'):
        return {'path': rel, 'status': 'present'}
    fields = dict(line.split(' ', 1) for line in data.decode().splitlines())
    url = 'https://media.githubusercontent.com/media/JeremiahTaorong/Vampire-Hunter/main/' + urllib.parse.quote(rel, safe='/')
    with urllib.request.urlopen(url, timeout=120) as response:
        payload = response.read()
    if len(payload) != int(fields['size']) or hashlib.sha256(payload).hexdigest() != fields['oid'].split(':')[1]:
        raise ValueError('LFS digest mismatch: ' + rel)
    backup = EVIDENCE / 'lfs-pointers' / (fields['oid'].split(':')[1] + '.txt')
    backup.parent.mkdir(parents=True, exist_ok=True)
    backup.write_bytes(data)
    path.write_bytes(payload)
    return {'path': rel, 'status': 'restored', 'size': len(payload), 'sha256': hashlib.sha256(payload).hexdigest()}

def copy_asset(rel):
    src, dst = SOURCE / rel, STAGE / rel
    dst.parent.mkdir(parents=True, exist_ok=True)
    shutil.copy2(src, dst)
    meta = src.with_name(src.name + '.meta')
    if meta.exists():
        shutil.copy2(meta, dst.with_name(dst.name + '.meta'))

def main():
    import sys
    deps = (SOURCE / 'Assets/Shared/PlayerMotion/dependencies.txt').read_text().splitlines()
    index = {}
    for meta in (SOURCE / 'Assets').rglob('*.meta'):
        match = re.search(r'^guid: ([0-9a-f]{32})', meta.read_text(encoding='utf-8', errors='ignore'), re.M)
        if match:
            index[match[1]] = meta.with_suffix('').relative_to(SOURCE).as_posix()
    pending = ['Assets/Demo/Characters/NPC/Villager/NPC_Villager_Gesture.prefab']
    visited = set(deps)
    while pending:
        rel = pending.pop()
        if rel in visited or not (SOURCE / rel).is_file():
            continue
        visited.add(rel)
        if Path(rel).suffix in ['.prefab','.mat','.controller','.anim','.asset','.mask','.shadergraph']:
            data = (SOURCE / rel).read_text(encoding='utf-8', errors='ignore')
            for guid in re.findall(r'guid: ([0-9a-f]{32})', data):
                if guid in index:
                    pending.append(index[guid])
    deps = sorted(visited)
    images = ['Art_Direction/Prologue_Dark_Fog_Concept_20261028.png', 'Evidence/zombie-integration-20261107/pursuit-gameplay.png']
    EVIDENCE.mkdir(parents=True, exist_ok=True)
    if '--restore' in sys.argv:
        paths = ['VampireHunter_Demo_Independent/' + p for p in deps + images]
        with concurrent.futures.ThreadPoolExecutor(max_workers=6) as pool:
            results = list(pool.map(restore, paths))
        (EVIDENCE / 'restored-assets.json').write_text(json.dumps(results, indent=2), encoding='utf-8')
        print('Verified LFS restoration:', sum(r['status'] == 'restored' for r in results))
    for rel in deps:
        copy_asset(rel)
    for folder in ['Assets/Demo/Scripts', 'Assets/Demo/Characters/Hunter/Integration', 'Assets/Shared/PlayerMotion/Runtime', 'Assets/Crypt', 'Assets/Demo/ThirdParty/SkyshinVolumeFog/Runtime']:
        base = SOURCE / folder
        if base.exists():
            for p in base.rglob('*'):
                if p.is_file():
                    copy_asset(p.relative_to(SOURCE))
    for p in (SOURCE / 'ProjectSettings').glob('*'):
        if p.is_file():
            dst = STAGE / 'ProjectSettings' / p.name
            dst.parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(p, dst)
    packages = STAGE / 'Packages'
    packages.mkdir(parents=True, exist_ok=True)
    manifest = json.loads((SOURCE / 'Packages/manifest.json').read_text())
    manifest['dependencies'] = {k:v for k,v in manifest['dependencies'].items() if k.startswith('com.unity.modules.') or k in ['com.unity.ai.navigation', 'com.unity.render-pipelines.universal', 'com.unity.test-framework', 'com.unity.ugui']}
    (packages / 'manifest.json').write_text(json.dumps(manifest, indent=2))
    print('Staged validation project:', STAGE)

if __name__ == '__main__':
    main()

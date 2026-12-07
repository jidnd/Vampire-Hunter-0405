"""Record the exact local source/package and test results for this scoped change."""
from pathlib import Path
import difflib
import hashlib
import json
import re

EVIDENCE = Path(__file__).resolve().parent
PROJECT = EVIDENCE.parent.parent
ROOT = PROJECT.parent
BACKUP = ROOT / 'Backups/CryptOperationFixes_20261130'

def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def record(path, relative_to):
    return {'path': path.relative_to(relative_to).as_posix(), 'bytes': path.stat().st_size, 'sha256': sha(path)}

old = json.loads((BACKUP / 'manifest.json').read_text(encoding='utf-8-sig'))
diff = []
changed = []
for item in old:
    path = ROOT / item['path']
    if sha(path).lower() != item['sha256'].lower():
        changed.append(item['path'])
        before = (BACKUP / 'files' / item['path']).read_text(encoding='utf-8-sig').splitlines(True)
        after = path.read_text(encoding='utf-8-sig').splitlines(True)
        diff.extend(difflib.unified_diff(before, after, 'before/'+item['path'], 'after/'+item['path']))
(EVIDENCE / 'source-changes.diff').write_text(''.join(diff), encoding='utf-8')
added = [
    'Assets/Crypt/Runtime/CryptChapter.Persistence.cs',
    'Assets/Crypt/Runtime/CryptChapter.Session.cs',
    'Assets/Crypt/Editor/CryptOperationVerification.cs',
]
source = [ROOT / p for p in changed]
source += [PROJECT / (p+suffix) for p in added for suffix in ('', '.meta')]
(EVIDENCE / 'source-manifest.json').write_text(json.dumps([record(p, ROOT) for p in source], indent=2)+'\n', encoding='utf-8')

baseline = json.loads((PROJECT / 'Evidence/crypt-visual-fixes-20261123/source-manifest.json').read_text())
world = [item for item in baseline if item['path'].startswith('Assets/Crypt/Generated/')]
world_changed = [item['path'] for item in world if not (PROJECT/item['path']).is_file() or sha(PROJECT/item['path']) != item['sha256']]
(EVIDENCE / 'world-consistency.json').write_text(json.dumps({'baseline': 'crypt-visual-fixes-20261123/source-manifest.json', 'checked': len(world), 'changed': world_changed}, indent=2)+'\n')
assert not world_changed, world_changed

package = PROJECT / 'Builds/CryptOperations_20261130'
files = [p for p in package.rglob('*') if p.is_file() and 'PlayFrom04Save' not in p.parts]
(EVIDENCE / 'package-manifest.json').write_text(json.dumps([record(p, package) for p in sorted(files)], indent=2)+'\n', encoding='utf-8')

results = {}
for name in ('playmode-operations.txt', 'playmode.txt', 'build-player-development.txt', 'packaged/packaged-effects.txt'):
    content = (EVIDENCE/name).read_text(encoding='utf-8-sig')
    results[name] = {'pass': len(re.findall(r'^PASS ', content, re.M)), 'fail': len(re.findall(r'^FAIL ', content, re.M)), 'text': content if 'build-player' in name else ''}
    assert 'FAIL ' not in content, name
    if name.startswith('playmode'):
        assert 'Exit=0' in content, name
(EVIDENCE / 'results-summary.json').write_text(json.dumps(results, indent=2)+'\n', encoding='utf-8')
print(json.dumps({'results': results, 'world_files_unchanged': len(world), 'changed_source_files': len(source), 'package_files': len(files)}, indent=2))

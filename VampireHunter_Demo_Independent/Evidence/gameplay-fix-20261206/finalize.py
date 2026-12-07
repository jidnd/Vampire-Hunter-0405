from pathlib import Path
import difflib
import hashlib
import json
import shutil

ROOT = Path(__file__).resolve().parents[3]
PROJECT = ROOT / 'VampireHunter_Demo_Independent'
EVIDENCE = Path(__file__).resolve().parent
BACKUP = ROOT / 'Backups/CryptGameplayFix_20261206'


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def entry(path, base):
    return {'path': path.relative_to(base).as_posix(), 'bytes': path.stat().st_size, 'sha256': sha(path)}


def write(name, value):
    (EVIDENCE / name).write_text(json.dumps(value, indent=2), encoding='utf-8')


originals = json.loads((BACKUP / 'manifest.json').read_text(encoding='utf-8'))
restored, diff = [], []
for item in originals:
    path = ROOT / item['path']
    before = BACKUP / 'files' / item['path']
    if '/ProjectSettings/' in item['path']:
        if sha(path) != item['sha256']:
            generated = EVIDENCE / 'build-generated' / item['path']
            generated.parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(path, generated)
            shutil.copy2(before, path)
            restored.append(item['path'])
    else:
        diff.extend(difflib.unified_diff(before.read_text(encoding='utf-8-sig').splitlines(True),
                                       path.read_text(encoding='utf-8-sig').splitlines(True),
                                       fromfile='before/' + item['path'], tofile='after/' + item['path']))
(EVIDENCE / 'changes.diff').write_text(''.join(diff), encoding='utf-8')
write('build-settings-restored.json', {'restored': restored, 'all_settings_match_before': all(
    sha(ROOT / i['path']) == i['sha256'] for i in originals if '/ProjectSettings/' in i['path'])})

prior = PROJECT / 'Evidence/crypt-new-motion-20261206'
old = json.loads((prior / 'source-manifest.json').read_text(encoding='utf-8'))['files']
changed = [i['path'] for i in old if not (ROOT / i['path']).exists() or sha(ROOT / i['path']) != i['sha256']]
old_package = PROJECT / 'Builds/CryptNewMotion_20261206'
old_files = json.loads((prior / 'package-manifest.json').read_text(encoding='utf-8'))
package_changes = [i['path'] for i in old_files if not (old_package / i['path']).exists() or sha(old_package / i['path']) != i['sha256']]
scene = 'VampireHunter_Demo_Independent/Assets/Crypt/Generated/Crypt_04_05.unity'
baseline = next(i for i in old if i['path'] == scene)
consistency = {'previous_source_files_checked': len(old), 'changed_existing': changed,
               'previous_package_files_checked': len(old_files), 'previous_package_changes': package_changes,
               'scene_unchanged': sha(ROOT / scene) == baseline['sha256']}
assert len(changed) == 3 and not package_changes and consistency['scene_unchanged'], consistency
write('consistency.json', consistency)
paths = changed + ['VampireHunter_Demo_Independent/Assets/Crypt/Editor/CryptGameplayFixVerification.cs',
                   'VampireHunter_Demo_Independent/Assets/Crypt/Editor/CryptGameplayFixVerification.cs.meta']
write('source-manifest.json', {'origin_commit': '03741ed73c16193057a36b09813604dc133231d5',
                               'files': [entry(ROOT / p, ROOT) for p in paths], 'scene': entry(ROOT / scene, ROOT)})
package = PROJECT / 'Builds/CryptGameplayFix_20261206'
write('package-manifest.json', [entry(p, package) for p in sorted(package.rglob('*')) if p.is_file()])
log = (EVIDENCE / 'unity-build.log').read_text(encoding='utf-8', errors='replace')
warnings = list(dict.fromkeys(line for line in log.splitlines() if 'warning CS' in line or line.startswith('Renderer at index')))
(EVIDENCE / 'build-warnings.txt').write_text('Build summary: see build-player.txt. Log excerpts (duplicates collapsed):\n' + '\n'.join(warnings), encoding='utf-8')
summary = {}
for file, count in [('targeted.txt', 29), ('integration/playmode.txt', 55), ('packaged/packaged-effects.txt', 12)]:
    lines = (EVIDENCE / file).read_text(encoding='utf-8').splitlines()
    summary[file] = {'pass': sum(s.startswith('PASS ') for s in lines), 'fail': sum(s.startswith('FAIL ') for s in lines)}
    assert summary[file] == {'pass': count, 'fail': 0}, summary
write('validation-summary.json', summary)
print(json.dumps({'validation': summary, 'consistency': consistency}, indent=2))

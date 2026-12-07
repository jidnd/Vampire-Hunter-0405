from pathlib import Path
import difflib
import hashlib
import json
import shutil

ROOT = Path(__file__).resolve().parents[3]
PROJECT = ROOT / 'VampireHunter_Demo_Independent'
HERE = Path(__file__).resolve().parent
BACKUP = ROOT / 'Backups/CryptSceneFix_20261206'


def sha(path):
    with path.open('rb') as source:
        digest = hashlib.sha256()
        for block in iter(lambda: source.read(1024 * 1024), b''):
            digest.update(block)
    return digest.hexdigest()


def entry(path, base):
    return {'path': path.relative_to(base).as_posix(), 'bytes': path.stat().st_size, 'sha256': sha(path)}


def write(name, value):
    (HERE / name).write_text(json.dumps(value, indent=2), encoding='utf-8')


print('Restoring build-generated project settings...', flush=True)
originals = json.loads((BACKUP / 'manifest.json').read_text(encoding='utf-8'))
restored, diff = [], []
for item in originals:
    path = ROOT / item['path']
    before = BACKUP / 'files' / item['path']
    if '/ProjectSettings/' in item['path']:
        if sha(path) != item['sha256']:
            generated = HERE / 'build-generated' / item['path']
            generated.parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(path, generated)
            shutil.copy2(before, path)
            restored.append(item['path'])
    else:
        diff.extend(difflib.unified_diff(before.read_text(encoding='utf-8-sig').splitlines(True),
                                       path.read_text(encoding='utf-8-sig').splitlines(True),
                                       fromfile='before/' + item['path'], tofile='after/' + item['path']))
(HERE / 'changes.diff').write_text(''.join(diff), encoding='utf-8')
write('build-settings-restored.json', {'restored': restored, 'all_settings_match_before': all(
    sha(ROOT / i['path']) == i['sha256'] for i in originals if '/ProjectSettings/' in i['path'])})

baseline = json.loads((PROJECT / 'Evidence/crypt-new-motion-20261206/source-manifest.json').read_text(encoding='utf-8'))['files']
prior = json.loads((PROJECT / 'Evidence/gameplay-fix-20261206/source-manifest.json').read_text(encoding='utf-8'))['files']
expected = {i['path']: i for i in baseline}
expected.update({i['path']: i for i in prior})
changed = [name for name, item in expected.items() if sha(ROOT / name) != item['sha256']]
allowed = ['VampireHunter_Demo_Independent/Assets/Crypt/Runtime/CryptChapter.cs',
           'VampireHunter_Demo_Independent/Assets/Crypt/Runtime/CryptCombatDriver.cs',
           'VampireHunter_Demo_Independent/Assets/Crypt/Editor/CryptGameplayFixVerification.cs']
assert set(changed) == set(allowed), changed
world_manifest = json.loads((PROJECT / 'Evidence/crypt-visual-fixes-20261123/source-manifest.json').read_text(encoding='utf-8'))
world = [i for i in world_manifest if i['path'].startswith('Assets/Crypt/Generated/') and not i['path'].endswith('.unity')]
world_changes = [i['path'] for i in world if sha(PROJECT / i['path']) != i['sha256']]
print('Checking previous delivered package...', flush=True)
old_package = PROJECT / 'Builds/CryptGameplayFix_20261206'
old_files = json.loads((PROJECT / 'Evidence/gameplay-fix-20261206/package-manifest.json').read_text(encoding='utf-8'))
package_changes = [i['path'] for i in old_files if sha(old_package / i['path']) != i['sha256']]
scene = 'VampireHunter_Demo_Independent/Assets/Crypt/Generated/Crypt_04_05.unity'
consistency = {'previous_source_files_checked': len(expected), 'changed_existing': changed,
               'generated_world_assets_checked': len(world), 'generated_world_changes': world_changes,
               'scene_unchanged': sha(ROOT / scene) == expected[scene]['sha256'],
               'previous_package_files_checked': len(old_files), 'previous_package_changes': package_changes}
assert not world_changes and not package_changes and consistency['scene_unchanged'], consistency
write('consistency.json', consistency)
added = ['VampireHunter_Demo_Independent/Assets/Crypt/Runtime/CryptCameraVisibility.cs',
         'VampireHunter_Demo_Independent/Assets/Crypt/Editor/CryptSceneFixVerification.cs']
files = changed + added + [path + '.meta' for path in added]
write('source-manifest.json', {'origin_commit': '03741ed73c16193057a36b09813604dc133231d5',
                               'files': [entry(ROOT / p, ROOT) for p in files], 'scene': entry(ROOT / scene, ROOT)})
print('Recording new package and validation results...', flush=True)
package = PROJECT / 'Builds/CryptSceneFix_20261206'
write('package-manifest.json', [entry(p, package) for p in sorted(package.rglob('*')) if p.is_file()])
log = (HERE / 'unity-build.log').read_text(encoding='utf-8', errors='replace')
warnings = list(dict.fromkeys(line for line in log.splitlines() if 'warning CS' in line or line.startswith('Renderer at index')))
(HERE / 'build-warnings.txt').write_text('Build summary: see build-player.txt. Duplicated warning excerpts collapsed.\n' + '\n'.join(warnings), encoding='utf-8')
summary = {}
for file, count in [('targeted.txt', 33), ('gameplay-regression/targeted.txt', 29), ('integration/playmode.txt', 55), ('packaged/packaged-effects.txt', 12)]:
    lines = (HERE / file).read_text(encoding='utf-8').splitlines()
    summary[file] = {'pass': sum(line.startswith('PASS ') for line in lines), 'fail': sum(line.startswith('FAIL ') for line in lines)}
    assert summary[file] == {'pass': count, 'fail': 0}, summary
write('validation-summary.json', summary)
print(json.dumps({'validation': summary, 'consistency': consistency}, indent=2), flush=True)

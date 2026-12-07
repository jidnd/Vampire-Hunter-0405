from pathlib import Path
import hashlib,json,difflib,re

HERE=Path(__file__).resolve().parent
PROJECT=HERE.parent.parent
ROOT=PROJECT.parent
BACKUP=ROOT/'Backups/CryptNewMotion_20261206'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def info(p):return {'path':p.relative_to(ROOT).as_posix(),'bytes':p.stat().st_size,'sha256':sha(p)}
original=json.loads((BACKUP/'manifest.json').read_text())
changed=[];patch=[]
for item in original:
    p=ROOT/item['path']
    if sha(p)!=item['sha256']:
        changed.append(p)
        patch.extend(difflib.unified_diff((BACKUP/'files'/item['path']).read_text(encoding='utf-8-sig').splitlines(True),p.read_text(encoding='utf-8-sig').splitlines(True),'before/'+item['path'],'after/'+item['path']))
(HERE/'existing-changes.diff').write_text(''.join(patch),encoding='utf-8')
imported=json.loads((HERE/'import-manifest.json').read_text())
import_changes=[x['path'] for x in imported['files'] if sha(ROOT/x['path'])!=x['sha256']]
new=[PROJECT/x for x in ['Assets/Crypt/Runtime/CryptCombatDriver.cs','Assets/Crypt/Runtime/CryptCombatReceiver.cs','Assets/Crypt/Editor/CryptCombatIntegration.cs','Assets/Crypt/Editor/CryptNewMotionVerification.cs']]
sources=set(changed+[ROOT/x['path'] for x in imported['files']]+new+[Path(str(p)+'.meta') for p in new])
(HERE/'source-manifest.json').write_text(json.dumps({'origin_commit':imported['commit'],'changed_existing':[p.relative_to(ROOT).as_posix() for p in changed],'imported_adaptations':import_changes,'files':[info(p) for p in sorted(sources)]},indent=2)+'\n')
baseline=json.loads((PROJECT/'Evidence/crypt-visual-fixes-20261123/source-manifest.json').read_text())
world=[x for x in baseline if x['path'].startswith('Assets/Crypt/Generated/') and not x['path'].endswith('.unity')]
drift=[x['path'] for x in world if sha(PROJECT/x['path'])!=x['sha256']]
(HERE/'world-assets.json').write_text(json.dumps({'checked':len(world),'changed':drift,'scene':'Actor, components and collision layers updated in the existing scene; map generation not run.'},indent=2)+'\n')
assert not drift,drift
results=(HERE/'playmode.txt').read_text(encoding='utf-8')
assert 'Exit=0' in results and 'FAIL ' not in results
effects=(HERE/'packaged/packaged-effects.txt').read_text(encoding='utf-8')
assert 'FAIL ' not in effects
package=PROJECT/'Builds/CryptNewMotion_20261206'
files=[p for p in package.rglob('*') if p.is_file() and 'PlayFrom04Save' not in p.parts]
(HERE/'package-manifest.json').write_text(json.dumps([{'path':p.relative_to(package).as_posix(),'bytes':p.stat().st_size,'sha256':sha(p)} for p in sorted(files)],indent=2)+'\n')
print(json.dumps({'playmode_pass':len(re.findall('^PASS ',results,re.M)),'packaged_pass':len(re.findall('^PASS ',effects,re.M)),'changed_existing':len(changed),'imports':len(imported['files']),'adapted_imports':import_changes,'world_assets_unchanged':len(world),'package_files':len(files)},indent=2))

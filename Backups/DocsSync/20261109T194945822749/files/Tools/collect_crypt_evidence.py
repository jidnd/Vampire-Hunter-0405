"""Collect the tested Crypt scene and its Unity-generated GUIDs without moving source assets."""
from pathlib import Path
import difflib, hashlib, json, shutil

ROOT=Path(__file__).resolve().parents[1]
SOURCE=ROOT/'VampireHunter_Demo_Independent'
STAGE=ROOT/'Validation/Crypt'
OUT=SOURCE/'Evidence/crypt-feedback-20261108'

def copy_file(src,dst):
    dst.parent.mkdir(parents=True,exist_ok=True)
    shutil.copy2(src,dst)

def main():
    report=(STAGE/'Evidence/crypt-feedback-20261108/playmode.txt').read_text(encoding='utf-8')
    if 'Exit=0' not in report or '\nFAIL ' in report:
        raise ValueError('Refusing to collect a failed run')
    for source in (STAGE/'Assets/Crypt/Generated').rglob('*'):
        if source.is_file():copy_file(source,SOURCE/source.relative_to(STAGE))
    for source in (STAGE/'Assets/Crypt').rglob('*.meta'):
        target=SOURCE/source.relative_to(STAGE)
        if target.exists() and source.read_bytes()!=target.read_bytes():
            raise ValueError('Existing source GUID differs: '+str(target))
        copy_file(source,target)
    for rel in ['Assets/Crypt.meta','Assets/Demo/Scripts/DemoChapterHooks.cs.meta']:
        copy_file(STAGE/rel,SOURCE/rel)
    for source in (STAGE/'Evidence/crypt-feedback-20261108').glob('*'):
        if source.is_file():copy_file(source,OUT/source.name)
    patches=[]
    paths=['Assets/Demo/Scripts/DemoMovement.cs','Assets/Demo/Scripts/DemoChapterHooks.cs','Assets/Demo/Scripts/DemoHealth.cs','Assets/Demo/Scripts/DemoEnemy.cs','Assets/Demo/Characters/Hunter/Integration/HunterGameplayAnimator.cs']
    records=[]
    for rel in paths:
        before=OUT/'before'/Path(rel).name
        after=SOURCE/rel
        patches.extend(difflib.unified_diff(before.read_text(encoding='utf-8').splitlines(True),after.read_text(encoding='utf-8').splitlines(True),fromfile='before/'+rel,tofile='after/'+rel))
        records.append(dict(path=rel,before_sha256=hashlib.sha256(before.read_bytes()).hexdigest(),after_sha256=hashlib.sha256(after.read_bytes()).hexdigest()))
    for p in (SOURCE/'Assets/Crypt').rglob('*'):
        if p.is_file():records.append(dict(path=p.relative_to(SOURCE).as_posix(),sha256=hashlib.sha256(p.read_bytes()).hexdigest()))
    (OUT/'shared-runtime.diff').write_text(''.join(patches),encoding='utf-8')
    (OUT/'implementation-manifest.json').write_text(json.dumps(records,indent=2),encoding='utf-8')
    print('Collected',sum(line.startswith('PASS ') for line in report.splitlines()),'passing checks and scene assets.')

if __name__=='__main__':main()

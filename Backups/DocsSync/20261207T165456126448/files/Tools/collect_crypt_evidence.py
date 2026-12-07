"""Collect the tested Crypt scene and its Unity-generated GUIDs without moving source assets."""
from pathlib import Path
import argparse, difflib, hashlib, json, re, shutil

ROOT=Path(__file__).resolve().parents[1]
SOURCE=ROOT/'VampireHunter_Demo_Independent'
STAGE=ROOT/'Validation/Crypt'

def copy_file(src,dst):
    dst.parent.mkdir(parents=True,exist_ok=True)
    shutil.copy2(src,dst)

def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--evidence',default='crypt-feedback-20261108')
    args=parser.parse_args()
    if Path(args.evidence).name!=args.evidence or args.evidence in ['.','..']:
        raise ValueError('Evidence must be a directory name')
    OUT=SOURCE/'Evidence'/args.evidence
    stage_evidence=STAGE/'Evidence'/args.evidence
    report=(stage_evidence/'playmode.txt').read_text(encoding='utf-8')
    if 'Exit=0' not in report or '\nFAIL ' in report:
        raise ValueError('Refusing to collect a failed run')
    build=(stage_evidence/'build-player.txt').read_text(encoding='utf-8')
    if not build.startswith('Succeeded\nErrors=0\n'):
        raise ValueError('Refusing to collect an unsuccessful player build')
    # A code-only rebuild can otherwise silently package an older generated scene.
    indicator_meta=(STAGE/'Assets/Crypt/Runtime/CryptTargetIndicator.cs.meta').read_text(encoding='utf-8')
    indicator_guid=next(line.split(': ',1)[1] for line in indicator_meta.splitlines() if line.startswith('guid: '))
    scene=(STAGE/'Assets/Crypt/Generated/Crypt_04_05.unity').read_text(encoding='utf-8')
    if 'guid: '+indicator_guid not in scene:
        raise ValueError('Generated scene is stale: selected-target indicator is missing')
    profile=(STAGE/'Assets/Crypt/Generated/CryptVolume.asset').read_text(encoding='utf-8')
    if re.search(r'(?m)^  - \{fileID: 0\}',profile):
        raise ValueError('Post-processing profile contains missing component references')
    for source in (STAGE/'Assets/Crypt/Generated').rglob('*'):
        if source.is_file():copy_file(source,SOURCE/source.relative_to(STAGE))
    for source in (STAGE/'Assets/Crypt').rglob('*.meta'):
        target=SOURCE/source.relative_to(STAGE)
        if target.exists() and source.read_bytes()!=target.read_bytes():
            raise ValueError('Existing source GUID differs: '+str(target))
        copy_file(source,target)
    for rel in ['Assets/Crypt.meta','Assets/Demo/Scripts/DemoChapterHooks.cs.meta']:
        copy_file(STAGE/rel,SOURCE/rel)
    for source in stage_evidence.glob('*'):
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

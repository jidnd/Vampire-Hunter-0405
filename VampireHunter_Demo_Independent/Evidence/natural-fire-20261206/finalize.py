# -*- coding: utf-8 -*-
"""Finalize only after Unity and the actual WindowsPlayer checks succeed."""
from pathlib import Path
import datetime
import difflib
import hashlib
import json
import shutil

EV=Path(__file__).resolve().parent
PROJECT=EV.parents[1]
ROOT=PROJECT.parent
BACKUP=ROOT/'Backups/CryptNaturalFire_20261206'
BUILD=PROJECT/'Builds/CryptNaturalFire_20261206'

def read(path): return path.read_text(encoding='utf-8')
def sha(path): return hashlib.sha256(path.read_bytes()).hexdigest()
def save(path,data): path.write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')

summary={}
for label,path,count in [('editor',EV/'after/review.txt',24),('player',EV/'packaged/packaged-effects.txt',22)]:
    text=read(path); passed=sum(line.startswith('PASS ') for line in text.splitlines())
    assert passed==count and not any(line.startswith('FAIL ') for line in text.splitlines()),(label,passed,text)
    if label=='editor': assert 'RuntimeErrors=0' in text and 'Exit=0' in text
    summary[label]={'passed':passed,'failed':0,'result':path.relative_to(EV).as_posix()}
assert json.loads(read(EV/'packaged/exit.json'))['exit']==0
for file in ['04-reading-area.png','05-brazier.png','05-brazier-later.png','05-brazier-close.png']:
    assert (EV/'packaged/images'/file).stat().st_size>10000,file
result=read(EV/'build-player.txt');assert result.startswith('Succeeded\nErrors=0\n'),result
warnings=int(result.split('Warnings=')[1].splitlines()[0]);summary['build']={'errors':0,'warnings':warnings}
summary['total']=46;summary['run_at']=datetime.datetime.now(datetime.timezone(datetime.timedelta(hours=8))).isoformat()
save(EV/'validation-summary.json',summary)

backup=json.loads(read(BACKUP/'manifest.json'))['files']; restored=[]
for item in backup:
    if '/ProjectSettings/' in item['path'] and sha(ROOT/item['path'])!=item['sha256']:
        target=ROOT/item['path'];restored.append({'path':item['path'],'build_sha256':sha(target),'restored_sha256':item['sha256']})
        shutil.copy2(BACKUP/'files'/item['path'],target)
if restored or not (EV/'build-settings-restored.json').exists():save(EV/'build-settings-restored.json',{'restored':restored})

geometry=[i for i in backup if '/Assets/Crypt/Art/' in i['path'] and not i['path'].endswith(('BL_SoftEmber.mat','BL_TaperedFlame.mat'))]
assert all(sha(ROOT/i['path'])==i['sha256'] for i in geometry)
save(EV/'preserved-art.json',{'unchanged_files':len(geometry)})
atlas=PROJECT/'Assets/Viking Village/Textures/Effects/ParticleFlamesSheet.png'
save(EV/'flame-source.json',{'source':atlas.relative_to(ROOT).as_posix(),'sha256':sha(atlas),'frames':32,'grid':[8,4],'license':'Existing Viking Village terms; no change to source or license; not claimed as CC0.'})

(BUILD/'Play_From04.cmd').write_bytes(b'@echo off\r\ncd /d "%~dp0"\r\nstart "" "%~dp0VampireHunter_Crypt.exe" --crypt-review-session "%~dp0PlayFrom04Save"\r\n')
(BUILD/'README.txt').write_text('04/05 fire refinement - 2026-12-06\nRun Play_From04.cmd for a separate playtest save. Keep the complete folder together.\n32-frame authored flame detail, restrained glow, smaller embers; original gameplay and assets preserved.\nWASD move, mouse look, left click attack, R combo, right mouse guard, Space dodge, F draw/sheath, E investigate, Q Blood Burst, 1/2 healing, Esc menu.\n',encoding='utf-8')

report='''# 04/05 火盆火焰自然度调整

2026-12-06，Asia/Taipei。按用户“黄色光团”反馈调整九处火盆，完成后提供新 WindowsPlayer 的实际相机画面。[授权与范围](../../../Docs/03_Management/Review_Evidence/CRYPT_NATURAL_FIRE_20261206.md)。仅独立 Demo，Testing；正式系统批准 0/13、T01–T16 不变。

## 改动

- 将白色渐变亮片替换为仓库现有 Viking Village 的 8×4、32 帧火焰动画，保留橙红色纹理、细长火舌和暗部；URP 使用帧间插值。
- 火焰发射率 28→5/秒，寿命 0.35–0.7→1.1–1.5秒，速度 0.25–0.6→0.025–0.055米/秒。长形火舌在盆内交叠燃烧，渐隐结束，不再收缩为漂浮黄点。
- 火焰材质增益从黄色 HDR `(3,1.8,0.85)` 改为中性 `(1.15,1.15,1.15)`，直接保留原动画的温度层次。火星尺寸 0.015–0.03→0.006–0.012米。
- 局部火光向房间内偏移0.25米，04/05基准强度分别1.1/1.4，降低火盆后石柱的过曝。

原火盆和阅读台模型、Voss E阅读、碰撞、导航、战斗和存档规则保留。连续应用两次确认不重复生成。共享火焰原图与既有素材许可不变，不将 Viking 素材记为 CC0。[火焰来源与校验值](flame-source.json)、[原美术资源保留审计](preserved-art.json)、[核心数据前](core-before.txt)/[后](core-after.txt)。

## 实际画面

以下四张来自本轮真实 WindowsPlayer 的章节和轨道相机，不含原生 HUD，不是生成式图片：

- [04 阅读区](packaged/images/04-reading-area.png)
- [05 火盆近景](packaged/images/05-brazier-close.png)
- [05 火盆整体](packaged/images/05-brazier.png) · [0.45秒后](packaged/images/05-brazier-later.png)

旧版对照：[04 原黄色光团](before/04-reading-area.png)、[05 原黄色光团](before/05-iron-brazier.png)。这两张复用上一轮相同场景的实际运行截图。另保留本轮编辑器运行图于 after/。

## 验证与边界

- Windows Unity 2022.3.62f3 / URP 14.0.12 / D3D11，RTX 5060 Laptop GPU。
- [24项 Editor/Play Mode检查](after/review.txt)通过：模型与材质、原E调查、两关路径、动画图集、细长低速火舌及运行错误检查。
- [同帧火焰开关像素检查](flame-pixel-check.txt)与[0.45秒动态轮廓检查](flame-animation-check.txt)确认火焰实际可见且轮廓在变化。
- [22项真实WindowsPlayer检查](packaged/packaged-effects.txt)通过，包括图集动画、帧间插值与打包着色器；[退出码](packaged/exit.json)为0。
- [Windows构建](build-player.txt)成功，0错误 / WARNINGS警告；共46项通过。文档一致性另由 docs_workflow check 验证。

本轮只调美术特效，未重复整套战斗回归；保留的互动与路径已在专项中实测。没有声称完整实体键鼠通关、长期性能或用户外观验收完成。

[从04开始试玩](../../Builds/CryptNaturalFire_20261206/Play_From04.cmd)，独立试玩存档位于新包目录，旧包及旧存档保留。场景仍为 Assets/Crypt/Generated/Crypt_04_05.unity。

恢复：[1170文件修改前快照](../../../Backups/CryptNaturalFire_20261206/manifest.json)，文档快照 Backups/DocsSync/20261206T210121658244。构建引起的ProjectSettings变化已恢复，见[记录](build-settings-restored.json)。[源清单](source-manifest.json)、[包清单](package-manifest.json)、[代码差异](changes.diff)、[变更原件校验](changed-originals.json)。无 Git 元数据，无提交、推送或发布。
'''.replace('WARNINGS',str(warnings))
(EV/'REPORT.md').write_text(report,encoding='utf-8')
state_path=ROOT/'Docs/03_Management/workflow_state.json';state=json.loads(read(state_path));state['updated_date']='2026-12-06'
state['next_action']='试玩04/05火焰调整版，确认32帧橙红火舌、较小火星及较低的石柱反光；24项专项与22项实际包内检查通过，外观人工验收与长期性能待验，Testing。'
state['demo_summary']='04/05九处火盆已改用现有32帧火焰动画，降低黄色叠加、上升速度、火星尺寸及局部过曝；保留模型、E阅读、碰撞和导航。46项检查通过，Windows构建0错误/'+str(warnings)+'警告，已提供实际WindowsPlayer相机截图。外观与长期性能待验，Testing。'
state['environment_summary']='Windows Unity 2022.3.62f3 / URP 14.0.12 / D3D11。本轮24项Editor/Play Mode与22项真实WindowsPlayer检查通过，构建0错误/'+str(warnings)+'警告；新包实际相机截图，不含HUD。未做完整实体键鼠通关或长期性能验收。'
goal=state['demo_goal'];goal['crypt_evidence']=EV.relative_to(ROOT).as_posix()+'/REPORT.md';goal['crypt_scope_evidence']='Docs/03_Management/Review_Evidence/CRYPT_NATURAL_FIRE_20261206.md'
goal['crypt_natural_fire_status']='Testing';goal['crypt_natural_fire_evidence']=goal['crypt_evidence'];goal['crypt_natural_fire_build']=(BUILD/'Play_From04.cmd').relative_to(ROOT).as_posix();goal['crypt_natural_fire_validation']='24 targeted Editor/Play Mode + 22 real WindowsPlayer checks passed; player camera images saved; build 0 errors / '+str(warnings)+' warnings; appearance acceptance and long-term performance pending.'
save(state_path,state)

for file,text in [
('README.md','## 04/05 火焰调整版（2026-12-06）\n\n九处火盆改为32帧细节火焰，降低黄色叠加和石柱过曝，减小火星。24项专项及22项真实包内检查通过。[从04开始试玩](VampireHunter_Demo_Independent/Builds/CryptNaturalFire_20261206/Play_From04.cmd) · [游戏包截图与报告](VampireHunter_Demo_Independent/Evidence/natural-fire-20261206/REPORT.md)。外观与长期性能待验，Testing。下方为历史交付。\n\n'),
('Docs/06_Demo_Integration/CRYPT_04_05.md','2026-12-06 火焰调整：九处火盆使用32帧橙红火舌，降低亮度叠加、火星尺寸和石柱反光；模型、E阅读与原碰撞/路径保留。46项检查通过。[最新试玩](../../VampireHunter_Demo_Independent/Builds/CryptNaturalFire_20261206/Play_From04.cmd) · [新包实际画面与报告](../../VampireHunter_Demo_Independent/Evidence/natural-fire-20261206/REPORT.md)。外观人工与长期性能待验，Testing。下方为历史交付。\n\n'),
('Docs/03_Management/CHANGE_LOG.md','2026-12-06 · DEMO-CRYPT-NATURAL-FIRE：按用户对黄色光团的反馈，九处火盆复用Viking现有32帧火焰图集、URP帧间插值，降低叠加、上升速度、火星大小和局部过曝。24项专项与22项WindowsPlayer检查通过；构建0错误/'+str(warnings)+'警告，保存新包实际相机截图。模型、互动、碰撞、导航和规则保留。独立Demo Testing，正式0/13与T01–T16不变。[报告](../../VampireHunter_Demo_Independent/Evidence/natural-fire-20261206/REPORT.md)；[授权](Review_Evidence/CRYPT_NATURAL_FIRE_20261206.md)。\n\n')]:
    target=ROOT/file;content=read(target)
    if 'natural-fire-20261206/REPORT.md' not in content:
        pos=content.find('\n')+1;target.write_text(content[:pos]+'\n'+text+content[pos:],encoding='utf-8')

changes=[];diff=[]
for item in backup:
    target=ROOT/item['path'];current=sha(target)
    if current!=item['sha256']:
        changes.append({'path':item['path'],'before':item['sha256'],'after':current})
        if target.suffix in ['.cs','.md','.json','.mat']:
            diff.extend(difflib.unified_diff(read(BACKUP/'files'/item['path']).splitlines(True),read(target).splitlines(True),fromfile='before/'+item['path'],tofile='after/'+item['path']))
save(EV/'changed-originals.json',changes);(EV/'changes.diff').write_text(''.join(diff),encoding='utf-8')
for label,folder in [('source',PROJECT/'Assets/Crypt'),('package',BUILD)]:
    records=[{'path':p.relative_to(folder).as_posix(),'bytes':p.stat().st_size,'sha256':sha(p)} for p in sorted(folder.rglob('*')) if p.is_file() and 'PlayFrom04Save' not in p.parts]
    save(EV/(label+'-manifest.json'),{'files':records})
print(json.dumps(summary,ensure_ascii=False))

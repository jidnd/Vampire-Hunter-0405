# -*- coding: utf-8 -*-
"""Finalize verified local furnishing replacement evidence; safe to run again."""
from pathlib import Path
import json
import hashlib
import shutil
import difflib
import datetime

EV = Path(__file__).resolve().parent
PROJECT = EV.parents[1]
ROOT = PROJECT.parent
BACKUP = ROOT / 'Backups/CryptBrazierLectern_20261206'
BUILD = PROJECT / 'Builds/CryptBrazierLectern_20261206'

def load_text(path):
    return path.read_text(encoding='utf-8')

def save_json(path, value):
    path.write_text(json.dumps(value, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')

summary = {}
for label, file, count in [('furnishings', EV/'after/review.txt', 21), ('scene', EV/'regression/scene/targeted.txt',33), ('gameplay', EV/'regression/gameplay/targeted.txt',29), ('packaged', EV/'packaged/packaged-effects.txt',20)]:
    text = load_text(file)
    passed = sum(line.startswith('PASS ') for line in text.splitlines())
    assert passed == count and not any(line.startswith('FAIL ') for line in text.splitlines()), (label,passed,text)
    if label != 'packaged':
        assert 'Exit=0' in text and 'RuntimeErrors=0' in text
    summary[label] = {'passed':passed,'failed':0,'source':file.relative_to(EV).as_posix()}
build_result = load_text(EV/'build-player.txt')
assert build_result.startswith('Succeeded\nErrors=0\n'),build_result
summary['build']={'errors':0,'warnings':int(build_result.split('Warnings=')[1].splitlines()[0]),'path':BUILD.relative_to(ROOT).as_posix()}
summary['total']=sum(summary[key]['passed'] for key in ['furnishings','scene','gameplay','packaged'])
summary['run_at']=datetime.datetime.now(datetime.timezone(datetime.timedelta(hours=8))).isoformat()
save_json(EV/'validation-summary.json',summary)

backup=json.loads(load_text(BACKUP/'manifest.json'))['files']
restored=[]
for item in backup:
    if item['path'].startswith('VampireHunter_Demo_Independent/ProjectSettings/'):
        target=ROOT/item['path']; current=hashlib.sha256(target.read_bytes()).hexdigest()
        if current != item['sha256']:
            shutil.copy2(BACKUP/'files'/item['path'],target)
            restored.append({'path':item['path'],'build_sha256':current,'restored_sha256':item['sha256']})
if restored or not (EV/'build-settings-restored.json').exists():
    save_json(EV/'build-settings-restored.json',{'restored':restored})
(BUILD/'Play_From04.cmd').write_bytes(b'@echo off\r\ncd /d "%~dp0"\r\nstart "" "%~dp0VampireHunter_Crypt.exe" --crypt-review-session "%~dp0PlayFrom04Save"\r\n')
(BUILD/'README.txt').write_text('04/05 CC0 brazier and open-book lectern - 2026-12-06\nRun Play_From04.cmd for a separate playtest save. Keep the whole folder together.\nWASD move, mouse look, left click attack, R combo, right mouse guard, Space dodge, F draw/sheath, E investigate, Q Blood Burst, 1/2 healing, Esc menu.\n',encoding='utf-8')

report='''# 04/05 火盆与阅读台免费替换版

2026-12-06，Asia/Taipei。用户选择 A1＋B1 并要求 URP/灯光适配，原下载需要登录后，明确改选同类免费替代。[授权与范围](../../../Docs/03_Management/Review_Evidence/CRYPT_BRAZIER_LECTERN_20261206.md)。独立 Demo 为 Testing；正式系统批准 0/13、T01–T16 不变。

## 替换内容

| 内容 | 数量与实际来源 | 处理 |
|---|---|---|
| 三脚铁火盆 | 9 处：04 三处、05 六处；[Fantasy Brazier Kit](https://3d.freegameui.net/en/models/fantasy-brazier-kit) 的 TB_ 五个组件，每件 3372 三角形 | 1.22m 高落地模型替换悬空方块支架；原铁架、方盘、球形火芯及旧粒子隐藏/停用 |
| 木制阅读台与展开书本 | 1 处；[Library Reading Lectern](https://tevy.dev/models/library-reading-lectern)，1012 三角形 | 高 1.25m，替换黑色方台与红色平板；保留原 Voss field notes 调查 |
| URP 材质 | 模型原有颜色、法线与 ORM 贴图 | 重打包 Metallic/Smoothness 和 AO，铁器及旧纸张色调适配现场 |
| 火焰和灯光 | 9 组新火焰及稀疏火星，原 9 盏火光和新增 1 盏阅读补光 | 柔边透明贴图消除方形火星；亮度、范围、闪烁及位置随火盆调整 |

两款均来自官方公开直链，无登录、付费或新增账号，发布方许可为 CC0-1.0，可商用和修改。原始 GLB、来源、SHA-256 见 [source-downloads](source-downloads)。保留完整火盆套件原件，游戏只引用三脚型；未冒充 Sketchfab 的 A1/B1 原款。

原互动位置与序列化、碰撞、NavMesh 数据未改：[前](core-before.txt) / [后](core-after.txt)。新物件不增加碰撞与调查目标。原石柱、祭坛、墓碑、地面、符文、骷髅及 Viking 火把保留；构建菜单可重新应用，本轮连续应用两次确认不会重复添加。

## 验证

- Windows Unity 2022.3.62f3 / URP 14.0.12 / D3D11，NVIDIA GeForce RTX 5060 Laptop GPU。
- [21 项换模与互动检查](after/review.txt)：真实粒子、原 E 阅读、章节路径、URP 贴图、旧物隐藏、数量与重复应用检查。
- [火焰可见像素检查](flame-pixel-check.txt)：同一帧相机开关新粒子渲染，确认粒子实际改变画面。
- [33 项场景回归](regression/scene/targeted.txt)、[29 项玩法回归](regression/gameplay/targeted.txt)通过。
- [20 项 WindowsPlayer 包内检查](packaged/packaged-effects.txt)通过；[构建结果](build-player.txt)为 0 错误 / WARNINGS 警告。
- 共 103 项通过，无失败和运行时错误；[汇总](validation-summary.json)。文档一致性另由 docs_workflow check 校验。

上述为 Unity 实际运行和代码驱动输入测试；相机渲染不包含原生 HUD，不代表完整实体键鼠通关、全角度人工验收或长期性能结论。

## 实际画面

| 位置 | 修改前 | 修改后 |
|---|---|---|
| 04 阅读台与火盆 | [前](before/04-reading-lectern.png) | [后](after/04-reading-lectern.png) · [阅读台近景](after/04-reading-lectern-close.png) |
| 04 阅读区 | [前](before/04-reading-area.png) | [后](after/04-reading-area.png) |
| 05 铁火盆 | [前](before/05-iron-brazier.png) | [后](after/05-iron-brazier.png) |
| 05 大厅 | [前](before/05-hall.png) | [后](after/05-hall.png) |

## 试玩与恢复

[从04开始试玩](../../Builds/CryptBrazierLectern_20261206/Play_From04.cmd)，使用新目录里的独立试玩存档，旧包和存档保留。编辑器场景仍为 Assets/Crypt/Generated/Crypt_04_05.unity。

修改前 [684 文件快照](../../../Backups/CryptBrazierLectern_20261206/manifest.json)；文档快照 Backups/DocsSync/20261206T185651383760。[配置恢复记录](build-settings-restored.json)、[源文件清单](source-manifest.json)、[包清单](package-manifest.json)、[差异](changes.diff)。无 Git 元数据，无提交、推送或发布。
'''.replace('WARNINGS',str(summary['build']['warnings']))
(EV/'REPORT.md').write_text(report,encoding='utf-8')

state_path=ROOT/'Docs/03_Management/workflow_state.json'; state=json.loads(load_text(state_path))
state['updated_date']='2026-12-06'
state['next_action']='试玩火盆与阅读台免费替换版04/05，确认三脚铁火盆、展开书本、URP材质及局部灯光；21项换模、33项场景、29项玩法和20项包内检查通过，完整实体键鼠与长期性能待验，Testing。'
state['demo_summary']='04/05原方块火盆9处和阅读台1处已换成免登录CC0模型，完成URP贴图、柔边火焰和灯光适配；原Voss调查、碰撞、导航及前一批场景素材保留。103项检查通过，Windows构建0错误/'+str(summary['build']['warnings'])+'警告；完整人工与长期性能待验，Testing。'
state['environment_summary']='Windows Unity 2022.3.62f3 / URP 14.0.12 / D3D11。本轮83项Editor/Play Mode和20项实际WindowsPlayer检查通过，构建0错误/'+str(summary['build']['warnings'])+'警告；实际相机截图已保存，原生完整通关与长期性能待验。'
goal=state['demo_goal']; goal['crypt_evidence']=EV.relative_to(ROOT).as_posix()+'/REPORT.md'; goal['crypt_scope_evidence']='Docs/03_Management/Review_Evidence/CRYPT_BRAZIER_LECTERN_20261206.md'
goal['crypt_furnishings_status']='Testing'; goal['crypt_furnishings_evidence']=goal['crypt_evidence']; goal['crypt_furnishings_build']=(BUILD/'Play_From04.cmd').relative_to(ROOT).as_posix()
goal['crypt_furnishings_validation']='21 furnishing + 33 scene + 29 gameplay + 20 packaged checks passed; build 0 errors / '+str(summary['build']['warnings'])+' warnings; native complete playthrough and long-term performance pending.'
save_json(state_path,state)

updates=[('README.md','## 04/05 火盆和阅读台替换版（2026-12-06）\n\n免登录CC0模型已替换9处旧火盆和1处阅读台，完成URP材质、柔边火焰及灯光适配。103项检查通过。\n\n[从04开始试玩](VampireHunter_Demo_Independent/Builds/CryptBrazierLectern_20261206/Play_From04.cmd) · [实际截图与报告](VampireHunter_Demo_Independent/Evidence/brazier-lectern-20261206/REPORT.md)。完整人工试玩与长期性能待验，Testing。下方为历史交付。\n\n'),('Docs/06_Demo_Integration/CRYPT_04_05.md','2026-12-06 火盆和阅读台替换：免登录CC0三脚铁火盆9处、带展开书本的阅读台1处，完成URP材质、柔边火焰和灯光调整。103项检查通过，完整人工与长期性能待验，Testing。[最新试玩](../../VampireHunter_Demo_Independent/Builds/CryptBrazierLectern_20261206/Play_From04.cmd) · [截图与报告](../../VampireHunter_Demo_Independent/Evidence/brazier-lectern-20261206/REPORT.md)。下方为历史交付。\n\n'),('Docs/03_Management/CHANGE_LOG.md','2026-12-06 · DEMO-CRYPT-BRAZIER-LECTERN：按用户免登录免费替代选择，替换9处旧火盆和1处阅读台，完成URP贴图、柔边火焰、灯光适配。21项换模、33项场景、29项玩法及20项WindowsPlayer检查通过；构建0错误/'+str(summary['build']['warnings'])+'警告。原Voss调查、碰撞、导航及既有换模保留。独立Demo Testing，正式0/13与T01–T16不变。[报告](../../VampireHunter_Demo_Independent/Evidence/brazier-lectern-20261206/REPORT.md)；[授权](Review_Evidence/CRYPT_BRAZIER_LECTERN_20261206.md)。\n\n')]
for relative,paragraph in updates:
    target=ROOT/relative; text=load_text(target)
    if 'brazier-lectern-20261206/REPORT.md' not in text:
        pos=text.find('\n')+1; target.write_text(text[:pos]+'\n'+paragraph+text[pos:],encoding='utf-8')
provenance=PROJECT/'Assets/Crypt/Art/ThirdParty/README.md'; text=load_text(provenance)
if '## 火盆与阅读台替换' not in text:
    text+='\n## 火盆与阅读台替换\n\n- Fantasy Brazier Kit（三脚型），CC0-1.0：https://3d.freegameui.net/en/models/fantasy-brazier-kit\n- Library Reading Lectern（带展开书本），CC0-1.0：https://tevy.dev/models/library-reading-lectern\n\n公开直链，无登录；原始GLB、来源和SHA-256在 Evidence/brazier-lectern-20261206/source-downloads。离线转换为原生Mesh、URP贴图和Prefab，游戏无需联网。不是此前Sketchfab的A1/B1原款。\n'
    provenance.write_text(text,encoding='utf-8')

diff=[]; changed=[]
for item in backup:
    target=ROOT/item['path']; digest=hashlib.sha256(target.read_bytes()).hexdigest()
    if digest != item['sha256']:
        changed.append({'path':item['path'],'before':item['sha256'],'after':digest})
        if target.suffix in ['.cs','.md','.cjs','.json']:
            diff.extend(difflib.unified_diff(load_text(BACKUP/'files'/item['path']).splitlines(True),load_text(target).splitlines(True),fromfile='before/'+item['path'],tofile='after/'+item['path']))
(EV/'changes.diff').write_text(''.join(diff),encoding='utf-8'); save_json(EV/'changed-originals.json',changed)
for label,folder in [('source',PROJECT/'Assets/Crypt'),('package',BUILD)]:
    items=[{'path':f.relative_to(folder).as_posix(),'bytes':f.stat().st_size,'sha256':hashlib.sha256(f.read_bytes()).hexdigest()} for f in sorted(folder.rglob('*')) if f.is_file() and 'PlayFrom04Save' not in f.parts]
    save_json(EV/(label+'-manifest.json'),{'files':items})
print(json.dumps(summary,ensure_ascii=False))

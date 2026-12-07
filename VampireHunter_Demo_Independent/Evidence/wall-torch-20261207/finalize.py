# -*- coding: utf-8 -*-
"""Write the reviewable local handoff after current Unity/player checks pass."""
from pathlib import Path
import hashlib,json,datetime,shutil,difflib

EV=Path(__file__).resolve().parent
PROJECT=EV.parents[1]
ROOT=PROJECT.parent
BACKUP=ROOT/'Backups/CryptWallTorch_20261207'
BUILD=PROJECT/'Builds/CryptWallTorch_20261207'
def read(p): return p.read_text(encoding='utf-8')
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
def save(p,data): p.write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')

summary={}
for label,path,count in [('art',EV/'after/review.txt',31),('scene',EV/'regression/scene/targeted.txt',33),('gameplay',EV/'regression/gameplay/targeted.txt',29),('player',EV/'packaged/packaged-effects.txt',28)]:
    text=read(path);passed=sum(s.startswith('PASS ') for s in text.splitlines())
    assert passed==count and not any(s.startswith('FAIL ') for s in text.splitlines()),(label,passed,text)
    if label!='player':assert 'RuntimeErrors=0' in text and 'Exit=0' in text
    summary[label]={'passed':passed,'failed':0,'source':path.relative_to(EV).as_posix()}
assert json.loads(read(EV/'packaged/exit.json'))['exit']==0
for file in ['04-reading-area.png','04-wall-torch-close.png','05-wall-torch.png','05-hall.png']:assert (EV/'packaged/images'/file).stat().st_size>10000
result=read(EV/'build-player.txt');assert result.startswith('Succeeded\nErrors=0\n'),result
warnings=int(result.split('Warnings=')[1].splitlines()[0]);summary['build']={'errors':0,'warnings':warnings};summary['total']=121
summary['run_at']=datetime.datetime.now(datetime.timezone(datetime.timedelta(hours=8))).isoformat();save(EV/'validation-summary.json',summary)

baseline=json.loads(read(BACKUP/'manifest.json'))['files'];restored=[]
for item in baseline:
    if '/ProjectSettings/' in item['path'] and sha(ROOT/item['path'])!=item['sha256']:
        target=ROOT/item['path'];restored.append({'path':item['path'],'build_sha256':sha(target),'restored_sha256':item['sha256']});shutil.copy2(BACKUP/'files'/item['path'],target)
if restored or not (EV/'build-settings-restored.json').exists():save(EV/'build-settings-restored.json',{'restored':restored})
art=[i for i in baseline if '/Assets/Crypt/Art/' in i['path']]
assert all(sha(ROOT/i['path'])==i['sha256'] for i in art), 'Prior art asset changed'
save(EV/'preserved-art.json',{'unchanged_original_art_files':len(art)})
(BUILD/'Play_From04.cmd').write_bytes(b'@echo off\r\ncd /d "%~dp0"\r\nstart "" "%~dp0VampireHunter_Crypt.exe" --crypt-review-session "%~dp0PlayFrom04Save"\r\n')
(BUILD/'README.txt').write_text('04/05 A1 stone walls + B2 wall torch pass - 2026-12-07\nRun Play_From04.cmd for a separate playtest save. Keep the complete folder together.\n19 wall segments, 80 masonry panels, 6 iron wall torches, refined 32-frame natural fire.\nWASD move, mouse look, left click attack, R combo, right mouse guard, Space dodge, F draw/sheath, E investigate, Q Blood Burst, 1/2 healing, Esc menu.\n',encoding='utf-8')

report='''# 04/05 A1石墙与B2壁挂火把

2026-12-07，Asia/Taipei。按用户明确选择A1＋B2，替换两关墙面和壁挂火把，适配URP、灯光并复用上一轮自然火焰。[授权与范围](../../../Docs/03_Management/Review_Evidence/CRYPT_WALL_TORCH_20261207.md)。独立Demo为Testing，正式批准0/13、T01–T16不变。

## 完成内容

| 内容 | 实际变化 |
|---|---|
| A1粗石墙 | 19段原墙替换为80片原模型拼接/裁切面板；保持墙长、墙高和门洞，保留破损边角、凹凸砖缝和底部潮湿痕迹 |
| 原合并墙砖 | 在旧静态网格中按连通部件及原墙包围盒移除8328个旧墙砖三角形；保留地面及非墙部分，不覆盖旧源网格 |
| B2壁挂火把 | 04两处替换，05四处外围墙面布置，共6处；去掉自带浅色小墙块，保留木柄、黑色火把头、铁背板和支架 |
| 材质和灯光 | 保留源颜色/法线/ORM贴图并生成URP金属平滑度/AO；每处壁火使用局部暖色闪烁点光，避免白色发光棒和大面积过曝 |
| 自然火焰 | 6处壁火共用现有32帧火焰图集、材质和插值设置，按壁火大小缩放；9处原火盆的效果保留 |

选定来源均为公开直链CC0模型：[A1 Dungeon Wall Straight](https://tevy.dev/models/dungeon-wall-straight)、[B2 Wall Torch Sconce](https://mint.gg/free-3d-models/wall-torch-sconce)。原GLB、来源与SHA-256保留在source-downloads/。没有另换候选或新增登录。B2原19336三角形，去墙后保留数量见[裁切记录](torch-mesh-trim.txt)；模型裁切保留原UV和法线。火焰贴图来自既有Viking Village，其原有许可不变。

原墙碰撞体、门洞、导航及调查目标未更改：[核心数据前](core-before.txt)/[后](core-after.txt)。新增装饰无碰撞或调查脚本，接入原镜头遮挡隐藏；连续应用两次检查数量不重复。原石柱、祭坛、墓碑、地面、骷髅、符文、阅读台和火盆保留，[既有美术资源审计](preserved-art.json)。

## 新游戏包实际画面

以下图片来自本轮WindowsPlayer的真实章节、角色和轨道相机，不含原生HUD，不是生成式效果图：

- [04阅读区](packaged/images/04-reading-area.png) · [04石墙与火把近景](packaged/images/04-wall-torch-close.png)
- [05壁挂火把](packaged/images/05-wall-torch.png) · [05大厅](packaged/images/05-hall.png)

[旧版04对照](before/04-reading-area.png)、[旧版05局部](before/05-brazier-close.png)复用上一轮相同场景的实际游戏包截图。本轮Editor运行图另存于after/。

## 验证

Windows Unity 2022.3.62f3 / URP14.0.12 / D3D11，RTX5060 Laptop GPU。

- [31项换模专项](after/review.txt)：模型数量、墙体边界/门洞、旧合并墙砖剔除、材质、自然火焰、镜头、原E阅读及四条真实NavMesh路线。
- [33项场景回归](regression/scene/targeted.txt)、[29项玩法回归](regression/gameplay/targeted.txt)通过。
- [28项实际WindowsPlayer检查](packaged/packaged-effects.txt)通过，[退出码](packaged/exit.json)为0。
- [构建](build-player.txt)成功，0错误 / WARNINGS警告；本轮共121项通过，[汇总](validation-summary.json)。文档一致性另由docs_workflow check校验。

门洞寻路测试在切换预设后等待0.35秒，让既有NavMesh carving状态提交；未改导航实现或规则。新增和原有互动/镜头行为已运行检查，未把代码驱动输入记作完整实体键鼠通关。全角度人工观感、长期性能仍待验收，Testing。

## 试玩和恢复

[从04开始试玩](../../Builds/CryptWallTorch_20261207/Play_From04.cmd)，使用新包内独立试玩存档，旧包和旧存档保留。Unity场景仍为Assets/Crypt/Generated/Crypt_04_05.unity；完整重建菜单最后应用墙壁/壁火步骤，避免重新生成时丢失本轮外观。

[1172文件修改前备份](../../../Backups/CryptWallTorch_20261207/manifest.json)，文档快照Backups/DocsSync/20261207T002340622722。[构建设置恢复](build-settings-restored.json)、[源文件清单](source-manifest.json)、[包清单](package-manifest.json)、[代码差异](changes.diff)、[变更原件](changed-originals.json)。无Git元数据，无提交、推送或发布。
'''.replace('WARNINGS',str(warnings))
(EV/'REPORT.md').write_text(report,encoding='utf-8')

state_path=ROOT/'Docs/03_Management/workflow_state.json';state=json.loads(read(state_path));state['updated_date']='2026-12-07'
state['next_action']='试玩A1石墙＋B2壁挂火把版04/05，确认墙砖、铁托火把、URP暖光及自然火焰观感；31项换模、33项场景、29项玩法和28项真实包内检查通过，完整人工和长期性能待验，Testing。'
state['demo_summary']='04/05十九段墙替换为80片A1粗石墙，移除8328个旧合并墙砖三角形；B2壁挂火把共6处，完成URP、暖光与现有32帧自然火焰适配。原碰撞、门洞、导航、E阅读和既有美术保留。121项检查通过，Windows构建0错误/'+str(warnings)+'警告；实际新包截图已保存，人工观感与长期性能待验，Testing。'
state['environment_summary']='Windows Unity2022.3.62f3 / URP14.0.12 / D3D11。当前31项换模、33项场景、29项玩法与28项真实WindowsPlayer检查通过，构建0错误/'+str(warnings)+'警告，实际包内相机截图不含HUD。完整实体键鼠与长期性能未验收。'
goal=state['demo_goal'];goal['crypt_evidence']=EV.relative_to(ROOT).as_posix()+'/REPORT.md';goal['crypt_scope_evidence']='Docs/03_Management/Review_Evidence/CRYPT_WALL_TORCH_20261207.md';goal['crypt_wall_torch_status']='Testing';goal['crypt_wall_torch_evidence']=goal['crypt_evidence'];goal['crypt_wall_torch_build']=(BUILD/'Play_From04.cmd').relative_to(ROOT).as_posix();goal['crypt_wall_torch_validation']='31 art + 33 scene + 29 gameplay + 28 actual WindowsPlayer checks passed; build 0 errors / '+str(warnings)+' warnings; native full playthrough, full-angle appearance and long-term performance pending.';save(state_path,state)
for file,paragraph in [
('README.md','## 04/05 石墙与壁挂火把版（2026-12-07）\n\n19段墙替换为80片A1粗石墙，B2壁挂火把6处，完成URP、暖光与自然火焰适配。121项检查通过。[最新试玩](VampireHunter_Demo_Independent/Builds/CryptWallTorch_20261207/Play_From04.cmd) · [新包实际图片与报告](VampireHunter_Demo_Independent/Evidence/wall-torch-20261207/REPORT.md)。外观人工及长期性能待验，Testing。下方为历史交付。\n\n'),
('Docs/06_Demo_Integration/CRYPT_04_05.md','2026-12-07 A1＋B2：19段墙使用80片粗石墙，B2壁挂火把6处，URP和自然火焰已适配；原碰撞、导航、门洞和E阅读保留。121项检查通过。[最新试玩](../../VampireHunter_Demo_Independent/Builds/CryptWallTorch_20261207/Play_From04.cmd) · [实际图片与报告](../../VampireHunter_Demo_Independent/Evidence/wall-torch-20261207/REPORT.md)。完整人工和长期性能待验，Testing。下方为历史交付。\n\n'),
('Docs/03_Management/CHANGE_LOG.md','2026-12-07 · DEMO-CRYPT-WALL-TORCH：按用户A1＋B2选择，19段墙使用80片粗石墙，剔除8328个旧合并墙砖三角形，保留非墙部分；B2壁挂火把6处，去掉自带浅色墙块并保留铁托结构，URP/暖光/既有自然火焰适配。31项专项、33项场景、29项玩法及28项实际包内检查通过；构建0错误/'+str(warnings)+'警告，保存新包截图。原碰撞、导航、互动和规则保留，独立Demo Testing、正式0/13与T01–T16不变。[报告](../../VampireHunter_Demo_Independent/Evidence/wall-torch-20261207/REPORT.md)；[授权](Review_Evidence/CRYPT_WALL_TORCH_20261207.md)。\n\n')]:
    target=ROOT/file;text=read(target)
    if 'wall-torch-20261207/REPORT.md' not in text:
        position=text.find('\n')+1;target.write_text(text[:position]+'\n'+paragraph+text[position:],encoding='utf-8')

changes=[];diff=[]
for item in baseline:
    target=ROOT/item['path'];current=sha(target)
    if current!=item['sha256']:
        changes.append({'path':item['path'],'before':item['sha256'],'after':current})
        if target.suffix in ['.cs','.md','.json']:diff.extend(difflib.unified_diff(read(BACKUP/'files'/item['path']).splitlines(True),read(target).splitlines(True),fromfile='before/'+item['path'],tofile='after/'+item['path']))
save(EV/'changed-originals.json',changes);(EV/'changes.diff').write_text(''.join(diff),encoding='utf-8')
for label,folder in [('source',PROJECT/'Assets/Crypt'),('package',BUILD)]:
    save(EV/(label+'-manifest.json'),{'files':[{'path':p.relative_to(folder).as_posix(),'bytes':p.stat().st_size,'sha256':sha(p)} for p in sorted(folder.rglob('*')) if p.is_file() and 'PlayFrom04Save' not in p.parts]})
print(json.dumps(summary,ensure_ascii=False))

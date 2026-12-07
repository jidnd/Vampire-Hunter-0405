# -*- coding: utf-8 -*-
"""Record local delivery only after current Unity and actual-player checks pass."""
from pathlib import Path
import json, hashlib, difflib, re, html

EV=Path(__file__).resolve().parent
PROJECT=EV.parents[1]
ROOT=PROJECT.parent
BACKUP=ROOT/'Backups/CryptUtilityProps_20261207'
BUILD=PROJECT/'Builds/CryptUtilityProps_20261207'
def read(p): return p.read_text(encoding='utf-8-sig')
def sha(p): return hashlib.sha256(p.read_bytes()).hexdigest()
def save(p,data): p.write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')

tests={
    'utility':EV/'after/review.txt',
    'scene':EV/'regression/scene/targeted.txt',
    'gameplay':EV/'regression/gameplay/targeted.txt',
    'player_utility':EV/'packaged/packaged-review.txt',
    'player_effects':EV/'packaged-effects/packaged-effects.txt',
}
counts={}
for name,path in tests.items():
    body=read(path)
    assert '\nFAIL ' not in body and 'RuntimeErrors=0' in body if name!='player_effects' else '\nFAIL ' not in body
    counts[name]=sum(line.startswith('PASS ') for line in body.splitlines())
assert counts=={'utility':38,'scene':33,'gameplay':29,'player_utility':9,'player_effects':28},counts
build=read(EV/'build-player.txt');assert build.startswith('Succeeded') and 'Errors=0' in build
warnings=int(re.search(r'Warnings=(\d+)',build).group(1));total=sum(counts.values())
assert read(EV/'core-before.txt')==read(EV/'core-after.txt')
assert json.loads(read(EV/'packaged/exit.json'))['exitCode']==0
assert json.loads(read(EV/'packaged-effects/exit.json'))['exitCode']==0

baseline=json.loads(read(BACKUP/'manifest.json'));changed=[];art=[];patch=[]
for item in baseline:
    p=PROJECT/item['path'];actual=sha(p) if p.exists() else None
    if actual!=item['sha256']:
        changed.append({'path':item['path'],'before':item['sha256'],'after':actual})
        if p.exists() and p.suffix in {'.cs','.unity','.shader','.asset','.json'}:
            patch.extend(difflib.unified_diff(read(BACKUP/item['path']).splitlines(True),read(p).splitlines(True),fromfile='before/'+item['path'],tofile='after/'+item['path']))
    if item['path'].startswith('Assets/Crypt/Art/'):art.append({'path':item['path'],'unchanged':actual==item['sha256']})
assert all(x['unchanged'] for x in art)
assert {x['path'] for x in changed}=={'Assets/Crypt/Editor/CryptBuilder.cs','Assets/Crypt/Generated/Crypt_04_05.unity'},changed
save(EV/'changed-originals.json',changed);save(EV/'preserved-art.json',{'checked':len(art),'unchanged':sum(x['unchanged'] for x in art),'files':art})
(EV/'changes.diff').write_text(''.join(patch),encoding='utf-8')
save(EV/'validation-summary.json',{'checks':counts,'total':total,'buildErrors':0,'buildWarnings':warnings,'runtimeErrors':0,'originalAuthorityUnchanged':True,'existingArtFilesUnchanged':len(art),'status':'Testing','limits':['No full native keyboard/mouse playthrough','No long-term performance acceptance','Subjective art review pending']})
save(EV/'package-manifest.json',[{'path':p.relative_to(BUILD).as_posix(),'bytes':p.stat().st_size,'sha256':sha(p)} for p in BUILD.rglob('*') if p.is_file() and 'PlayFrom04Save' not in p.parts])

report=f'''# 04/05 五类物件换模与 URP 适配

2026-12-07，Asia/Taipei。按用户明确选择 A1＋B1＋C1＋D1＋E1 完成替换。[用户原话与范围](../../../Docs/03_Management/Review_Evidence/CRYPT_UTILITY_PROPS_20261207.md)。独立 Demo 状态 Testing；正式系统仍为 0/13 批准，T01–T16 未改变。

## 实际完成

| 方案 | 数量和处理 |
|---|---|
| A1 水洼 | 四处矩形积水面替换为原模型的三组不规则水面；保留 108 个朝上三角形，移除侧壁和底面，透明混合、边缘渐隐、细微波纹及 URP 光照。原石地面可透过水面看见 |
| B1 检查点 | 两处铁提灯配十二边倒角石座，替换方块；局部低强度暖光与共享自然火焰，停止两盏旧检查点光源，避免重复照明 |
| C1 开战符文石 | 一处裂纹符文立石；保留原颜色、法线和粗糙度贴图，通过材质选择绿色苔藓压暗去饱和，蓝色雕刻改为低强度暗红，原贴图文件不改 |
| D1 准备台 | 一处打开书本的木制书台，复用此前阅读区的模型和材质；调整朝向并补少量暖光，保留准备菜单 |
| E1 出口 | 一扇铁箍橡木门装在北端原墙面，配匹配石材的拱框和局部暖光；原出口触发物仍位于门前，通关条件不变 |

选定的免费 CC0 来源：[A1 Puddle Plate](https://3dassets.dev/assets/izakaya-alley-and-ramen-shop-puddle-plate-467c25c5)、[B1 Iron Lantern](https://mint.gg/free-3d-models/iron-lantern)、[C1 Fantasy Rune Stone](https://mint.gg/free-3d-models/fantasy-rune-stone)、[D1 Library Reading Lectern](https://tevy.dev/models/library-reading-lectern)、[E1 Dungeon Oak Door](https://tevy.dev/models/dungeon-oak-door)。原 GLB、来源和 SHA-256 见 [source-manifest.json](source-manifest.json) 与 source-downloads/；D1 复用上一轮已归档、已适配的同款资源。未新增登录、联网安装或运行时下载。

九个旧占位渲染器隐藏，五个原交互目标保留。原位置、范围、触发体、碰撞、CryptInteractable/DemoInteractable 和导航障碍的[前](core-before.txt)/[后](core-after.txt)序列化完全一致。新增美术无碰撞或交互组件，连续应用两次没有复制物件或灯光。原有 {len(art)} 个美术文件均未改动，[逐文件审计](preserved-art.json)。既有墙壁、壁火、九个自然火焰火盆、祭坛、石棺、墓碑和角色保留。

## 当前 Windows 游戏包画面

以下为本轮 WindowsPlayer 实际章节和游戏轨道相机渲染，不含 HUD，没有图片提亮或生成式修饰。[八张截图相册](gallery.html)。

- [04 首个提灯检查点](packaged/images/04-first-lantern-checkpoint.png)
- [04 不规则透明积水](packaged/images/04-soft-shore-puddles.png)
- [04 回程提灯检查点](packaged/images/04-return-lantern-checkpoint.png)
- [05 准备区整体](packaged/images/05-preparation-and-rune-stone.png)
- [05 暗红符文石](packaged/images/05-crimson-rune-stone.png)
- [05 打开书本的准备台](packaged/images/05-open-book-preparation.png)
- [05 大厅](packaged/images/05-hall.png)
- [05 礼拜堂橡木出口门](packaged/images/05-chapel-oak-door.png)

## 验证范围和结果

Windows Unity 2022.3.62f3 / URP 14.0.12 / D3D11 / NVIDIA RTX 5060 Laptop GPU。

- [38 项专项](after/review.txt)：重应用、旧方块隐藏、原交互/碰撞/导航数据一致、材质纹理、透明水实际渲染贡献、石框朝向、共享火焰、实际 E 输入检查点/准备/开战/出口以及四条真实 NavMesh 路线。
- 出口分别在未清场、无碎片、无证词时仍拒绝完成，满足全部条件后打开原完成面板；没有放宽原有门槛。
- [33 项原场景回归](regression/scene/targeted.txt)和[29 项原玩法回归](regression/gameplay/targeted.txt)通过。
- [9 项实际 WindowsPlayer 换模检查](packaged/packaged-review.txt)、[28 项实际包内效果检查](packaged-effects/packaged-effects.txt)通过；两个独立进程退出码均为 0。
- [构建](build-player.txt)成功，0 错误 / {warnings} 警告；合计 {total} 项通过，[汇总](validation-summary.json)。水面启用/关闭的同帧实际渲染差异见 [water-render.txt](after/water-render.txt)。

保留初次测试的编译辅助调用错误和水材质队列检查失败记录；最终已改为现有公开菜单接口和显式透明队列。首次画面检查还纠正了石拱楔块面朝向、书台朝向与局部照明，相关中间图在 attempt-before-portal-normal-fix/，不作为最终交付图片。最终检查以本报告链接的当前结果为准。

输入为真实章节 Update 路径的代码帧注入，并非完整实体键鼠通关。所有验证采用隔离存档，不接触玩家正常存档。完整人工观感、长时性能及全游戏联通仍待验收，保持 Testing。

## 试玩和恢复

[从 04 开始试玩](../../Builds/CryptUtilityProps_20261207/Play_From04.cmd)，使用新包内独立存档。旧游戏包保留。Unity 场景仍为 Assets/Crypt/Generated/Crypt_04_05.unity，重建菜单最后应用本轮物件替换。

修改前 [1273 文件备份](../../../Backups/CryptUtilityProps_20261207/manifest.json)，文档快照 Backups/DocsSync/20261207T010957712197。只有原 Builder 重建入口和场景文件在工程快照范围内发生变化；新增换模、取证、材质 Shader 和美术文件另存。[变更原件](changed-originals.json)、[差异](changes.diff)、[包摘要](package-manifest.json)。离线转换器仅增加对不含图片的合法 GLB 的兼容处理。没有 Git 元数据、提交、推送或发布。
'''
(EV/'REPORT.md').write_text(report,encoding='utf-8')

shots=[('04-first-lantern-checkpoint.png','B1 · 04 首个提灯检查点'),('04-soft-shore-puddles.png','A1 · 04 透明水洼'),('04-return-lantern-checkpoint.png','B1 · 04 回程检查点'),('05-preparation-and-rune-stone.png','05 准备区整体'),('05-crimson-rune-stone.png','C1 · 暗红符文石'),('05-open-book-preparation.png','D1 · 打开书本的准备台'),('05-hall.png','05 血祭大厅'),('05-chapel-oak-door.png','E1 · 礼拜堂橡木出口门')]
cards=[]
for name,title in shots:
    assert (EV/'packaged/images'/name).is_file()
    cards.append(f'<figure><a href="packaged/images/{name}" target="_blank"><img src="packaged/images/{name}" alt="{html.escape(title)}" loading="lazy"></a><figcaption>{html.escape(title)}</figcaption></figure>')
(EV/'gallery.html').write_text('<!doctype html><html lang="zh-CN"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>04/05 五类物件换模实景</title><style>body{background:#121722;color:#eff2fb;font-family:system-ui,"Microsoft YaHei",sans-serif;margin:30px auto;max-width:1500px;padding:20px}p{color:#b6bfd1;line-height:1.8}main{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:20px}figure{margin:0;background:#1d2638;border:1px solid #344057;border-radius:10px;overflow:hidden}img{display:block;width:100%;height:auto}figcaption{padding:15px}a{color:#b6d4ff}@media(max-width:800px){main{grid-template-columns:1fr}}</style><h1>04 / 05 · 五类物件换模实景</h1><p>本轮 Windows 试玩包实际渲染，保留 URP 灯光，不含 HUD。点击查看原尺寸图片。\nA1 水洼 · B1 提灯检查点 · C1 暗红符文石 · D1 准备书台 · E1 橡木出口门。</p><main>'+''.join(cards)+'</main></html>',encoding='utf-8')

state_path=ROOT/'Docs/03_Management/workflow_state.json';state=json.loads(read(state_path));state['updated_date']='2026-12-07'
state['next_action']=f'查看并试玩04/05五类物件换模版：A1透明水洼4处、B1提灯检查点2处、C1暗红符文石、D1准备书台、E1橡木出口门；原交互保留，{total}项检查通过，人工外观和长期性能待验，Testing。'
state['demo_summary']=f'04/05已替换A1水洼、B1提灯检查点、C1符文石、D1准备书台与E1出口门，完成URP/局部灯光及C1暗苔藓和暗红符文适配。原交互、碰撞与导航数据一致，既有美术文件未改；{total}项检查通过，Windows构建0错误/{warnings}警告，保存8张实际包内图片，Testing。'
state['environment_summary']=f'Windows Unity2022.3.62f3 / URP14.0.12 / D3D11。当前38项换模、33项场景、29项玩法及37项真实WindowsPlayer检查通过，构建0错误/{warnings}警告。完整实体键鼠与长期性能未验收。'
goal=state['demo_goal'];goal['crypt_evidence']=EV.relative_to(ROOT).as_posix()+'/REPORT.md';goal['crypt_scope_evidence']='Docs/03_Management/Review_Evidence/CRYPT_UTILITY_PROPS_20261207.md';goal['crypt_utility_props_status']='Testing';goal['crypt_utility_props_evidence']=goal['crypt_evidence'];goal['crypt_utility_props_build']=(BUILD/'Play_From04.cmd').relative_to(ROOT).as_posix();goal['crypt_utility_props_validation']=f'{total} checks passed: 38 art, 33 scene, 29 gameplay, 9 packaged models, 28 packaged effects. Build 0 errors / {warnings} warnings. Native full playthrough, subjective art and long-term performance pending.';save(state_path,state)

entries=[
('README.md',f'## 04/05 五类物件换模版（2026-12-07）\n\n透明水洼、提灯检查点、暗红符文石、准备书台和橡木出口门已适配URP及灯光；原交互保留，{total}项检查通过。[最新试玩](VampireHunter_Demo_Independent/Builds/CryptUtilityProps_20261207/Play_From04.cmd) · [实际游戏图片与报告](VampireHunter_Demo_Independent/Evidence/utility-props-20261207/REPORT.md)。人工观感与长期性能待验，Testing。下方为历史交付。'),
('Docs/06_Demo_Integration/CRYPT_04_05.md',f'2026-12-07 五类物件换模：A1水洼4处、B1提灯检查点2处、C1暗红符文石、D1准备书台、E1橡木出口门，URP与灯光已适配；保留原交互、碰撞与导航。{total}项检查通过。[最新试玩](../../VampireHunter_Demo_Independent/Builds/CryptUtilityProps_20261207/Play_From04.cmd) · [实际图片与报告](../../VampireHunter_Demo_Independent/Evidence/utility-props-20261207/REPORT.md)。人工观感与长期性能待验，Testing。下方为历史交付。'),
('Docs/03_Management/CHANGE_LOG.md',f'2026-12-07 · DEMO-CRYPT-UTILITY-PROPS：按用户A1＋B1＋C1＋D1＋E1选择替换四处积水、两个检查点、开战柱、准备台和出口。URP、透明水、局部暖光、C1暗苔藓与暗红符文适配；原交互、碰撞、导航序列化一致，既有美术源文件未改。{total}项检查通过，构建0错误/{warnings}警告，8张当前WindowsPlayer图片。独立Demo Testing、正式0/13与T01–T16不变。[报告](../../VampireHunter_Demo_Independent/Evidence/utility-props-20261207/REPORT.md) · [授权](Review_Evidence/CRYPT_UTILITY_PROPS_20261207.md)。')]
for relative,paragraph in entries:
    target=ROOT/relative;body=read(target)
    if 'utility-props-20261207/REPORT.md' not in body:
        position=body.find('\n')+1;target.write_text(body[:position]+'\n'+paragraph+'\n\n'+body[position:],encoding='utf-8')
print(json.dumps({'checks':counts,'total':total,'warnings':warnings,'existingArtPreserved':len(art),'report':str(EV/'REPORT.md')},ensure_ascii=False))

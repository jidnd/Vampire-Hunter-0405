# coding: utf-8
from pathlib import Path
import hashlib, html, json, re

OUT=Path(__file__).resolve().parent
PROJECT=OUT.parents[1]
ROOT=PROJECT.parent
counts={}
for kind in ('editor','packaged'):
    text=(OUT/kind/'verification.txt').read_text(encoding='utf-8')
    counts[kind]={'passed':len(re.findall(r'^PASS ',text,re.M)),'failed':len(re.findall(r'^FAIL ',text,re.M)),'runtime_errors':int(re.search(r'RuntimeErrors=(\d+)',text)[1]),'exit':int(re.search(r'Exit=(\d+)',text)[1])}
    assert counts[kind]['failed']==0 and counts[kind]['exit']==0 and counts[kind]['runtime_errors']==0
build=(OUT/'build-player.txt').read_text(encoding='utf-8')
assert build.startswith('Succeeded') and 'Errors=0' in build
warnings=int(re.search(r'Warnings=(\d+)',build)[1])
preservation=json.loads((OUT/'source-change-summary.json').read_text(encoding='utf-8'))
assert preservation['preserved_art_files']==preservation['total_art_files']
summary={'date':'2026-12-07','scope':'Four approved 04/05 repairs only','unity':'2022.3.62f3','urp':'14.0.12','graphics':'D3D11 / RTX 5060 Laptop','validation':counts,'build':build.splitlines(),'art_files_unchanged':preservation['total_art_files'],'other_chapters_fully_regressed':False,'formal_approvals':'0/13 unchanged','T01-T16':'unchanged','status':'Testing'}
(OUT/'summary.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding='utf-8')

body='''<h1>04/05 四项试玩问题已修复</h1><p>2026-12-07 · Windows · Unity 2022.3.62f3 / URP 14.0.12 / D3D11</p>
<p class="lead">补齐实体碰撞，改善受阻镜头，按画面选择 E 目标，并将出口交互对齐门前。</p>
<div class="box"><b>实际验证：</b>编辑器 54 项、WindowsPlayer 54 项检查通过，两处运行时错误均为 0；新构建 0 错误 / 10 条既有警告。包含 16 次四方向实体接近、连续镜头转动、交互/通关前置、原开场兼容和未改 AI 的真实守卫战。不是完整 OS 键鼠通关或长期性能验收。</div>
<table><tr><th>修复项</th><th>实现与结果</th></tr>
<tr><td>符文石、书台和两个检查点</td><td>5 个简单实体碰撞体与原 E 触发器分开；4 个导航雕刻障碍。16 次方向接近均在实体表面停止；主要路线仍完整。</td></tr>
<tr><td>近柱与贴墙镜头</td><td>柱体保留角色碰撞，相机前景按需淡出；实墙仍阻挡镜头，受阻时寻找侧移/抬高位置并平滑过渡。侧柱 1.02m→4.50m，墙边 0.94m→约3.92m，角色保持可见。遮挡角色的火焰仅随前景淡出，原火焰素材和参数未改。</td></tr>
<tr><td>E 目标竞争</td><td>先检查范围、画面可见性和实际视线，再按距屏幕中央程度选择；小幅镜头变化保留目标，选中物件显示金色角标和原名称。相同站位能在书台与符文石间切换，提示与 E 执行一致。原精华长按优先逻辑保留。</td></tr>
<tr><td>出口提前完成</td><td>原触发物件移至 (0,1,60.1)，range 从2.8改为1.5，沿用0.3容差。旧 z=56.2 位置不再提供出口；门前 z=59 可交互。依次核对守卫、碎片、幸存者三项条件，全部满足后才完成。</td></tr></table>
<h2>同一站位与镜头输入的前后画面</h2><p>以下为实际引擎摄像机渲染，前图取自上一轮审查，后图取自本轮真实 WindowsPlayer；未调亮或修图。</p>
'''
for title,before,after in (
    ('侧柱附近：恢复第三人称距离，遮挡柱体淡出','05-camera-east-pier-compression.png','05-east-pier-camera-fixed.png'),
    ('贴墙附近：侧移与抬高，角色保持可见','05-camera-side-wall-compression.png','05-side-wall-camera-fixed.png')):
    body+=f'<h3>{html.escape(title)}</h3><div class="pair"><figure><figcaption>修改前</figcaption><a href="../playtest-review-20261207/images/{before}"><img src="../playtest-review-20261207/images/{before}"></a></figure><figure><figcaption>修改后 · WindowsPlayer</figcaption><a href="packaged/images/{after}"><img src="packaged/images/{after}"></a></figure></div>'
native=OUT/'native/05-selected-target.jpg'
if native.is_file():
    body+='<h2>原生窗口：当前交互目标</h2><p>金色角标标识当前 E 目标，下方显示该物件的交互名称。</p><a href="native/05-selected-target.jpg"><img src="native/05-selected-target.jpg"></a>'
body+='<h2>门前与准备区</h2><div class="pair">'
for name in ('05-door-front-exit.png','05-preparation-fixed.png'):
    body+=f'<figure><a href="packaged/images/{name}"><img src="packaged/images/{name}"></a></figure>'
body+='''</div><h2>验证与保留范围</h2><ul>
<li>原检查点、准备菜单、开战、碎片、幸存者、清房和出口条件保留。实际 AI 样本仍可通过1次血爆与4次普攻点击清房，角色剩82 HP；未将测试夹具的强制清房计作实战。</li>
<li>627 个既有 Crypt/Art 文件摘要全部一致；Packages、ProjectSettings 与既有模型/贴图未改。改动清单含场景、章节代码、符文淡出着色器、QA驱动和两份共享镜头文件。</li>
<li>共享镜头仅新增可选的章节位置求解回调；普通战斗场景仍走原默认求解。其他章节没有完整回归。</li>
<li>自动输入入口仅在 Editor/Development 编译中存在，正常输入默认不被替代；包内审查需显式命令行参数，存档与正常进度隔离。</li>
<li>正式系统批准仍0/13，T01–T16不变，Demo保持Testing。剩余五项审查建议尚未实施。</li></ul>
<p>原生桌面快捷方式出现 Windows“打开文件－安全警告”，未代替用户确认，因此本轮不将桌面 HUD 外观或完整手动通关记为通过。展示图来自已成功运行并验证的 WindowsPlayer 摄像机渲染；金色选中角标的主观外观仍可由用户试玩确认。</p>
<details><summary>首轮失败与修正记录</summary><p>初次无图形设备启动未用于外观验收；后续均使用D3D11。早期移动夹具按终点投影判断，墙边绕行和书台桌面先接触使断言不准确，已改成沿目标方向持续移动并采样所有实体碰撞体的最小净距。实战夹具补齐了原样本的锁定与镜头初始化；开场夹具恢复Human状态后测试。打包首轮发现InputOverride仅编译到Editor，已扩展为开发包测试钩子。保留各attempt日志，最终两环境均54 PASS / 0 FAIL。</p><p>画面检查还发现半透明柱体及前景火焰仍遮挡角色，已改为完整平滑淡出，并保留演出对渲染状态的控制。</p></details>
<h2>交付与证据</h2><p><a href="../../Builds/CryptFourRepairs_20261207/Play_From04.cmd">从04开始试玩新包</a> · <a href="editor/verification.txt">Editor检查</a> · <a href="packaged/verification.txt">实际Player检查</a> · <a href="build-player.txt">构建结果</a> · <a href="unity-build.log">构建日志</a> · <a href="source-change-summary.json">文件变化与美术保全</a> · <a href="summary.json">机器摘要</a></p>
<p>恢复位置：Backups/CryptFourFixes_20261207（1364个原文件副本及摘要）；文档前快照 Backups/DocsSync/20261207T120335948027。没有推送或发布。</p>'''
css='body{max-width:1180px;margin:auto;padding:28px;background:#111721;color:#e4e9f1;font:16px/1.8 system-ui,sans-serif}a{color:#a4ceff}h1,h2,h3{line-height:1.4}.lead{font-size:21px}.box,details{padding:20px;border:1px solid #41516c;background:#1c2637;border-radius:8px;margin:24px 0}table{border-collapse:collapse;width:100%;margin:24px 0}td,th{padding:14px;border:1px solid #41516c;text-align:left;vertical-align:top}td:first-child{width:24%}.pair{display:grid;grid-template-columns:1fr 1fr;gap:16px}figure{margin:0}img{width:100%;height:auto}figcaption{color:#dfbf80;padding:8px 0}@media(max-width:750px){.pair{grid-template-columns:1fr}}'
body=body.replace('/ 10 条既有警告',f'/ {warnings} 条既有警告')
(OUT/'REPORT.html').write_text('<!doctype html><html lang="zh-CN"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>04/05 四项修复与前后对比</title><style>'+css+'</style>'+body+'</html>',encoding='utf-8')

state_path=ROOT/'Docs/03_Management/workflow_state.json'
state=json.loads(state_path.read_text(encoding='utf-8'))
state['updated_date']='2026-12-07'
state['next_action']='试玩04/05四项修复版：实体碰撞、受阻镜头、屏幕目标选择和门前出口交互。Editor与WindowsPlayer各54项通过，构建0错误/10警告；人工完整路线与长期性能仍待验收，Testing。'
state['demo_goal']['crypt_four_repairs_status']='Testing'
state['demo_goal']['crypt_four_repairs_evidence']='VampireHunter_Demo_Independent/Evidence/four-repairs-20261207/REPORT.html'
state['demo_goal']['crypt_four_repairs_build']='VampireHunter_Demo_Independent/Builds/CryptFourRepairs_20261207/Play_From04.cmd'
state['demo_goal']['crypt_four_repairs_validation']='54 Editor and 54 actual WindowsPlayer checks passed; runtime errors 0 in each; build 0 errors / 10 existing warnings; 627 art files unchanged. Full native input playthrough, other chapters and long-term performance not certified.'
state['demo_summary']='按用户选择修复04/05前四项试玩问题：5个实体碰撞体与4个导航障碍，近柱淡出和实墙安全侧移/抬高，屏幕中央可见E目标与角标，出口移至门前。Editor及实际WindowsPlayer各54项通过，构建0错误/10警告；627个既有美术文件未改，Testing。'
state['environment_summary']='Windows Unity2022.3.62f3 / URP14.0.12 / D3D11 / RTX5060 Laptop。本轮54项Editor与54项实际Player检查通过，含真实AI清房、16次方向接近和连续受阻镜头。完整实体键鼠路线、其它章节及长期性能未验收。'
state['next_action']=state['next_action'].replace('10警告',f'{warnings}警告')
state['demo_goal']['crypt_four_repairs_validation']=state['demo_goal']['crypt_four_repairs_validation'].replace('10 existing warnings',f'{warnings} existing warnings')
state['demo_summary']=state['demo_summary'].replace('10警告',f'{warnings}警告')
state_path.write_text(json.dumps(state,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
log_path=ROOT/'Docs/03_Management/CHANGE_LOG.md'
text=log_path.read_text(encoding='utf-8')
entry='2026-12-07 · DEMO-CRYPT-FOUR-PLAYTEST-REPAIRS：按用户逐项选择并要求先修改，修复道具实体碰撞、近柱/墙镜头、E屏幕目标选择与出口锚点。5个实体体积、4个导航雕刻障碍；侧柱镜距4.5m、墙边约3.92m且主角可见，淡出兼容原演出。Editor和实际WindowsPlayer各54项通过，0运行时错误；构建0错误/10条既有警告。627个美术文件摘要不变，清房/碎片/幸存者等条件保留；共享镜头为可选回调，其它章节未全量回归。首轮失败与修正记录保留；完整原生键鼠、长期性能未验收，Testing、正式0/13、T01–T16不变。[报告与前后实景](../../VampireHunter_Demo_Independent/Evidence/four-repairs-20261207/REPORT.html) · [授权](Review_Evidence/CRYPT_FOUR_REPAIRS_20261207.md)。\n\n'
entry=entry.replace('10条既有警告',f'{warnings}条既有警告')
if 'DEMO-CRYPT-FOUR-PLAYTEST-REPAIRS' not in text:text=text.replace('# 文档变更日志\n\n','# 文档变更日志\n\n'+entry,1)
else:text=re.sub(r'2026-12-07 · DEMO-CRYPT-FOUR-PLAYTEST-REPAIRS：[^\n]*\n\n',lambda _:entry,text,count=1)
log_path.write_text(text,encoding='utf-8')
print(json.dumps(summary,ensure_ascii=False,indent=2))

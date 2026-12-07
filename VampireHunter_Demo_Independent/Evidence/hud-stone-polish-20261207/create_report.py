# coding: utf-8
from pathlib import Path
from html.parser import HTMLParser
import hashlib,html,json,re,shutil

OUT=Path(__file__).resolve().parent
PROJECT=OUT.parents[1]
ROOT=PROJECT.parent
checks={}
for name in ('editor','packaged','four-repairs-regression'):
    text=(OUT/name/'verification.txt').read_text(encoding='utf-8')
    item={'passed':len(re.findall(r'^PASS ',text,re.M)),'failed':len(re.findall(r'^FAIL ',text,re.M)),'runtime_errors':int(re.search(r'RuntimeErrors=(\d+)',text)[1]),'exit':int(re.search(r'Exit=(\d+)',text)[1])}
    assert item['passed']>0 and item['failed']==0 and item['runtime_errors']==0 and item['exit']==0,item
    checks[name]=item
build=(OUT/'build-player.txt').read_text(encoding='utf-8');assert build.startswith('Succeeded') and 'Errors=0' in build
warnings=int(re.search(r'Warnings=(\d+)',build)[1])
preservation=json.loads((OUT/'preservation.json').read_text(encoding='utf-8'))
assert preservation['art_files']==preservation['preserved_art_files'] and preservation['physical_signatures_equal']
assert (OUT/'physical-before.txt').read_bytes()==(OUT/'physical-after.txt').read_bytes()
for name in ('04-entry-hud-and-fractured-pier','04-carved-cracked-sarcophagus','04-irregular-vault-fragments','05-preparation-unified-hud','05-preparation-and-full-controls','05-battle-unified-hud','05-shield-broken-hud'):
    assert (OUT/'packaged/images'/f'{name}.png').stat().st_size>100000
build_folder=PROJECT/'Builds/CryptHudStonePolish_20261207'
shutil.copy2(PROJECT/'Builds/CryptFourRepairs_20261207/Play_From04.cmd',build_folder/'Play_From04.cmd')
summary={'date':'2026-12-07','scope':['unified HUD and Rune Stone wording/state','fractured foreground stone silhouettes'],'unity':'2022.3.62f3','urp':'14.0.12','platform':'Windows / D3D11 / RTX5060 Laptop','checks':checks,'build_errors':0,'build_warnings':warnings,'player_framebuffer_images':7,'coffins':4,'rubble_objects':60,'rubble_variants':12,'art_files_preserved':preservation['art_files'],'physical_interaction_parameters_preserved':True,'status':'Testing','full_native_input_playthrough':False}
(OUT/'summary.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding='utf-8')

sections=[
    ('统一后的 HUD 与物件名称','移除左下重复键位框及技能栏重复提示；体力并入状态栏，正常游玩只留一条紧凑按键提示。目标和 E 提示使用 Rune Stone。','05-preparation-unified-hud'),
    ('完整键位集中到准备菜单','按 Esc 查看完整操作；普通状态不显示 F8 调试说明，菜单开启时隐藏底部简短说明。','05-preparation-and-full-controls'),
    ('战斗开始后立即更新','目标标题变为 BLOOD SHIELD，文本转为破盾、回 BP 和躲避预警，不再提示开战。','05-battle-unified-hud'),
    ('破盾状态','护盾被正式破坏后，标题和目标同步显示 SHIELD BROKEN 与 attack now；清房后依次指向碎片、幸存者和出口。','05-shield-broken-hud'),
    ('入口塌石','把单一规则长方体替换成三块带斜断面、破角和错落高度的石体，保留原来的阻挡体积与通路。','04-entry-hud-and-fractured-pier'),
    ('四座石棺','每座采用分层棺身、缺角边缘和两片有裂隙的厚重石盖；铁环、十字、骷髅及周围道具保留。','04-carved-cracked-sarcophagus'),
    ('近景碎石','60 处碎石、拱顶散落石片和移位棺盖使用 12 个共享不规则网格，增加破角和斜切面；没有新增小石头碰撞。','04-irregular-vault-fragments')]
cards=''.join(f'<section><h2>{html.escape(title)}</h2><p>{html.escape(description)}</p><a href="packaged/images/{name}.png"><img loading="lazy" src="packaged/images/{name}.png" alt="{html.escape(title)}"></a></section>' for title,description,name in sections)
body=f'''<h1>04/05 HUD 与近景石材修改</h1><p>2026-12-07 · Unity 2022.3.62f3 / URP 14.0.12 / Windows D3D11</p>
<p class="lead">合并重复按键说明，统一 Rune Stone 名称与战斗阶段提示；改善入口塌石、四座石棺和60处碎石的方块轮廓。</p>
<div class="note"><b>实际验证：</b>编辑器专项 {checks['editor']['passed']} 项、真实 WindowsPlayer 专项 {checks['packaged']['passed']} 项、上一轮四项修复包内回归 {checks['four-repairs-regression']['passed']} 项全部通过，运行时错误均为0。最终构建0错误 / {warnings}条既有警告。
<p>以下7张图片为本轮 WindowsPlayer 的真实呈现帧，包含实际 HUD；无 AI 生成、调亮或图像修饰。使用脚本设置位置与测试状态，不能据此声称完成全流程人工键鼠通关。</p></div>
{cards}
<section><h2>保留范围与限制</h2><ul>
<li>碰撞、导航障碍、交互位置、范围和 action 签名修改前后完全一致；仅 Rune Stone 的显示名称更新。前一轮实体道具、镜头、E选择和出口修复继续通过54项包内回归，含真实守卫AI清房。</li>
<li>627个既有 Crypt/Art 文件均保持原摘要；新材质复用项目原有纯石灰岩贴图，网格和材质副本保存到独立 Generated/HudStonePolish_20261207。Packages、ProjectSettings与共享动作文件没有修改。</li>
<li>游戏文字沿用F27英文UI约束；没有调整战斗数值、感染、BP/C、技能费用或通关条件。</li>
<li>专项HUD破盾测试通过守卫正式 ReceiveBurst 入口建立状态夹具，不作为付费施法/难度验收；付费血爆与真实剑击由独立的54项回归验证。</li>
<li>前景石材多出分块与裂面，需要用户继续验收整体风格。长期性能、其它章节和完整人工路线未全量测试；Demo状态为Testing，正式0/13与T01–T16不变。</li></ul></section>
<details><summary>首轮诊断与修正</summary><p>首次预览借用了石墙材质，砖缝形成不合适的黑色横条，已改用现有无砌缝石灰岩贴图。首次HUD破盾夹具未能释放血爆，后明确区分状态夹具与真实施法回归。隐藏窗口无法导出有效呈现帧，黑帧已被像素检查拒绝；改用可见原生窗口后导出7张有效图片。各首轮日志保留，不计作最终通过。</p></details>
<section><h2>交付与证据</h2><p><a href="../../Builds/CryptHudStonePolish_20261207/Play_From04.cmd">从04开始试玩新包</a> · <a href="editor/verification.txt">编辑器专项</a> · <a href="packaged/verification.txt">实际包内专项</a> · <a href="four-repairs-regression/verification.txt">54项回归</a> · <a href="build-player.txt">构建结果</a> · <a href="preservation.json">文件与物理保全</a> · <a href="summary.json">机器摘要</a>。</p>
<p>恢复：Backups/CryptHudStonePolish_20261207（1376个修改前文件副本及摘要）；文档前快照 Backups/DocsSync/20261207T143424658677。旧试玩包保留，无上传、推送或发布。</p></section>'''
css='body{max-width:1120px;margin:auto;padding:28px;background:#111722;color:#e4e9f2;font:16px/1.8 system-ui,sans-serif}a{color:#a3cdff}h1,h2{line-height:1.4}.lead{font-size:21px}.note,section,details{padding:22px;margin:24px 0;background:#1b2535;border:1px solid #394a63;border-radius:8px}img{display:block;width:100%;height:auto;margin-top:18px}li{margin:8px 0}'
(OUT/'REPORT.html').write_text('<!doctype html><html lang="zh-CN"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>04/05 HUD 与近景石材</title><style>'+css+'</style>'+body+'</html>',encoding='utf-8')
class Links(HTMLParser):
    def __init__(self):super().__init__();self.paths=[]
    def handle_starttag(self,tag,attrs):
        for key,value in attrs:
            if key in ('src','href') and value:self.paths.append(value)
links=Links();links.feed((OUT/'REPORT.html').read_text(encoding='utf-8'));assert all((OUT/path).is_file() for path in links.paths)

state_path=ROOT/'Docs/03_Management/workflow_state.json';state=json.loads(state_path.read_text(encoding='utf-8'))
state['updated_date']='2026-12-07'
state['next_action']='试玩04/05 HUD与近景石材版：紧凑按键提示与准备页完整键位、Rune Stone和实时阶段目标；入口断石、4座分层裂盖石棺、60处不规则碎石。34项Editor、34项Player专项和54项Player回归通过，外观及长期性能继续验收，Testing。'
state['demo_goal']['crypt_hud_stone_polish_status']='Testing'
state['demo_goal']['crypt_hud_stone_polish_evidence']='VampireHunter_Demo_Independent/Evidence/hud-stone-polish-20261207/REPORT.html'
state['demo_goal']['crypt_hud_stone_polish_build']='VampireHunter_Demo_Independent/Builds/CryptHudStonePolish_20261207/Play_From04.cmd'
state['demo_goal']['crypt_hud_stone_polish_validation']=f'34 Editor targeted, 34 WindowsPlayer targeted, 54 WindowsPlayer prior-fix regression checks passed. Runtime errors 0. Build 0 errors / {warnings} existing warnings. Seven actual framebuffer images including HUD. Original physics/nav/interaction authority and 627 art files preserved; full human input/performance pending.'
state['demo_summary']=f'按用户两项选择合并HUD键位提示，Rune Stone名称与战斗/清房阶段即时更新；替换入口塌石、4座石棺与60处碎石渲染网格。34项Editor、34项实际Player专项和54项Player回归通过，构建0错误/{warnings}警告，保存7张含HUD真实游戏帧；原物理/交互参数及627个美术文件不变，Testing。'
state['environment_summary']=f'Windows Unity2022.3.62f3 / URP14.0.12 / D3D11 / RTX5060 Laptop。34项Editor及34项实际Player专项、54项Player回归通过，0运行时错误；最终构建0错误/{warnings}条既有警告。包含真实HUD呈现帧，完整实体键鼠、长期性能及其它章节未验收。'
state_path.write_text(json.dumps(state,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
log_path=ROOT/'Docs/03_Management/CHANGE_LOG.md';text=log_path.read_text(encoding='utf-8')
entry=f'2026-12-07 · DEMO-CRYPT-HUD-STONE-POLISH：按用户两项选择，合并重复HUD与键位说明、统一Rune Stone并动态显示准备/护盾/破盾/清房/出口阶段；入口塌石改三块断石、4座石棺分层与裂盖、60处碎石采用12个不规则共享变体。原碰撞、导航、交互位置/范围/action签名一致，627个既有美术文件摘要不变。34项Editor、34项实际Player专项及54项实际Player回归通过，0运行时错误，构建0错误/{warnings}条既有警告，7张含HUD真实呈现帧。首轮材质/状态夹具/隐藏黑帧诊断保留。Testing、正式0/13、T01–T16不变；完整人工路线和长期性能未验收。[报告与图片](../../VampireHunter_Demo_Independent/Evidence/hud-stone-polish-20261207/REPORT.html) · [授权](Review_Evidence/CRYPT_HUD_STONE_POLISH_20261207.md)。\n\n'
if 'DEMO-CRYPT-HUD-STONE-POLISH' not in text:text=text.replace('# 文档变更日志\n\n','# 文档变更日志\n\n'+entry,1)
else:text=re.sub(r'2026-12-07 · DEMO-CRYPT-HUD-STONE-POLISH：[^\n]*\n\n',lambda _:entry,text,count=1)
log_path.write_text(text,encoding='utf-8')
print(json.dumps(summary,ensure_ascii=False,indent=2));print('Validated report links:',len(links.paths))

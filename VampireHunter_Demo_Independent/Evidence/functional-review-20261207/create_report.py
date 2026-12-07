# coding: utf-8
from pathlib import Path
from html.parser import HTMLParser
import json,hashlib,html,re

OUT=Path(__file__).resolve().parent;PROJECT=OUT.parents[1];ROOT=PROJECT.parent
reports=[json.loads((OUT/'runtime-observations.json').read_text(encoding='utf-8')),json.loads((OUT/'followups/runtime-observations.json').read_text(encoding='utf-8'))]
assert all(not r['errors'] for r in reports)
observations={x['id']:x for r in reports for x in r['observations']}
for key in ('diagonal-speed','free-cursor-dodge','prebattle-target-lock','prebattle-burst-cost','npc-trigger-blocks-heavy','invalid-logical-save','steady-sprint-diagonal','natural-npc-cover'):assert observations[key]['issue'],key
before=json.loads((OUT/'source-before.json').read_text(encoding='utf-8'));expected={x['path']:x['sha256'] for x in before};current={}
for folder in ('Assets/Crypt','Assets/Demo/CombatTest_20261129','Packages','ProjectSettings'):
    for path in (PROJECT/folder).rglob('*'):
        if path.is_file():current[path.relative_to(PROJECT).as_posix()]=hashlib.sha256(path.read_bytes()).hexdigest()
preservation={'baseline_files':len(expected),'current_files':len(current),'changed':[x for x in expected.keys()&current.keys() if expected[x]!=current[x]],'missing':sorted(expected.keys()-current.keys()),'added':sorted(current.keys()-expected.keys()),'temporary_script_removed':not (PROJECT/'Assets/Crypt/Editor/CryptFunctionalAuditTemporary.cs').exists() and not (PROJECT/'Assets/Crypt/Editor/CryptFunctionalAuditTemporary.cs.meta').exists(),'scene_saved':False,'fixes_applied':False,'player_rebuilt':False}
assert not any(preservation[k] for k in ('changed','missing','added')) and preservation['temporary_script_removed'],preservation
(OUT/'source-preservation.json').write_text(json.dumps(preservation,ensure_ascii=False,indent=2),encoding='utf-8')

findings=[
dict(id='G01',priority='P1',title='幸存者交互触发盒能挡住守卫重击',
evidence='同一站位，交互Trigger启用时守卫实际重击伤害为0；临时禁用该Trigger作为对照时伤害为18。补查中守卫从正常出生点(0,45)自行追到右侧NPC附近，重击再次造成0伤害，射线首先命中Surviving villager且isTrigger=true。',
impact='可利用没有实体阻挡作用的交互区域规避守卫重击，影响战斗规则和难度。',
steps='开始05战斗，把守卫引到右侧幸存者附近；走到NPC另一侧，使NPC的互动区域处于守卫与角色之间，站在重击范围内。',
cause='CryptElite.Update 的重击视线使用默认 Physics.Linecast，会将 Trigger 当成实体遮挡。NPC原人物的碰撞体已禁用，实际挡刀的是交互触发盒。',
proposal='重击遮挡检测忽略Trigger，并统一使用实体遮挡层；保留真实墙柱的挡刀效果。',
acceptance='同样站位，开关NPC交互组件不改变重击伤害；实体墙柱依旧能阻挡攻击，翻滚/格挡行为不变。',source='../../Assets/Crypt/Runtime/CryptElite.cs',records=['npc-linecast-True','npc-heavy-True','npc-heavy-False','npc-trigger-blocks-heavy','natural-npc-cover']),
dict(id='G02',priority='P1',title='斜向移动和冲刺比直行快约41%',
evidence='步行直线2.300m/s，W+D斜走3.253m/s；加长加速阶段的补查中，直线冲刺4.500m/s，斜向冲刺6.364m/s，比例均为1.414。',
impact='斜着跑可以更快赶路和躲招，破坏移动速度与走位难度的一致性。',
steps='在无障碍地面分别持续按W和W+D，再加Shift比较；本轮通过相同控制器的原始输入帧测量水平位移。',
cause='CryptCombatDriver未限制二维输入长度，(1,1)的长度为sqrt(2)；CombatFighter自由移动直接用输入长度乘速度。原独立动作场景的输入曾有ClampMagnitude，接入章节时缺失。',
proposal='在章节输入进入运动器前将移动向量限制到长度1；保持转向、步行和冲刺既有速度参数。',
acceptance='W、A、W+D等方向在稳定步行/冲刺阶段的速度一致，攻击中移动和防御移动仍受原有速度限制。',source='../../Assets/Crypt/Runtime/CryptCombatDriver.cs',records=['walk-straight','walk-diagonal','steady-sprint-(0.00, 1.00)','steady-sprint-(1.00, 1.00)','steady-sprint-diagonal']),
dict(id='G03',priority='P1',title='未开战的守卫仍可锁定，Q会白扣资源并增加永久污染',
evidence='没有通过符文石/准备页开战时，中键仍能锁定守卫。实际Q输入使BP从20变0、committedC从25变30；守卫HP仍120，血盾仍在，InCombat仍为false。',
impact='玩家把显示为有效目标的守卫当成战斗对象，却损失资源；这次污染记在战斗外的永久值中。',
steps='05准备状态直接接近守卫但不开战，中键锁定，再将Q释放到守卫附近。',
cause='新控制器的锁定候选只检查存活/距离/视线，没有排除未开战守卫；血爆照常支付费用，但守卫ReceiveBurst因不在战斗而拒绝生效。旧控制路径的未开战提示没有接到新控制器。',
proposal='统一锁定、攻击与技能目标的开战状态校验；针对未开战守卫拦截无效操作并提示使用符文石，避免误扣资源。',
acceptance='开战前守卫不会被当成可战斗目标；误操作有明确提示且不误扣资源，正常开战后仍能锁定和破盾。',source='../../Assets/Crypt/Runtime/CryptCombatDriver.cs',records=['prebattle-target-lock','prebattle-burst-cost']),
dict(id='G04',priority='P2',title='释放鼠标模式下，Space/F/R静默无效',
evidence='自由鼠标时按Space：动作数0、状态Free、体力100；捕获鼠标后同样按键：进入Roll，体力降到80。自由鼠标时F/R同样没有触发动作。WASD在该模式下仍能移动，HUD仍显示Space Dodge。',
impact='启动时或按Tab释放鼠标后，玩家能走动却可能无法及时翻滚、防御或出招，容易误以为按键失灵。',
steps='在启动默认的自由鼠标状态，或用Tab释放鼠标后，按WASD和Space/F/R；再捕获鼠标重复比较。',
cause='这是当前导入控制模式的限制，不是本轮新改坏；CryptCombatDriver在处理翻滚/连招/拔剑前，遇到!captured会直接返回。模式限制没有在常驻提示中说明。',
proposal='让键盘动作独立于鼠标捕获处理，鼠标捕获只约束镜头与鼠标输入；同步明确当前模式提示。',
acceptance='两种鼠标模式均能执行键盘翻滚和装备动作，菜单仍屏蔽动作，输入切换不会产生额外攻击。',source='../../Assets/Crypt/Runtime/CryptCombatDriver.cs',records=['free-cursor-dodge','free-cursor-other-keys']),
dict(id='G05',priority='P3',title='存档缺少部分剧情状态一致性校验',
evidence='仅在隔离目录构造故障档：infected=false、cleared=true、fragment=true、survivorHeard=true、phase=Cleared。主档和备份都使用此合法JSON时，Load仍返回true，没有进入损坏存档恢复。',
impact='若文件出现语法合法但剧情标记矛盾的损坏，可能进入任务目标、守卫和出口状态不一致的世界。本轮未发现正常保存流程会生成这样的状态。',
steps='这是故障注入用例，不是普通游玩步骤；不需要用户改动自己的存档。测试文件均在独立审查目录。',
cause='ValidProgress检查了数值范围和部分标记关系，但没有覆盖清房必须已感染、阶段与清房标记一致等约束。',
proposal='补齐阶段枚举、剧情前置和相关标记的一致性校验；不合法时按现有备份/恢复流程处理。',
acceptance='矛盾故障档被拒绝或安全迁移；正常历史存档仍能载入，原文件与备份不被静默覆盖。',source='../../Assets/Crypt/Runtime/CryptChapter.Persistence.cs',records=['invalid-logical-save'])]
(OUT/'findings.json').write_text(json.dumps(findings,ensure_ascii=False,indent=2),encoding='utf-8')
rows=''.join(f'<tr><td><a href="#{f["id"]}">{f["id"]}</a></td><td>{f["priority"]}</td><td>{html.escape(f["title"])}</td><td>{html.escape(f["proposal"])}</td></tr>' for f in findings)
cards=''
for f in findings:
    cards+=f'<section id="{f["id"]}"><div class="tag">{f["priority"]}</div><h2>{f["id"]} {html.escape(f["title"])}</h2>'
    for key,label in [('evidence','实测证据'),('impact','影响'),('steps','复现'),('cause','原因'),('proposal','建议修改'),('acceptance','验收建议')]:cards+=f'<p><b>{label}：</b>{html.escape(f[key])}</p>'
    cards+=f'<p><a href="{f["source"]}">对应源码</a>；原始观察编号：{html.escape(", ".join(f["records"]))}。</p></section>'
body=f'''<h1>04/05 玩法与功能审查</h1><p>2026-12-07 · 当前 HUD/石材版对应源码与场景 · Unity 2022.3.62f3 / WindowsEditor / D3D11</p>
<p class="lead">确认4个直接影响游玩的功能问题，另有1个故障存档容错缺口。建议先处理交互触发盒挡刀、斜向加速和未开战目标的资源消耗。</p>
<div class="note"><b>本轮范围：</b>移动、鼠标模式、锁定、技能、守卫AI、菜单暂停、死亡重试和读档。没有评估画风、模型风格或灯光。
<p>使用当前生产控制器、输入帧、物理、实际守卫AI及存档API，显式设置测试位置并使用隔离存档。主审查19条观察、补查4条，运行时错误均为0；观察包含缺陷复现，不能记作23项功能通过。不是完整人工键鼠通关，也没有重新构建Player。</p>
<p>核对{len(expected)}个Crypt、动作模块、Packages、ProjectSettings文件：0改动、0增删；临时检查器及meta已移除，场景/资源未保存修改。本轮只记录问题和方案。</p></div>
<table><tr><th>编号</th><th>优先级</th><th>确认问题</th><th>建议</th></tr>{rows}</table>{cards}
<section><h2>本次样本中未发现异常的功能</h2><ul>
<li>准备菜单暂停时，游戏时间及血爆冷却保持不变。</li>
<li>战斗死亡后返回05准备区，HP/动作模块HP/体力均恢复100，控制器启用，战斗状态与临时污染清除，原永久污染和药剂数量保留。</li>
<li>战斗中存档后加载，战斗被中断、临时污染回滚，已消费药剂保留，返回房间标记为05。</li>
<li>主存档语法损坏时成功读取有效备份，显示备份恢复提示，保留已记录的调查标记。</li></ul><p>这些是明确用例的结果，不代表覆盖了所有边界、平台或长期运行情况。</p></section>
<section><h2>原始证据</h2><p><a href="runtime-observations.json">19条主审查观察</a> · <a href="followups/runtime-observations.json">4条补查观察</a> · <a href="unity-functional-audit.log">主日志</a> · <a href="followups/unity-followup.log">补查日志</a> · <a href="source-preservation.json">文件保全</a> · <a href="CryptFunctionalAuditTemporary.cs">临时检查器副本（不在Assets内）</a>。</p>
<p>审查前文档快照：Backups/DocsSync/20261207T145805649314。当前5项发现尚未修复。Demo保持Testing，正式系统批准0/13及T01–T16不变；没有推送或发布。</p></section>'''
css='body{max-width:1140px;margin:auto;padding:28px;background:#111722;color:#e5eaf3;font:16px/1.85 system-ui,sans-serif}h1,h2{line-height:1.4}a{color:#a4ceff}.lead{font-size:21px}.note,section{padding:24px;background:#1b2638;border:1px solid #3c4f6c;border-radius:8px;margin:24px 0}.tag{color:#f0c17c;font-weight:bold}table{border-collapse:collapse;width:100%;margin:24px 0}th,td{border:1px solid #3c4f6c;padding:12px;vertical-align:top;text-align:left}li{margin:8px 0}'
(OUT/'REPORT.html').write_text('<!doctype html><html lang="zh-CN"><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><title>04/05 玩法与功能审查</title><style>'+css+'</style>'+body+'</html>',encoding='utf-8')
class Links(HTMLParser):
    def __init__(self):super().__init__();self.paths=[]
    def handle_starttag(self,tag,attrs):
        for key,value in attrs:
            if key in ('href','src') and value and not value.startswith('#'):self.paths.append(value)
links=Links();links.feed((OUT/'REPORT.html').read_text(encoding='utf-8'));assert all((OUT/p).is_file() for p in links.paths)
summary={'findings':5,'normal_play_findings':4,'fault_injection_findings':1,'observations':sum(len(r['observations']) for r in reports),'runtime_errors':0,'preserved_source_files':len(expected),'game_changes':False,'status':'ReviewOnly_Unfixed'}
(OUT/'summary.json').write_text(json.dumps(summary,ensure_ascii=False,indent=2),encoding='utf-8')

state_path=ROOT/'Docs/03_Management/workflow_state.json';state=json.loads(state_path.read_text(encoding='utf-8'))
state['updated_date']='2026-12-07'
state['next_action']='审阅04/05本轮功能审查：交互Trigger挡守卫重击、斜向移动加速、未开战守卫锁定/Q白扣资源、自由鼠标键盘动作静默失效；另有故障档状态一致性缺口。仅审查未修复，Testing。'
state['demo_goal']['crypt_functional_review_status']='ReviewOnly_FourGameplayFindings_OneFaultInjectionFinding_Unfixed'
state['demo_goal']['crypt_functional_review_evidence']='VampireHunter_Demo_Independent/Evidence/functional-review-20261207/REPORT.html'
state['demo_goal']['crypt_functional_review_validation']='19 main + 4 follow-up runtime observations, zero runtime errors; scripted current controller/physics/guardian AI/save APIs, isolated saves, no OS full playthrough; 1508 scoped source/config files unchanged; no fixes or new Player build.'
state['demo_summary']='按用户要求进行纯玩法/功能复查：确认Trigger挡重击、斜向加速、未开战守卫锁定/Q扣资源、自由鼠标下键盘动作限制4项游玩问题，另有故障存档状态校验缺口。23条运行观察、0运行错误；1508个范围内源码/配置文件不变，临时检查器已移除，未修复或重建，Testing。'
state['environment_summary']='Windows Unity2022.3.62f3 / D3D11。本轮为当前场景真实控制器、物理、守卫AI及隔离存档API复现，含正常出生点追击补查；不是完整OS键鼠通关。死亡/读档/暂停等指定样本正常，发现未修复缺陷，Testing。'
state_path.write_text(json.dumps(state,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
log_path=ROOT/'Docs/03_Management/CHANGE_LOG.md';text=log_path.read_text(encoding='utf-8')
entry='2026-12-07 · DEMO-CRYPT-FUNCTIONAL-REVIEW：按用户要求仅检查玩法/功能，记录4项游玩缺陷与1项故障存档校验缺口：NPC交互Trigger挡守卫重击（0/18伤害对照及正常出生点追击复现）、斜向步行/冲刺均快41%、未开战守卫可锁定且Q扣20BP并增加5永久C却不破盾、自由鼠标模式下Space/F/R静默无效，以及矛盾剧情坏档仍被接受。主审查19条、补查4条运行观察，0运行时错误；菜单冷却暂停、死亡重试、战斗读档回滚与坏主档备份恢复指定用例正常。1508个源码/配置文件摘要不变，临时检查器及meta已移除；未保存场景、修复、重建或推送。Testing、正式0/13与T01–T16不变。[报告与原始证据](../../VampireHunter_Demo_Independent/Evidence/functional-review-20261207/REPORT.html)。\n\n'
if 'DEMO-CRYPT-FUNCTIONAL-REVIEW' not in text:text=text.replace('# 文档变更日志\n\n','# 文档变更日志\n\n'+entry,1)
log_path.write_text(text,encoding='utf-8')
print(json.dumps(summary,ensure_ascii=False,indent=2));print('Local links valid:',len(links.paths))

# coding: utf-8
from pathlib import Path
import json, hashlib, difflib, html

p = Path(__file__).resolve().parents[2]
root, e = p.parent, Path(__file__).resolve().parent
runs = {}
for key in ('editor', 'packaged', 'four-repairs-regression'):
    text = (e/key/'verification.txt').read_text(encoding='utf-8')
    assert 'Exit=0' in text and 'RuntimeErrors=0' in text
    assert not any(x.startswith('FAIL ') for x in text.splitlines()), key
    runs[key] = sum(x.startswith('PASS ') for x in text.splitlines())
manifest = json.loads((root/'Backups/CryptFunctionFixes_20261207/manifest.json').read_text())
known = {x['path'] for x in manifest}
changed = [x['path'] for x in manifest if not (p/x['path']).is_file() or hashlib.sha256((p/x['path']).read_bytes()).hexdigest() != x['sha256']]
added = []
for scope in ['Assets/Crypt', 'Assets/Demo/CombatTest_20261129', 'Packages', 'ProjectSettings']:
    added += [f.relative_to(p).as_posix() for f in (p/scope).rglob('*') if f.is_file() and f.relative_to(p).as_posix() not in known]
art = [x for x in manifest if x['path'].startswith('Assets/Crypt/Art/')]
changed_art = [x for x in changed if x.startswith('Assets/Crypt/Art/')]
changed_scenes = [x for x in changed if x.endswith('.unity')]
assert not changed_art and not changed_scenes
(e/'preservation.json').write_text(json.dumps(dict(baselineFiles=len(manifest), artFilesUnchanged=len(art), changed=changed, added=added, changedArt=changed_art, changedScenes=changed_scenes), indent=2), encoding='utf-8')
diffs = []
for rel in changed:
    if rel.endswith('.cs'):
        old = (root/'Backups/CryptFunctionFixes_20261207/files'/rel).read_text(encoding='utf-8-sig')
        after = (p/rel).read_text(encoding='utf-8-sig')
        diffs.extend(difflib.unified_diff(old.splitlines(True), after.splitlines(True), fromfile='before/'+rel, tofile='after/'+rel))
(e/'production.diff').write_text(''.join(diffs), encoding='utf-8')
build = (e/'build-player.txt').read_text()
assert 'Succeeded' in build and 'Errors=0' in build
exe = p/'Builds/CryptFunctionalFixes_20261207/VampireHunter_Crypt.exe'
summary = dict(date='2026-12-07 Asia/Taipei', checks=runs, runtimeErrors=0, build=build, playerSHA256=hashlib.sha256(exe.read_bytes()).hexdigest(), changedProductionFiles=changed, status='Testing; scoped regressions passed; formal systems 0/13; T01-T16 not executed')
(e/'results.json').write_text(json.dumps(summary, indent=2, ensure_ascii=False), encoding='utf-8')
rows = [
    ('交互触发盒挡守卫重击', '重击射线忽略 Trigger；相同点位开/关 NPC Trigger 都造成18伤害，实体掩体仍挡住伤害。'),
    ('斜向移动加速', '步行直走/斜走均2.3 m/s，冲刺均4.5 m/s；半幅输入仍按比例移动。'),
    ('未开战守卫锁定和 Q 白扣资源', '战斗状态统一过滤锁定、辅助瞄准、威胁和近战命中；无效近战/Q 提示准备菜单或符文石，不扣血能或污染。探索 Q 和开战后破盾均保留；通关后不误报尚未开战。'),
    ('自由鼠标下键盘动作失效', 'Space、F、R 不依赖鼠标捕获或悬停 HUD；菜单暂停仍拦截动作，首次鼠标点击仍只捕获视角。'),
    ('逻辑坏档被接受', '校验阶段、感染、开门、战斗、胜利、奖励、精华、永久堕落和污染的关系；备份回退、双坏档保护、旧版本迁移、死亡与中断恢复均通过。'),
]
body = ''.join('<tr><td>'+html.escape(a)+'</td><td>'+html.escape(b)+'</td></tr>' for a, b in rows)
links = ''.join('<li><a href="'+key+'/verification.txt">'+key+': '+str(n)+' PASS / 0 runtime errors</a></li>' for key, n in runs.items())
report = '''<!doctype html><meta charset="utf-8"><title>04/05 五项功能修复</title><style>body{max-width:1100px;margin:40px auto;padding:0 24px;background:#11161c;color:#e5e7eb;font:17px/1.65 system-ui}a{color:#9bcaff}table{border-collapse:collapse}td,th{padding:14px;border:1px solid #445}pre{white-space:pre-wrap}h1,h2{color:#f0d5a2}</style><h1>04/05 五项玩法与功能修复</h1><p>2026-12-07 · Asia/Taipei · 用户授权：都修改一下。现有美术、场景、URP 材质和灯光文件保持不变。</p><table><tr><th>问题</th><th>结果</th></tr>'''+body+'<h2>真实运行验证</h2><p>Unity 2022.3.62f3 / Windows / D3D11。脚本输入通过当前生产控制器，使用实际物理、守卫AI和隔离存档；不是完整 OS 键鼠人工通关。</p><ul>'+links+'</ul><pre>'+html.escape(build)+'</pre><p>保留范围：'+str(len(manifest))+' 个原始源码/配置摘要；'+str(len(art))+' 个既有 Art 文件未变；场景文件未变。正式审批仍0/13，T01–T16未执行，Demo仍为Testing；其它章节和长期性能未全量回归。</p><h2>过程与恢复</h2><p>首次受限 Unity 进程卡在许可证通信，终止本次拥有的进程后以正常本地权限运行。早期探索 Q 用例在04点位未施放，改用已知空旷的05进门通道后通过，未为此改变技能规则。补充边界测试曾错误写只读 Notice 属性，已改为只读比较并完整重跑。失败日志和首轮结果保留。</p><ul><li><a href="preservation.json">文件保留清单</a></li><li><a href="production.diff">生产差异</a></li><li><a href="results.json">结果摘要和最终可执行文件摘要</a></li><li><a href="../../../Backups/CryptFunctionFixes_20261207/manifest.json">修改前1508文件备份</a></li><li><a href="../../Builds/CryptFunctionalFixes_20261207/Play_From04.cmd">从04试玩新版</a></li></ul>'
(e/'REPORT.html').write_text(report, encoding='utf-8')
print(json.dumps(summary, ensure_ascii=False, indent=2))

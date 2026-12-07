# coding: utf-8
from pathlib import Path
import json, hashlib, difflib, html, wave, audioop

p = Path(__file__).resolve().parents[2]
r, e = p.parent, Path(__file__).resolve().parent
runs = {}
for key in ('editor', 'packaged', 'functional-regression', 'four-repairs-regression'):
    text = (e/key/'verification.txt').read_text(encoding='utf-8')
    assert 'Exit=0' in text and 'RuntimeErrors=0' in text, key
    assert not any(line.startswith('FAIL ') for line in text.splitlines()), key
    runs[key] = sum(line.startswith('PASS ') for line in text.splitlines())
manifest = json.loads((r/'Backups/CryptAudioPass_20261207/manifest.json').read_text())
known = {x['path'] for x in manifest}
changed = [x['path'] for x in manifest if not (p/x['path']).is_file() or hashlib.sha256((p/x['path']).read_bytes()).hexdigest() != x['sha256']]
assert not any(x.endswith('.unity') or x.startswith('Assets/Crypt/Art/') or 'FirstPersonCharacter/Audio/' in x for x in changed)
added = []
for scope in ['Assets/Crypt', 'Assets/Demo/CombatTest_20261129', 'Packages', 'ProjectSettings']:
    added += [f.relative_to(p).as_posix() for f in (p/scope).rglob('*') if f.is_file() and f.relative_to(p).as_posix() not in known]
preservation = dict(baselineFiles=len(manifest), artFilesUnchanged=sum(x['path'].startswith('Assets/Crypt/Art/') for x in manifest), changed=changed, added=added, changedScenes=[], changedOriginalRepositoryAudio=[])
(e/'preservation.json').write_text(json.dumps(preservation, indent=2), encoding='utf-8')
diffs = []
for rel in changed:
    if rel.endswith('.cs'):
        old = (r/'Backups/CryptAudioPass_20261207/files'/rel).read_text(encoding='utf-8-sig')
        after = (p/rel).read_text(encoding='utf-8-sig')
        diffs.extend(difflib.unified_diff(old.splitlines(True), after.splitlines(True), fromfile='before/'+rel, tofile='after/'+rel))
(e/'production.diff').write_text(''.join(diffs), encoding='utf-8')
build = (e/'build-player.txt').read_text()
assert 'Succeeded' in build and 'Errors=0' in build
recordings = {}
for name in ('04-walk-and-flames.wav', '05-combat.wav'):
    with wave.open(str(e/'packaged'/name), 'rb') as w:
        data = w.readframes(w.getnframes())
        metrics = dict(seconds=w.getnframes()/w.getframerate(), channels=w.getnchannels(), rate=w.getframerate(), peak=audioop.max(data, 2)/32768, rms=audioop.rms(data, 2)/32768)
        assert metrics['seconds'] > 2 and .001 < metrics['peak'] < .98
        recordings[name] = metrics
version = {rel: hashlib.sha256((p/rel).read_bytes()).hexdigest() for rel in changed+added}
dll = 'Builds/CryptAudio_20261207/VampireHunter_Crypt_Data/Managed/Assembly-CSharp.dll'
version[dll] = hashlib.sha256((p/dll).read_bytes()).hexdigest()
(e/'final-version-sha256.json').write_text(json.dumps(version, indent=2), encoding='utf-8')
summary = dict(date='2026-12-07 Asia/Taipei', checks=runs, runtimeErrors=0, repositoryClipsReferencedDirectly=5, externalCC0SelectedClips=22, build=build, recordings=recordings, status='Testing; scoped regressions passed; no full native-input or human listening acceptance; formal systems 0/13 and T01-T16 unchanged')
(e/'results.json').write_text(json.dumps(summary, indent=2, ensure_ascii=False), encoding='utf-8')
run_links = ''.join('<li><a href="'+key+'/verification.txt">'+key+': '+str(n)+' PASS / 0 runtime errors</a></li>' for key, n in runs.items())
players = ''.join('<p>'+html.escape(name)+' — '+str(round(info['seconds'], 2))+' 秒，峰值 '+str(round(info['peak'], 3))+'</p><audio controls preload="none" src="packaged/'+name+'"></audio>' for name, info in recordings.items())
report = '''<!doctype html><meta charset="utf-8"><title>04/05 仓库优先音效接入</title><style>body{max-width:1050px;margin:40px auto;padding:0 24px;background:#11161c;color:#e5e7eb;font:17px/1.7 system-ui}a{color:#9bcaff}audio{width:100%;max-width:700px}pre{white-space:pre-wrap}h1,h2{color:#f0d5a2}</style><h1>04/05 仓库优先音效接入</h1><p>2026-12-07 · 用户授权：优先使用仓库的音效，如果没有的就用网上的。</p><p>直接引用仓库 Footstep01–04.wav 与 Land.wav，五条原文件及其元数据未修改。章节没有跳跃，Jump.wav 保留但未误接为翻滚。缺项采用22条已筛选的免费 CC0 音效；未下载另一套脚步替代现成素材。</p><h2>游戏内实际输出试听</h2><p>以下为最终 Windows 包在相机同位置的测试监听器录下的实际混音，不是离线拼接。录音组件仅在显式测试模式创建；为避免与相机过场音源共用回调，将监听器放在相机原点的测试子物体，普通游戏入口不改变监听器。未录麦克风。</p>'''+players+'''<h2>接入行为</h2><ul><li>脚步按实际移动距离触发，随机变体避免立即重复；站立、传送不误播。</li><li>翻滚落地使用仓库 Land.wav；挥剑按攻击窗口同步，三段连招三次破风，提前取消不延迟出声。</li><li>金属格挡、护盾碰撞、血爆释放、破盾、守卫预备/重击/受击和药剂分别触发；技能消耗和伤害规则不变。</li><li>环境和火焰循环做衔接及音量处理；火焰使用空间衰减并限制同时播放数量。</li><li>菜单、焦点暂停和过场暂停同步音源；恢复和跳过演出保留音频资产。</li></ul><h2>验证</h2><p>Unity 2022.3.62f3 / Windows / D3D11。生产控制器输入帧、真实物理/守卫AI、音源采样时钟与监听器DSP输出；存档隔离。不是完整OS键鼠人工通关或人工听感验收，普通声卡/耳机上的主观音量仍可由用户试听调整。</p><ul>'''+run_links+'</ul><pre>'+html.escape(build)+'''</pre><p>原场景文件、627个既有Art文件、仓库音频和meta均保留。共享战斗反馈使用可选回调，其它章节默认行为保留，未全量回归其它章节或长期性能。正式0/13与T01–T16不变，Demo仍为Testing。</p><h2>来源与恢复</h2><ul><li><a href="../../Assets/Crypt/Audio/CREDITS.txt">作者、源页面、许可与处理方式</a></li><li><a href="../../../Sources/Audio_20261207/acquisition.json">下载地址与SHA-256</a></li><li><a href="../../../Sources/Audio_20261207/selection.json">22条选段映射</a></li><li><a href="preservation.json">文件保留校验</a></li><li><a href="production.diff">生产代码差异</a></li><li><a href="final-version-sha256.json">最终源码、资产及程序集摘要</a></li><li><a href="../../../Backups/CryptAudioPass_20261207/manifest.json">修改前1524文件备份</a></li><li><a href="../../Builds/CryptAudio_20261207/Play_From04.cmd">从04启动新版</a></li></ul><h2>过程记录</h2><p>首个下载连接停滞后改用有超时的下载并保存来源。首次导入脚本使用已废弃的预载属性，按本机Unity接口修正。首轮录音回调与相机过场音源共享组件出现7条测试运行错误，改为同位置独立测试监听器；第二轮重复过场受已看标记拦截，改用明确重播入口。最终完整重跑通过，早期日志和验证文本保留。未推送或发布。</p>'''
(e/'REPORT.html').write_text(report, encoding='utf-8')
print(json.dumps(summary, ensure_ascii=False, indent=2))

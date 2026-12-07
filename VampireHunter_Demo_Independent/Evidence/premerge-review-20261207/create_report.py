# coding: utf-8
from pathlib import Path
import json, html, hashlib

p = Path(__file__).resolve().parents[2]
e, r = Path(__file__).resolve().parent, p.parent
runtime = json.loads((e/'runtime-observations.json').read_text(encoding='utf-8'))
preserved = json.loads((e/'source-preservation.json').read_text(encoding='utf-8'))
assert not runtime['errors'] and not preserved['changed'] and not preserved['added']
assert preserved['temporaryInspectorRemoved']
observed = {x['id']: x for x in runtime['observations']}
assert observed['exit-does-not-transition']['issue'] and observed['cross-chapter-state']['issue']
assert not observed['normal-burst-after-draw']['issue']
arena = (e/'remote-CombatArena.cs').read_text(encoding='utf-8-sig')
camera = (e/'remote-CombatCameraRig.cs').read_text(encoding='utf-8-sig')
assert not any(x in arena for x in ['TargetEligible', 'FeedbackAudio', 'CanTarget'])
assert 'ResolvePosition' not in camera
remote = {
    'repository': 'https://github.com/JeremiahTaorong/Vampire-Hunter',
    'date': '2026-12-07 Asia/Taipei',
    'remotePrologueMeta': 'https://raw.githubusercontent.com/JeremiahTaorong/Vampire-Hunter/main/VampireHunter_Demo_Independent/Assets/Demo/Scenes/Prologue_CastleVista.unity.meta',
    'remotePrologueHTTP': 200,
    'remotePrologueGUID': '2a638f3553e0e49eba203cf972a1d52c',
    'localProloguePresent': (p/'Assets/Demo/Scenes/Prologue_CastleVista.unity').exists(),
    'localGitMetadata': any((folder/'.git').exists() for folder in [r, r.parent]),
    'remoteArenaSHA256': hashlib.sha256((e/'remote-CombatArena.cs').read_bytes()).hexdigest(),
    'remoteCameraSHA256': hashlib.sha256((e/'remote-CombatCameraRig.cs').read_bytes()).hexdigest(),
    'remoteArenaHasChapterHooks': False,
    'remoteCameraHasObstructionHook': False,
    'note': 'One guessed Courtyard_LibraryHall path returned 404; not treated as proof that the remote chapter is absent. No full remote clone or current-head merge was performed.'
}
assert not remote['localProloguePresent'] and not remote['localGitMetadata']
(e/'remote-comparison.json').write_text(json.dumps(remote, indent=2), encoding='utf-8')
findings = [
    dict(id='chapter_portals', priority='P1', title='章节出入口仍是试玩边界', evidence='exit 完成后仍停在 Crypt_04_05；return 只提示 Library is not included。', impact='不能从藏书大厅进入/返回，也不会由05继续下一章。', proposal='增加配置化目标场景与出生点，保留守卫、碎片、证词的现有完成条件。', source='Assets/Crypt/Runtime/CryptChapter.cs:267'),
    dict(id='cross_chapter_state', priority='P1', title='跨章节玩家状态尚未移交', evidence='在隔离的有效已清房档设置并保存HP67/C45/BP37/药剂1；直接加载本地已有旧序章后HP100。回到Crypt能恢复67/45/37/1，说明单章存档有效，但没有统一承接。', impact='直接拼接场景会使用各章默认资源，不能保证HP/BP/C、消耗和剧情状态连续。', proposal='统一跨场景玩家快照与章节本地状态入口/出口适配；定义首次进入与重入规则。', source='Assets/Crypt/Runtime/CryptChapter.cs:87'),
    dict(id='build_profile', priority='P1', title='构建校验会覆盖整合场景列表', evidence='临时把序章与Crypt两场景加入Build Settings；执行CryptBuildProfile.Validate后只剩Crypt。探针后已恢复原设置字节。', impact='整合后再次调用现有单章构建脚本，会移除其它章节的构建条目。', proposal='将显式单章配置与只读Validate分离，增加使用完整场景列表的整合构建入口。', source='Assets/Crypt/Editor/CryptBuildProfile.cs:17'),
    dict(id='shared_script_transfer', priority='P1', title='只上传Crypt目录会遗漏共享脚本接口', evidence='当前远端CombatArena无TargetEligible/CanTarget/FeedbackAudio，CombatCameraRig无ResolvePosition；本地Crypt直接引用这些成员。', impact='只迁移Assets/Crypt及场景到当前远端，将出现缺成员编译问题；共享战斗行为也会不一致。', proposal='在远端最新分支上逐项合并CombatArena.cs、CombatCameraRig.cs、CombatFighter.cs及本轮Crypt变更与meta，再做整合编译和回归。', source='Assets/Crypt/Runtime/CryptCombatDriver.cs:49')
]
(e/'findings.json').write_text(json.dumps(findings, ensure_ascii=False, indent=2), encoding='utf-8')
rows = ''.join('<tr><td>'+x['priority']+'</td><td>'+html.escape(x['title'])+'</td><td>'+html.escape(x['evidence'])+'</td><td>'+html.escape(x['proposal'])+'</td></tr>' for x in findings)
checks = ''.join('<li>'+html.escape(x['id']+': '+x['detail'])+'</li>' for x in runtime['observations'] if not x['issue'])
report = '''<!doctype html><meta charset="utf-8"><title>04/05 合并前功能审查</title><style>body{max-width:1200px;margin:35px auto;padding:0 24px;background:#11161c;color:#e5e7eb;font:16px/1.7 system-ui}h1,h2{color:#efd6a5}a{color:#9bcaff}table{border-collapse:collapse}td,th{border:1px solid #445;padding:12px;vertical-align:top}pre{white-space:pre-wrap}</style><h1>04/05 合并前功能审查</h1><p>2026-12-07 · Asia/Taipei · 只检查玩法/功能与章节整合。本轮未修复、保存场景、重建游戏包、提交或推送。</p><p>结论：发现4类合并前问题。出入口与跨章节快照属于独立试玩尚未接入的功能边界；构建配置覆盖和共享脚本缺失则会直接影响整合。当前不能把单章通过视为完整章节联调通过。</p><h2>待处理问题</h2><table><tr><th>优先级</th><th>问题</th><th>证据</th><th>建议</th></tr>'''+rows+'''</table><h2>GitHub迁移状态</h2><p>本地目录没有.git，且缺少远端已存在的新版序章Prologue_CastleVista.unity（远端meta HTTP200，GUID已记录）。应以远端最新工作副本为基础迁入04/05及共享变更，再做完整章节联调。不要把当前目录当作远端完整镜像；本轮没有验证当前远端全部章节或执行合并。</p><p><a href="https://github.com/JeremiahTaorong/Vampire-Hunter">远端说明</a> · <a href="remote-comparison.json">实际读取的远端元数据与摘要</a> · <a href="remote-CombatArena.cs">远端Arena快照</a> · <a href="remote-CombatCameraRig.cs">远端CameraRig快照</a></p><h2>本轮真实运行检查</h2><p>Unity2022.3.62f3 / WindowsEditor / D3D11；17条运行观察，0运行错误。使用正常autoLoad、全新隔离存档、生产故事/技能API；准备菜单装备操作以相同状态变更构造前置，击杀使用可控ReceiveBurst完成，未声称完整键鼠通关。跨场景载入的是本地旧PrologueSettlement，用于状态与生命周期探针，不是当前远端新版序章。实际下一章尚未加载。</p><ul>'''+checks+'''</ul><p>自动拔刀时首次Q被动作互斥拒绝，等待完整拔刀后恢复正常，已排除永久失效。早期探针缺少装备前置、拔刀等待和输入隔离，日志保留，未把这些夹具中断作为产品缺陷。</p><h2>文件与依赖</h2><p>场景和音频库814个依赖未见未恢复LFS指针，场景未解析GUID为0，缺脚本组件0；Assets内重复GUID扫描0。本轮范围内1618个源码/资源/配置摘要全部保持，临时检查器及meta已移除。最近音效轮次257次检查的已测版本摘要仍一致；本轮没有把该257次计作新运行。</p><ul><li><a href="runtime-observations.json">原始运行观察</a></li><li><a href="run-result.txt">退出结果</a></li><li><a href="build-profile-probe.txt">场景列表覆盖复现</a></li><li><a href="asset-audit.txt">依赖检查</a></li><li><a href="source-preservation.json">源码未改证明</a></li><li><a href="findings.json">问题清单</a></li></ul><p>仍为Testing，正式系统批准0/13、T01–T16保持原状态。未验收完整人工路线、长期性能、干净克隆后的冷导入或完整远端章节整合。</p>'''
(e/'REPORT.html').write_text(report, encoding='utf-8')
print('Premerge report: four unresolved integration findings; 17 observations, zero runtime errors; 1618 files unchanged.')

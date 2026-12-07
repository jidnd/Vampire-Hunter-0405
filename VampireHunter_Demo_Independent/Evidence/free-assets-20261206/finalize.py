# -*- coding: utf-8 -*-
"""Finalize this local evidence set only after the real build and checks pass."""
from pathlib import Path
import datetime
import hashlib
import json
import shutil

EV = Path(__file__).resolve().parent
PROJECT = EV.parents[1]
ROOT = PROJECT.parent
BACKUP = ROOT / 'Backups/CryptFreeAssetPass_20261206'
BUILD = PROJECT / 'Builds/CryptFreeAssets_20261206'

summary = json.loads((EV / 'validation-summary.json').read_text(encoding='utf-8'))
result = (EV / 'build-player.txt').read_text(encoding='utf-8')
assert result.startswith('Succeeded\nErrors=0\n')
package = (EV / 'packaged/packaged-effects.txt').read_text(encoding='utf-8')
assert '\nFAIL ' not in package
passed = sum(line.startswith('PASS ') for line in package.splitlines())
assert passed == 16
summary['packaged'] = dict(passed=passed, failed=0, exit=0)
summary['total'] = summary['editor_total'] + passed
summary['build_errors'] = 0
summary['build_warnings'] = int(result.split('Warnings=')[1].splitlines()[0])
summary['run_at'] = datetime.datetime.now(datetime.timezone(datetime.timedelta(hours=8))).isoformat()
(EV / 'validation-summary.json').write_text(json.dumps(summary, indent=2), encoding='utf-8')

manifest = json.loads((BACKUP / 'manifest.json').read_text(encoding='utf-8'))['files']
restored = []
for item in manifest:
    if item['path'].startswith('VampireHunter_Demo_Independent/ProjectSettings/'):
        target = ROOT / item['path']
        before = hashlib.sha256(target.read_bytes()).hexdigest()
        if before != item['sha256']:
            shutil.copy2(BACKUP / 'files' / item['path'], target)
            restored.append(dict(path=item['path'], build_sha256=before, restored_sha256=item['sha256']))
(EV / 'build-settings-restored.json').write_text(json.dumps(dict(restored=restored), indent=2), encoding='utf-8')
(BUILD / 'Play_From04.cmd').write_bytes(b'@echo off\r\ncd /d "%~dp0"\r\nstart "" "%~dp0VampireHunter_Crypt.exe" --crypt-review-session "%~dp0PlayFrom04Save"\r\n')
(BUILD / 'README.txt').write_text('04/05 free CC0 art pass - 2026-12-06\nRun Play_From04.cmd for a separate playtest save. Keep the whole folder together.\nWASD move, mouse look, left click attack, R combo, right button guard, Space dodge, F draw/sheath, E investigate, Q Blood Burst, 1/2 healing, Esc menu.\nOriginal player saves and old builds remain separate.\n', encoding='utf-8')

report = '''# 04/05 免费素材定向换模

2026-12-06，Asia/Taipei。按用户明确要求采用方案 B，并在原 Sketchfab 下载需要登录时，按用户选择使用同类免费 CC0 替代。[授权原话](../../../Docs/03_Management/Review_Evidence/CRYPT_FREE_ASSETS_20261206.md)。范围仅独立 Demo 04/05；状态 Testing，正式系统批准 0/13 与 T01–T16 不变。

## 实际改动

| 内容 | 本轮加入或替换 | 来源与用途 |
|---|---|---|
| 石柱 | 20 根 | Tevy 的 Stone Vault Pillar / Dungeon Stone Pillar；替换门洞、拱架和大厅支柱外观 |
| 祭坛 | 1 座 | Tevy 的 Crypt Altar with Candles；雕刻面向南侧玩家，保留碎片及原交互 |
| 墓碑 | 6 座，3 种造型 | 风化圆顶、尖顶和石十字；位于墓葬与墙边 |
| 石地面 | 108 个原有网格块 | Poly Haven Monastery Stone Floor，2K 颜色、法线与粗糙度，按 1.8m 世界尺度连续映射 |
| 骷髅 | 3 组新增摆放 | 现有完整头骨、无下颌头骨、杆上头骨 |
| 符文石 | 3 座新增摆放 | 现有 Viking Village 红色刻纹石碑 |
| 火把 | 4 支新增摆放 | 现有短柄与立杆 Prefab；章节兼容材质及受限粒子数量 |
| 木质支撑 | 4 个变体 | 现有 pf_pillar_03–06，用于边缘装饰；不记作石柱 |

[完整素材来源与许可](../../Assets/Crypt/Art/ThirdParty/README.md)。6 个固定 v1 GLB 的 SHA-256 及 3 张地面贴图的官方 MD5 均匹配，见 [校验记录](official-download-checksums.json)。原 GLB 归档在本轮 source-downloads；用 Three.js 官方随附的 Meshopt/Basis 解码器离线转成 Unity 原生 Mesh、PNG、URP 材质与 Prefab，游戏运行时不联网。原 Viking Village 的 88 个源文件摘要未变，见 [一致性记录](existing-viking-consistency.json)。

直接修改现有 Crypt_04_05 场景，不重建关卡。原碰撞体、导航资产、交互对象及位置不变；旧柱和旧祭坛仅隐藏外观，原物理和逻辑继续使用。新增装饰不带 Collider 或交互脚本，沿原墓葬、边缘及墙面安排。加入章节 cutaway 以处理新外观的前景遮挡。生成器增加本轮美术接入钩子；重新生成04/05时可重新应用已导入资源。重复应用先恢复记录的原网格、材质及可见性，再接入，不叠加装饰。

## 实测结果

Windows / Unity 2022.3.62f3 / URP 14.0.12 / D3D11 / NVIDIA GeForce RTX 5060 Laptop GPU；各验证使用本轮 Evidence 内的隔离存档。

| 检查 | 结果 | 原始证据 |
|---|---|---|
| 本轮场景、材质、通路和交互 | 14 PASS，0 FAIL，RuntimeErrors=0 | [专项](after/review.txt)、[Unity 日志](unity-after.log) |
| 既有场景修复回归 | 33 PASS，0 FAIL，RuntimeErrors=0 | [结果](scene-regression/targeted.txt)、[日志](unity-scene-regression.log) |
| 既有玩法修复回归 | 29 PASS，0 FAIL，RuntimeErrors=0 | [结果](gameplay-regression/targeted.txt)、[日志](unity-gameplay-regression.log) |
| 新人物、真实刀刃与章节集成 | 55 PASS，0 FAIL | [结果](integration/playmode.txt)、[日志](unity-integration.log) |
| WindowsPlayer 包内检查 | 16 PASS，0 FAIL，PlayerExit=0 | [结果](packaged/packaged-effects.txt)、[日志](packaged/player.log) |
| Windows x64 Development 构建 | Succeeded，0 错误，10 警告 | [构建结果](build-player.txt)、[完整日志](unity-build.log)、[警告摘录](build-warnings.txt) |

共 131 项 Editor/Play Mode 检查加 16 项实际包内检查，全部通过。包内检查覆盖新模型是否随包保留、新材质是否被错误裁剪、地面贴图及新增火把是否实际发射粒子，并保留原战斗效果验证。原始碰撞和互动序列化审计前后相同：[修改前](core-before.txt)、[修改后](core-after.txt)。构建警告来自现有旧 API 脚本、Renderer 配置、雾和 MicroAVL 着色器，本轮未修改这些源文件。

不是新增正式 T01–T16 通过记录，也不将自动输入或镜头渲染记为完整原生键鼠通关。全视角人工试玩、外观满意度及长期性能仍待验收，Testing。

## 画面对照

以下是实际角色、章节和轨道镜头运行时的相机渲染，不包含原生 HUD；未使用生成式图片替代实机画面。

| 位置 | 修改前 | 修改后 |
|---|---|---|
| 04 墓穴整体 | [前](before/04-crypt-overview.png) | [后](after/04-crypt-overview.png) |
| 04 墓葬与材质 | [前](before/04-burial-detail.png) | [后](after/04-burial-detail.png) |
| 05 血祭大厅 | [前](before/05-hall-overview.png) | [后](after/05-hall-overview.png) |
| 05 雕刻祭坛 | [前](before/05-altar-detail.png) | [后](after/05-altar-detail.png) |
| 05 符文与火把 | [前](before/05-rune-and-torch.png) | [后](after/05-rune-and-torch.png) |

## 试玩与恢复

[从04开始的独立存档试玩](../../Builds/CryptFreeAssets_20261206/Play_From04.cmd)。保留整个包目录；正常游戏存档、旧试玩包与旧试玩存档独立保留。编辑器入口仍为 Assets/Crypt/Generated/Crypt_04_05.unity。

修改前备份：[清单](../../../Backups/CryptFreeAssetPass_20261206/manifest.json)。构建产生的 ProjectSettings 变动已恢复为本轮开始前的文件，见 [恢复记录](build-settings-restored.json)。Windows 本机 Python 缺少 IANA 时区数据库，snapshot/sync 使用临时等价 UTC+8 时区对象完成，不修改文档校验工具或基准。

[验证汇总](validation-summary.json)、[包文件清单](package-manifest.json)、[修改差异](changes.diff)、[源码资源清单](source-manifest.json)。无 Git 元数据，没有提交、推送或发布。
'''
(EV / 'REPORT.md').write_text(report, encoding='utf-8')

state_path = ROOT / 'Docs/03_Management/workflow_state.json'
state = json.loads(state_path.read_text(encoding='utf-8'))
state['updated_date'] = '2026-12-06'
state['next_action'] = '试玩免费素材换模版04/05，确认石柱、祭坛、墓碑、石地面与骷髅/符文/火把的观感及遮挡；131项场景/玩法回归与16项包内检查通过，完整实体键鼠、全角度及长期性能待验，Testing。'
goal = state['demo_goal']
goal['crypt_evidence'] = 'VampireHunter_Demo_Independent/Evidence/free-assets-20261206/REPORT.md'
goal['crypt_scope_evidence'] = 'Docs/03_Management/Review_Evidence/CRYPT_FREE_ASSETS_20261206.md'
goal['crypt_free_assets_status'] = 'Testing'
goal['crypt_free_assets_evidence'] = goal['crypt_evidence']
goal['crypt_free_assets_build'] = 'VampireHunter_Demo_Independent/Builds/CryptFreeAssets_20261206/Play_From04.cmd'
goal['crypt_free_assets_validation'] = '14 art + 33 scene + 29 gameplay + 55 integration + 16 packaged checks passed; build 0 errors / 10 warnings; native full playthrough and long-term performance pending.'
state['demo_summary'] = '04/05已接入方案B免费定向换模：20根石柱、雕刻祭坛、6座墓碑、108块地面网格及现有骷髅/符文/火把/木柱装饰；原碰撞、导航与互动保持。131项场景/玩法检查和16项实际包内检查通过，Windows构建0错误/10警告。外观、全角度实体键鼠与长期性能待验，Testing。'
state['environment_summary'] = 'Windows Unity 2022.3.62f3 / URP 14.0.12 / D3D11。当前换模版131项Editor/Play Mode检查及16项WindowsPlayer包内检查通过，构建0错误/10警告；实际相机截图已保存，原生完整通关与长期性能待验。'
state_path.write_text(json.dumps(state, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')

updates = [
    ('README.md', '## 04/05 免费素材换模版（2026-12-06）\n\n已接入20根石柱、雕刻祭坛、6座风化墓碑、108块石地面网格，以及现有骷髅、符文石、火把和木柱装饰。131项场景/玩法检查及16项包内检查通过，Windows构建0错误/10警告。[从04开始试玩](VampireHunter_Demo_Independent/Builds/CryptFreeAssets_20261206/Play_From04.cmd) · [实际截图与完整报告](VampireHunter_Demo_Independent/Evidence/free-assets-20261206/REPORT.md)。外观、完整实体键鼠、全视角和长期性能待验，Testing。下方保留历史交付。\n\n'),
    ('Docs/06_Demo_Integration/CRYPT_04_05.md', '2026-12-06 免费素材定向换模：20根石柱、雕刻祭坛、6座风化墓碑和108个石地面网格更新，新增骷髅、符文石、火把与木柱边缘装饰。原碰撞、导航和交互保留。131项场景/玩法回归与16项包内检查通过，构建0错误/10警告。[最新独立存档试玩](../../VampireHunter_Demo_Independent/Builds/CryptFreeAssets_20261206/Play_From04.cmd) · [来源、真实截图与验证](../../VampireHunter_Demo_Independent/Evidence/free-assets-20261206/REPORT.md)。全角度人工试玩和长期性能待验，Testing。下方为历史版本。\n\n'),
    ('Docs/03_Management/CHANGE_LOG.md', '2026-12-06 · DEMO-CRYPT-FREE-ASSETS：按用户明确授权的方案B与同类免费CC0替代选择，在现有04/05场景接入20根石柱、雕刻祭坛、6座墓碑、108块扫描石地面网格和现有骷髅/符文/火把/木柱。原碰撞、导航、互动和玩法数据保留，新增装饰无碰撞及交互，兼容已有cutaway。131项场景/玩法回归和16项WindowsPlayer检查通过，构建0错误/10警告；新独立存档包CryptFreeAssets_20261206，旧包保留，正式0/13与T01–T16不变，独立Demo Testing。[报告](../../VampireHunter_Demo_Independent/Evidence/free-assets-20261206/REPORT.md)；[授权](Review_Evidence/CRYPT_FREE_ASSETS_20261206.md)。\n\n'),
]
for rel, paragraph in updates:
    target = ROOT / rel
    text = target.read_text(encoding='utf-8')
    position = text.find('\n') + 1
    target.write_text(text[:position] + '\n' + paragraph + text[position:].lstrip('\n'), encoding='utf-8')
print('Report, scope, status and launcher saved. Settings restored:', len(restored))

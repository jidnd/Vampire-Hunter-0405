# 04/05 免费素材定向换模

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

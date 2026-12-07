# 04/05 四项场景与交互修复

2026-12-06，Asia/Taipei。用户要求“把这四项进行修改”，[原话与范围](../../../Docs/03_Management/Review_Evidence/CRYPT_SCENE_FIX_20261206.md)。仅独立 Demo 04/05，保持 Testing，正式系统和 T01–T16 不变。

## 修复

1. **靠墙/柱时主角挡镜头**：新增章节局部 `CryptCameraVisibility`。相机距人物观察中心小于 1.1m 时临时隐藏挡镜头的人物网格，恢复到 1.35m 后重新显示，避免阈值附近反复闪动。保留原相机碰撞和轨道，不把相机强推出墙外，不改变人物物理、动画、刀刃或输入。
2. **04 入口前景**：按相机到主角脚部、躯干、头部的视线检查入口可见方块，遮挡时仅临时隐藏网格；视角离开后恢复。返回触发器、E 交互及前轮新增的实体入口边界全部保留。
3. **05 幸存者遮挡**：使用实际启用 NPC 网格的包围范围判断是否挡在相机和主角之间，挡住时临时隐藏 NPC 网格；转开镜头后恢复。保留幸存者和证词交互，不启用原来关闭的其他模型模块。组件停用/销毁时还原它自己修改过的可见性。
4. **精华隔柱吸收**：章节统一提供范围及实体视线判断，HUD 目标选择与 `TryAbsorb` 启动均采用该判断；被柱/墙挡住时提示绕行，拒绝开始引导。绕行到可见位置后按原规则长按 E，原 35 HP / 8 BP、引导互斥和一次性消费不变。

可见性采用临时显示/隐藏，不宣称实现透明材质渐变。演出期间恢复本组件的网格开关，演出继续独立控制原有 cutaway 标志，避免演出结束后留下永久隐藏。新增逻辑由现有章节驱动在启动时安装，无需重建或重存场景；导入的 CombatFighter/CombatMotion/CombatCameraRig 和动作资源未修改。占位物美术、旧火把文案及重复按键提示不属于本次四项范围。

## 验证

Windows 11 / Unity 2022.3.62f3 / URP 14.0.12 / D3D11 / NVIDIA GeForce RTX 5060 Laptop GPU。测试存档全部在本轮 Evidence 内，不读写玩家正常进度。

- [33 项场景专项](targeted.txt)：33 PASS、0 FAIL，RuntimeErrors=0、Exit=0；[日志](unity-targeted.log)。覆盖 04 两侧墙/05 石柱原复现位置、保持墙体防穿透、移开后人物恢复、入口隐藏/还原及返回交互、真实入口演出接管/恢复、幸存者隐藏/还原与实际 E 证词、组件停用恢复、隔柱两种启动入口拒绝且无资源变化、绕柱吸收及原引导/结算、近墙隐藏人物时真实刀刃仍造成 32 伤害。
- [前轮玩法修复回归](gameplay-regression/targeted.txt)：29 PASS、0 FAIL，RuntimeErrors=0、Exit=0；[完整日志](unity-gameplay.log)。覆盖入口跌落、菜单后摇/F8、E 短按/长按及调查重叠选择。
- [新人物集成回归](integration/playmode.txt)：55 PASS、0 FAIL，运行时错误 0、Exit=0；[完整日志](unity-integration.log)。实际走跑、拔收剑、32 普攻/72 连招/回 BP、守卫 AI 格挡、翻滚、感染回环、失焦/模态暂停、重试和存档保护均重新检查。
- [Windows x64 Development 构建](build-player.txt)：Succeeded、Errors=0、Warnings=6；[构建日志](unity-build.log)，[警告摘录](build-warnings.txt)来自既有第三方脚本和 Renderer 回退等配置。
- [实际 WindowsPlayer 包内检查](packaged/packaged-effects.txt)：12 PASS、0 FAIL、PlayerExit=0，无运行时错误；[日志](packaged/player.log)。验证新包启动时章节组件和预警/粒子等资源正常，不将这些效果检查冒充实体键鼠通关或全部相机角度验收。

实际相机渲染对照（不包含原生 HUD）：

| 场景 | 修改前 | 修改后 |
|---|---|---|
| 04 西墙 | [原衣服遮满画面](../scene-review-20261206/04-west-wall-yaw90.png) | [近距保持环境视野](04-west-wall-fixed.png) |
| 04 入口 | [黑色前景](../scene-review-20261206/focused-04-entry-before.png) | [保留交互并移除视线遮挡](04-entry-fixed.png) |
| 05 幸存者 | [NPC 挡住主角](../scene-review-20261206/focused-05-survivor-before.png) | [遮挡时隐藏 NPC](05-survivor-fixed.png)、[转开后恢复 NPC](05-survivor-restored.png) |

检查通过不等于全部可见 UI、角度、分辨率或完整实体键鼠通关通过；长期性能和战斗平衡仍待完整试玩。前轮 7 段路线来自场景复查，本轮不将其记为重新执行的路线验收。

## 交付与恢复

新包：[Play_From04.cmd](../../Builds/CryptSceneFix_20261206/Play_From04.cmd)，同目录 `VampireHunter_Crypt.exe`，请保留整个包目录。使用新包自己的 `PlayFrom04Save`；旧包和旧试玩存档保留。编辑器仍使用 `Assets/Crypt/Generated/Crypt_04_05.unity`。

代码差异：[changes.diff](changes.diff)；[来源摘要](source-manifest.json)；[一致性核对](consistency.json)；[新包摘要](package-manifest.json)；[计数汇总](validation-summary.json)。现有场景文件和 260 个生成世界资源保持摘要不变；原修复包的 256 个文件未变化。构建生成的设置已留副本并恢复本轮开始前内容，见 [build-settings-restored.json](build-settings-restored.json)。新运行时组件和 Editor 专项检查均包含对应 meta。

恢复：[修改前备份](../../../Backups/CryptSceneFix_20261206/manifest.json)。未修改冻结 GDD、正式审批或其他章节；没有 Git 元数据，没有提交、推送或发布。

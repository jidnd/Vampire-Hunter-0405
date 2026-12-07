# 04/05 三项体验补充

2026-11-08 实施，2026-11-09 继续核对 Windows 包并收尾。独立 Demo，状态 Testing。授权见 `Docs/03_Management/Review_Evidence/CRYPT_EXPERIENCE_HUD_20261108.md`。沿用 GDD §§2–6、9–10、R27/R29/R30/R47/R60/R66/R67/R70/R73/R75/R77/R82/R84，以及 F02/F09/F11/F15/F16/F21/F24–F29/F34/F38 与 SCM N-04/N-05 的既有原型规则。未修改冻结规则，正式系统 0/13 批准、T01–T16 未执行不变。

## 本轮结果

1. 技能栏显示血爆、药剂和再生的可用条件、费用、施法/引导、冷却数字与进度条、资源不足及暂停/死亡等状态。Human 不提前显示血系信息。UI 和真实释放共用状态查询，前摇不提前扣费或开启冷却；Fallen 的额外污染显示与实际结算均为 0。调大字号并调整底部文字位置，保留暗色、旧金色和血红色表现。
2. 当前存活目标脚下增加细金色括角；战斗状态条区分 SELECTED / APPROACHING / ATTACKING。标记跟随敌人，不拦截点击，随目标切换、地面点击、菜单、死亡、重试与目标失效更新。采用独立运行时材质并清理资源。
3. 三种策略各进行三场真实 AI 战斗，比较站桩、按预警闪避，以及开局血爆打空后恢复。没有增加伤害、减伤、资源赠送、无敌时长或治疗支持。结果支持本轮维持原参数。

## 验证与证据边界

环境：Windows / Unity 2022.3.62f3 / URP 14.0.12 / AI Navigation 1.1.6 / D3D11，4 workers。`CryptVerification.RunAll` 生成场景、真实 Play Mode 检查和 Windows x64 Development Build。最终次数、构建结果及逐场数据见下方最终运行记录。

保留上一轮 217 项检查，新增技能状态/实际使用一致性、释放后冷却、暂停时钟、Fallen 实际释放费用，以及目标标记跟随、隐藏、切换、失效、死亡和重试验证。三策略经过共享移动器、实际 AI、普攻/血爆命中与 Dodge 输入帧；初始预设为 100 HP / 20 BP。脚本反应时点用于可重复比较，不等于真人难度或手感验收。

11 月 9 日 Windows 实际窗口检查过 READY、NEED BP、FULL HP、CASTING、PAUSED、DEFEATED 与费用提示；调整后的小字及底部快捷键可见。实际鼠标可导航、Q 可前摇并按实际费用释放、Esc 可切换准备菜单。有限窗口操作中也出现过站桩死亡，不把这段过程称为完整人工通关。

实际窗口检查发现：后续复制把隔离工程生成场景换回旧版本，导致代码和编辑器测试虽有目标标记，包内缺少组件。已重新执行生成、完整回归与构建，再收回生成场景；收集工具新增组件 GUID 和构建成功校验，拒绝收集缺失目标组件的旧场景。没有据此擅改共享鼠标射线逻辑。

`selected-guardian.png` 等为 Editor 场景相机实渲染，不能当作含 IMGUI 的 Windows HUD 截图。`hud-*.state.txt` 仅是状态文本。隐藏窗口导出得到黑帧，已保留在 `failed-hidden-captures` 并排除；旧导出的零退出码不能证明图像有效，开发导出入口现增加可见像素检查并拒绝黑帧。窗口审阅来自 Computer Use 实际观察，未另存有效 HUD 截图。

`first-playmode.txt` / `first-balance*` 为较早一轮数据；`unity-delivery.log` 保留早期 Average 类型转换编译失败，随后已修复。`unity-final.log` 为此前完整通过；`unity-final-ui-build.log` 是旧生成场景上的排版重建，不作为最终场景交付依据。最终依据为 `unity-regenerated-delivery.log` 与最终 `playmode.txt` / `build-player.txt` / `balance.csv`。

## 交付与恢复

- 完整 Windows 包：`Validation/Crypt/Builds/CryptPrototype/`，运行 `VampireHunter_Crypt.exe`，保留同目录数据和 DLL。Esc → `05 / Ready` 直测；`04 / Human` 从感染前开始。
- 主工程：`VampireHunter_Demo_Independent/Assets/Crypt/Generated/Crypt_04_05.unity`。隔离工程的生成资源和 GUID 已收回；代码与证据摘要见 `implementation-manifest.json`，共享脚本差异见 `shared-runtime.diff`。
- 玩法测试使用 Evidence 下独立 test-saves。实际 Windows 试玩沿用本原型自己的存档，开发预设会重置它；不接触旧序章存档。
- 修改前 Crypt 在 `Backups/CryptV2_BeforeExperienceHUD_20261108/Assets_Crypt`，共享脚本在本目录 `before`。文档快照包括 `Backups/DocsSync/20261108T220252802249`、`20261109T194048291876` 和 `20261109T194945822749`。

未完成的验收：真人连续路线与技能/闪避手感、首次玩家理解、各分辨率 UI、长时间性能与完整序章/A/B 示例回归。02/03/06 实体连通、完整形态及圣系成长仍属既有后续范围。本目录无 Git 元数据，本轮未提交、推送或发布。

## 最终运行记录（2026-11-09）

重新生成场景后：**271 PASS、0 FAIL、Exit=0**。最终包构建 **Succeeded，Errors=0，Warnings=2**；两条为既有 MicroAVL shadergraph 负数 pow 提示，未在本轮修复。完整记录见 `build-player.txt` 与 `unity-regenerated-delivery.log`。

| 策略 | 场次 | 用时/秒 | 剩余 HP | 承伤 | 闪避 | 血爆 | 结算 C | 通关 |
|---|---:|---:|---:|---:|---:|---:|---:|---|
| 站桩 | 1 | 8.01 | 34 | 66 | 0 | 2 | 35 | 是 |
| 站桩 | 2 | 8.02 | 34 | 66 | 0 | 2 | 35 | 是 |
| 站桩 | 3 | 8.02 | 34 | 66 | 0 | 2 | 35 | 是 |
| 按预警闪避 | 1 | 9.53 | 100 | 0 | 3 | 2 | 35 | 是 |
| 按预警闪避 | 2 | 9.51 | 100 | 0 | 3 | 2 | 35 | 是 |
| 按预警闪避 | 3 | 11.53 | 82 | 18 | 3 | 2 | 35 | 是 |
| 开局打空后恢复 | 1 | 23.65 | 76 | 24 | 8 | 3 | 40 | 是 |
| 开局打空后恢复 | 2 | 19.05 | 76 | 24 | 6 | 3 | 40 | 是 |
| 开局打空后恢复 | 3 | 21.37 | 76 | 24 | 7 | 3 | 40 | 是 |

站桩平均承伤 66 HP，闪避平均 6 HP；打空恢复每场承伤 24 HP，三场均重新取得 BP 后通关。站桩/闪避各释放两次血爆，C=35；打空恢复释放三次，C=40。没有使用药剂或再生。维持原参数，后续真人测试再判断预警理解和操作容错。

最终包实际窗口补检：在 05 Ready 预设，鼠标点击守卫后金色四角出现并随目标稳定显示，点击地面后标记消失且角色实际寻路；确认包内已含目标标记。源/隔离工程共 321 个 Crypt 及相关共享文件逐字节一致；完整包 230 个文件的 SHA-256 见 `final-package-manifest.json`，核对见 `delivery-consistency.txt`。

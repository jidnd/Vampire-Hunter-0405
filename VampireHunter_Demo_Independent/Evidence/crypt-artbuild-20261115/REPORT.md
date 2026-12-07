# 04/05 画面打磨更新 Windows 包

2026-11-15。授权见 `Docs/03_Management/Review_Evidence/CRYPT_ART_DELIVERY_20261115.md`。对应 SCM N-04/N-05、O-08、C-11，沿用 GDD 与 F 登记簿的既有玩法。本轮只交付已有视觉打磨并修复保存/构建一致性，不改变战斗数值、剧情、流程或冻结规则。独立 Demo 保持 Testing；正式系统批准 0/13 与 T01–T16 未执行状态不变。

## 本轮纳入的视觉修改

- 地砖采用错缝排列、轻微大小/高度/朝向变化、冷暖石色及少量细裂缝；碎石增加形状、旋转和层次。导航继续使用独立基础面。
- 守卫保留原骨骼与重击动作，改善冷灰黑甲、磨损边缘和冷暖补光；缩小胸前血核。
- 仅在 Crypt 实例移除火把的灰白烟团，保留火焰和火星；低处雾改为更暗、更贴地的长条渐隐。
- 加宽并增强石缝血脉可读性，Human 阶段仍隐藏；血爆保留暗红中心，增强红色短碎片和瞬时光，保持与橙红危险预警的区分。
- 保留本轮较亮的环境光与较轻的暗角配置，修复 Bloom、Vignette、Tonemapping 未作为资源子对象持久保存的问题，让配置重载并进入 Windows 包。值仍为 Bloom 0.25、阈值 1.2、Vignette 0.16、ACES。

## 工程与验证方式

Unity 2022.3.62f3 / WindowsEditor / URP 14.0.12 / AI Navigation 1.1.6 / D3D11 / 4 workers。源工程 `VampireHunter_Demo_Independent`，隔离验证工程 `Validation/Crypt`。

`CryptVerification.RunAll` 重新生成场景、保存后重开，再执行原 271 项局部检查与三项后处理保存检查，最后构建 Windows x64 Development 包。实际玩法走共享移动器、NavMesh、真实 AI 和动作结算；三种策略各三场。脚本输入帧不是 OS 键鼠连续试玩。

生成器在重建旧 Renderer 资源前解除隔离工程当前管线，避免生成中出现旧 Renderer 丢失提示；只在本来使用 Crypt 管线的范围内重新绑定。后处理组件加入同一 profile 资源并保存。证据收集工具支持指定新目录，保留旧轮结果，并拒绝失败的回归/构建、缺少目标组件的旧场景以及含空后处理组件引用的配置。

首次新增检查错误地使用 `AssetDatabase.IsSubAsset` 判断隐藏的 Volume 组件。诊断显示组件已有资源路径且 `EditorUtility.IsPersistent=True`，但该 API 返回 False；已修正为检查三个组件均持久、属于同一资源、磁盘引用非空、重载参数一致。失败原始记录为 `initial-profile-check.txt`、`named-profile-check.txt`、`diagnostic-profile-check.txt`，相应日志与 `diagnostic-profile-state.txt` 保留，不计为通过。

最终结果、Windows 窗口观察与交付校验在本报告后续记录。完整原始日志为 `unity-delivery.log`，功能结果为 `playmode.txt`，构建结果为 `build-player.txt`；`balance.csv` 保留逐场数据。Editor 相机截图不包含 IMGUI，不能替代 Windows HUD 或完整人工通关证据。

## 交付与恢复

试玩包目标：`Validation/Crypt/Builds/CryptPrototype/VampireHunter_Crypt.exe`，保留整个目录的数据与 DLL。Esc → `04 / Human` 从感染前测试；Esc → `05 / Ready` 直接测试大厅。开发预设会重置本原型自己的存档。

旧包、修改前 Crypt 源码及原收集工具已保存在 `Backups/Crypt_BeforeArtDelivery_20261115/`；旧包 230 个文件已按上一轮 SHA-256 清单核对一致。文档修改前快照为 `Backups/DocsSync/20261115T162133535526`。五个相关共享运行时脚本修改前副本在本目录 `before/`，本轮不改共享玩家或旧序章场景。

仍待验收：真人连续路线、动作手感、首次玩家理解、各分辨率 UI 与长时性能；02/03/06 实体联通与完整形态等范围不在本轮。未提交、推送或发布。

## 最终结果（2026-11-15）

- 完整局部回归：**274 PASS、0 FAIL、Exit=0**。保留原 271 项，增加三项后处理持久化/引用/重载参数检查。
- Windows x64 包：**Succeeded、Errors=0、Warnings=2**。两条是既有 MicroAVL shadergraph 的负数 pow 提示；本轮没有声称修复。
- 九场真实 AI 战斗全部通关。站桩平均承伤 66 HP；脚本预警闪避此轮平均 0 HP；开局打空后恢复平均 24 HP，三场都重新获得 BP 后通关。未使用药剂/再生或强制伤害/资源注入，维持原数值；与上一轮的反应时序差异不能当作真人难度或性能改善结论。逐场数据见 balance.csv。
- 新生成场景包含暖色守卫补光、6 层贴地雾、135 个静态石块分组、两个供能晶体，没有 fx_smoke；生成摘要见 generated-features.json。
- 主工程/隔离工程 447 个 Crypt 及相关共享文件逐字节一致，Crypt 文件集合一致；5 个共享运行时脚本本轮未改。完整包 231 个文件已生成 SHA-256 清单，其中 8 个文件相对旧包改变或新增。清单见 final-package-manifest.json、package-changed-files.txt、delivery-consistency.txt。

## Windows 实际窗口复查

通过 computer-use 技能检查冷启动画面、Esc 菜单、05 Ready 开发入口、鼠标实际导航、选中守卫金色括角、正常技能卡和 Q 释放。包内可见错缝地砖与细裂缝、调整后的守卫冷暖照明、较暗贴地雾；火把保留火焰且没有原灰白烟团。实际 Q 释放画面中看见增强后的红色碎片，BP 20→0，C 25→30，HUD 显示 Recovery 和释放费用。最后恢复 05 Ready；这不是完整真人路线或战斗通关。窗口截图由工具现场展示，未另存为文件证据。

Windows Player 日志仍有两条启动期“Failed to create agent because there is no valid NavMesh”，与上一轮 standalone-capture.log 一致；随后实际鼠标导航正常。本轮保留该既有初始化提示，不宣称日志完全无警告。日志副本见 windows-player.log。

本轮完成用户要求的本地 Windows 画面更新；未进行长时性能和全序章回归，未推送或发布。

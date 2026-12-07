# 04 血印/旧封印实际点击缺陷修复

2026-11-16，独立 Demo，Testing。用户明确反馈“能移动，但血印或旧封印点不到”，承接既有可玩制作授权进行纠错；[范围记录](../../../Docs/03_Management/Review_Evidence/CRYPT_INTERACTION_20261116.md)。

## 复现与覆盖缺口

[初始真实射线/点击结果](click-probe.txt)：从 Z=16 和 Z=18.8 点击血印中心，相机射线首先命中 `Carved circular blood-seal plinth`，而非后方的隐藏交互框；没有选择交互，落入地面寻路并提示不可达。血印外圈没有落在原小交互框内。旧封印中心可点击，部分右边缘被倒塌石柱挡住。

圆柱台体使用了原始 CapsuleCollider；非均匀缩放使其碰撞不贴合低矮的可见圆柱。前几轮感染演出测试直接调用章节交互，未验证可见表面的真实鼠标选取；该覆盖缺口已补上，不把旧通过数当作本次真实点击已经正确的证据。

本机正常存档只读检查另显示 infected=true、echoAttuned=true、resumeRoom=4，即已经完成 04 的感染和旧封印调谐。原载入底部提示仍沿用初始“调查血印”，容易误导玩家再次点击已完成机关。没有修改或重置该存档；摘要/状态见 `original-save-readonly.json`。

## 修复

1. 血印台的实体碰撞改用真实低矮 MeshCollider，选中石台时映射至原来的单一血印交互。没有创建重复剧情事件。
2. 可见圆形区域使用扁平点击面，血印中心/外圈、旧封印石板/可见环边都可选择；新增命中层只由 Crypt 的选择器查询，普通技能/攻击射线忽略该层，不新增战斗遮挡。点击面放在纯视觉血脉层之外，仍不参与导航烘焙。
3. 章节选择器只处理最近的实际表面，并忽略玩家自身碰撞；墙和倒塌石柱继续阻挡后方交互，不穿墙选择。点击仍调用原自动靠近/交互路径，切换交互时取消尚未释放的普攻。
4. 鼠标悬停显示英文机关名和“Left click to investigate / attune”。已完成机关显示 Investigated / Attuned，并在点击时给出当前下一步，不重播感染、不重复扣费。
5. 载入进度后底部提示按真实状态生成：未感染调查血印；未调谐沿血脉回头；04 完成则提示通道已开、继续北上到 05。

原正常存档、感染第 7 秒单次结算、9/13/10 秒演出、BP/C、战斗数值和其它章节保持原样。修改限 Crypt；共享 DemoMovement、DemoInteractable 和人物 Prefab 未修改。关联 F09/F15/F36、SCM S01/S07/S08/S09/S11/S13、N-04/N-05。

## 交付入口

- **从 04 开始自由玩**：`Validation/Crypt/Builds/CryptInteractionPreview_20261116/Play_From04.cmd`，首次使用新的独立 PlayFrom04Save，之后继续该槽位；不会覆盖原正常进度，不会自动连续播放完三段或跳到 05。
- **继续原正常进度**：`Validation/Crypt/Builds/CryptInteraction_20261116/VampireHunter_Crypt.exe`。本机已完成 04 的存档可以直接往北进入 05。
- **只看三段动画**：同一预览包中的 `Preview_Cinematics.cmd`，使用另一独立 PreviewSave；与上面自由试玩入口区分。

## 验证

环境 Windows / Unity 2022.3.62f3 / URP 14.0.12 / AI Navigation 1.1.6 / D3D11。全部用独立测试存档。

- 新增真实鼠标帧从 Crypt 的生产 Update 输入路径进入，经过相机射线、自动寻路和原交互事件；不以直接调用 Interact 作为点击正确的证据。检查血印中心/左右环、旧封印石板/左侧环、Human 隐藏状态、完成反馈、墙体阻挡、HUD 屏蔽与普攻中切换交互。
- [105 项专项](cinematic-checks.txt)全部 PASS（原 81＋新增 24），0 FAIL、Exit=0；[303 项完整回归](playmode.txt)与[九场 AI 战斗](balance-summary.txt)通过。[标准](build-player.txt)/[独立试玩检查包](build-player-development.txt)均 Succeeded、Errors=0、Warnings=0，进程退出码 0；`unity-final.log` / `unity-preview-build.log` 保留原始输出。
- 第一次新增旧封印点击面置于血脉视觉根下，触发既有“纯视觉层无 Collider”检查；已移至独立装饰根并增加感染前不可发现的检查，未放宽原视觉/导航约束。初始失败保留 `initial-playmode.txt` / `initial-full.log`。
- [原生窗口](native-review.txt)真实鼠标点击血印环边，观察到悬停提示、自动靠近、感染演出及 BP=20/C=25。回程阶段发生 `failed to activate captured window`；刷新绑定后重试一次仍失败，停止原生输入，不宣称原生 04 完整通关。旧封印中心/左环及开门由生产鼠标输入 Update 的专项覆盖。原正常存档在原生检查前后 SHA-256 一致。
- [516 个 Crypt 文件](source-consistency.json)主/隔离工程一致；[改动记录](changed-files.json)确认 234 个共享/工程配置摘要未变。`package-manifest.json` 记录交付包摘要（标准 145 文件，含自由试玩入口的检查包 231 文件）。

## 恢复与状态

源码/配置备份 `Backups/CryptInteraction_20261116/manifest.json`（1254 文件）；文档快照 `Backups/DocsSync/20261116T220102827678`。旧包和旧证据保留。临时初始复现脚本移出 Assets，归档为 `initial-click-probe.cs`。

正式系统批准 0/13，T01–T16 不变；独立 Demo 保持 Testing。没有修改其它章节、提交或推送。

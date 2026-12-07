# 04/05 三项流程修复

2026-11-16；独立 Demo，状态 **Testing**。授权为用户“先修 1–3”，见 [授权记录](../../../Docs/03_Management/Review_Evidence/CRYPT_FLOW_FIXES_20261116.md)。原问题和复现证据保留在 [审阅报告](../crypt-flow-review-20261116/REPORT.md)。

## 修复结果

1. **统一开战区域检查。** 菜单按钮和场景开战交互均使用章节的 `InBattlePreparationArea` 条件。沿用准备点 7 米范围，同时根据战斗门实际 BoxCollider 的内侧表面及玩家 NavMeshAgent 半径加 0.05 米安全余量，要求整个玩家导航胶囊跨过门。门外/门槛请求不播放亮相、不封门、不开始仪式、不补 BP、不关闭准备菜单；进入门内后仍先播放首次 05 亮相，再由玩家主动开战。使用门的局部几何计算，避免读取关闭状态下为空的 Collider.bounds。
2. **章节声音随演出暂停。** 导演同步暂停/继续 CryptSoundscape 的环境音、心跳和事件音；暂停期间冻结音量渐变并拒绝新的事件音。结束、跳过和取消都会解除暂停。继续使用音源 Pause/UnPause 保留播放位置，不使用全局 AudioListener 暂停，也不修改其它章节声音。
3. **章节内缓存已看记录。** CryptCinematics 缓存 04/05 两个已看标记；首次加载、存档目录变化和章节切换存档时读取，完成/跳过时更新内存，取消不标为已看。共享播放器继续负责原有 JSON 持久化。正常入口轮询和 GuardianSeen 查询不再每帧读盘；正常存档/Development 隔离存档切换后刷新各自标记。

本次仅修改 Crypt 章节运行代码、验证代码、生成资产和记录；共享脚本、其它章节、存档 schema=3、感染 BP/C 数值、战斗数值、9/13/10 秒镜头与分镜均未改动。审阅第 4–6 项的引导/动作/构图打磨未实施。关联 F16/F28/F36、SCM S07/S05/S01/S13/S12、N-04/N-05；不改变冻结规则。

## 交付

- 标准试玩：`Validation/Crypt/Builds/CryptFlowFixes_20261116/VampireHunter_Crypt.exe`。沿用正常试玩存档，不显示开发预设。
- 独立动画预览：`Validation/Crypt/Builds/CryptFlowFixesPreview_20261116/Preview_Cinematics.cmd`。包内 PreviewSave，独立于正常进度。结束 R 重播，短按 Esc 暂停/继续，长按一秒跳过。
- 旧包及上轮证据保留，不覆盖。

## 验证与限制

Windows / Unity 2022.3.62f3 / URP 14.0.12 / AI Navigation 1.1.6 / D3D11；隔离 Crypt 工程真实 Play Mode。专项以独立临时存档运行，不修改用户正常存档。

- [61 项动画与流程专项](cinematic-checks.txt)：原 33 项加本轮 28 项。含 Z=31、33.4、33.7 的门外/门槛拒绝，门内 Z=34.2 首次亮相、跳过后仍拒绝门外请求、门内正常开战/最低 BP 和完整 NavMesh 路径；原章节/导演声音暂停、混音冻结、恢复、暂停中跳过和取消；JSON 被独占锁定时连续 90 帧不重播、普通/开发存档标记隔离、显式更换目录刷新、取消不写入标记。
- [完整回归](playmode.txt)：303 PASS、0 FAIL、Exit=0；[九场脚本操控真实 AI 战斗](balance-summary.txt)全部通关。[标准构建](build-player.txt)与[预览构建](build-player-development.txt)均 Succeeded、Errors=0、Warnings=0、进程退出码 0。61 项专项日志 `unity-final.log`，最终完整战斗回归/标准构建日志 `unity-regression.log`，预览构建日志 `unity-preview-build.log`。
- 首次专项检查错误地使用 PlayOneShot 音源的主音轨 timeSamples 判定一次性音效恢复；该音源没有主 clip 时钟。改为检查一次性音效的播放状态，并以循环心跳采样进度验证继续。最终记录 heart/ambient/event 均为 True，心跳采样由 5174 推进到 7996（具体数值随运行环境变化）。早期日志保留为 `initial-unity-final.log`，不计为通过结果。
- 首次新增嵌套协程失败后未正确退出批处理；已展平该辅助迭代器使异常通过现有失败退出路径。中途错误重启/进程占用日志保留 `failed-restart.log`；最终完整干净运行才作为交付依据。
- 旧回归在三处死亡/重试后直接从 04 检查点调用开战，该路径正是本次要禁止的门外请求。已让这三处测试先回到既有 05 准备位，再验证原战斗行为，并增加一项准备区可重开检查；未放宽游戏位置校验，原 302 项扩为 303 项。初始失败结果 `initial-playmode.txt` 及 `preparation-setup-run.log` 保留。
- `source-consistency.json`：456 个 Crypt 文件在主工程/隔离工程的字节摘要一致。`changed-files.json`：与备份相比，234 个共享代码/工程配置文件摘要不变；改动限于 Crypt（含重生成场景/Volume）。`package-manifest.json`记录构建包摘要。

没有把代码/脚本验证扩大为真人完整通关、所有原生 UI 分辨率或长时间性能验收；未宣称测量到修复前的明显卡顿。缓存验证针对避免存储读取和正确的槽位生命周期。完整首玩理解仍需后续验收。

## 恢复与阶段

源码/配置 1142 文件备份 `Backups/CryptFlowFixes_20261116/manifest.json`；文档快照 `Backups/DocsSync/20261116T120905206515`。先导出到独立目录校验再恢复，不自动覆盖用户当前内容。

独立 Demo 保持 Testing；正式系统批准 0/13、T01–T16 不变。本轮没有提交/推送或扩展其它关卡。

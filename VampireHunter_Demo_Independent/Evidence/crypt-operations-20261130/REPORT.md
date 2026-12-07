# 04/05 操作与存档五项修复

2026-11-30，Asia/Taipei（UTC+08:00）。主工程 `VampireHunter_Demo_Independent`，独立 Demo 保持 Testing。

依据用户在当前 Codex 聊天引用五项问题表后明确要求“这个都按照你的方案修改”。授权：[CRYPT_OPERATION_FIXES_20261130](../../../Docs/03_Management/Review_Evidence/CRYPT_OPERATION_FIXES_20261130.md)。来源：GDD §§4.1–4.2、5.2、9.2，R29/R30/R77/R82/R84，F06/F07/F09/F13/F15/F16/F27/F34/F38，SCM N-04/N-05。无正式 Task ID，正式系统 0/13 和 T01–T16 状态不变。

## 实现

1. 首次没有存档可正常开始；已有主档/备份均不可读则暂停，拒绝自动保存及退出保存，保留原文件。恢复页可重试读取，或经明确点击先逐字节复制旧主档、备份、临时文件及演出记录，再重新开始。恢复副本在原存档的 `Recovery` 子目录；路径使用较短标识，避免 Windows 长路径限制。主档损坏而备份有效时明确反馈，下一次保存不会把坏主档覆盖到有效备份。写入失败以独立提示显示，可重试；游戏内已发生的资源变化不因写入失败被重复结算。
2. 死亡优先于 Esc 准备请求；死亡时关闭故事/准备菜单、清理动作、瞄准和目标。重试一并恢复 HP、控制和暂停状态。
3. 未开战点击守卫会停止无效追击/挥刀，提示装备 Blood Burst 并主动开始仪式。屏幕点击与普攻入口均防护；不自动开战。正式开战后原有盾上命中 BP 和伤害规则保留。
4. 探索读档以保存的 04/05 房间决定安全出生点，清房标记不再强行覆盖 04。战中退出或死亡继续遵守失败规则：回 05 准备区、丢弃 pending C、保留持久消耗。
5. 失焦或应用挂起暂停，回到窗口仍等待 Resume / Esc。原有准备菜单、故事页、演出手动暂停状态保留；恢复时排空输入。守卫、仪式和章节操作均识别暂停。共享 DemoPresentation 仅新增默认关闭的外部挂起入口，只有本关使用。

保存格式仍为 schema 3。未改伤害、费用、污染、感染第 7 秒提交或关卡内容；没有重建场景。与上次交付摘要比较，261 个生成场景资源全部一致，见 [world-consistency.json](world-consistency.json)。修改 7 份已有源码，新增 3 份源码及其 .meta；精确内容见 [source-changes.diff](source-changes.diff) 和 [source-manifest.json](source-manifest.json)。历史 Validation/Crypt 源码和 11 月 20 日试玩包保留。

## 验证

环境：Windows 11 / Unity 2022.3.62f3 / URP 14.0.12 / D3D11 / NVIDIA GeForce RTX 5060 Laptop GPU。全部玩法测试仅使用 Evidence 下独立测试存档，没有读取或覆盖玩家正常存档。

- 专项：45 PASS、0 FAIL、Exit=0，见 [playmode-operations.txt](playmode-operations.txt)。包含缺档、双坏档、退出防覆盖、备份恢复、保留旧档后新游戏、不可写路径、真实文件锁、死亡 Esc、实际屏幕射线选择未开战守卫、清房后 04/05 继续、战中回滚、战斗/菜单/故事/感染演出失焦恢复。
- 完整回归：370 PASS、0 FAIL、Exit=0，运行时 Error/Exception/Assert 为 0，见 [playmode.txt](playmode.txt) 与 [unity-regression-build.log](unity-regression-build.log)。45 项专项中的 44 个功能断言包含在这 370 项内，不能重复相加。
- 九场真实 AI 战斗全部清房。站桩平均承伤 66、脚本闪避平均承伤 0、打空后恢复三场均通关；无强制扣敌人 HP、治疗、补 BP 或数值改变。原始 [balance.csv](balance.csv)、[balance-summary.txt](balance-summary.txt)。不当作真人难度研究。
- 新 Windows x64 Development 包构建成功，0 错误、6 条警告：2 条未修改水体脚本的 CS0109，4 条 URP 缺少索引 1 Renderer 后回退到默认 Renderer 的配置提示，见 [build-player-development.txt](build-player-development.txt)、[build-warnings.txt](build-warnings.txt)。没有开启普通玩家开发预设入口。
- 包内 12 项效果检查通过，PlayerExit=0，见 [packaged-effects.txt](packaged/packaged-effects.txt) 和 [player.log](packaged/player.log)。这是实际 WindowsPlayer 的 Shader/粒子/清理/运行错误检查，不是 OS 键鼠测试。
- 新包 255 个交付文件记录于 [package-manifest.json](package-manifest.json)。Unity 构建自动修改的 ProjectSettings 已恢复，构建时副本保存在 build-time-settings；项目配置恢复不改变已生成包的窗口设置。

## 试玩

新包：`Builds/CryptOperations_20261130/VampireHunter_Crypt.exe`。同目录 `Play_From04.cmd` 使用该包自己的 `PlayFrom04Save`，不覆盖正常试玩进度；已有此目录存档时继续其进度。请保留整个包目录。

直接打开主工程 `Assets/Crypt/Generated/Crypt_04_05.unity` 也包含本次代码修复。旧包不自动获得更新。

## 失败记录与未测边界

首轮专项发现恢复副本路径过长，已缩短并重跑。第二轮的战斗验证只等待 0.45 秒，未可靠覆盖编辑器帧调度后的命中窗口；改为等待完整攻击周期，并记录真实 HP/BP/目标后通过，没有因此调整生产攻击时序。原始失败日志分别在 attempt-1-long-recovery-path 和 attempt-2-combat-fixture；最终通过结果仅来自最后一次专项及完整回归。

沙箱启动 Unity 无法连接本机许可 IPC；在正常 Windows 环境执行最终测试。可见窗口补查期间 computer-use 的 list_windows 两次超时，重置后恢复，但未列出隐藏启动的试玩窗口；没有据此点击或声称 UI 通过。仅在独立 native-ready 目录记录了一次启动，测试进程已按 PID 和完整程序路径核对关闭。

未完成实际 OS 键鼠连续通关、新恢复界面的可见排版验收、原生 Alt-Tab 的人工操作验收、多分辨率可见 UI 或长时间性能测试；失焦回调和界面状态的逻辑证据来自真实 Play Mode 的同一运行路径。没有重跑完整的 129 项独立章节演出专项。

恢复位置：`Backups/CryptOperationFixes_20261130/manifest.json`；文档修改前快照 `Backups/DocsSync/20261130T001044837094/manifest.json`。当前目录没有 Git 元数据，按文件摘要及备份追溯；无提交、推送或发布。

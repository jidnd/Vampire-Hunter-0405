# Vampire Hunter — 项目状态

> 自动生成；源：workflow_state.json + requirements.json + 原始 SCM。不要手工改此派生文件。


更新日期：2026-11-16（Asia/Shanghai）。当前阶段：Phase2_S01_Review。

系统明确批准：**0/13**；开发状态为 NotStarted 的系统：**13/13**；基准测试通过：**0/16**。

仅制作 04/05 工程修复，未新增开场内容或其它关卡。构建入口、素材完整性、独立开发存档、两房间安全继续、现有感染暂停/跳过和导航初始化已修复；302 项检查与九场 AI 战斗通过，Windows 构建 0 错误/0 警告。共享文件及范围缩小前的原始资源还原有变化，独立 Demo 仍 Testing。

## 当前行动

04/05 工程修复已进入新版 Windows 包：302 项检查通过、九场 AI 战斗通关、构建 0 错误/0 警告。修复构建入口、依赖、开发存档隔离、两房间安全继续、现有感染演出暂停/跳过与导航初始化；未新增开场内容或其它房间。下一步完整真人路线、首玩理解、原生 UI 各分辨率与长时性能验收。共享代码/构建配置和范围缩小前的素材还原确有变化，其它关卡未全量回归；正式批准仍 0/13。

- [Demo 目标与第一步草案](02_Systems/DEMO_GOAL_DRAFT.md)：独立 Demo 授权边界；最新实现及证据见当前行动。
- [S01 v0.1 待审正文](02_Systems/S01_Player_Control.md)：重点看 §9 的 Q1–Q6。
- [基准与文件名差异](00_Baseline/BASELINE_INDEX.md)；[目录/Git/Unity 检查](03_Management/INITIAL_INSPECTION.md)。
- [13 系统目录与状态](02_Systems/SYSTEM_INDEX.md)；[动态需求覆盖](01_Coverage/System_Coverage_Tracking.md)。
- [审阅记录](03_Management/REVIEW_REGISTER.md)；[变更日志](03_Management/CHANGE_LOG.md)；[测试索引](05_Testing/TEST_INDEX.md)。
- [同步与恢复用法](03_Management/RECOVERY_AND_SYNC.md)；[本次文档校验记录](03_Management/Evidence/BOOTSTRAP_VALIDATION.md)。

## 阶段门与限制

S02–S13 尚未起草；模板不是初稿。全部 13 份明确确认后才生成 Project_Plan.md / Task_Registry.md；当前没有开发任务 ID 或技术方案批准。

Windows Unity 2022.3.62f3 / URP 14.0.12 / D3D11。302 项局部检查通过；九场 AI 战斗通关；467 个相关主/隔离文件一致；标准包与独立检查包均构建成功，0 错误/0 警告。完成 135 秒三分辨率 Editor 负载采样及有限原生窗口菜单/寻路/战败重试检查，原生日志无导航初始化失败和异常。未完成真人连续路线、首玩理解、原生 UI 多分辨率、其它关卡全量回归或长期性能；未提交/推送。

R/F 123 条都有主责映射，其中 3 条 ENG、2 条 PM。映射率不是细化率、批准率、实现率或测试通过率。T01–T16 的当前状态见测试索引；独立 Demo 的自动播放模式证据见独立工程 Evidence。

## 继续工作

先读根目录 AGENTS.md，按基准索引读取来源。更新前快照，修改后运行 sync 与 check。脚本不自动批准，不执行外部操作，不监视后台变化。初始副本在 Backups/Bootstrap_2026-10-28；导出恢复不覆盖当前文件。

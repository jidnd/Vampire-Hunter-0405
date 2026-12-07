# Vampire Hunter — 项目状态

> 自动生成；源：workflow_state.json + requirements.json + 原始 SCM。不要手工改此派生文件。


更新日期：2026-12-07（Asia/Shanghai）。当前阶段：Phase2_S01_Review。

系统明确批准：**0/13**；开发状态为 NotStarted 的系统：**13/13**；基准测试通过：**0/16**。

按用户“优先使用仓库的音效，如果没有的就用网上的”接入04/05音效：直接引用仓库4条脚步与Land.wav，缺项补22条CC0，保留心跳/预警信号层。脚步/翻滚/挥剑/格挡/血爆/守卫/机关与暂停恢复接入；64项Editor、64项实际Player专项和75+54项Player玩法回归通过，0运行错误。实际包两段监听器录音，构建0错误/10条既有警告；场景、627个Art文件及仓库原音频/meta未变，Testing。

## 当前行动

试听仓库优先接入的04/05新版音效并实际游玩：仓库4条脚步与落地直接复用，缺项补22条CC0；64项Editor、64项Player音效专项及129项既有玩法Player回归通过。主观听感、完整人工键鼠与长期性能仍待验收，Testing。

- [Demo 目标与第一步草案](02_Systems/DEMO_GOAL_DRAFT.md)：独立 Demo 授权边界；最新实现及证据见当前行动。
- [S01 v0.1 待审正文](02_Systems/S01_Player_Control.md)：重点看 §9 的 Q1–Q6。
- [基准与文件名差异](00_Baseline/BASELINE_INDEX.md)；[目录/Git/Unity 检查](03_Management/INITIAL_INSPECTION.md)。
- [13 系统目录与状态](02_Systems/SYSTEM_INDEX.md)；[动态需求覆盖](01_Coverage/System_Coverage_Tracking.md)。
- [审阅记录](03_Management/REVIEW_REGISTER.md)；[变更日志](03_Management/CHANGE_LOG.md)；[测试索引](05_Testing/TEST_INDEX.md)。
- [同步与恢复用法](03_Management/RECOVERY_AND_SYNC.md)；[本次文档校验记录](03_Management/Evidence/BOOTSTRAP_VALIDATION.md)。

## 阶段门与限制

S02–S13 尚未起草；模板不是初稿。全部 13 份明确确认后才生成 Project_Plan.md / Task_Registry.md；当前没有开发任务 ID 或技术方案批准。

Windows Unity2022.3.62f3 / D3D11。本轮使用生产控制器输入帧、实际音源时钟、物理/守卫AI与相机同位置测试监听器DSP输出录制，存档隔离；不是完整OS键鼠人工通关或人工听感验收，其它章节和长期性能未全量回归。

R/F 123 条都有主责映射，其中 3 条 ENG、2 条 PM。映射率不是细化率、批准率、实现率或测试通过率。T01–T16 的当前状态见测试索引；独立 Demo 的自动播放模式证据见独立工程 Evidence。

## 继续工作

先读根目录 AGENTS.md，按基准索引读取来源。更新前快照，修改后运行 sync 与 check。脚本不自动批准，不执行外部操作，不监视后台变化。初始副本在 Backups/Bootstrap_2026-10-28；导出恢复不覆盖当前文件。

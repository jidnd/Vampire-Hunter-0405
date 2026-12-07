# Vampire Hunter — 项目状态

> 自动生成；源：workflow_state.json + requirements.json + 原始 SCM。不要手工改此派生文件。


更新日期：2026-11-16（Asia/Shanghai）。当前阶段：Phase2_S01_Review。

系统明确批准：**0/13**；开发状态为 NotStarted 的系统：**13/13**；基准测试通过：**0/16**。

04/05 implemented and Testing; latest patch repairs the actual blood-seal click blocker and adds visible-area selection and progress feedback. Independent from-04 free-play entry delivered; original normal save remains intact. No other chapter/shared-script changes.

## 当前行动

04 click defects repaired after real ray/input reproduction: low stone mesh collider, visible seal click surfaces, hover/completed feedback and correct loaded-progress hints. 105 cinematic/flow/click checks plus 303 full regression checks and nine real-AI battles passed. Release and isolated free-play build: 0 errors/0 warnings. Play_From04.cmd starts an independent free-play slot; normal save preserved. Native blood-seal click/infection verified; return attempt stopped after window activation failed twice, so no full native 04 completion claim. Await user retry with new entry.

- [Demo 目标与第一步草案](02_Systems/DEMO_GOAL_DRAFT.md)：独立 Demo 授权边界；最新实现及证据见当前行动。
- [S01 v0.1 待审正文](02_Systems/S01_Player_Control.md)：重点看 §9 的 Q1–Q6。
- [基准与文件名差异](00_Baseline/BASELINE_INDEX.md)；[目录/Git/Unity 检查](03_Management/INITIAL_INSPECTION.md)。
- [13 系统目录与状态](02_Systems/SYSTEM_INDEX.md)；[动态需求覆盖](01_Coverage/System_Coverage_Tracking.md)。
- [审阅记录](03_Management/REVIEW_REGISTER.md)；[变更日志](03_Management/CHANGE_LOG.md)；[测试索引](05_Testing/TEST_INDEX.md)。
- [同步与恢复用法](03_Management/RECOVERY_AND_SYNC.md)；[本次文档校验记录](03_Management/Evidence/BOOTSTRAP_VALIDATION.md)。

## 阶段门与限制

S02–S13 尚未起草；模板不是初稿。全部 13 份明确确认后才生成 Project_Plan.md / Task_Registry.md；当前没有开发任务 ID 或技术方案批准。

Windows Unity 2022.3.62f3 / URP 14.0.12 / D3D11. 105 cinematic/flow/click checks, 303 full regression checks and nine scripted real-AI battles passed. Both builds zero errors/warnings; 516 Crypt files consistent, 234 shared/config hashes unchanged. Native real click triggered infection and BP20/C25; old-seal return was not completed natively due repeated window activation failure. Original normal-save hash preserved. Full human route/all resolutions/endurance remain unverified; no commit/push.

R/F 123 条都有主责映射，其中 3 条 ENG、2 条 PM。映射率不是细化率、批准率、实现率或测试通过率。T01–T16 的当前状态见测试索引；独立 Demo 的自动播放模式证据见独立工程 Evidence。

## 继续工作

先读根目录 AGENTS.md，按基准索引读取来源。更新前快照，修改后运行 sync 与 check。脚本不自动批准，不执行外部操作，不监视后台变化。初始副本在 Backups/Bootstrap_2026-10-28；导出恢复不覆盖当前文件。

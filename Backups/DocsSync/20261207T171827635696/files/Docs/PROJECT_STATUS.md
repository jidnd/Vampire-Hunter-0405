# Vampire Hunter — 项目状态

> 自动生成；源：workflow_state.json + requirements.json + 原始 SCM。不要手工改此派生文件。


更新日期：2026-12-07（Asia/Shanghai）。当前阶段：Phase2_S01_Review。

系统明确批准：**0/13**；开发状态为 NotStarted 的系统：**13/13**；基准测试通过：**0/16**。

完成用户要求的非画风合并前审查：17条正常autoLoad/故事/技能/隔离存档/旧序章切换运行观察，0运行错误。确认出入口未接、跨章状态无移交、构建校验会把2场景改成1、只传Crypt遗漏远端共享接口四类整合问题。单章读档与切场景音频/暂停清理正常；1618个源码/资源/配置摘要不变，临时检查器已移除，未修复、重建或推送，Testing。

## 当前行动

先处理04/05整合前四项：章节出入口、跨章资源/剧情状态、Validate覆盖场景列表、共享战斗脚本接口同步；以远端最新工作副本迁入改动，再做完整章节联调。本轮仅审查未修复或推送。

- [Demo 目标与第一步草案](02_Systems/DEMO_GOAL_DRAFT.md)：独立 Demo 授权边界；最新实现及证据见当前行动。
- [S01 v0.1 待审正文](02_Systems/S01_Player_Control.md)：重点看 §9 的 Q1–Q6。
- [基准与文件名差异](00_Baseline/BASELINE_INDEX.md)；[目录/Git/Unity 检查](03_Management/INITIAL_INSPECTION.md)。
- [13 系统目录与状态](02_Systems/SYSTEM_INDEX.md)；[动态需求覆盖](01_Coverage/System_Coverage_Tracking.md)。
- [审阅记录](03_Management/REVIEW_REGISTER.md)；[变更日志](03_Management/CHANGE_LOG.md)；[测试索引](05_Testing/TEST_INDEX.md)。
- [同步与恢复用法](03_Management/RECOVERY_AND_SYNC.md)；[本次文档校验记录](03_Management/Evidence/BOOTSTRAP_VALIDATION.md)。

## 阶段门与限制

S02–S13 尚未起草；模板不是初稿。全部 13 份明确确认后才生成 Project_Plan.md / Task_Registry.md；当前没有开发任务 ID 或技术方案批准。

Windows Unity2022.3.62f3 / D3D11。本轮正常开局与隔离探针，跨场景对象为本地旧PrologueSettlement；当前远端新版序章/庭院/下一章完整联调、干净克隆冷导入、完整OS键鼠与长期性能未验收。最近音效轮257次检查的已测版本摘要仍一致，非本轮重跑。

R/F 123 条都有主责映射，其中 3 条 ENG、2 条 PM。映射率不是细化率、批准率、实现率或测试通过率。T01–T16 的当前状态见测试索引；独立 Demo 的自动播放模式证据见独立工程 Evidence。

## 继续工作

先读根目录 AGENTS.md，按基准索引读取来源。更新前快照，修改后运行 sync 与 check。脚本不自动批准，不执行外部操作，不监视后台变化。初始副本在 Backups/Bootstrap_2026-10-28；导出恢复不覆盖当前文件。

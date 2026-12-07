# Vampire Hunter — 项目状态

> 自动生成；源：workflow_state.json + requirements.json + 原始 SCM。不要手工改此派生文件。


更新日期：2026-12-06（Asia/Shanghai）。当前阶段：Phase2_S01_Review。

系统明确批准：**0/13**；开发状态为 NotStarted 的系统：**13/13**；基准测试通过：**0/16**。

04/05 前轮四项玩法修复保持交付。本轮进一步复查确认四项未修复的场景/交互问题：靠墙镜头、入口前景、幸存者遮挡、精华隔柱吸收；7 段主要通路可达，缺失脚本/空或不支持材质/运行时错误均为 0。生产代码、场景和修复包未变；完整实体键鼠、战斗平衡与长期性能待验收，Testing。

## 当前行动

依据 scene-review-20261206 报告处理新发现的四项场景/交互问题：靠墙镜头、04 入口前景、05 幸存者遮挡、精华隔柱吸收。本轮只完成检查与复现；完整实体键鼠、战斗平衡和长期性能仍待验收。

- [Demo 目标与第一步草案](02_Systems/DEMO_GOAL_DRAFT.md)：独立 Demo 授权边界；最新实现及证据见当前行动。
- [S01 v0.1 待审正文](02_Systems/S01_Player_Control.md)：重点看 §9 的 Q1–Q6。
- [基准与文件名差异](00_Baseline/BASELINE_INDEX.md)；[目录/Git/Unity 检查](03_Management/INITIAL_INSPECTION.md)。
- [13 系统目录与状态](02_Systems/SYSTEM_INDEX.md)；[动态需求覆盖](01_Coverage/System_Coverage_Tracking.md)。
- [审阅记录](03_Management/REVIEW_REGISTER.md)；[变更日志](03_Management/CHANGE_LOG.md)；[测试索引](05_Testing/TEST_INDEX.md)。
- [同步与恢复用法](03_Management/RECOVERY_AND_SYNC.md)；[本次文档校验记录](03_Management/Evidence/BOOTSTRAP_VALIDATION.md)。

## 阶段门与限制

S02–S13 尚未起草；模板不是初稿。全部 13 份明确确认后才生成 Project_Plan.md / Task_Registry.md；当前没有开发任务 ID 或技术方案批准。

Windows Unity 2022.3.62f3 / URP 14.0.12 / D3D11。55 项新动作关卡集成检查通过，运行时错误 0；最终 Windows Development 构建成功（0 错误 / 6 警告）；12 项实际包内效果检查通过。旧 370 项回归及九场旧输入平衡脚本不作为新控制器验证。实体键鼠、原生 UI、多视角完整路线及长期性能待验收。

R/F 123 条都有主责映射，其中 3 条 ENG、2 条 PM。映射率不是细化率、批准率、实现率或测试通过率。T01–T16 的当前状态见测试索引；独立 Demo 的自动播放模式证据见独立工程 Evidence。

## 继续工作

先读根目录 AGENTS.md，按基准索引读取来源。更新前快照，修改后运行 sync 与 check。脚本不自动批准，不执行外部操作，不监视后台变化。初始副本在 Backups/Bootstrap_2026-10-28；导出恢复不覆盖当前文件。

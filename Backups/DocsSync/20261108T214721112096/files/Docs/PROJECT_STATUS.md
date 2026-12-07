# Vampire Hunter — 项目状态

> 自动生成；源：workflow_state.json + requirements.json + 原始 SCM。不要手工改此派生文件。


更新日期：2026-11-08（Asia/Shanghai）。当前阶段：Phase2_S01_Review。

系统明确批准：**0/13**；开发状态为 NotStarted 的系统：**13/13**；基准测试通过：**0/16**。

04/05 墓穴 v2 三项视觉重点已改：贴石面血脉、暗红碎片血爆与橙红预警分离、守卫冷色轮廓及原动作重映射。181 项 Play Mode 检查通过，Windows 包更新，11 对同机位画面可审阅；完整键鼠和主观观感待验收，状态仍为 Testing。

## 当前行动

04/05 三项视觉重点已实现：石面血脉/裂口、暗红血爆与橙红危险预警区分、守卫冷色轮廓和抬刀/蓄力/落刀/恢复。真实 Unity 181 项检查通过，Windows 包重新构建，11 对实渲染对照已保存。下一步完整键鼠和视觉观感审阅；正式系统仍 0/13 批准。

- [Demo 目标与第一步草案](02_Systems/DEMO_GOAL_DRAFT.md)：独立 Demo 授权边界；最新实现及证据见当前行动。
- [S01 v0.1 待审正文](02_Systems/S01_Player_Control.md)：重点看 §9 的 Q1–Q6。
- [基准与文件名差异](00_Baseline/BASELINE_INDEX.md)；[目录/Git/Unity 检查](03_Management/INITIAL_INSPECTION.md)。
- [13 系统目录与状态](02_Systems/SYSTEM_INDEX.md)；[动态需求覆盖](01_Coverage/System_Coverage_Tracking.md)。
- [审阅记录](03_Management/REVIEW_REGISTER.md)；[变更日志](03_Management/CHANGE_LOG.md)；[测试索引](05_Testing/TEST_INDEX.md)。
- [同步与恢复用法](03_Management/RECOVERY_AND_SYNC.md)；[本次文档校验记录](03_Management/Evidence/BOOTSTRAP_VALIDATION.md)。

## 阶段门与限制

S02–S13 尚未起草；模板不是初稿。全部 13 份明确确认后才生成 Project_Plan.md / Task_Registry.md；当前没有开发任务 ID 或技术方案批准。

原有 5 份 Markdown 保留。Windows Unity 2022.3.62f3 / URP 14.0.12 / D3D11 隔离工程 181 项检查通过，Windows 构建成功。已修正测试相机遗留绑定，重拍视觉并重测三段路线；撤回旧 POLISH 帧时间改善结论，不宣称总体性能提升。完整键鼠、冷启动和独立包长期性能未测，无提交或推送；源码与文档快照保留。

R/F 123 条都有主责映射，其中 3 条 ENG、2 条 PM。映射率不是细化率、批准率、实现率或测试通过率。T01–T16 的当前状态见测试索引；独立 Demo 的自动播放模式证据见独立工程 Evidence。

## 继续工作

先读根目录 AGENTS.md，按基准索引读取来源。更新前快照，修改后运行 sync 与 check。脚本不自动批准，不执行外部操作，不监视后台变化。初始副本在 Backups/Bootstrap_2026-10-28；导出恢复不覆盖当前文件。

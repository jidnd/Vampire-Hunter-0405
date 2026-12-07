# Vampire Hunter — 项目状态

> 自动生成；源：workflow_state.json + requirements.json + 原始 SCM。不要手工改此派生文件。


更新日期：2026-11-08（Asia/Shanghai）。当前阶段：Phase2_S01_Review。

系统明确批准：**0/13**；开发状态为 NotStarted 的系统：**13/13**；基准测试通过：**0/16**。

既有序章保留；04/05 墓穴 v2 已完成四项纠错及后续打磨：仪式/寻路反馈、随死亡点保存的精华、边缘脉冲、血脉/血爆/守卫轮廓与装饰分块。162 项 Play Mode 检查通过，Windows 包已更新；同机编辑器短测启用 MeshRenderer 1841→410。完整键鼠、观感和独立包长期性能待验收，状态仍为 Testing。

## 当前行动

04/05 后续打磨完成：仪式打断独立反馈、HUD 寻路失败提示、实际死亡点精华/存档迁移、全场边缘脉冲，以及血脉/血爆/守卫轮廓调整和装饰分块合并。Unity WindowsEditor 162 项检查通过；下一步完整实际键鼠、独立包长时性能和观感验收，正式系统仍 0/13 批准。

- [Demo 目标与第一步草案](02_Systems/DEMO_GOAL_DRAFT.md)：独立 Demo 授权边界；最新实现及证据见当前行动。
- [S01 v0.1 待审正文](02_Systems/S01_Player_Control.md)：重点看 §9 的 Q1–Q6。
- [基准与文件名差异](00_Baseline/BASELINE_INDEX.md)；[目录/Git/Unity 检查](03_Management/INITIAL_INSPECTION.md)。
- [13 系统目录与状态](02_Systems/SYSTEM_INDEX.md)；[动态需求覆盖](01_Coverage/System_Coverage_Tracking.md)。
- [审阅记录](03_Management/REVIEW_REGISTER.md)；[变更日志](03_Management/CHANGE_LOG.md)；[测试索引](05_Testing/TEST_INDEX.md)。
- [同步与恢复用法](03_Management/RECOVERY_AND_SYNC.md)；[本次文档校验记录](03_Management/Evidence/BOOTSTRAP_VALIDATION.md)。

## 阶段门与限制

S02–S13 尚未起草；模板不是初稿。全部 13 份明确确认后才生成 Project_Plan.md / Task_Registry.md；当前没有开发任务 ID 或技术方案批准。

原有 5 份 Markdown 保留。Crypt 在 Windows Unity 2022.3.62f3 / URP 14.0.12 / D3D11 隔离工程实测，162 项检查通过，Windows 独立构建成功；已有三段路线显式渲染帧间隔与预热场景重载对照，完整 OS 键鼠、冷启动和独立包长期性能未测。本轮无 Git 提交或推送；源码与文档前置快照保留。

R/F 123 条都有主责映射，其中 3 条 ENG、2 条 PM。映射率不是细化率、批准率、实现率或测试通过率。T01–T16 的当前状态见测试索引；独立 Demo 的自动播放模式证据见独立工程 Evidence。

## 继续工作

先读根目录 AGENTS.md，按基准索引读取来源。更新前快照，修改后运行 sync 与 check。脚本不自动批准，不执行外部操作，不监视后台变化。初始副本在 Backups/Bootstrap_2026-10-28；导出恢复不覆盖当前文件。

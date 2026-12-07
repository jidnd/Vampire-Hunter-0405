# Vampire Hunter — 项目状态

> 自动生成；源：workflow_state.json + requirements.json + 原始 SCM。不要手工改此派生文件。


更新日期：2026-11-08（Asia/Shanghai）。当前阶段：Phase2_S01_Review。

系统明确批准：**0/13**；开发状态为 NotStarted 的系统：**13/13**；基准测试通过：**0/16**。

04/05 墓穴 v2 保留三项视觉改进，新增修复鼠标接管、方向与 Q 同帧、HUD 阻挡和瞄准标记生命周期。217 项真实 Play Mode 检查通过，Windows 包更新；输入组合由帧注入同一 Update 路径验证，完整 OS 键鼠与主观手感待测，状态仍为 Testing。

## 当前行动

04/05 四项输入与标记纠错完成：鼠标接管连续普攻、WASD+Q 同帧响应、HUD 瞄准阻挡和断弧随施法结束清理。Unity 217 项检查通过，Windows 包更新；下一步完整 OS 键鼠与主观手感验收。正式系统仍 0/13 批准。

- [Demo 目标与第一步草案](02_Systems/DEMO_GOAL_DRAFT.md)：独立 Demo 授权边界；最新实现及证据见当前行动。
- [S01 v0.1 待审正文](02_Systems/S01_Player_Control.md)：重点看 §9 的 Q1–Q6。
- [基准与文件名差异](00_Baseline/BASELINE_INDEX.md)；[目录/Git/Unity 检查](03_Management/INITIAL_INSPECTION.md)。
- [13 系统目录与状态](02_Systems/SYSTEM_INDEX.md)；[动态需求覆盖](01_Coverage/System_Coverage_Tracking.md)。
- [审阅记录](03_Management/REVIEW_REGISTER.md)；[变更日志](03_Management/CHANGE_LOG.md)；[测试索引](05_Testing/TEST_INDEX.md)。
- [同步与恢复用法](03_Management/RECOVERY_AND_SYNC.md)；[本次文档校验记录](03_Management/Evidence/BOOTSTRAP_VALIDATION.md)。

## 阶段门与限制

S02–S13 尚未起草；模板不是初稿。全部 13 份明确确认后才生成 Project_Plan.md / Task_Registry.md；当前没有开发任务 ID 或技术方案批准。

原有 5 份 Markdown 保留。Windows Unity 2022.3.62f3 / URP 14.0.12 / D3D11 隔离工程 217 项检查通过，Windows 构建成功。共享移动器通过可选输入契约接入 Crypt，旧无接口普攻回归通过；全序章/A/B 示例未全量重跑。视觉对照与取证更正保留在上一轮记录，不宣称总体性能提升。完整 OS 键鼠、冷启动和独立包长期性能未测，无提交/推送，快照保留。

R/F 123 条都有主责映射，其中 3 条 ENG、2 条 PM。映射率不是细化率、批准率、实现率或测试通过率。T01–T16 的当前状态见测试索引；独立 Demo 的自动播放模式证据见独立工程 Evidence。

## 继续工作

先读根目录 AGENTS.md，按基准索引读取来源。更新前快照，修改后运行 sync 与 check。脚本不自动批准，不执行外部操作，不监视后台变化。初始副本在 Backups/Bootstrap_2026-10-28；导出恢复不覆盖当前文件。

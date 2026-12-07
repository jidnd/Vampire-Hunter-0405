# Vampire Hunter — 项目状态

> 自动生成；源：workflow_state.json + requirements.json + 原始 SCM。不要手工改此派生文件。


更新日期：2026-11-16（Asia/Shanghai）。当前阶段：Phase2_S01_Review。

系统明确批准：**0/13**；开发状态为 NotStarted 的系统：**13/13**；基准测试通过：**0/16**。

04/05 墓穴 v2 画面打磨已进入 Windows 试玩包，包含错缝地砖、守卫冷暖照明、暗色贴地雾、更清晰的血脉/血爆，并保留技能状态和目标标记。修复 Bloom/暗角/色调映射保存问题；274 项局部检查通过，九场 AI 战斗通关并进行有限实际窗口复查，玩法数值不变，独立 Demo 仍为 Testing。

## 当前行动

2026-11-16 已提交当前工程静态审阅及序章/八房开场演出方案 v0.1，待用户审阅。优先问题为主工程构建入口、582 个未还原 LFS 指针、开发预设覆盖原型存档和章节联通；拟先制作 04 开场/感染与 05 准备区样板。本轮未改玩法或制作动画，未重新运行 Unity；11 月 15 日既有验证记录继续保留，正式系统仍 0/13 批准。

- [Demo 目标与第一步草案](02_Systems/DEMO_GOAL_DRAFT.md)：独立 Demo 授权边界；最新实现及证据见当前行动。
- [S01 v0.1 待审正文](02_Systems/S01_Player_Control.md)：重点看 §9 的 Q1–Q6。
- [基准与文件名差异](00_Baseline/BASELINE_INDEX.md)；[目录/Git/Unity 检查](03_Management/INITIAL_INSPECTION.md)。
- [13 系统目录与状态](02_Systems/SYSTEM_INDEX.md)；[动态需求覆盖](01_Coverage/System_Coverage_Tracking.md)。
- [审阅记录](03_Management/REVIEW_REGISTER.md)；[变更日志](03_Management/CHANGE_LOG.md)；[测试索引](05_Testing/TEST_INDEX.md)。
- [同步与恢复用法](03_Management/RECOVERY_AND_SYNC.md)；[本次文档校验记录](03_Management/Evidence/BOOTSTRAP_VALIDATION.md)。

## 阶段门与限制

S02–S13 尚未起草；模板不是初稿。全部 13 份明确确认后才生成 Project_Plan.md / Task_Registry.md；当前没有开发任务 ID 或技术方案批准。

Windows Unity 2022.3.62f3 / URP 14.0.12 / D3D11 隔离工程 274 项局部检查通过，Windows 构建成功（0 错误、2 条既有 MicroAVL 提示）。源/隔离工程 447 个相关文件逐字节一致，旧包完整备份；已实际检查新版地砖/守卫/雾、目标标记和血爆。两条既有 NavMesh 启动初始化提示保留，随后导航正常。完整真人路线、各分辨率、全序章/A/B 示例及长时性能未全量验收；本轮无提交/推送。

R/F 123 条都有主责映射，其中 3 条 ENG、2 条 PM。映射率不是细化率、批准率、实现率或测试通过率。T01–T16 的当前状态见测试索引；独立 Demo 的自动播放模式证据见独立工程 Evidence。

## 继续工作

先读根目录 AGENTS.md，按基准索引读取来源。更新前快照，修改后运行 sync 与 check。脚本不自动批准，不执行外部操作，不监视后台变化。初始副本在 Backups/Bootstrap_2026-10-28；导出恢复不覆盖当前文件。

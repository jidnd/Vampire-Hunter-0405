# Vampire Hunter — 项目状态

> 自动生成；源：workflow_state.json + requirements.json + 原始 SCM。不要手工改此派生文件。


更新日期：2026-12-07（Asia/Shanghai）。当前阶段：Phase2_S01_Review。

系统明确批准：**0/13**；开发状态为 NotStarted 的系统：**13/13**；基准测试通过：**0/16**。

04/05十九段墙替换为80片A1粗石墙，移除8328个旧合并墙砖三角形；B2壁挂火把共6处，完成URP、暖光与现有32帧自然火焰适配。原碰撞、门洞、导航、E阅读和既有美术保留。121项检查通过，Windows构建0错误/10警告；实际新包截图已保存，人工观感与长期性能待验，Testing。

## 当前行动

试玩A1石墙＋B2壁挂火把版04/05，确认墙砖、铁托火把、URP暖光及自然火焰观感；31项换模、33项场景、29项玩法和28项真实包内检查通过，完整人工和长期性能待验，Testing。

- [Demo 目标与第一步草案](02_Systems/DEMO_GOAL_DRAFT.md)：独立 Demo 授权边界；最新实现及证据见当前行动。
- [S01 v0.1 待审正文](02_Systems/S01_Player_Control.md)：重点看 §9 的 Q1–Q6。
- [基准与文件名差异](00_Baseline/BASELINE_INDEX.md)；[目录/Git/Unity 检查](03_Management/INITIAL_INSPECTION.md)。
- [13 系统目录与状态](02_Systems/SYSTEM_INDEX.md)；[动态需求覆盖](01_Coverage/System_Coverage_Tracking.md)。
- [审阅记录](03_Management/REVIEW_REGISTER.md)；[变更日志](03_Management/CHANGE_LOG.md)；[测试索引](05_Testing/TEST_INDEX.md)。
- [同步与恢复用法](03_Management/RECOVERY_AND_SYNC.md)；[本次文档校验记录](03_Management/Evidence/BOOTSTRAP_VALIDATION.md)。

## 阶段门与限制

S02–S13 尚未起草；模板不是初稿。全部 13 份明确确认后才生成 Project_Plan.md / Task_Registry.md；当前没有开发任务 ID 或技术方案批准。

Windows Unity2022.3.62f3 / URP14.0.12 / D3D11。当前31项换模、33项场景、29项玩法与28项真实WindowsPlayer检查通过，构建0错误/10警告，实际包内相机截图不含HUD。完整实体键鼠与长期性能未验收。

R/F 123 条都有主责映射，其中 3 条 ENG、2 条 PM。映射率不是细化率、批准率、实现率或测试通过率。T01–T16 的当前状态见测试索引；独立 Demo 的自动播放模式证据见独立工程 Evidence。

## 继续工作

先读根目录 AGENTS.md，按基准索引读取来源。更新前快照，修改后运行 sync 与 check。脚本不自动批准，不执行外部操作，不监视后台变化。初始副本在 Backups/Bootstrap_2026-10-28；导出恢复不覆盖当前文件。

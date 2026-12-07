# Vampire Hunter — 项目状态

> 自动生成；源：workflow_state.json + requirements.json + 原始 SCM。不要手工改此派生文件。


更新日期：2026-12-07（Asia/Shanghai）。当前阶段：Phase2_S01_Review。

系统明确批准：**0/13**；开发状态为 NotStarted 的系统：**13/13**；基准测试通过：**0/16**。

按用户反馈修复近物体完全消失，真实遮挡最低保留45%不透明度、镜头避开实体并恢复过场隐藏标记；守卫HP120→150、追击1.4/1.8m/s、恢复1.25s，前摇/伤害/破盾窗口不变。399次Editor/Windows检查通过、0运行错误；新包已生成，攻击音效已核对解释。Testing；主观难度与完整原生输入未验收。

## 当前行动

截图内04/05核心功能已实现，待整合验收；交接前同步旧验证脚本的120HP假设，接章节出入口和跨章HP/BP/C、药水、剧情/碎片状态。遵守此前“不用修改”保留构建校验原行为；本轮仅核对，未推送。

- [Demo 目标与第一步草案](02_Systems/DEMO_GOAL_DRAFT.md)：独立 Demo 授权边界；最新实现及证据见当前行动。
- [S01 v0.1 待审正文](02_Systems/S01_Player_Control.md)：重点看 §9 的 Q1–Q6。
- [基准与文件名差异](00_Baseline/BASELINE_INDEX.md)；[目录/Git/Unity 检查](03_Management/INITIAL_INSPECTION.md)。
- [13 系统目录与状态](02_Systems/SYSTEM_INDEX.md)；[动态需求覆盖](01_Coverage/System_Coverage_Tracking.md)。
- [审阅记录](03_Management/REVIEW_REGISTER.md)；[变更日志](03_Management/CHANGE_LOG.md)；[测试索引](05_Testing/TEST_INDEX.md)。
- [同步与恢复用法](03_Management/RECOVERY_AND_SYNC.md)；[本次文档校验记录](03_Management/Evidence/BOOTSTRAP_VALIDATION.md)。

## 阶段门与限制

S02–S13 尚未起草；模板不是初稿。全部 13 份明确确认后才生成 Project_Plan.md / Task_Registry.md；当前没有开发任务 ID 或技术方案批准。

Windows Unity2022.3.62f3 / URP14.0.12 / D3D11 RTX5060 Laptop；Editor130+WindowsPlayer269次检查，实际控制器/物理/相机/AI和隔离存档；构建0错误/6现有警告。无Git元数据，原场景/627Art/音频/共享模块/配置摘要不变。正式0/13、T01–T16未执行，跨章整合及长期性能待验证。 已按用户要求清理Library及14个旧试玩包约20.589GiB，旧包4个存档文件已备份；5592个源码/配置/最新版文件SHA-256未变，最新包保留。下次启动Unity会重新导入；历史包路径不再可用。

R/F 123 条都有主责映射，其中 3 条 ENG、2 条 PM。映射率不是细化率、批准率、实现率或测试通过率。T01–T16 的当前状态见测试索引；独立 Demo 的自动播放模式证据见独立工程 Evidence。

## 继续工作

先读根目录 AGENTS.md，按基准索引读取来源。更新前快照，修改后运行 sync 与 check。脚本不自动批准，不执行外部操作，不监视后台变化。初始副本在 Backups/Bootstrap_2026-10-28；导出恢复不覆盖当前文件。

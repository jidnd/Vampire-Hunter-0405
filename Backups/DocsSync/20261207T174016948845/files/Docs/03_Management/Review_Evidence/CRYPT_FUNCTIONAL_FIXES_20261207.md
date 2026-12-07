# 04/05 五项玩法与功能修复授权

日期：2026-12-07（Asia/Taipei）。来源：当前聊天。

用户在前次纯玩法/功能复查后明确要求：“都修改一下”。授权范围为该次已确认的五项问题：交互 Trigger 挡守卫重击、斜向移动快约41%、未开战守卫可锁定且 Q 白扣 BP/C、自由鼠标下 Space/F/R 失效，以及逻辑矛盾的存档仍被接受。

本轮进行独立 Demo 04/05 的实现纠错、真实 Unity/WindowsPlayer 定向回归及本地 Windows 构建。未改变美术、场景、材质、灯光、技能费用、伤害、永久堕落或战斗失败规则；普通探索施法保留。相关依据为 GDD v4 §4、§5/§6、§9 的输入/战斗/持久化边界，R82/R84、F16/F29/F34/F38，以及 SCM S01/S02/S04/S05/S08/S12 契约和 Narrative Room 04/05 的感染、开门与守卫战顺序。

此授权不代表正式系统设计批准；0/13、T01–T16 和 Demo Testing 边界保留。无 Git 元数据，使用文件摘要及备份追溯；无提交、推送或发布。

修改前：`Backups/CryptFunctionFixes_20261207/manifest.json`，1508 个范围内文件。文档快照：`Backups/DocsSync/20261207T151634672747`。

最终结果、失败尝试、测试模式与未测范围：`VampireHunter_Demo_Independent/Evidence/functional-fixes-20261207/REPORT.html`。

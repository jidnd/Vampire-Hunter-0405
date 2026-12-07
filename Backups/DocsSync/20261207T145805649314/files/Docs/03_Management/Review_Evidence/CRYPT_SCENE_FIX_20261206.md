# 04/05 四项场景与交互问题修复授权

- 日期：2026-12-06（Asia/Taipei）。来源：当前 Codex 聊天。
- 用户在收到四项场景复查结果后明确要求：**“把这四项进行修改”**。
- 范围：靠墙/石柱时相机被主角身体内部遮住；04 入口返回方块遮挡下方视野；05 幸存者挡住主角；精华可隔实体石柱吸收。
- 实施方向：章节局部的可见性处理，近距隐藏主角、隐藏遮挡镜头的入口/NPC，恢复视角时自动还原；保留对象、交互和物理边界。提示与吸收启动共用实体视线检查，保留引导互斥、不可主动取消、有效受击中断及一次性结算。
- 来源：原始 [场景复查报告](../../../VampireHunter_Demo_Independent/Evidence/scene-review-20261206/REPORT.md)；此前 [独立 Demo 新动作授权](CRYPT_NEW_MOTION_20261206.md)；GDD 操作/治疗段落，F09/F24/F25/F27、R33/R37/R41/R44，SCM S01/S02/S04/S08/S13，Narrative N-04/N-05。新镜头仅限已授权的独立 Demo，不修改冻结设计。
- 包含实现、真实 Unity 回归、截图核对及本地 Windows 试玩包交付；不含美术占位物整体重做、数值调整、其他章节或推送/发布。
- 修改前恢复点：`Backups/CryptSceneFix_20261206/manifest.json`；文档快照 `Backups/DocsSync/20261206T152703558559/manifest.json`。
- 验证与交付：[本轮报告](../../../VampireHunter_Demo_Independent/Evidence/scene-fix-20261206/REPORT.md)。独立 Demo 保持 Testing；正式系统 0/13 与 T01–T16 不变，无正式 Task ID。

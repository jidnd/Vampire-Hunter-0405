# 04/05 玩法复查修复授权

- 日期：2026-12-06（Asia/Taipei）。来源：当前 Codex 聊天。
- 用户先要求“检查一下现在玩法之类的有没有什么问题”；在得到 4 项已复现问题后明确要求：**“都进行修改”**。
- 范围：04 入口越界坠落、Esc 清除已提交攻击后摇、F8 与准备菜单/其他状态冲突、E 调查提示与精华吸收优先级不一致。允许实施、真实运行验证及本地试玩包更新。
- 采用已提出的修复方向：物理边界与最后安全点恢复；暂停保留动作和接触去重；动作库与菜单互斥且不可借动作库取消攻击；调查和精华按距离统一选择提示/输入目标（同距调查优先），短按调查、长按 E 启动原精华引导。
- 相关来源：独立 Demo 新模组授权 [CRYPT_NEW_MOTION_20261206.md](CRYPT_NEW_MOTION_20261206.md)；GDD §4 操作与治疗引导、F09、R33/R37/R41/R44；SCM S01/S02/S04/S08 及 Narrative N-04/N-05。原始新模组输入覆盖仅限独立 Demo；本轮不更改冻结设计或伤害、BP/C、守卫参数。
- 原始缺陷证据：[玩法复查](../../../VampireHunter_Demo_Independent/Evidence/gameplay-review-20261206/REPORT.md)。修复结果：[本轮验证](../../../VampireHunter_Demo_Independent/Evidence/gameplay-fix-20261206/REPORT.md)。
- 恢复：`Backups/CryptGameplayFix_20261206/manifest.json`；修改前文档快照 `Backups/DocsSync/20261206T143155696352/manifest.json`。
- 独立 Demo 保持 Testing；没有新增正式任务 ID，正式系统 0/13 与 T01–T16 状态保持不变；不推送、发布或上传。

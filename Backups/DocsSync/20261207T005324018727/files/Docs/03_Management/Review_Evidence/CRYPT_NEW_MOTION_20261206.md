# 04/05 接入 GitHub 新人物动作模组

- 日期：2026-12-06（Asia/Taipei，UTC+08:00）。
- 来源：当前 Codex 聊天。用户在已比较 04/05 与 GitHub 新动作模组后要求：**“把我现在的代码改成和github新动作模组一样”**，实施中补充 **“继续”**。
- 范围：当前主工程的 04/05 使用 GitHub P12–P18 人物及动作控制：Hooded Rogue、逐次双向普攻、R 三段连招、鼠标转向、攻击减速移动、持续移动格挡、翻滚、拔收剑、体能、锁定与自由镜头、动作库检查。
- 原始来源：`https://github.com/JeremiahTaorong/Vampire-Hunter`，本轮固定提交 `03741ed73c16193057a36b09813604dc133231d5`。隔离获取目录 `RemoteSources/CombatModule_20261206`；导入文件和原始摘要见本轮 Evidence/import-manifest.json。
- 本授权明确替换独立 Demo 的旧鼠标自动普攻/点击移动方式；不把新输入规则写回冻结 GDD 或正式 S01–S13，不宣称获得正式系统批准。相关来源为 GDD §§4、5、9，F06/F07/F08/F09/F13/F15/F16/F27/F34/F38，SCM N-04/N-05。
- 04/05 保留感染、BP/C、血爆破盾、守卫与仪式、调查、一次性奖励及 schema-3 存档。新增体能和物理剑击沿用新模组；H 同时支持药剂入口，但继续遵守本关引导、库存和感染药效。E 调查／吸收，Q／1／2 保留，死亡重试用 Enter 避免占用 R。
- 只替换两关人物与控制接入。原共享人物 Prefab、其他关卡和旧试玩包保留；守卫没有替换成 Combat Lab 的四只 Zombie 或血兽。
- 改动前备份 `Backups/CryptNewMotion_20261206/manifest.json`（34 文件）；文档快照 `Backups/DocsSync/20261206T024819884551/manifest.json`。
- 独立 Demo 保持 Testing；正式 0/13、T01–T16 状态不变；没有建立正式任务 ID，没有推送或发布。

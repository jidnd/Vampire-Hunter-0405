# 04/05截图任务核对授权与结论

来源：2026-12-07本聊天用户截图及原话“你检查一下我的任务完成了吗”。范围为核对，不修改玩法。

日期：2026-12-07（Asia/Taipei）。来源：本聊天用户截图及“你检查一下我的任务完成了吗”。结论：截图内04/05核心功能已实现，可标记为“功能完成，待整合验收”；不等于前后章节已经接通或正式系统Verified。

| 截图要求 | 当前结果 | 核对依据与范围 |
| --- | --- | --- |
| 04 调查血印后固定剧情感染 | 已实现 | CryptChapter.cs:231–239、301–316；CryptProgress.cs:24–29；调查是主线前提，过场完成/跳过只提交一次。 |
| 04 感染后BP/C显示和Fallen判定 | 已实现 | CryptChapter.cs:477–485；CryptProgress.cs:22–23、45–66；Human不显示BP/C、不触发Fallen，感染后启用临时/永久形态规则。 |
| 04 尸体精华长按E恢复HP/BP且不加C | 已实现 | CryptCombatDriver.cs:122–128；CryptChapter.cs:168–177、217–219；当前单敌房在05守卫死亡清房后产生精华，长按E启动引导，成功+35HP/+8BP，不修改C，每份只用一次。 |
| 04 解锁第一个血系技能Blood Burst | 已实现 | CryptChapter.Skills.cs:32–33及准备菜单；感染前锁定，感染后可装备并使用，仍需准备区装备检查。 |
| 04 感染前没有强制血系路障 | 已实现 | CryptChapter.cs:236–251；调查血印不扣BP、不需要血爆。感染后回访封印打开04→05通路，不要求Human施放血技。 |
| 04 感染前后检查点 | 已实现 | CryptBuilder.cs:99–102；当前场景保留两处检查点；CryptChapter.cs:253–256、Retry；前/后感染使用状态分别保存。 |
| 05 准备区装备检查与最低BP保障 | 已实现 | CryptChapter.cs:281–298；CryptProgress.cs:31–36；未装备必要血爆且非Fallen不能锁门开战，BP不足时补到20，只保证一次血爆。 |
| 05 用Blood Burst破精英血盾 | 已实现 | CryptElite.cs:118–143；普通命中有盾时不伤本体，血爆付费释放破盾7秒并伤害30。Parried只打断动作，不破盾。敌人基于DemoEnemy，无另设中Boss。 |
| 05 普攻获取BP、防资源卡死 | 已实现 | CryptElite.cs:118–124、CryptCombatReceiver.cs:15–21；持盾和破盾状态的有效普攻均+4BP，空血爆后仍可用有效命中攒回20BP。 |
| 05 第一份主线解药碎片1/3 | 已实现 | CryptChapter.cs:259–260；CryptProgress.cs:76–80；清房后允许领取并保存fragment，重复领取无效，单片不解除感染。 |

## 交接前剩余事项

**整合缺项：chapter-transition**。入口return仍提示Library未包含，出口仅显示04/05完成页；没有03/02→04、05→06的实际场景衔接。 来源：`Assets/Crypt/Runtime/CryptChapter.cs:267–278`。

**整合缺项：cross-chapter-state**。现有碎片/感染/资源在Crypt自己的存档有效；尚无整游戏统一HP/BP/C、药水、剧情/碎片状态移交。之前运行探针已见HP67跨到本地旧序章后变100。 来源：`Evidence/premerge-review-20261207/runtime-observations.json`。

**验证工具收尾，静态发现：legacy-test-values**。CryptVerification.cs:166仍固定期待一次血爆后HP90，沿用旧120HP；当前守卫EncounterHealth=150，一次30伤害应剩120。CryptBalanceVerification.cs:60的漏空判断也仍固定Health==120。应改为当前配置/实际开战血量推导。该发现本轮未运行旧工具复现，不是当前游戏血爆失败；新版本399项定向检查已通过。 来源：`Assets/Crypt/Editor/CryptVerification.cs:166; Assets/Crypt/Editor/CryptBalanceVerification.cs:60`。

## 本轮方法与证据

按截图逐条读取当前代码、场景配置、GDD F15/F16/R30、Narrative04/05和SCM契约；核对当前版本清单1625文件，缺失/摘要变化0。最新399项Editor/Windows检查的源码与最新包仍匹配，当前运行记录包括Q破盾/付费、真实AI战斗、检查点交互、碎片唯一性与存档保护。历史55项新控制器集成记录补充感染跳过、装备检查、真实持盾/破盾普攻BP行为；属于历史证据，不冒充本轮新执行。

本轮未启动Unity、未修改生产脚本/场景/美术/存档，也未重新运行完整键鼠或跨章节路线。源码核对不替代完整人工验收。刚清理的Library保持未重建。截图没有要求实现03/06或最终Boss，本报告把整合缺项与截图模块功能分开。

证据：`Evidence/visibility-balance-20261207/change-summary.json`、`final-version-sha256.json`及其中各轮verification.txt；`Evidence/crypt-new-motion-20261206/playmode.txt`；`Evidence/premerge-review-20261207/runtime-observations.json`。

保持用户此前“不用修改”构建校验行为的边界。本轮仅检查和记录；Demo继续Testing，正式0/13、T01–T16不变，没有提交/推送。

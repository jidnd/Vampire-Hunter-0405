# 04/05 四项玩法问题修复

2026-12-06，Asia/Taipei。用户授权“都进行修改”，见[范围记录](../../../Docs/03_Management/Review_Evidence/CRYPT_GAMEPLAY_FIX_20261206.md)。独立 Demo 保持 Testing；正式系统和 T01–T16 审批不变。

## 改动

1. **入口越界/跌落**：新人物驱动创建南入口完整物理阻挡，阻挡走路和翻滚。记录当前可行走地面的最后安全点，人物跌落到地面以下时回到安全点；没有可用记录时回到对应检查点。不消耗 HP，不修改剧情/奖励。
2. **菜单取消攻击后摇**：准备菜单和故事页不再通过旧动画桥接重置新模组状态。暂停保留攻击、动画进度、接触去重和待执行动作；恢复后继续原攻击，不能立即额外支付一次普攻。
3. **F8 状态冲突**：动作库只在人物空闲且没有关卡阻塞时开启；攻击、引导和准备菜单期间拒绝开启。Esc/F8 均可退出动作库，打开故事页/准备界面时关闭动作库，避免隐藏检查状态。
4. **E 提示/实际交互**：HUD 和实际输入按距离共用同一个目标选择规则（同距优先普通调查），避免永久调查对象覆盖整片精华范围。显示 E 调查时短按调查该对象；只有显示 Hold E 精华提示时持续按 E 至少 0.35 秒才开始既有 1.4 秒释放/1.5 秒完成引导；开始后继续遵守不可主动取消、有效受击打断及成功结算规则。调查后必须松开 E 才能开始另一次吸收。

未调整 32 普攻、72 连招、体能、血盾、守卫或仪式数值；导入的 CombatFighter/CombatMotion 及动画资源未改。没有重建地图和改存档结构。

## 验证

Windows 11 / Unity 2022.3.62f3 / URP 14.0.12 / D3D11。本轮使用独立 Evidence 存档，不读写玩家正常进度。验证器通过生产关卡 Update 注入输入帧，使用真实动画、CharacterController、刀刃接触及存档接口；不是实体键鼠通关。

- [29 项专项](targeted.txt)：29 PASS、0 FAIL，RuntimeErrors=0、Exit=0；[完整日志](unity-targeted.log)。覆盖原坐标向后走四秒、翻滚越界、强制跌落恢复、真实 32 伤害后的暂停/恢复/重复命中/立即再次攻击、菜单中的 F8、攻击中的 F8、Esc 退出动作库、模态替换、精华和碎片重叠时调查、松键要求、短按不吸收、长按及引导互斥。
- [新人物集成回归](integration/playmode.txt)：55 PASS、0 FAIL、Exit=0，运行时错误 0；[完整日志](unity-integration.log)。覆盖走跑、拔收剑、真实刀刃伤害/回 BP、三段连招、守卫 AI 格挡、翻滚、失焦与模态暂停、感染回环、05 装备门槛、死亡/重试、清房返回 04 读档、坏档保护及开发/正常存档隔离。
- [Windows x64 Development 构建](build-player.txt)：Succeeded、Errors=0、Warnings=6；[完整日志](unity-build.log)，警告摘录见 [build-warnings.txt](build-warnings.txt)。警告来自既有脚本和 Renderer 回退等配置。
- [实际 WindowsPlayer 包内检查](packaged/packaged-effects.txt)：12 PASS、0 FAIL、PlayerExit=0；预警材质/Shader、粒子发射及效果清理正常，无运行时错误；[实际包日志](packaged/player.log)。这 12 项验证效果资源，不冒充玩法键鼠通关。

保留首次验证记录 `attempt-1-phase-sampling.txt/.log`：验证器在输入帧被处理前记录了动画进度，跨过一个正常推进帧后才判断暂停，造成一次错误失败。已改成关卡处理 Esc 后再取进度基准，保持原严格冻结断言；此问题没有通过改生产逻辑规避。最终攻击暂停采样为 0.2677323 → 0.2677323。`attempt-license.log` 记录首次启动未连接授权服务；不计入玩法测试。

`passed-initial-26.txt/.log` 与 `passed-initial-integration.txt/.log` 保留首次修复通过版本。收尾复查将普通调查优先细化为按距离共用目标，避免永久调查对象遮蔽精华，并追加原重叠位置短按、目标提示及永久对象覆盖范围 3 项检查；最终专项为 29 项，55 项集成回归也已在最终代码上重新执行。最终包结果仅使用最新构建及实际包日志。

## 交付与边界

修复版：[Play_From04.cmd](../../Builds/CryptGameplayFix_20261206/Play_From04.cmd)，同目录 `VampireHunter_Crypt.exe`，请保留整个包目录。该入口使用自己的 `PlayFrom04Save`；旧新动作包及其试玩存档保留。编辑器仍打开 `Assets/Crypt/Generated/Crypt_04_05.unity`。

改动摘要：[source-manifest.json](source-manifest.json)、[consistency.json](consistency.json)；新包摘要：[package-manifest.json](package-manifest.json)。构建自动写入的 ProjectSettings 已留生成副本并恢复本轮开始前内容，见 [build-settings-restored.json](build-settings-restored.json)。

恢复点：[源文件备份](../../../Backups/CryptGameplayFix_20261206/manifest.json)。代码差异见 [changes.diff](changes.diff)。没有 Git 元数据，没有提交、推送或发布。

尚未完成实体键鼠整条路线、自由镜头各角度遮挡、各分辨率可见 UI 和长期性能/新战斗平衡人工验收。本轮修复已复现缺陷，不将这些待测项声称为已通过。

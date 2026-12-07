# 04/05 试玩流程修复

2026-11-20 · 独立 Demo · Testing。[复查后的四项授权](../../../Docs/03_Management/Review_Evidence/CRYPT_PLAYTEST_FLOW_20261120.md)

- 05 战败重试和战中保存后的继续进入门内准备区。旧版战斗存档若仍标记 04，也按 05 战败处理。04 仍使用原检查点。现有失败回滚和已消耗资源规则继续生效。
- 世界输入和 HUD 绘制共用面板、按钮边界。测试用同一个曾误拦截的位置验证左键移动与 Q 瞄准。
- 目标栏区分旧封印、北门开启、过门、准备、战斗及战后调查。首次导管预警同步给出 Q 打断提示。
- 出口检查守卫、碎片和证词。待办内容按当前进度提示。结算显示已保存的碎片和证词，可继续探索或结束试玩。

Windows Unity 2022.3.62f3、URP 14.0.12、D3D11。129 项章节专项及 323 项 Play Mode 回归通过，含九场使用正式 AI 的脚本战斗。回归覆盖结算打开、暂停和继续探索。两个 Windows 包零错误、零警告构建，安装后合计校验 376 个文件，保留原试玩入口和存档路径。安装后的预览版通过独立存档启动检查。完整真人流程仍待测。

- [章节专项](cinematic-checks.txt) · [完整回归](playmode.txt) · [AI 战斗](balance-summary.txt)
- [正式版构建](build-player.txt) · [预览版构建](build-player-development.txt) · [安装校验](installed-builds.json) · [启动检查](packaged-startup.txt)
- [源码一致性](source-consistency.json) · [修改前快照](../../../Backups/DocsSync/20261120T134831229231/manifest.json)

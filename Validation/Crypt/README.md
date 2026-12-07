# Crypt 04 / 05 — Windows 独立试玩工程

2026-11-23 的视觉修复和新 Development 验证包位于主工程 `VampireHunter_Demo_Independent`。从其 `Builds/CryptVisualFixes_20261123/Play_From04.cmd` 可用独立存档试玩。[本轮修复与验证](../../VampireHunter_Demo_Independent/Evidence/crypt-visual-fixes-20261123/REPORT.txt)。本隔离工程与下方包保留 11 月 20 日状态，尚未同步今天的视觉源码。

用 Unity Hub 添加本文件所在目录 `Validation/Crypt`，版本 **2022.3.62f3**。打开 `Assets/Crypt/Generated/Crypt_04_05.unity`，按 Play。

最新 Windows 试玩程序为 `Builds/CryptMasonry_20261120/VampireHunter_Crypt.exe`，读取原正常存档。已有 04 进度可直接穿过已开的北门去 05。

从 04 开始自由玩，请双击 `Builds/CryptMasonryPreview_20261120/Play_From04.cmd`。该入口采用包内的 PlayFrom04Save，首次启动从 04 开始。感染后沿血脉回走会看见村民回声。点击旧封印，跟着亮起的火把走向逐段抬升的北门。05 可趁导管预警，把血爆打在带盾守卫和导管之间，尝试同时破盾和打断仪式。

观看三段动画，请双击 `Builds/CryptMasonryPreview_20261120/Preview_Cinematics.cmd`，依次播放 04 开场 9 秒、感染 13 秒、05 守卫亮相 10 秒。结束后按 R 或 Replay 重播。短按 Esc 暂停或继续，长按一秒跳过。该入口使用包内 PreviewSave。

左键移动、攻击、调查；WASD 接管；Space 翻滚；感染后 Q 血爆（鼠标瞄地）；1 药剂；2 血液再生；守卫死后靠近精华长按 E；Esc 准备；死亡 R 重试。现有感染演出短按 Esc 暂停/继续，长按约一秒跳过，原感染结算仍发生一次。标准包不显示开发预设。

05 战败重试或在战斗中退出后继续，会回到门内准备区。目标栏先指引穿过 04 北门，再提示装备和开战。第一次导管预警即可看到打断提示。

体验版 v2：04 调查中央血印后，沿新显露的血脉返回入口附近旧封印，调查后打开北侧墓道。05 在准备菜单装备 Blood Burst，然后在准备区点击 Begin ritual fight。战斗时离开脉冲标记，或用血爆覆盖供能晶体打断预警；破盾后普攻守卫，战后拿祭坛碎片、询问右侧幸存者，到北侧通道打开结算页，可继续探索或结束试玩。

编辑器可通过 Esc 选择独立开发预设，Development 检查包还需显式传入 `--crypt-dev-tools`。预设写独立 Development 存档，菜单可恢复正常进度。标准包继续正常存档，探索到 05 后可从准备区继续。修复与验证见主工程 `Evidence/six-fixes-20261116/REPORT.md`。

本工程保留 11 月 20 日当时与主工程一致的 `Assets/Crypt` 代码和经过恢复的原人物资源，仅隔离无关的未恢复 LFS 资产；11 月 23 日的修复以主工程为准。`Library`、`Temp`、`Logs` 为本机缓存。通过仓库 `Tools/prepare_crypt_workspace.py` 可准备依赖，`--restore` 仅下载原资源且校验其原指针摘要。

完整边界与参数见仓库 `Docs/06_Demo_Integration/CRYPT_04_05.md`；新版测试和截图见主工程 `Evidence/crypt-v2-20261108`，初版证据保留。当前是独立原型，不是完整八房或正式系统验收。

# Crypt 04 / 05 — 体验版 v2

2026-11-08，Asia/Taipei。状态 Testing，正式系统 0/13 与 T01–T16 的审批/验收状态不变。

## 实际变更

按当前聊天用户明确选择「以 B 为主线，完成 A 的视觉与战斗反馈，再加入 C 的一个场地机制」实施，授权见 `Docs/03_Management/Review_Evidence/CRYPT_EXPERIENCE_V2_20261108.md`。

- B：感染前后同空间对照，感染后显露石壁/地面的血脉，返回入口附近旧封印调查后打开北侧墓道；这是感知互动，不是免费释放血术，不追加主线必要 BP/C。回环状态、两处环境线索持久保存，旧版通关存档迁移到数据版本 2。感染后的检查点在门前，不能用死亡跳过回环。
- A：不对称石棺、移位棺盖、坍塌绕行、积水、圆形封印台、战斗断柱；原骨架的守卫增加黑化护甲、冠/肩刺、血核和重刃；感染时原动作、火把压暗、心跳与 HUD 渐显；血爆冲击、碎片、瞬时光、破盾声及轻微镜头反馈。村民复用原模型并增加虚弱姿态。声音为原创程序合成，未下载或购买资源。
- C：单一仪式供能源，在中部战区标记玩家当时的位置，预警后一次结算；走位或 Dodge 可躲，Blood Burst 覆盖供能源可中断当前预警，费用仍只结算一次。清房熄灭供能源，重试与失败清理所有临时预警。

脉冲配置 v2：首次开战后 5 秒开始预警；预警 1.7 秒、半径 2.4 米、伤害 12 HP、零 C，结算后 7.5 秒再预警。中心限定在 x=[-7,7]、z=[37,50] 的战区。血爆仍为 20 BP / +5 C / 0.5 秒前摇 / 3 秒冷却，精英仍 HP=120、7 秒破盾窗口。未增加强制血术次数或新中 Boss。

## 真实验证

Unity 2022.3.62f3 / WindowsEditor / URP 14.0.12 / AI Navigation 1.1.6 / D3D11，4 workers。

`CryptVerification.RunAll`：生成场景 → 实际 Play Mode API 驱动验证 → 退出播放 → Windows x64 Development Build。

- `playmode.txt`：**88 项 PASS，Exit=0**。
- `build-player.txt`：**Succeeded，Errors=0，Warnings=2**；警告来自既有 MicroAVL shadergraph 的 pow 负值提示。
- `unity-delivery.log` 保留完整日志。本次检查未发现运行时异常或脚本编译错误。
- `04-crypt.png` / `04-infected.png`：同机位感染前后对照。
- `05-pulse-warning.png`：实际脉冲预警；`05-blood-burst.png`：正式释放后的冲击与破盾帧；`05-shield-broken.png`：破盾后的战斗空间。

88 项包含初版主要回归，并新增：人类不见血脉、北门真实封锁、两条线索与叙事暂停、感染后感知切换、原接近交互实际走回旧封印、开门后区域导航连通、回访零额外污染、可见守卫附件的世界尺寸、显式引用的能量 shader、脉冲预警/一次伤害/离开范围/闪避无敌/血爆打断/暂停时钟/重试清理/胜利停止，以及 v1 通关存档迁移。

## 过程与恢复

最初机械测试通过，但截图发现原骨骼层级缩放使新附件过大。已按父骨骼世界缩放换算尺寸，替换旧匕首表现；新增可见附件 bounds 验证并实际复查截图。原失败与过大附件图保留在 `attachment-check-failure.txt`、`before-attachment-size-fix.png`，未把它们列作最终画面。

原型 v1 源码、生成场景与资源备份：仓库 `Backups/CryptV1_BeforeExperienceRevision_20261108`。文档快照：`Backups/DocsSync/20261108T174019650984`。初版 51 项测试证据保留在相邻 `crypt-20261108`。

主工程 `Assets/Crypt` 与隔离验证工程 `Validation/Crypt/Assets/Crypt` 对应；生成场景与 Unity GUID 由收集工具复制回主工程。摘要见 `implementation-manifest.json`。本轮没有修改旧序章、共享玩家 Prefab 或原始五份设计文件，也没有提交、推送或发布。

## 试玩与边界

本机更新包：仓库 `Validation/Crypt/Builds/CryptPrototype/VampireHunter_Crypt.exe`。Esc → `04 / Human` 体验新回环，`05 / Ready` 直接测试新战斗。旧通关进度不会自动重置。

独立 Windows 包已构建；本轮未执行完整 OS 键鼠连续试玩、声音主观试听、性能/长时运行或原序章回归。画面为原型实渲染，不代表最终美术批准。02/03/06 双向区域连接、完整八房、完整形态/成长与最终结局仍不在本轮完成范围。

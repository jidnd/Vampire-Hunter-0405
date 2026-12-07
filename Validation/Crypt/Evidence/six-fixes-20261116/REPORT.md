# 04/05 工程修复与验证

2026-11-16（Asia/Taipei）。独立 Demo 保持 Testing。依据用户“先把这六个问题修复”“只需要做04和05章节”，不制作逐关开场内容、不制作 02/03/06、不改变战斗数值或正式系统批准状态。

## 交付与操作

标准包：`Validation/Crypt/Builds/CryptPrototype_20261116/VampireHunter_Crypt.exe`，保留整个目录；旧 CryptPrototype 包保留。标准包不显示开发预设。Esc 为准备；已有感染演出中短按 Esc 暂停/继续、长按约一秒跳过。保留原 4.8 秒演出与 3 秒事件提交，跳过仍结算一次原感染结果。

独立检查包位于 `Builds/CryptReview_20261116`，仅 Development 包显式传入 `--crypt-dev-tools` 才显示预设。窗口验证另传 `--crypt-review-session`，测试存档位于本轮 Evidence/native-session，未使用用户正常存档；检查选项不进入标准 Release 包。

## 六项处理

1. 主/隔离工程只启用当前 Crypt_04_05 场景，删除无效/旧构建入口引用，原场景文件保留。新增专用构建配置，构建前拒绝缺失或仍为 LFS 指针的依赖。标准包使用 BuildOptions.None。
2. 范围缩小前，主工程 582 个 LFS 文件、535 个唯一对象已经全部还原，0 失败，逐文件核验原 size/SHA-256，保留原指针。包含五个序章、三个僵尸示例、两个共享运动示例场景的原始内容还原，不是重新设计或重新保存这些场景。恢复工具现在默认只检查墓穴依赖，完整恢复需显式 --all-assets。
3. 正常存档兼容原位置，开发预设写入独立 Development 子目录，进入预设前保存正常进度，菜单可恢复正常进度；标准包隐藏预设。演出已看记录也随存档分离。显式测试目录按调用方指定位置写入。
4. 04/05 保持同一角色经实体墓道往返，不重置 HP/BP/C/药剂。记录安全探索所在房间，继续 05 存档从准备区进入，战斗中断沿用失败/检查点规则。02/03/06 仅明确提示不在两关试玩范围，不假称已经跨场景接通。
5. 演出统一取得相机、输入和动作控制，伤害/AI/仪式识别演出状态；游戏时钟暂停，演出用独立时钟。结束、跳过、暂停、取消/禁用恢复控制、镜头和时间，交还时排空两帧输入。接入的是现有感染演出，没有新增开场分镜、动画资源；剧情事件仍幂等结算。
6. 玩家/守卫 agent 待烘焙表面就绪后激活，静态幸存者禁用多余 agent，生成器在隐藏父物体下配置实例。MicroAVL Additive graph 的 Power 输入增加绝对值保护，消除负底数警告，非负输入保持不变。执行以下验证。

## 最终验证

- playmode.txt：**302 PASS、0 FAIL、Exit=0**，包含原 274 项与 28 项新增专项。Unity 2022.3.62f3 / WindowsEditor / URP 14.0.12 / D3D11；重建、重载场景，走真实 NavMesh/AI/技能结算。覆盖感染自然完成及跳过、暂停/恢复、两房间往返/读档、存档隔离。
- balance.csv / balance-summary.txt：九场真实 AI 战斗全部通关，站桩平均承伤 66，脚本闪避平均承伤 6，开局打空后三场均恢复资源通关。没有修改数值，不作为真人难度结论。
- build-player.txt：标准 Windows 包 **Succeeded、Errors=0、Warnings=0**。独立检查包 build-player-development.txt 同样 0 错误/警告；完整日志 unity-final.log、unity-review-build.log。
- delivery-consistency.json：467 个相关文件在主/隔离工程逐字节一致；release-package-manifest.json 为新包完整清单。
- scoped-soak.txt：1280×720、1440×900、1920×1080 各 45 秒，累计 135 秒；寻路失败均为 0，分配内存约 982.8 MB→984.1 MB。是 Editor 离屏实时负载采样，测试器补 HP/BP 以维持负载，不能当作独立包 FPS、难度、原生 HUD 多分辨率或长期耐久认证。采样早于现有感染接入，所采样的导航/守卫/仪式代码后续未变。
- native-player.log / native-checks.json：实际独立 Development 窗口检查了 04 点击寻路、准备、05 Ready、恢复原 04 Human、05 开战、站立承伤/死亡、R 重试及再次恢复正常进度。最后正常存档 Human HP100、开发存档 Infected HP100；0 条 NavMesh 初始化失败、0 条异常。画面由工具现场展示，没有将 Editor 相机截图当作原生 HUD 截图。
- restored-lfs.json / pending-lfs.json / lfs-pointers：原始指针、大小、摘要和恢复记录。

首轮新增检查曾在已死亡停用的守卫上检查 isOnNavMesh，已先恢复存活状态；旧测试中途切预设改为先显式取消感染并等输入排空。失败记录 initial-playmode.txt、initial-unity-regression.log、infection-integration-initial-playmode.txt、infection-integration-initial-unity-final.log 保留；最终 302 项只来自最后一次完整运行。初次沙箱许可 IPC 失败后改用正常 Windows 许可环境运行。

## 边界与恢复

关卡内容只修改 04/05，但共享移动、受击、相机、动画、交互脚本、MicroAVL graph、构建配置、素材原文与文档确有变化；不声称其它所有文件完全未动。其它关卡没有全量回归。准确范围见 changed-files.json 与 Docs/03_Management/Review_Evidence/CRYPT_FIX_SCOPE_20261116.md。

完整 OS 键鼠连续通关、首次玩家理解、各分辨率原生 UI、长时间性能仍待后续验收；部分前景/战区封门仍可遮挡角色，属于原型美术待打磨。窗口未完成可确认的感染暂停/长按跳过操作，其逻辑证据为真实 Play Mode 检查，未标成 OS 键鼠通过。

正式系统仍 0/13 批准，T01–T16 不变；未提交、推送、发布。源码恢复：Backups/SixFixes_20261116/manifest.json 及对应原文件；文档快照 Backups/DocsSync/20261116T014802630511、20261116T022146901405；旧 Windows 包原目录保留。

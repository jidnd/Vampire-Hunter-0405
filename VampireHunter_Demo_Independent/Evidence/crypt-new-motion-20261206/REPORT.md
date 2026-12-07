# 04/05 新人物动作模组接入

日期：2026-12-06（Asia/Taipei）。独立 Demo，Testing。用户授权见 [本轮范围](../../../Docs/03_Management/Review_Evidence/CRYPT_NEW_MOTION_20261206.md)。正式系统 0/13、T01–T16 状态不变；没有正式 Task ID。

## 已交付

GitHub 原始来源：[Vampire-Hunter](https://github.com/JeremiahTaorong/Vampire-Hunter)，固定提交 `03741ed73c16193057a36b09813604dc133231d5`。先在 `RemoteSources/CombatModule_20261206` 隔离获取，再导入人物及 CombatTest 资源；原始文件摘要见 [import-manifest.json](import-manifest.json)。使用真实 CombatFighter / CombatMotion / CombatWeapon / CombatCameraRig，保留 P14/P16/P17/P18 的动画、接触窗口、转向、体能和装备规则。

当前主工程 `Assets/Crypt/Generated/Crypt_04_05.unity` 已替换为 Hooded Rogue、新动作及自由/锁定镜头。CharacterController 唯一负责人物位移；旧 DemoMovement 已禁用，NavMeshAgent 仅作为关卡导航/检查点锚点，运行时关闭其位置和朝向控制。保留原世界地形、墙体、机关、守卫和两房间联通；为新模组设置物理层，增加角色补光。原共享人物 Prefab 和其他章节没有替换。

新操作：WASD/Shift；左键双向普攻；R 三段连招；按住右键移动格挡；Space 方向翻滚；F 拔收剑；中键锁定、滚轮切换/缩放、鼠标镜头、V 回正、Tab 光标、F8 人物动作库。

关卡接入：E 近距离调查，精华附近 E 引导吸收；Q 血爆；1/H 药剂、2 再生继续遵守本关库存、引导和污染规则；Esc 准备/故事页，Enter 战败重试。鼠标捕获时 Q 使用镜头中央落点，释放光标后使用鼠标落点。旧“左键调查”悬停提示停用，显示 E 提示。R 不再承担死亡重试。

感染提交、BP/C、技能费用、血盾与仪式、碎片/证词、唯一奖励、schema-3 存档、坏档保护和正常/开发槽位隔离均保留。物理普攻沿用新模组每刀 32，R 三次共 72；有效命中各获原本的 4 BP，盾上只获 BP，破盾后结算真实剑击伤害。守卫重击通过新格挡/翻滚判定，仪式范围攻击不可用剑挡，但可按原规则走位或翻滚回避。受伤、死亡、菜单、演出及存档切换统一停止不再有效的动作和待执行攻击。

## 验证结果

环境：Windows 11 / Unity 2022.3.62f3 / URP 14.0.12 / D3D11 / NVIDIA GeForce RTX 5060 Laptop GPU。独立测试存档位于本轮 Evidence 内，未读写玩家正常存档。

- [playmode.txt](playmode.txt)：**55 PASS、0 FAIL、Exit=0**。是真实 Unity 动画图、CharacterController、物理刀刃、守卫 AI、关卡事件和文件 I/O 检查；原始完整日志 [unity-final.log](unity-final.log)。运行时 Error/Exception/Assert 为 0。
- 覆盖原始角色/动作资源、初始化 HP、唯一位移控制、走跑、完整拔收剑及可见性、第一捕获点击不攻击、攻击移动和鼠标转向、准备状态空挥、盾上单次 BP、真实血爆、32 普攻、R 三次真实接触共 72/12 BP、真实守卫 AI 格挡、格挡耗费与复位、不可格挡仪式伤害、翻滚无敌及结束、暂停/恢复、F8、E 感染、原回环、装备门槛、完整死亡动画、重试、04 清房回访读档、坏档保护和开发/正常槽位切换时清除旧攻击。
- [build-player.txt](build-player.txt)：最终 Windows x64 Development 包 **Succeeded / Errors=0 / Warnings=6**。警告与来源摘录见 [build-warnings.txt](build-warnings.txt)，包括未修改脚本及原渲染配置回退提示。
- [packaged-effects.txt](packaged/packaged-effects.txt)：实际 WindowsPlayer **12 PASS、0 FAIL、PlayerExit=0**。确认预警 Shader/材质、粒子发射、效果清理及实际包无运行时错误；完整 [player.log](packaged/player.log)。该检查不是实际键鼠输入验证。
- [new-character-05.png](new-character-05.png)：真实编辑器相机渲染，核对新人物、材质和镜头，不含原生 IMGUI/HUD，不冒充真人通关截图。
- 改动和交付摘要见 [source-manifest.json](source-manifest.json)、[existing-changes.diff](existing-changes.diff)、[world-assets.json](world-assets.json)、[package-manifest.json](package-manifest.json)。除现有关卡场景中的人物/组件/物理层更新，原生成场景资源保持原摘要；没有重建地图。

旧的 370 项回归以旧自动普攻和移动接口为前提，本轮没有将其报告成新模组通过。没有重跑完整 129 项独立演出专项或九场旧输入平衡脚本；新动作采用本轮独立的实际集成检查。

## 入口与恢复

新试玩包：`Builds/CryptNewMotion_20261206/VampireHunter_Crypt.exe`。同目录 `Play_From04.cmd` 使用自己的 `PlayFrom04Save`；目录已有存档则继续。请保留整个包目录。包内 README.txt 提供新按键说明。标准程序仍兼容原正常进度，旧包不自动更新。

Unity 直接打开原来的 `Assets/Crypt/Generated/Crypt_04_05.unity` 即使用新动作。重新生成 04/05 的菜单也会重新接入新人物，避免重建后退回旧动作。

改动前备份：`Backups/CryptNewMotion_20261206/manifest.json`（34 文件）；原人物和旧包保持可恢复。构建时自动改动的 ProjectSettings 已留副本并恢复。当前无 Git 元数据；没有提交、推送、发布或上传。

## 失败记录和实际边界

保留 attempt-1-authority、attempt-2-cursor-resume、attempt-3-pause-boundary、attempt-4-equipment-fixture 的初轮日志；分别定位运行时 NavMesh 控制属性、技能后光标恢复、帧中即时暂停，以及测试流程遗漏必需技能装备。生产问题已修正；没有为通过测试降低伤害、取消装备门槛或放宽判定。passed-initial、passed-53、passed-55 保留中间通过版本；最终计数仅来自最后的 unity-final.log 和 playmode.txt。

实体键鼠手感、原生 UI 各分辨率、自由镜头下的完整人工路线/场景遮挡和长期性能仍待人工验收。更换镜头会改变原俯视关卡的观察角度；本轮没有扩展为场景美术重做，也没有宣称所有视角均已验收。

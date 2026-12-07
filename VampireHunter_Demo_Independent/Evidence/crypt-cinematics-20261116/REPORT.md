# 04 开场＋感染＋05 守卫亮相

2026-11-16，独立 Demo，状态 **Testing**。授权见 [本次用户原话](../../../Docs/03_Management/Review_Evidence/CRYPT_CINEMATICS_20261116.md)。仅制作这三段；其它关卡开场仍是提案。

## 交付与观看

- 正常试玩：`Validation/Crypt/Builds/CryptCinematics_20261116/VampireHunter_Crypt.exe`，标准 Release 包，沿正常存档首次进入时播放。
- 连看三段：`Validation/Crypt/Builds/CryptCinematicPreview_20261116/Preview_Cinematics.cmd`，独立 Development 预览包。显式传入 `--crypt-cinematic-showcase --crypt-review-session <包内 PreviewSave>`，与正常进度分离。结束界面按 R 或 Replay 重播，Close preview 退出。
- 短按 Esc 暂停/继续，长按一秒跳过。暂停同步停止镜头、人物动作、火把粒子和演出声音。正常结束、跳过和取消均释放相机与输入。
- [静音相机预览](camera-preview.gif)：600×375，64 帧，2 FPS，约 32 秒；由真实 Unity 相机输出合成，不包含 IMGUI 字幕/标题/HUD，也不是完整原生视频。声音和完整帧率以程序为准。

## 制作内容

| 演出 | 时长与镜头 | 玩法边界 |
|---|---|---|
| 04 入场 | 9 秒；石棺、冷光血印、持火把猎人走入后交还 | 入口首次触发；不感染、不显露感染后能力；回访不重播 |
| 感染 | 13 秒；0–3 秒血印回应，3–7 秒痛楚与火光压低，7–10 秒血脉渐显，10–13 秒感染 HUD 渐显 | 仅主动调查触发；第 7 秒提交原事件，BP=20、C=25，沿原逻辑保存且仅一次；跳过执行同一结果；提交前取消不感染，提交后取消保留已有结果 |
| 05 亮相 | 10 秒；守卫/血盾并转身面向玩家，遗物/幸存者，镜头退回准备位 | 首次抵达触发；不自动开战、不扣资源、不发奖励、不推进仪式。仍由玩家主动开战 |

固定斜俯视，实测镜头俯角保持 40–50°；英文标题/字幕、项目内程序合成滴水/脚步/锁链/呼吸/低频音，没有新增外部素材或配音。临时补光、血盾/血脉材质属性、火把时钟、动画时钟、前景切除和相机目标在结束时恢复；成功亮相后守卫保持面向玩家，取消则恢复原朝向。

新增章节导演 `CryptCinematics`，由 CryptBuilder 接入现有公共播放器。修改 CryptChapter 的感染表现路径和首次开战前亮相保护、CryptPerception 的 13 秒节奏；保留无导演时的旧感染回退。预览及测试辅助仅在 Editor/Development 编译。本次没有修改共享播放器、共享人物代码、其它关卡内容或冻结玩法数值。

## 实测证据

环境：Windows，Unity 2022.3.62f3，URP 14.0.12，AI Navigation 1.1.6，D3D11。`CryptCinematicVerification.RunFinal` 在真实 Play Mode 运行三段专项后串接原有完整回归及 Release 构建；退出码 0。

- [33 项动画专项](cinematic-checks.txt)：自然播放与时长、真实相机输出、俯角、输入/动作/火把暂停、首次触发、回访记忆、跳过单次结算、取消前后结算边界、JSON 重载、守卫不自动开战、姿态与相机恢复，全部 PASS。
- [302 项原有回归](playmode.txt)：全部 PASS，Exit=0；含 [九场脚本操控的真实 AI 战斗](balance-summary.txt)，并非真人完整通关。
- [标准构建](build-player.txt) 与 [独立预览构建](build-player-development.txt)：Succeeded，Errors=0，Warnings=0。
- 最终专项/回归日志 `unity-final-cinematics.log`；最终预览日志 `unity-preview-build-reviewed.log`。首次测试失败及初始构建命令错误日志保留，不能作为最终通过证据。早期失败为守卫 NavMesh 高度微调判定过严，已先稳定一帧并分别检查水平/垂直容差后重跑全流程。
- [64 张相机帧](frames/)覆盖三段自然演出；不是字幕/UI 的自动截图证据。
- [454 个 Crypt 文件主工程/验证工程摘要](source-consistency.json)一致；[本次与 902 文件备份比较](changed-files.json)记录改动和新增文件，备份内共享播放器及构建列表六文件保持原摘要。包文件摘要另见 `package-manifest.json`。

完整真人流程、首次理解、其它章节全量回归、长时间性能、所有 UI 分辨率尚未验收。原生窗口仅作本次动画暂停/字幕/结束重播入口的有限抽查，实际结果见 `native-review.txt`，不能扩大为全部 UI 验收。正式系统批准仍 0/13，T01–T16 仍 NotRun，没有建立正式任务计划、提交或推送。

## 恢复

修改前 902 文件快照：`Backups/CryptCinematics_20261116/manifest.json`；文档快照：`Backups/DocsSync/20261116T075045299013`。旧包及此前 six-fixes 证据保留。先导出至独立目录校验再比较，不自动覆盖用户当前内容。

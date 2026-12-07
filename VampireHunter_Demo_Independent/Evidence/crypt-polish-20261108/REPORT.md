# 04/05 后续打磨与性能对照

> 2026-11-08 取证更正：后续视觉复查发现，旧无接口玩家回归检查曾临时把 DemoCamera 绑定到测试角色，销毁测试角色后没有恢复。这影响本报告末段 `04-stone-seam-veins.png` / `05-readable-guardian.png` 的构图，并影响修改后固定路线采样的视野；这些截图与前后帧时间对照不能支持原有画面/性能结论。162 项功能检查及构建结果仍有原始行为证据，装饰网格数量减少仍可核验。本轮保留原始数据，撤回上述帧时间改善结论；修正相机后的同机位截图与重新采样见相邻 `crypt-visual-20261108/REPORT.md`。

2026-11-08；独立 Demo 状态仍为 Testing。授权：`Docs/03_Management/Review_Evidence/CRYPT_POLISH_20261108.md`。来源对应 R33/R34/R43/R47/R66、F09/F24/F25/F26/F28 与 SCM C-02/C-07/C-10、N-04/N-05；不改变正式系统 0/13 批准与 T01–T16 未执行状态。

## 完成内容

- 仪式打断有独立 6 秒 HUD 提示，释放费用文字也保留打断结果。供能源在打断后压暗并熄灯，播放独立下降音；新一轮预警恢复，重试清理。局部材质属性不影响共享血脉。
- 移动器发送可选寻路失败事件，新 HUD 显示 4 秒原因，故事提示保留。两行提示与动作进度条分开，避免提示期间启动动作造成文字重叠。旧无订阅章节保留原 message 行为。
- 精华在守卫实际死亡点附近的导航面出现，球体/吸收锚点一致；点击只靠近，长按 E 开始吸收。死亡坐标随 JSON 保存，已吸收不再生成。schema=3，旧 v1/v2 存档迁移；旧存档无死亡坐标时保留原锚点。
- 脉冲标记实际可行走位置，取消中心 x=[-7,7]/z=[37,50] 的夹取。六处大厅边缘/出口通道实测可受到预警和一次伤害；离开预警仍无伤。1.7 秒预警、2.4 米范围、12 HP、间隔、BP/C 和 Dodge 解法不变。
- 血脉贴近地砖缝和墙体，主脉细亮/支脉暗；血爆增加暗红透明中心、细短亮边和不规则碎片，移除破盾时多余的圆环。危险预警仍为橙红完整边界。守卫增加无阴影冷色侧光，保留原骨骼和战斗动作。
- 装饰地砖/墙块按材质、6 米空间分组为 74 个网格块。导航基础、碰撞、门、可交互对象、切除拱肋和动态对象保留独立；未全场合成一个大网格。

## 功能验证与构建

环境：Unity 2022.3.62f3 / WindowsEditor / URP 14.0.12 / AI Navigation 1.1.6 / D3D11，4 workers。

最终 `CryptVerification.RunAll` 真实 Play Mode API 驱动 **162 PASS、0 FAIL、Exit=0**；包含之前 128 项回归和本轮 34 项检查。测试使用独立 Evidence/test-saves；最终性能重载也通过 sceneLoaded 在 Start 前设置独立存档目录。

新增检查包括：锁门后不可达提示/路径清理、HUD 独立频道、打断提示和光源持续/恢复/重试清理、暗红效果 shader、六处边缘实际脉冲伤害与离开规避、异地掉落/点击靠近/引导吸收/重载唯一性、v2 存档迁移与旧锚点、血脉材质层次、无阴影守卫光源及装饰合并。

`unity-final.log` 为最终完整玩法/采样/构建日志。其后仅调整两行 HUD 的矩形位置，使其避开动作进度条；`unity-hud-build.log` 为该排版调整后的最终构建，未为坐标调整重复全套玩法测试。`build-player.txt`：**Succeeded，Errors=0，Warnings=0**。完整回归后的前一次构建有 2 个既有 MicroAVL shader pow 警告，最终增量构建未重新报告它们，不表示已修改该 shader。前轮 `unity-delivery.log` 为过程记录。

实际截图：`04-stone-seam-veins.png`、`05-readable-guardian.png`、`05-interrupted-dark-burst.png`、`05-blood-burst.png`。截图为相机实渲染，不包含 IMGUI HUD；提示行为由真实状态检查验证，完整 OS 键鼠/各分辨率 UI 观感仍待人工验收。

## 同机性能短测

Ryzen 9 9955HX / NVIDIA GeForce RTX 5060 Laptop GPU；WindowsEditor 批处理 D3D11，1440×900 RenderTexture，每帧显式 Camera.Render 一次，无帧率上限。每段预热 1 秒后测 8 秒，使用实际导航路线；战斗段启用守卫 AI、仪式和血爆效果，采样驱动恢复玩家 HP 以保持场景。没有使用这些数据声称正常玩家战斗表现或独立包 GPU 时间。

| 指标 | 修改前 | 最终修改后 |
|---|---:|---:|
| 启用 MeshRenderer | 1,841 | 410 |
| 活跃灯光 | 21 | 22 |
| 04 Human 平均 / P95 帧间隔（ms） | 1.74 / 2.35 | 1.38 / 1.85 |
| 04 Infected 平均 / P95（ms） | 1.72 / 2.22 | 1.40 / 1.81 |
| 05 AI/脉冲/效果 平均 / P95（ms） | 2.43 / 3.34 | 1.17 / 1.51 |
| 已导入场景预热重载（ms） | 212.54 | 179.68 |

原始数据：`performance-before.txt` / `performance-after.txt`，baseline 完整日志 `performance-before.log`。前后为同机、同采样方法；短测存在运行噪声和 AI 路线差异，帧间隔包含编辑器/脚本开销，不是纯 GPU 耗时，也不是实际显示器上的 FPS 保证。冷启动、独立 Windows 包长时帧率、音频主观试听和完整键鼠仍未测。

## 文件、入口与恢复

Windows 完整包：`Validation/Crypt/Builds/CryptPrototype/`，运行 `VampireHunter_Crypt.exe` 并保留同目录 DLL/数据。Esc → `04 / Human` 或 `05 / Ready`；旧通关不会自动清档。

主工程 `Assets/Crypt` 和隔离工程按文件比较；生成场景/资源/GUID 收回源目录，摘要见 `implementation-manifest.json`，共享源码差异见 `shared-runtime.diff`。共享玩家 Prefab、旧序章场景和五份原始设计文件未修改；无 Git 提交、推送或发布。

恢复：`Backups/CryptV2_BeforePolish_20261108`、本目录 `before/`；文档前置快照 `Backups/DocsSync/20261108T201432114762`。先前四项纠错与 v2 证据保留在相邻目录。02/03/06 连接、完整形态/成长/结局仍不在本轮完成范围。

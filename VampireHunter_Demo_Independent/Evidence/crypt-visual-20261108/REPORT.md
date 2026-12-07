# 04/05 三项视觉重点：实渲染与验证

2026-11-08；授权见 `Docs/03_Management/Review_Evidence/CRYPT_VISUAL_FOCUS_20261108.md`。独立 Demo 状态仍为 Testing；正式系统 0/13 批准和 T01–T16 未执行状态不变。来源：F24/F25/F28、R47/R66、SCM S13/C-02 与 N-04/N-05。

## 修改结果与前后对照

| 重点 | 修改前 | 修改后 |
|---|---|---|
| 石缝血脉近景 | [before-02](before-02-veins-detail.png) | [after-02](after-02-veins-detail.png) |
| 血爆与危险区同屏 | [before-06](before-06-burst-release.png) | [after-06](after-06-burst-release.png) |
| 守卫冷色轮廓近景 | [before-04](before-04-guardian-detail.png) | [after-04](after-04-guardian-detail.png) |
| 重击蓄力标准视角 | [before-09](before-09-heavy-hold.png) | [after-09](after-09-heavy-hold.png) |
| 重击落刀恢复 | [before-10](before-10-heavy-recovery.png) | [after-10](after-10-heavy-recovery.png) |

共 11 对同机位实渲染截图；01/03/05–11 为本关标准 1600×1000 视角，02/04 为相同机位近景检查。相机位置和场景地点一致，角色朝向、动画和火焰/雾粒子的采样相位存在差异，不当作逐像素静态实验；没有后期修图或 AI 替代画面。图中没有 IMGUI HUD。

1. **血脉贴入石面**：用窄网格替代朝向相机的亮线，加入暗色裂口底层、不等宽、细分支、渐细末端和局部圆角；主脉沿原地砖缝及墓墙延伸，支脉更暗，距离 UV 驱动轻微心跳脉动。原灰黑石室、暖火把与冷色环境保留。没有加入碰撞，Human 阶段仍整体隐藏。
2. **血爆与危险区分开**：玩家血爆前摇是五段暗红断弧；释放时取消完整周界圆，留下暗红半透明中心和 12 个不等距渐细碎屑。敌方危险区保留完整橙红圆/扇形边界。破盾碎片使用较暖的盾裂色，短光更快消退；核心与临时网格/材质按原生命周期释放。
3. **守卫轮廓与动作**：只修改本关敌人冷灰黑甲、冠刺/肩刺与重刃磨损边缘、无阴影冷侧光；共享猎人外观不变。原 Attack 逐点骨骼取样后，把抬刀约 0.20、落刀约 0.30 归一化位置映射到既有 0.9 秒预警内；后段快速挥下，接落刀后的恢复，避免恢复时又播第二段挥击。破盾播放 Hit 再回 Idle，并立刻移除被取消的重击预警。

既有血爆费用/污染/伤害/冷却、守卫 18 HP 伤害与 120 度/2.4 米命中范围、0.9 秒预警、1.4 秒攻击恢复、血爆造成的 1.2 秒停顿不变。

## 测试、诊断和构建

Unity 2022.3.62f3 / WindowsEditor / URP 14.0.12 / AI Navigation 1.1.6 / D3D11，4 workers。`CryptVerification.RunAll`：重建场景 → 真实 Play Mode API 驱动 → 同机位前后采样 → 性能短测 → Windows x64 Development Build。

- 最终 `playmode.txt`：**181 PASS、0 FAIL、Exit=0**。保留之前 162 项局部回归，更新其中血脉表现检查以适配网格；增加相机恢复检查和 18 项视觉/动作边界检查。
- 新检查包含：表面裂纹网格/支持 shader/无碰撞/有限 UV 与顶点、人类隐藏；五段暗红前摇、释放无整圆、12 个碎屑、一次费用与真实打空；特效到期销毁；真实手骨抬刀变化、破盾切 Hit/清预警/回 Idle，以及真实角色相机跟随。
- `build-player.txt`：**Succeeded，Errors=0，Warnings=2**。警告来自既有 MicroAVL shadergraph 的负数 pow 提示，未发现本轮脚本编译错误或最终运行时异常。
- `unity-final.log` 为最终完整日志；`unity-before.log` 记录修改前同机位取证；`unity-delivery.log` 是首轮过程日志。

首轮新增手骨检查发现，停速后只推进 Animator 状态并未稳定得到实际骨骼姿态。保留失败记录 `first-pose-failure.txt`；`pose-probe.txt` / `unity-pose-probe.log` 和 `probe-pose-*.png` 是逐点姿态诊断，不是最终画面。修复为仅本关守卫始终求值姿态，并显式采样原动画对应位置；最终检查实际手骨位移、受击状态和原伤害时点通过。

## 取证更正与重新采样

旧无接口玩家回归检查临时改变了 DemoCamera 目标，销毁临时玩家后未恢复。已补回真实角色绑定并加入检查。旧 `crypt-polish-20261108` 中最后两张构图及修改后路线性能视野不正确，已在旧报告顶部更正并撤回帧时间改善结论；旧原始数据保留。其余独立功能检查与装饰数量减少不因此失效。

这轮修改前通过独立入口拍摄旧场景、修改后经完整回归恢复相机再拍摄，两次性能驱动也显式绑定真实角色。

| 同机 1440×900 显式渲染短测 | 本轮修改前平均 / P95（ms） | 本轮修改后平均 / P95（ms） |
|---|---:|---:|
| 04 Human | 1.33 / 1.67 | 1.48 / 2.09 |
| 04 Infected | 1.42 / 1.88 | 1.39 / 1.76 |
| 05 AI/脉冲/效果 | 1.72 / 2.48 | 1.70 / 2.37 |

原始文件 `performance-before.txt` / `performance-after.txt`。Ryzen 9 9955HX / RTX 5060 Laptop；每段预热 1 秒、测 8 秒；WindowsEditor 批处理、无帧率上限，每采样帧显式 Camera.Render，记录帧间隔。数字包含编辑器/脚本开销，非纯 GPU 时间或独立包 FPS；小幅差异与运行噪声并存，本轮不声称总体性能提升。预热场景重载 190.44→206.87 ms，冷启动与长期性能未测。瞬时 renderer/light 计数包含刚拍摄后的短时特效，不用作固定资产数量比较。

## 交付与恢复

Windows 完整包：`Validation/Crypt/Builds/CryptPrototype/`；运行 `VampireHunter_Crypt.exe` 并保留同目录 DLL/数据。Esc → `04 / Human` 或 `05 / Ready`。源码场景：`VampireHunter_Demo_Independent/Assets/Crypt/Generated/Crypt_04_05.unity`。

主工程与隔离工程 `Assets/Crypt` 按完整文件集合逐字节一致，生成资源和 GUID 已收回；`implementation-manifest.json` 记录摘要。共享运动脚本、共享玩家 Prefab 和旧序章场景本轮未改；相机修复在独立检查代码中，不更改正式玩家相机规则。五份原始设计文件保留，无 Git 提交/推送/发布。

恢复：`Backups/CryptV2_BeforeVisualFocus_20261108/Assets_Crypt`；共享文件前置副本在本目录 `before/`；文档前置快照 `Backups/DocsSync/20261108T211603019270`。未完成：完整 OS 键鼠、主观动作手感/声音、不同屏幕 UI、独立包长时性能、02/03/06 连接与完整游戏系统。视觉最终是否满足预期由用户审阅，未据截图自行记录美术批准。

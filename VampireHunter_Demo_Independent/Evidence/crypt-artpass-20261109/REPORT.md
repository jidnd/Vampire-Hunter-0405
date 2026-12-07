# 04/05 墓穴美术打磨（地砖 / 守卫 / 烟雾 / 暗角 / 血脉 / 血爆）

2026-11-09，独立 Demo，状态 Testing。只调整既有暗色画风的表现细节，未改动画风、数值、玩法规则或流程。

## 本轮修改与原因

| 反馈问题 | 修改 |
|---|---|
| 地砖重复、整齐缝线、房间像灰盒；碎石是扁平矩形 | `Floor()` 改为错缝（running bond）+ 每块尺寸/高度/偏航随机；新增 `Stone warm` / `Stone cold` 两种石色；约 1/8 地砖加发丝裂缝；碎石由 24 块扁平方块改为 40 块三轴翻转碎块（另含二次碎屑）。 |
| 守卫融进背景；亮红斑竖锥比本体抢眼且含义不明 | 守卫甲色/金属度/光滑度上调，`wardenEdge` 提亮并带弱自发光；冷色轮廓光 3.6→4.8、范围 5.6，新增一盏暖色补光；胸口血核缩小。原先 2.2 m 单根红针改为约 1.1 m 的三段血导管晶簇。 |
| 烟雾是柔灰圆团、悬空无来源 | 移除共享玩家 Prefab 带入的 `fx_smoke`（保留 fx_fire / fx_sparks）；`CryptMist` 颜色压暗到 (.09,.12,.16,.085)，贴地 .2→.07，雾层更宽更扁；shader 边缘由圆形径向改为横向宽带。 |
| 暗角过重、底部约 1/3 近黑 | Vignette 计划值 .25→.16；环境光 (.12,.14,.18)→(.155,.17,.195)；冷色方向光 .65→.78。 |
| 血脉线太细、回访路线易漏看 | 主脉 .027→.044，墙内支脉 .016/.015→.026/.024，细分支 .014→.022，发丝 .009→.014；血脉材质亮度/透明度上调，裂纹底层加深。 |
| 血爆反馈弱、暗红核心在暗地面几乎不可见 | `CryptEffects.Burst` 改为使用传入颜色（此前忽略参数）；碎片 12→16、更宽更长；暗红核心提亮放大；瞬时补光 1.5→2.4；寿命 .65→.8。 |

涉及文件：
`Assets/Crypt/Editor/CryptBuilder.cs`、`CryptBuilder.Experience.cs`、`CryptVisualVerification.cs`、`CryptVisualReview.cs`、`Assets/Crypt/Runtime/CryptEffects.cs`、`CryptChapter.cs`、`Assets/Crypt/Shaders/CryptMist.shader`。

## 验证

- 环境：Unity 2022.3.62f3 / URP 14.0.12 / AI Navigation 1.1.6 / D3D11。隔离工程 `Validation/Crypt` 执行 `CryptBuilder.BuildBatch` → **CRYPT BUILD PASS**，场景重建于 21:09。
- `CryptVisualReview.CaptureArtPass()` 在 Play Mode 实渲染 11 张 1600×1000 截图，见本目录 `after-01…after-11`。
- 目视结果：地砖不再是均匀网格、碎石有体积；守卫面部/角冠/甲片轮廓可辨，红色晶簇缩短为冠簇状；悬浮灰团消失；整体亮度提升且暗色基调保留；血脉在游戏机位清晰可读；血爆呈亮红核心 + 放射碎片。
- 生成资源抽查：`Mist.mat` (.09,.12,.16,.085)、`RevealedVeins.mat` (.72,.008,.02,.92)、`Warden blackened armor.mat` (.205,.255,.305)；场景内 `Warden warm fill`=1、`Blood conduit shard`=2、`fx_smoke`=0、`Static stone chunk`=135、`Low drifting crypt mist`=6。
- `CryptVisualVerification` 的碎片期望由 12 同步更新为 16。

## 边界与未完成

- 截图为 Editor 相机 `Camera.Render()`，不含 IMGUI HUD；未模拟真实键鼠，未跑 271 项完整 Play Mode 回归与 Windows 构建。
- `CryptVolume.asset` 的 VolumeProfile 组件仍以 `{fileID: 0}` 保存（既有序列化问题），Vignette/Bloom 实际不随场景持久化；本轮可见的亮度改善来自环境光/方向光，不是 Vignette 数值。若要真正控制 Vignette/Bloom，需另修 profile 子资产序列化。
- 真人连续路线、手感、首次理解、各分辨率 UI 与长期性能仍未验收。

## 恢复

- 改前源码（6 个文件）与旧场景：`Backups/CryptV3_BeforeArtPass_20261109/`（取自未改动的 Validation 副本）。
- 主工程与 `Validation/Crypt` 的 7 个相关源码逐字节一致；生成场景与 `Assets/Crypt/Generated` 资源已同步回主工程。

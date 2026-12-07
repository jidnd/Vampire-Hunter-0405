# 04/05 石材与灯光打磨

2026-11-20 · 独立 Demo · Testing。[本轮样板与授权](../../../Docs/03_Management/Review_Evidence/CRYPT_MASONRY_20261120.md)

- 04 使用偏冷的石灰岩、低反光的石棺和氧化铁十字，调整棺盖的缺角与断面。墙根采用断续潮痕和矿物沉积，地砖用贴近地表的灰浆填缝，底层寻路和机关碰撞体采用原尺寸。
- 05 的两层祭坛有单独的砂岩断面和积烟材质，侧光落在台沿。走位区的地面保留低对比磨损，厅边使用更粗的石材。守卫、导管、血盾和攻击预警通过原有逻辑呈现。
- 两处可编辑源纹理位于 `Assets/Crypt/Editor/MasonryTextures/`。使用内置 imagegen 生成漫反射底纹。04 提示方向为平光直拍的灰色手凿石灰岩，强调矿物纹和少量孔隙。05 为平光直拍的细粒烟灰色砂岩，强调干燥、低对比和磨平的表面。两张均要求无缝、无砖缝、无光泽、无投影。生成器将底纹和岩层、孔隙细节烘入可平铺的颜色及法线贴图。

[04 北门与石棺实机图](04-northern-gate.png) · [05 守卫战实机图](05-ritual.png)

在 Windows Unity 2022.3.62f3、URP 14.0.12、D3D11 下运行。128 项章节专项和 303 项 Play Mode 回归通过，包含九场脚本驱动的实际 AI 战斗。正式和独立存档预览 Windows 包均以零错误、零警告构建。独立存档启动检查通过，完整真人试玩和帧率分析待测。

- [章节专项原始结果](cinematic-checks.txt) · [回归原始结果](playmode.txt) · [AI 战斗结果](balance-summary.txt)
- [正式构建](build-player.txt) · [独立存档构建](build-player-development.txt) · [启动检查](packaged-startup.txt)
- [源码核对](source-consistency.json) · [修改前快照](../../../Backups/DocsSync/20261120T121352134100/manifest.json)

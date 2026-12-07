# 04/05 火盆火焰自然度调整

2026-12-06，Asia/Taipei。按用户“黄色光团”反馈调整九处火盆，完成后提供新 WindowsPlayer 的实际相机画面。[授权与范围](../../../Docs/03_Management/Review_Evidence/CRYPT_NATURAL_FIRE_20261206.md)。仅独立 Demo，Testing；正式系统批准 0/13、T01–T16 不变。

## 改动

- 将白色渐变亮片替换为仓库现有 Viking Village 的 8×4、32 帧火焰动画，保留橙红色纹理、细长火舌和暗部；URP 使用帧间插值。
- 火焰发射率 28→5/秒，寿命 0.35–0.7→1.1–1.5秒，速度 0.25–0.6→0.025–0.055米/秒。长形火舌在盆内交叠燃烧，渐隐结束，不再收缩为漂浮黄点。
- 火焰材质增益从黄色 HDR `(3,1.8,0.85)` 改为中性 `(1.15,1.15,1.15)`，直接保留原动画的温度层次。火星尺寸 0.015–0.03→0.006–0.012米。
- 局部火光向房间内偏移0.25米，04/05基准强度分别1.1/1.4，降低火盆后石柱的过曝。

原火盆和阅读台模型、Voss E阅读、碰撞、导航、战斗和存档规则保留。连续应用两次确认不重复生成。共享火焰原图与既有素材许可不变，不将 Viking 素材记为 CC0。[火焰来源与校验值](flame-source.json)、[原美术资源保留审计](preserved-art.json)、[核心数据前](core-before.txt)/[后](core-after.txt)。

## 实际画面

以下四张来自本轮真实 WindowsPlayer 的章节和轨道相机，不含原生 HUD，不是生成式图片：

- [04 阅读区](packaged/images/04-reading-area.png)
- [05 火盆近景](packaged/images/05-brazier-close.png)
- [05 火盆整体](packaged/images/05-brazier.png) · [0.45秒后](packaged/images/05-brazier-later.png)

旧版对照：[04 原黄色光团](before/04-reading-area.png)、[05 原黄色光团](before/05-iron-brazier.png)。这两张复用上一轮相同场景的实际运行截图。另保留本轮编辑器运行图于 after/。

## 验证与边界

- Windows Unity 2022.3.62f3 / URP 14.0.12 / D3D11，RTX 5060 Laptop GPU。
- [24项 Editor/Play Mode检查](after/review.txt)通过：模型与材质、原E调查、两关路径、动画图集、细长低速火舌及运行错误检查。
- [同帧火焰开关像素检查](flame-pixel-check.txt)与[0.45秒动态轮廓检查](flame-animation-check.txt)确认火焰实际可见且轮廓在变化。
- [22项真实WindowsPlayer检查](packaged/packaged-effects.txt)通过，包括图集动画、帧间插值与打包着色器；[退出码](packaged/exit.json)为0。
- [Windows构建](build-player.txt)成功，0错误 / 10警告；共46项通过。文档一致性另由 docs_workflow check 验证。

本轮只调美术特效，未重复整套战斗回归；保留的互动与路径已在专项中实测。没有声称完整实体键鼠通关、长期性能或用户外观验收完成。

[从04开始试玩](../../Builds/CryptNaturalFire_20261206/Play_From04.cmd)，独立试玩存档位于新包目录，旧包及旧存档保留。场景仍为 Assets/Crypt/Generated/Crypt_04_05.unity。

恢复：[1170文件修改前快照](../../../Backups/CryptNaturalFire_20261206/manifest.json)，文档快照 Backups/DocsSync/20261206T210121658244。构建引起的ProjectSettings变化已恢复，见[记录](build-settings-restored.json)。[源清单](source-manifest.json)、[包清单](package-manifest.json)、[代码差异](changes.diff)、[变更原件校验](changed-originals.json)。无 Git 元数据，无提交、推送或发布。

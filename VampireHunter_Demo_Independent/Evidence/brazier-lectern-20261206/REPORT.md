# 04/05 火盆与阅读台免费替换版

2026-12-06，Asia/Taipei。用户选择 A1＋B1 并要求 URP/灯光适配，原下载需要登录后，明确改选同类免费替代。[授权与范围](../../../Docs/03_Management/Review_Evidence/CRYPT_BRAZIER_LECTERN_20261206.md)。独立 Demo 为 Testing；正式系统批准 0/13、T01–T16 不变。

## 替换内容

| 内容 | 数量与实际来源 | 处理 |
|---|---|---|
| 三脚铁火盆 | 9 处：04 三处、05 六处；[Fantasy Brazier Kit](https://3d.freegameui.net/en/models/fantasy-brazier-kit) 的 TB_ 五个组件，每件 3372 三角形 | 1.22m 高落地模型替换悬空方块支架；原铁架、方盘、球形火芯及旧粒子隐藏/停用 |
| 木制阅读台与展开书本 | 1 处；[Library Reading Lectern](https://tevy.dev/models/library-reading-lectern)，1012 三角形 | 高 1.25m，替换黑色方台与红色平板；保留原 Voss field notes 调查 |
| URP 材质 | 模型原有颜色、法线与 ORM 贴图 | 重打包 Metallic/Smoothness 和 AO，铁器及旧纸张色调适配现场 |
| 火焰和灯光 | 9 组新火焰及稀疏火星，原 9 盏火光和新增 1 盏阅读补光 | 柔边透明贴图消除方形火星；亮度、范围、闪烁及位置随火盆调整 |

两款均来自官方公开直链，无登录、付费或新增账号，发布方许可为 CC0-1.0，可商用和修改。原始 GLB、来源、SHA-256 见 [source-downloads](source-downloads)。保留完整火盆套件原件，游戏只引用三脚型；未冒充 Sketchfab 的 A1/B1 原款。

原互动位置与序列化、碰撞、NavMesh 数据未改：[前](core-before.txt) / [后](core-after.txt)。新物件不增加碰撞与调查目标。原石柱、祭坛、墓碑、地面、符文、骷髅及 Viking 火把保留；构建菜单可重新应用，本轮连续应用两次确认不会重复添加。

## 验证

- Windows Unity 2022.3.62f3 / URP 14.0.12 / D3D11，NVIDIA GeForce RTX 5060 Laptop GPU。
- [21 项换模与互动检查](after/review.txt)：真实粒子、原 E 阅读、章节路径、URP 贴图、旧物隐藏、数量与重复应用检查。
- [火焰可见像素检查](flame-pixel-check.txt)：同一帧相机开关新粒子渲染，确认粒子实际改变画面。
- [33 项场景回归](regression/scene/targeted.txt)、[29 项玩法回归](regression/gameplay/targeted.txt)通过。
- [20 项 WindowsPlayer 包内检查](packaged/packaged-effects.txt)通过；[构建结果](build-player.txt)为 0 错误 / 10 警告。
- 共 103 项通过，无失败和运行时错误；[汇总](validation-summary.json)。文档一致性另由 docs_workflow check 校验。

上述为 Unity 实际运行和代码驱动输入测试；相机渲染不包含原生 HUD，不代表完整实体键鼠通关、全角度人工验收或长期性能结论。

## 实际画面

| 位置 | 修改前 | 修改后 |
|---|---|---|
| 04 阅读台与火盆 | [前](before/04-reading-lectern.png) | [后](after/04-reading-lectern.png) · [阅读台近景](after/04-reading-lectern-close.png) |
| 04 阅读区 | [前](before/04-reading-area.png) | [后](after/04-reading-area.png) |
| 05 铁火盆 | [前](before/05-iron-brazier.png) | [后](after/05-iron-brazier.png) |
| 05 大厅 | [前](before/05-hall.png) | [后](after/05-hall.png) |

## 试玩与恢复

[从04开始试玩](../../Builds/CryptBrazierLectern_20261206/Play_From04.cmd)，使用新目录里的独立试玩存档，旧包和存档保留。编辑器场景仍为 Assets/Crypt/Generated/Crypt_04_05.unity。

修改前 [684 文件快照](../../../Backups/CryptBrazierLectern_20261206/manifest.json)；文档快照 Backups/DocsSync/20261206T185651383760。[配置恢复记录](build-settings-restored.json)、[源文件清单](source-manifest.json)、[包清单](package-manifest.json)、[差异](changes.diff)。无 Git 元数据，无提交、推送或发布。

# 04/05 A1石墙与B2壁挂火把

2026-12-07，Asia/Taipei。按用户明确选择A1＋B2，替换两关墙面和壁挂火把，适配URP、灯光并复用上一轮自然火焰。[授权与范围](../../../Docs/03_Management/Review_Evidence/CRYPT_WALL_TORCH_20261207.md)。独立Demo为Testing，正式批准0/13、T01–T16不变。

## 完成内容

| 内容 | 实际变化 |
|---|---|
| A1粗石墙 | 19段原墙替换为80片原模型拼接/裁切面板；保持墙长、墙高和门洞，保留破损边角、凹凸砖缝和底部潮湿痕迹 |
| 原合并墙砖 | 在旧静态网格中按连通部件及原墙包围盒移除8328个旧墙砖三角形；保留地面及非墙部分，不覆盖旧源网格 |
| B2壁挂火把 | 04两处替换，05四处外围墙面布置，共6处；去掉自带浅色小墙块，保留木柄、黑色火把头、铁背板和支架 |
| 材质和灯光 | 保留源颜色/法线/ORM贴图并生成URP金属平滑度/AO；每处壁火使用局部暖色闪烁点光，避免白色发光棒和大面积过曝 |
| 自然火焰 | 6处壁火共用现有32帧火焰图集、材质和插值设置，按壁火大小缩放；9处原火盆的效果保留 |

选定来源均为公开直链CC0模型：[A1 Dungeon Wall Straight](https://tevy.dev/models/dungeon-wall-straight)、[B2 Wall Torch Sconce](https://mint.gg/free-3d-models/wall-torch-sconce)。原GLB、来源与SHA-256保留在source-downloads/。没有另换候选或新增登录。B2原19336三角形，去墙后保留数量见[裁切记录](torch-mesh-trim.txt)；模型裁切保留原UV和法线。火焰贴图来自既有Viking Village，其原有许可不变。

原墙碰撞体、门洞、导航及调查目标未更改：[核心数据前](core-before.txt)/[后](core-after.txt)。新增装饰无碰撞或调查脚本，接入原镜头遮挡隐藏；连续应用两次检查数量不重复。原石柱、祭坛、墓碑、地面、骷髅、符文、阅读台和火盆保留，[既有美术资源审计](preserved-art.json)。

## 新游戏包实际画面

以下图片来自本轮WindowsPlayer的真实章节、角色和轨道相机，不含原生HUD，不是生成式效果图：

- [04阅读区](packaged/images/04-reading-area.png) · [04石墙与火把近景](packaged/images/04-wall-torch-close.png)
- [05壁挂火把](packaged/images/05-wall-torch.png) · [05大厅](packaged/images/05-hall.png)

[旧版04对照](before/04-reading-area.png)、[旧版05局部](before/05-brazier-close.png)复用上一轮相同场景的实际游戏包截图。本轮Editor运行图另存于after/。

## 验证

Windows Unity 2022.3.62f3 / URP14.0.12 / D3D11，RTX5060 Laptop GPU。

- [31项换模专项](after/review.txt)：模型数量、墙体边界/门洞、旧合并墙砖剔除、材质、自然火焰、镜头、原E阅读及四条真实NavMesh路线。
- [33项场景回归](regression/scene/targeted.txt)、[29项玩法回归](regression/gameplay/targeted.txt)通过。
- [28项实际WindowsPlayer检查](packaged/packaged-effects.txt)通过，[退出码](packaged/exit.json)为0。
- [构建](build-player.txt)成功，0错误 / 10警告；本轮共121项通过，[汇总](validation-summary.json)。文档一致性另由docs_workflow check校验。

门洞寻路测试在切换预设后等待0.35秒，让既有NavMesh carving状态提交；未改导航实现或规则。新增和原有互动/镜头行为已运行检查，未把代码驱动输入记作完整实体键鼠通关。全角度人工观感、长期性能仍待验收，Testing。

## 试玩和恢复

[从04开始试玩](../../Builds/CryptWallTorch_20261207/Play_From04.cmd)，使用新包内独立试玩存档，旧包和旧存档保留。Unity场景仍为Assets/Crypt/Generated/Crypt_04_05.unity；完整重建菜单最后应用墙壁/壁火步骤，避免重新生成时丢失本轮外观。

[1172文件修改前备份](../../../Backups/CryptWallTorch_20261207/manifest.json)，文档快照Backups/DocsSync/20261207T002340622722。[构建设置恢复](build-settings-restored.json)、[源文件清单](source-manifest.json)、[包清单](package-manifest.json)、[代码差异](changes.diff)、[变更原件](changed-originals.json)。无Git元数据，无提交、推送或发布。

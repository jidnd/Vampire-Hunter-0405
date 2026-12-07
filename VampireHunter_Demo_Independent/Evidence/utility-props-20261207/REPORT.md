# 04/05 五类物件换模与 URP 适配

2026-12-07，Asia/Taipei。按用户明确选择 A1＋B1＋C1＋D1＋E1 完成替换。[用户原话与范围](../../../Docs/03_Management/Review_Evidence/CRYPT_UTILITY_PROPS_20261207.md)。独立 Demo 状态 Testing；正式系统仍为 0/13 批准，T01–T16 未改变。

## 实际完成

| 方案 | 数量和处理 |
|---|---|
| A1 水洼 | 四处矩形积水面替换为原模型的三组不规则水面；保留 108 个朝上三角形，移除侧壁和底面，透明混合、边缘渐隐、细微波纹及 URP 光照。原石地面可透过水面看见 |
| B1 检查点 | 两处铁提灯配十二边倒角石座，替换方块；局部低强度暖光与共享自然火焰，停止两盏旧检查点光源，避免重复照明 |
| C1 开战符文石 | 一处裂纹符文立石；保留原颜色、法线和粗糙度贴图，通过材质选择绿色苔藓压暗去饱和，蓝色雕刻改为低强度暗红，原贴图文件不改 |
| D1 准备台 | 一处打开书本的木制书台，复用此前阅读区的模型和材质；调整朝向并补少量暖光，保留准备菜单 |
| E1 出口 | 一扇铁箍橡木门装在北端原墙面，配匹配石材的拱框和局部暖光；原出口触发物仍位于门前，通关条件不变 |

选定的免费 CC0 来源：[A1 Puddle Plate](https://3dassets.dev/assets/izakaya-alley-and-ramen-shop-puddle-plate-467c25c5)、[B1 Iron Lantern](https://mint.gg/free-3d-models/iron-lantern)、[C1 Fantasy Rune Stone](https://mint.gg/free-3d-models/fantasy-rune-stone)、[D1 Library Reading Lectern](https://tevy.dev/models/library-reading-lectern)、[E1 Dungeon Oak Door](https://tevy.dev/models/dungeon-oak-door)。原 GLB、来源和 SHA-256 见 [source-manifest.json](source-manifest.json) 与 source-downloads/；D1 复用上一轮已归档、已适配的同款资源。未新增登录、联网安装或运行时下载。

九个旧占位渲染器隐藏，五个原交互目标保留。原位置、范围、触发体、碰撞、CryptInteractable/DemoInteractable 和导航障碍的[前](core-before.txt)/[后](core-after.txt)序列化完全一致。新增美术无碰撞或交互组件，连续应用两次没有复制物件或灯光。原有 550 个美术文件均未改动，[逐文件审计](preserved-art.json)。既有墙壁、壁火、九个自然火焰火盆、祭坛、石棺、墓碑和角色保留。

## 当前 Windows 游戏包画面

以下为本轮 WindowsPlayer 实际章节和游戏轨道相机渲染，不含 HUD，没有图片提亮或生成式修饰。[八张截图相册](gallery.html)。

- [04 首个提灯检查点](packaged/images/04-first-lantern-checkpoint.png)
- [04 不规则透明积水](packaged/images/04-soft-shore-puddles.png)
- [04 回程提灯检查点](packaged/images/04-return-lantern-checkpoint.png)
- [05 准备区整体](packaged/images/05-preparation-and-rune-stone.png)
- [05 暗红符文石](packaged/images/05-crimson-rune-stone.png)
- [05 打开书本的准备台](packaged/images/05-open-book-preparation.png)
- [05 大厅](packaged/images/05-hall.png)
- [05 礼拜堂橡木出口门](packaged/images/05-chapel-oak-door.png)

## 验证范围和结果

Windows Unity 2022.3.62f3 / URP 14.0.12 / D3D11 / NVIDIA RTX 5060 Laptop GPU。

- [38 项专项](after/review.txt)：重应用、旧方块隐藏、原交互/碰撞/导航数据一致、材质纹理、透明水实际渲染贡献、石框朝向、共享火焰、实际 E 输入检查点/准备/开战/出口以及四条真实 NavMesh 路线。
- 出口分别在未清场、无碎片、无证词时仍拒绝完成，满足全部条件后打开原完成面板；没有放宽原有门槛。
- [33 项原场景回归](regression/scene/targeted.txt)和[29 项原玩法回归](regression/gameplay/targeted.txt)通过。
- [9 项实际 WindowsPlayer 换模检查](packaged/packaged-review.txt)、[28 项实际包内效果检查](packaged-effects/packaged-effects.txt)通过；两个独立进程退出码均为 0。
- [构建](build-player.txt)成功，0 错误 / 10 警告；合计 137 项通过，[汇总](validation-summary.json)。水面启用/关闭的同帧实际渲染差异见 [water-render.txt](after/water-render.txt)。

保留初次测试的编译辅助调用错误和水材质队列检查失败记录；最终已改为现有公开菜单接口和显式透明队列。首次画面检查还纠正了石拱楔块面朝向、书台朝向与局部照明，相关中间图在 attempt-before-portal-normal-fix/，不作为最终交付图片。最终检查以本报告链接的当前结果为准。

输入为真实章节 Update 路径的代码帧注入，并非完整实体键鼠通关。所有验证采用隔离存档，不接触玩家正常存档。完整人工观感、长时性能及全游戏联通仍待验收，保持 Testing。

## 试玩和恢复

[从 04 开始试玩](../../Builds/CryptUtilityProps_20261207/Play_From04.cmd)，使用新包内独立存档。旧游戏包保留。Unity 场景仍为 Assets/Crypt/Generated/Crypt_04_05.unity，重建菜单最后应用本轮物件替换。

修改前 [1273 文件备份](../../../Backups/CryptUtilityProps_20261207/manifest.json)，文档快照 Backups/DocsSync/20261207T010957712197。只有原 Builder 重建入口和场景文件在工程快照范围内发生变化；新增换模、取证、材质 Shader 和美术文件另存。[变更原件](changed-originals.json)、[差异](changes.diff)、[包摘要](package-manifest.json)。离线转换器仅增加对不含图片的合法 GLB 的兼容处理。没有 Git 元数据、提交、推送或发布。

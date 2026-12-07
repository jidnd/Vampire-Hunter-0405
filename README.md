# Vampire Hunter — 工程与开发记录

## 04/05 五类物件换模版（2026-12-07）

透明水洼、提灯检查点、暗红符文石、准备书台和橡木出口门已适配URP及灯光；原交互保留，137项检查通过。[最新试玩](VampireHunter_Demo_Independent/Builds/CryptUtilityProps_20261207/Play_From04.cmd) · [实际游戏图片与报告](VampireHunter_Demo_Independent/Evidence/utility-props-20261207/REPORT.md)。人工观感与长期性能待验，Testing。下方为历史交付。


## 04/05 石墙与壁挂火把版（2026-12-07）

19段墙替换为80片A1粗石墙，B2壁挂火把6处，完成URP、暖光与自然火焰适配。121项检查通过。[最新试玩](VampireHunter_Demo_Independent/Builds/CryptWallTorch_20261207/Play_From04.cmd) · [新包实际图片与报告](VampireHunter_Demo_Independent/Evidence/wall-torch-20261207/REPORT.md)。外观人工及长期性能待验，Testing。下方为历史交付。


## 04/05 火焰调整版（2026-12-06）

九处火盆改为32帧细节火焰，降低黄色叠加和石柱过曝，减小火星。24项专项及22项真实包内检查通过。[从04开始试玩](VampireHunter_Demo_Independent/Builds/CryptNaturalFire_20261206/Play_From04.cmd) · [游戏包截图与报告](VampireHunter_Demo_Independent/Evidence/natural-fire-20261206/REPORT.md)。外观与长期性能待验，Testing。下方为历史交付。


## 04/05 火盆和阅读台替换版（2026-12-06）

免登录CC0模型已替换9处旧火盆和1处阅读台，完成URP材质、柔边火焰及灯光适配。103项检查通过。

[从04开始试玩](VampireHunter_Demo_Independent/Builds/CryptBrazierLectern_20261206/Play_From04.cmd) · [实际截图与报告](VampireHunter_Demo_Independent/Evidence/brazier-lectern-20261206/REPORT.md)。完整人工试玩与长期性能待验，Testing。下方为历史交付。


## 04/05 免费素材换模版（2026-12-06）

已接入20根石柱、雕刻祭坛、6座风化墓碑、108块石地面网格，以及现有骷髅、符文石、火把和木柱装饰。131项场景/玩法检查及16项包内检查通过，Windows构建0错误/10警告。[从04开始试玩](VampireHunter_Demo_Independent/Builds/CryptFreeAssets_20261206/Play_From04.cmd) · [实际截图与完整报告](VampireHunter_Demo_Independent/Evidence/free-assets-20261206/REPORT.md)。外观、完整实体键鼠、全视角和长期性能待验，Testing。下方保留历史交付。

## 本地最新 04/05：新版人物动作（2026-12-06）

当前修复版已处理靠墙主角挡镜头、04 入口前景、05 幸存者遮挡及精华隔柱吸收，并保留之前的入口跌落、菜单后摇、F8 和 E 交互修复。最新入口：[场景修复版独立存档试玩](VampireHunter_Demo_Independent/Builds/CryptSceneFix_20261206/Play_From04.cmd)；[修复与截图报告](VampireHunter_Demo_Independent/Evidence/scene-fix-20261206/REPORT.md)。33 项场景专项、29 项玩法回归、55 项集成和 12 项包内效果检查通过，构建 0 错误 / 6 警告。近距离挡镜头的人物会临时隐藏，视角恢复后自动显示；物理与交互保留。完整实体键鼠、全视角路线、平衡和长期性能待验收，Testing。下段接入报告与旧包为历史记录。

已接入 GitHub `03741ed` 的 Hooded Rogue、鼠标转向普攻/R 连招、持续格挡、翻滚、体能与自由锁定镜头。使用 [新版独立存档入口](VampireHunter_Demo_Independent/Builds/CryptNewMotion_20261206/Play_From04.cmd)，或在主工程打开原 `Crypt_04_05.unity`。E 调查，Q／1／2 保留，Enter 战败重试。[操作与验证报告](VampireHunter_Demo_Independent/Evidence/crypt-new-motion-20261206/REPORT.md)。55 项集成及 12 项包内检查通过；原生键鼠、全视角路线和长期性能待验收，Testing。下方保留历史交付说明。

仓库当前为 **Public**，可直接浏览和克隆。向主仓库提交修改仍需 Collaborator 权限；[访问说明与用户确认记录](Docs/03_Management/Evidence/GITHUB_VISIBILITY_20261108.md)。

[按用途浏览项目目录](目录导航.md) · [人物、地图和光雾说明](Docs/06_Demo_Integration/README.md)

**04 / 05 墓穴原型**：[试玩与操作说明](Docs/06_Demo_Integration/CRYPT_04_05.md) · [隔离 Unity 工程](Validation/Crypt/README.md)。原序章入口仍保留。

2026-11-23：主工程视觉更新的三项问题已修复，329 项回归和 12 项包内效果检查通过。新 **Development 验证包**入口为 `VampireHunter_Demo_Independent/Builds/CryptVisualFixes_20261123/Play_From04.cmd`，使用包内独立存档。[修复与验证记录](VampireHunter_Demo_Independent/Evidence/crypt-visual-fixes-20261123/REPORT.txt)。下方 11 月 20 日包保留。

2026-11-20 最新 04/05 试玩。在 `Validation/Crypt/Builds/CryptMasonryPreview_20261120/Play_From04.cmd` 从 04 开始，使用独立存档。打开 `Validation/Crypt/Builds/CryptMasonry_20261120/VampireHunter_Crypt.exe` 继续原进度。新版加入 04 的石灰岩棺盖与墙根潮痕，以及 05 的砂岩祭坛和积烟。[新版实测与画面](VampireHunter_Demo_Independent/Evidence/crypt-masonry-20261120/REPORT.md) · [此前血脉与仪式演出](VampireHunter_Demo_Independent/Evidence/crypt-ritual-echo-20261119/REPORT.md)

现行试玩包还包含 05 准备区重试、分阶段目标和出口结算页。[功能回归记录](VampireHunter_Demo_Independent/Evidence/crypt-playtest-flow-20261120/REPORT.md)

Unity 2022.3.62f3 / URP / macOS 开发，迁移至 Windows 时保持同版本。

## 跨章节共享人物运动

**[Player Motion 模块入口](Modules/PlayerMotion/README.md)**：共享玩家 Prefab、导航/攻击/翻滚/受击/死亡、左手火把、章节相机绑定与 A/B 示例。已在两个独立场景实播验证；新章节复用同一份人物实现，剧情与存档留在章节层。现有序章保持原样。

## 打开正确的工程

在 Unity Hub 中添加 **VampireHunter_Demo_Independent** 子文件夹。
最新场景：`Assets/Demo/Scenes/PrologueSettlement_TerracedInteriors.unity`。
它包含当前猎人、左手火把、起伏村落、室内窗光、篝火和证人抱拳/交互/指路。
`VampireHunter` 是原始保留工程，不是最新 Demo 入口。

[Windows 下载与打开步骤](WINDOWS_SETUP.md) · [当前开发交接](开发记录/2026-10-30_独立Demo当前交接.md) · [集中开发记录](开发记录/开发记录.md)

## 仓库内容

保留工程源码、已导入素材、全部Unity `.meta`、Packages依赖配置、场景/Prefab、历史审阅场景、开发文档与有效测试标记。模型、纹理等二进制通过Git LFS保存；源文件禁用Git换行归一化，以保留跨平台字节一致性。

不上传可再生的Library/Temp/Logs/obj/UserSettings、个人编辑器配置、诊断`.log`、签名或环境凭据。Evidence的`.txt`完成标记及截图保留，避免初始化工具重新执行旧制作步骤。原始历史日志在Mac仍保留。

根目录`Assets/DungeonEnvironment_91Assets_202.unitypackage`（约3GB）不放入Git历史，原包以两个分卷保存于[私有Release附件](https://github.com/JeremiahTaorong/Vampire-Hunter/releases/tag/optional-source-packages-20261031)。使用`Tools/restore_optional_package.py`合并并验证SHA-256；当前Demo不依赖重新导入它。其他已导入素材与项目实际资源随工程上传。

## 验证与边界

克隆并拉取LFS后，在仓库根目录运行 `python Tools/verify_checkout.py` 可校验迁移清单的文件大小与SHA-256。具体上传核验见`Docs/03_Management/Evidence/GITHUB_TRANSFER_20261031.md`。

仓库还原不等于Windows实机验收；Windows的首次导入、渲染、键鼠和完整序章仍需验证。现有功能已测/未测范围以开发交接记录为准。GDD和正式系统审批不因上传改变。


## 完整源码与验证工程

当前可玩 Demo 位于 `VampireHunter_Demo_Independent`；独立僵尸验证位于 [Validation/Zombie](Validation/Zombie/README.md)，早期森林源工程与交接归入 [Archive](Archive/README.md)，设计参考与工作区资料位于 [Reference](Reference/README.md)。Unity 缓存和个人配置由本机恢复。完整同步记录见 [2026-11-08 GitHub 同步](Docs/03_Management/Evidence/GITHUB_SYNC_20261108.md)。

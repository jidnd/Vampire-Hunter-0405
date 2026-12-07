# 04 墓穴入口 / 05 血祭大厅：独立可玩原型

2026-12-07 当前入口：[最新04/05试玩](../../VampireHunter_Demo_Independent/Builds/CryptVisibilityBalance_20261207/Play_From04.cmd) · [实际画面、声音试听与399项验证](../../VampireHunter_Demo_Independent/Evidence/visibility-balance-20261207/REPORT.html)。已修复近物体完全隐藏并小幅提高守卫难度，Testing。按用户要求清理Library及14个旧试玩包；下方历史记录中的旧二进制不再保留，旧音效版存档已备份，测试报告与源码仍在。

2026-12-07 五类物件换模：A1水洼4处、B1提灯检查点2处、C1暗红符文石、D1准备书台、E1橡木出口门，URP与灯光已适配；保留原交互、碰撞与导航。137项检查通过。历史试玩包已清理（`VampireHunter_Demo_Independent/Builds/CryptUtilityProps_20261207/Play_From04.cmd`） · [实际图片与报告](../../VampireHunter_Demo_Independent/Evidence/utility-props-20261207/REPORT.md)。人工观感与长期性能待验，Testing。下方为历史交付。


2026-12-07 A1＋B2：19段墙使用80片粗石墙，B2壁挂火把6处，URP和自然火焰已适配；原碰撞、导航、门洞和E阅读保留。121项检查通过。历史试玩包已清理（`VampireHunter_Demo_Independent/Builds/CryptWallTorch_20261207/Play_From04.cmd`） · [实际图片与报告](../../VampireHunter_Demo_Independent/Evidence/wall-torch-20261207/REPORT.md)。完整人工和长期性能待验，Testing。下方为历史交付。


2026-12-06 火焰调整：九处火盆使用32帧橙红火舌，降低亮度叠加、火星尺寸和石柱反光；模型、E阅读与原碰撞/路径保留。46项检查通过。历史试玩包已清理（`VampireHunter_Demo_Independent/Builds/CryptNaturalFire_20261206/Play_From04.cmd`） · [新包实际画面与报告](../../VampireHunter_Demo_Independent/Evidence/natural-fire-20261206/REPORT.md)。外观人工与长期性能待验，Testing。下方为历史交付。


2026-12-06 火盆和阅读台替换：免登录CC0三脚铁火盆9处、带展开书本的阅读台1处，完成URP材质、柔边火焰和灯光调整。103项检查通过，完整人工与长期性能待验，Testing。历史试玩包已清理（`VampireHunter_Demo_Independent/Builds/CryptBrazierLectern_20261206/Play_From04.cmd`） · [截图与报告](../../VampireHunter_Demo_Independent/Evidence/brazier-lectern-20261206/REPORT.md)。下方为历史交付。


2026-12-06 免费素材定向换模：20根石柱、雕刻祭坛、6座风化墓碑和108个石地面网格更新，新增骷髅、符文石、火把与木柱边缘装饰。原碰撞、导航和交互保留。131项场景/玩法回归与16项包内检查通过，构建0错误/10警告。历史试玩包已清理（`VampireHunter_Demo_Independent/Builds/CryptFreeAssets_20261206/Play_From04.cmd`） · [来源、真实截图与验证](../../VampireHunter_Demo_Independent/Evidence/free-assets-20261206/REPORT.md)。全角度人工试玩和长期性能待验，Testing。下方为历史版本。

2026-12-06 场景修复：靠墙近距主角、入口前景、幸存者遮挡采用局部临时隐藏/自动恢复，保持物理及交互；精华提示与启动均增加实体视线检查。33 项场景专项、29 项玩法回归、55 项集成及 12 项实际包内效果检查通过，Windows Development 构建 0 错误 / 6 警告。历史试玩包已清理（`VampireHunter_Demo_Independent/Builds/CryptSceneFix_20261206/Play_From04.cmd`） · [完整报告与对照截图](../../VampireHunter_Demo_Independent/Evidence/scene-fix-20261206/REPORT.md)。旧包/存档保留，完整实体键鼠、全角度路线、平衡及长期性能仍待验收，Testing。下方为此前版本记录。

2026-12-06 玩法复查修复：入口阻挡及跌落回安全点、Esc/故事暂停保留攻击后摇、F8 与菜单/动作互斥并支持 Esc 退出、E 调查提示对象且长按才吸收精华。29 项专项、55 项新人物集成、12 项实际包内效果检查通过，Windows Development 构建 0 错误 / 6 警告。最新入口：历史试玩包已清理（`VampireHunter_Demo_Independent/Builds/CryptGameplayFix_20261206/Play_From04.cmd`），使用独立试玩存档；[完整证据](../../VampireHunter_Demo_Independent/Evidence/gameplay-fix-20261206/REPORT.md)。完整实体键鼠、各视角路线、平衡与长期性能待验收，Testing。下方为历史交付。

2026-12-06：当前 04/05 已接入 GitHub `03741ed` 的 Hooded Rogue 与新版动作/自由锁定镜头，使用 WASD、逐次左键普攻、R 连招、持续右键格挡、Space 翻滚、F 拔收剑。E 调查，Q／1／2 保留，战败 Enter 重试。55 项实际集成检查及 12 项包内效果检查通过，最终 Windows Development 构建 0 错误 / 6 警告；完整实体键鼠、各视角和长期性能待验收，Testing。[报告](../../VampireHunter_Demo_Independent/Evidence/crypt-new-motion-20261206/REPORT.md)。新入口：`VampireHunter_Demo_Independent/Builds/CryptNewMotion_20261206/Play_From04.cmd`。下方旧输入/角色说明属于历史版本。

2026-11-30：完成坏档/写入失败保护、死亡 Esc、未开战守卫点击、清房后返回 04 读档落点及失焦手动恢复五项修改。45 项专项、370 项完整回归（含九场 AI 战斗）和 12 项包内效果检查通过；Windows Development 构建 0 错误 / 6 条脚本及渲染配置警告。最新入口：`VampireHunter_Demo_Independent/Builds/CryptOperations_20261130/Play_From04.cmd`，使用独立试玩存档。实际键鼠和可见 UI 验收未完成，Testing。[本轮报告](../../VampireHunter_Demo_Independent/Evidence/crypt-operations-20261130/REPORT.md)。下方入口为历史交付记录。

2026-11-23：主工程已修复粒子初始化、预警着色器构建引用和视觉回归。329 项 Play Mode 检查及 12 项独立包效果检查通过；Windows Development 包构建 0 错误 / 14 条来自未修改代码的警告。[本轮修复记录](../../VampireHunter_Demo_Independent/Evidence/crypt-visual-fixes-20261123/REPORT.txt)。新包独立存档入口为 `VampireHunter_Demo_Independent/Builds/CryptVisualFixes_20261123/Play_From04.cmd`；下方 11 月 20 日隔离工程和包保留。

2026-11-20 更新了 [04→05 功能流程](../../VampireHunter_Demo_Independent/Evidence/crypt-playtest-flow-20261120/REPORT.md)。05 战败重试和战中退出后继续都会回到门内准备区，目标栏按开门、过门、装备、开战和战后调查分阶段提示。HUD 空白处继续接收世界输入。拿到碎片并听完证词后，北侧出口显示结算页。最新版包沿用下方路径。

2026-11-20 更新了 [04/05 石材质感](../../VampireHunter_Demo_Independent/Evidence/crypt-masonry-20261120/REPORT.md)。04 使用带潮痕的石灰岩、崩角棺盖和贴实的灰浆缝。05 使用积烟的砂岩祭坛，战斗区的纹理比厅边更轻。新环境素材应用在现有游戏镜头和演出中。独立试玩入口为 `Validation/Crypt/Builds/CryptMasonryPreview_20261120/Play_From04.cmd`。正常进度入口为 `Validation/Crypt/Builds/CryptMasonry_20261120/VampireHunter_Crypt.exe`。

以下为历史版本记录。旧试玩包已从本地构建目录清理，使用上面的最新版入口。

2026-11-20 更新了 [血脉与仪式演出](../../VampireHunter_Demo_Independent/Evidence/crypt-ritual-echo-20261119/REPORT.md)。新版在 04 回程加入村民回声，旧封印调谐后，血光沿路线点亮火把并抬起北门。05 亮相展示向血盾供能，战斗中同时破盾与打断仪式会看到血流倒冲。当时的自由试玩入口为 `Validation/Crypt/Builds/CryptRitualEchoPreview_20261119/Play_From04.cmd`，正常进度入口为 `Validation/Crypt/Builds/CryptRitualEcho_20261119/VampireHunter_Crypt.exe`。

2026-11-16 真实点击修复：血印台碰撞改为匹配低矮可见台体；石台/环边映射至原机关交互，悬停显示英文点击提示，已完成机关与载入提示会说明当前下一步。该版标准包为 `Validation/Crypt/Builds/CryptInteraction_20261116/VampireHunter_Crypt.exe`，独立存档入口为 `Validation/Crypt/Builds/CryptInteractionPreview_20261116/Play_From04.cmd`。105 项专项与 303 项回归通过；原生确认血印点击触发感染，未完成原生完整回程验证。详见 [点击缺陷修复报告](../../VampireHunter_Demo_Independent/Evidence/crypt-interaction-20261116/REPORT.md)。

2026-11-16 第 4–6 项打磨：增加沿血脉返回旧封印的脉冲引导和终点镜头、分阶段 05 提示、感染扶臂/弯腰/血纹与恢复表演、幸存者近景/暖光/前景切除，以及石棺、祭坛、旧封印、药瓶和村民遗物细节。仍为 9/13/10 秒，第 7 秒感染结算和玩法数值不变。新包 `Validation/Crypt/Builds/CryptPolish456_20261116/VampireHunter_Crypt.exe`，连看入口 `Validation/Crypt/Builds/CryptPolish456Preview_20261116/Preview_Cinematics.cmd`；[本轮报告与画面](../../VampireHunter_Demo_Independent/Evidence/crypt-polish456-20261116/REPORT.md)。下方保留历史记录，优先使用本段入口。

2026-11-16 三项修复更新：开战统一检查门内安全准备区；原章节心跳/环境/事件音随演出暂停和恢复；04/05 已看记录在章节内缓存，切换正常/开发存档时更新。新包 `Validation/Crypt/Builds/CryptFlowFixes_20261116/VampireHunter_Crypt.exe`，新预览 `Validation/Crypt/Builds/CryptFlowFixesPreview_20261116/Preview_Cinematics.cmd`。源代码、实测、包与边界见 [三项修复报告](../../VampireHunter_Demo_Independent/Evidence/crypt-flow-fixes-20261116/REPORT.md)。下方包路径为历史制作记录，优先使用本段最新入口。

2026-11-16 动画更新：按用户明确授权，仅实现 **04 开场 9 秒＋感染 13 秒＋05 守卫亮相 10 秒**。新试玩包 `Validation/Crypt/Builds/CryptCinematics_20261116/VampireHunter_Crypt.exe`；直接看三段使用 `Validation/Crypt/Builds/CryptCinematicPreview_20261116/Preview_Cinematics.cmd`，独立 PreviewSave，不覆盖正常进度，结束按 R 重播。全部支持短按 Esc 暂停/继续、长按一秒跳过。33 项专项检查、302 项既有回归通过，构建零错误/零警告；仍为 Testing，等待视觉反馈。详见 [动画报告](../../VampireHunter_Demo_Independent/Evidence/crypt-cinematics-20261116/REPORT.md)。

04 入场不感染；主动调查血印才进入感染，第 7 秒沿原逻辑结算一次，7–10 秒血脉浮现、10–13 秒 HUD 渐显。05 守卫转身面向玩家，镜头带过遗物和幸存者后退回准备位，不自动开战。本次只改 Crypt 章节内容及验证/文档，没有修改其它关卡或共享脚本。下方保留此前修复与制作历史。

2026-11-16：仅修复 04/05 工程问题，未新增开场内容。新版包为 `Validation/Crypt/Builds/CryptPrototype_20261116/VampireHunter_Crypt.exe`；302 项检查通过，构建 0 错误/0 警告。开发预设与正常进度分离，标准包隐藏预设，已有感染支持暂停/跳过。详见[修复与验证报告](../../VampireHunter_Demo_Independent/Evidence/six-fixes-20261116/REPORT.md)。下文保留之前的制作记录；未实现的其它房间仍不在本轮范围。

2026-11-15 更新；Unity 2022.3.62f3 / URP 14.0.12 / AI Navigation 1.1.6。体验版 v2：以感染后的世界感知与短回环为主线，加入视觉/战斗反馈与单一仪式脉冲。状态：Testing，正式系统审批不变。

## 入口

- 主工程场景：`VampireHunter_Demo_Independent/Assets/Crypt/Generated/Crypt_04_05.unity`。
- 隔离验证工程：仓库根目录 `Validation/Crypt`。原目录来自 ZIP，许多无关资源还是 LFS 指针；此工程只复制经过恢复的所需原资源与相同代码，避免无关导入失败。
- 编辑器菜单：`Vampire Demo → Crypt → Build 04 and 05` 重新生成原型；生成目录会被重建，应先备份手工修改。
- 标准包 Esc 打开准备菜单，不显示预设。编辑器或显式启用 `--crypt-dev-tools` 的 Development 包提供五个预设，只重置独立 Development 存档，可恢复正常进度。

## 操作与流程

鼠标左键移动/选择敌人并自动普攻/接近互动；WASD 接管；Space 翻滚；Q 按鼠标地面落点释放 Blood Burst；1 药剂；2 血液再生；在守卫精华附近长按 E 吸收；Esc 准备或关闭故事；战败 R 重试。

04：出生点 → 绕过坍塌墓道，可调查猎人布料和空锁链 → 点击古血印 → 感染演出与逐步显露 BP/C → 血脉浮现 → 沿血脉返回入口附近旧封印并调查 → 北侧墓道开启 → 05。回访封印是被感染后才能识别的感知互动，不是新血术，不额外扣 BP/增加 C。

05：准备台装备 Blood Burst → 右侧血印柱或准备菜单主动开战 → 血盾守卫与仪式脉冲 → Q 破盾、诱招后输出，离开橙红标记或 Dodge 避开脉冲 → 幸存者与祭坛碎片 → 通往 06 的原型结束提示。血爆覆盖红色供能晶体可中断正在预警的脉冲，且仍按一次血爆结算；这项操作可选。02/03/06 的实体联通仍是后续整合项。

开发验证可在编辑器/检查包按 Esc 选择 `04 / Human` 或 `05 / Ready`。标准包保留正常进度，不自动重置。感染期间短按 Esc 暂停/继续，长按约一秒跳过；玩法结果一致。

## 视觉与复用

复用当前银甲黑袍猎人、原骨骼与动作、左手火把、原村民模型。新增不对称石棺、移位棺盖、坍塌绕行、积水、圆形封印台和战斗断柱，延续近黑石室、冷色雾层与暖壁火。感染后显露地面/石壁血脉与回访封印，感染过程包含痛楚动作、火把压暗、心跳和资源 HUD 渐显。守卫基于原骨架增加黑化护甲、冠刺、肩刺、重刃与血核，仍属原型美术。血爆有扩张冲击、碎片、瞬时光和轻微镜头反馈，破盾有独立碎裂反馈。新增声音由本项目程序合成，不需下载或付费。固定斜俯视与前景切除保留。

读取共享玩家时发现其内嵌相机；本关实例移除该子相机并只绑定 Crypt 相机，原共享 Prefab 保留。`IDemoChapterHooks` / `IDemoEnemyHooks` 是可选接口，旧序章无实现时走原有流程；新增关卡不使用“任意敌人死亡即全章胜利”的回退。

## 本轮参数 v1（测试配置）

HP=100；隐藏前置 C=10；感染固定 +15；Cmax=100；Fallen 阈值=80，和上限分开。Burst：20 BP / +5 C / 0.5 秒前摇 / 3 秒释放后冷却 / 3.2 米命中半径；精英 HP=120，破盾窗口 7 秒；有效普攻 +4 BP；精英重击 18 HP，约 0.9 秒预警。

前摇中断不结算。战斗 C 为 pending，胜利提交，失败/退出丢弃；永久 Fallen 保留。BP 保障只补到一次 Burst 费用。精英盾阻止本体伤害但接受有效普攻获取 BP，保证打空后可恢复资源。治疗互斥且不可用 Dodge 主动取消；受有效攻击中断不扣费。

仪式脉冲 v2：开战 5 秒后开始首次预警；橙红圈预警 1.7 秒，半径 2.4 米，命中一次扣 12 HP，不增加 C；每次结算后 7.5 秒再预警。标记在战区内取玩家当时的位置，走位与 Dodge 都能避免伤害。预警期间血爆覆盖供能源可取消本次脉冲，无二次扣费；清房、失败与重试都会清理临时状态，清房熄灭供能源。准备菜单与故事页面暂停游戏时钟，关闭后恢复。

精华在本轮单精英死亡即清房时产生并保留，只能吸收一次。位置随守卫实际死亡点保存，点击只靠近，长按 E 开启吸收。更复杂多敌房的战中精华过期流程没有在此原型实现。Fallen 有资源/状态与药剂禁用逻辑，专属血爪外观、两技能槽完整转换和圣系成长转换仍待完整系统接入。当前只有 Blood Burst 装配，没有宣称完整圣系技能或 Blood Mist Dash 已实现。

## v2 四项纠错（2026-11-08）

- 准备菜单只有在开战成功后关闭并恢复时间。未装配 Burst 等失败条件保持菜单可见、战区未锁和一致的暂停状态；装备后可在同一菜单重试。
- 守卫重击改为半径 2.4 米、夹角 120 度的正面扇区。预警起始时固定位置与方向，图形与命中共用范围参数；背后、扇区外和超距不受该次伤害，原 18 HP 与 0.9 秒预警保留。
- Dodge 期间不能开启血爆、药剂、再生或精华引导；这些动作期间也不能开启 Dodge 或其他动作。有效受击产生 0.18 秒硬直，打断尚未释放的动作且不扣费用。
- 普攻先播放 Attack，再在本次周期的 40% 处结算一次伤害和有效命中 BP。默认周期 0.7 秒、命中时点 0.28 秒；释放时重新检查目标存活、选择、距离和视线。受击、走位、有效技能或 Dodge 请求可取消普攻，未释放伤害作废，已释放伤害不重复结算；取消不重置普攻间隔。

连续自动普攻时，技能、Dodge 和准备菜单请求可接管普攻；打开准备菜单取消当前普攻并暂停敌人和仪式。该时序通过可选 `IDemoTimedCombatHooks` 仅在 Crypt 启用；旧无接口章节仍走原有普攻流程。原共享玩家 Prefab 与旧序章场景未改。

## v2 后续打磨（2026-11-08）

- 仪式打断成功后，HUD 保留 6 秒独立提示；原血爆费用提示同时显示打断结果。供能源压暗并熄灭本体光源，播放单独的下降音；下一次预警恢复亮度，重试清理反馈，不修改共享血脉材质。
- 共享移动器通过可选事件发送寻路失败，Crypt HUD 用独立提示显示 4 秒。故事/技能提示不会被覆盖；锁门后的目标不可达会清理路径并说明原因。
- 精华锚点与可见球体跟随守卫实际死亡位置，保存在独立 JSON 中；点击只自动靠近，不会自动吸收。已消费精华不因重载出现。
- 脉冲取消大厅中部的中心夹取，标记玩家实际可行走位置，覆盖两侧、南侧与北部出口通道。预警仍为 1.7 秒/2.4 米/12 HP，离开预警或 Dodge 的解法、间隔和污染费用不变；本关不提供永久免疫脉冲的场边站位。
- 血脉改为沿地砖缝和墓墙延伸，主路线细亮、支线更暗，贴近地面并保留几何遮挡；血爆使用透明暗红中心、细而短促的亮边与不规则碎片，破盾以碎片和动作停顿突出；橙红危险预警保留完整边界。守卫增加随身冷色侧光，无新增阴影贴图。
- 仅把装饰地砖/墙面石块按材质和 6 米空间分组生成静态网格，保留独立导航基础、碰撞、机关与镜头切除拱肋。该轮启用 MeshRenderer 从 1,841 减到 410。后续发现测试角色曾遗留相机绑定，撤回该轮帧时间改善结论；正确跟随真实角色的重新采样见最新视觉证据。WindowsEditor 短测不能当作独立包长期 FPS。

## 三项视觉重点专项（2026-11-08）

血脉由朝向相机的细线改为贴石面的窄网格，具有暗色裂缝底层、不等宽和渐细分支；沿原地砖缝的小范围圆角和破碎石边生长，并用距离 UV 形成微弱心跳脉动。Human 阶段整体隐藏，回访路线、导航与互动条件不变。

血爆前摇使用五段暗红断弧；释放移除完整圆形周界，保留暗红半透明中心与不等距、渐细的碎片。危险预警仍是完整橙红圆/扇形边界，表达真实命中区；破盾增加暖色盾片碎裂，和血爆红色碎屑区分。释放费用/伤害/前摇与既有规则一致。

守卫只在本关使用稍亮的冷灰黑甲、冠刺/肩刺和重刃磨损边缘，以及无阴影冷侧光。实际骨骼采样确认原 Attack 在归一化约 0.20 抬刀、约 0.30 落刀；把原动作重新映射为前段抬刀/蓄力、后段快速挥下，并在原 0.9 秒伤害时点接上落刀姿态。后续保持落刀后的恢复，不播放额外攻击；破盾切 Hit 再回 Idle，立即清理已取消的重击预警。保留原 18 伤害、120 度/2.4 米扇区、1.4 秒恢复与血爆造成的 1.2 秒停顿。

验证工具现在恢复临时玩家测试之后的真实相机绑定，并重拍相同机位的 11 组前后画面（标准视角与标明的近景）。先前受错误绑定影响的两张构图和性能比较已在旧报告内更正，原始文件保留。

## 四项输入与标记纠错（2026-11-08）

本关每帧统一采样输入：有效技能/治疗请求先处理，再处理闪避、WASD 和世界点击，最后由共享移动器决定是否继续自动攻击。连续普攻时，点击地面可取消尚未释放的普攻并寻路撤退，点击另一个敌人可切换目标；已结算伤害保留，原攻击间隔不重置。WASD 与 Q 同帧时先尝试 Q，成功则停止移动并进入原有施法；失败时仍可正常走位。治疗、受击硬直与闪避的既有互斥保留。

Q 瞄准和世界点击共用 HUD 区域阻挡，并识别 EventSystem UI。鼠标停在顶部、底部资源栏或右侧目标面板时，Q 不会向界面后方释放、不扣 BP、不开始冷却。指针回到有效世界地面即可正常施法。

血爆前摇断弧由当前施法持有，正常释放、受有效攻击、死亡、重试、开发预设重置或章节销毁时同步清理；已成功释放的血爆效果和伤害不因清理前摇标记而撤销。没有增加输入排队，也没有更改施法/攻击时间、费用、污染、战斗数值或本轮画风。

共享移动器新增可选 `IDemoInputHooks`，只有 Crypt 选择统一输入帧；无接口章节继续直接读取 Unity Input。新增组合检查将输入帧注入同一 Update 路径，并实际经过屏幕射线、目标选择、NavMesh 位移和释放时结算；这不是 OS 键鼠连续试玩。

## 三项体验补充（2026-11-08）

- 技能栏：感染后显示 Q 血爆、1 药剂、2 再生的独立状态卡；可用、施法/引导、恢复、冷却倒计时/条、BP 不足、未装备、满血、药剂耗尽、Fallen 禁用及暂停/死亡都有文字状态。查询状态和实际释放使用同一判断，前摇不提前扣费/启动冷却；Fallen 卡片和释放提示按实际 0 额外 C 显示。Human 仅保留 HP、普通操作与药剂，不提前显示血系信息。
- 目标反馈：当前存活目标脚下显示细金色括角，状态区显示 SELECTED / APPROACHING / ATTACKING。标记跟随敌人，不带碰撞，不是范围预警；切换目标、点击地面、目标失效、菜单、死亡和重试均正确更新或隐藏。
- 平衡复核：站桩、按预警闪避、开局血爆打空后恢复三种策略各跑三场真实 AI 战斗。没有强制扣敌人血量、补 BP、恢复 HP、延长无敌或使用药剂。各轮原始数据与平均承伤见新报告；打空后可重新获得 BP 并通关，额外花费一次血爆的 BP/C。结果支持本轮维持原有数值。

这些是可重复策略脚本，并非真人难度研究。Windows 实际窗口已检查技能卡与字号；完整键鼠、动作手感、首次玩家理解和长期性能仍待人工验收。隐藏窗口开发导出曾得到黑帧，保留在 failed-hidden-captures 并明确排除，不能作为 HUD 实渲染证据；日常试玩不启用开发导出入口。

## 画面打磨进入 Windows 包（2026-11-15）

将 11 月 9 日预览中的错缝地砖、细裂缝与冷暖石色、更多碎石变化、守卫材质和冷暖补光、缩小的胸前血核、压暗贴地雾与移除火把灰烟、加宽的石缝血脉以及更清晰的血爆碎片纳入重新生成的场景。导航基础、碰撞、剧情、费用、伤害、攻击时序和感染流程不变。

后处理配置修复为将 Bloom、Vignette 与 Tonemapping 组件一起持久保存；重载后保留 Bloom 0.25 / 阈值 1.2、Vignette 0.16、ACES。此前只有配置名被保存而组件引用为空，旧预览不能证明这些效果已经进入旧包。新验证同时检查持久化状态、磁盘引用与重载参数。

本轮完整回归、九场战斗、构建结果、实际窗口检查及文件一致性记录见 `VampireHunter_Demo_Independent/Evidence/crypt-artbuild-20261115/REPORT.md`。旧完整 Windows 包和本轮修改前源码保留在 `Backups/Crypt_BeforeArtDelivery_20261115/`；11 月 9 日的 11 张预览与旧运行证据保持原样。

## 持久化与边界

独立存档位于 `Application.persistentDataPath/CryptPrototype/crypt-v1.json`，使用临时文件、安全替换与 `.bak`。感染、碎片、幸存者证词、清房、已耗药剂/精华等保留；读到未结束战斗按失败恢复。开发验证使用项目 Evidence 下单独的 test-saves，不接触正式存档。

为兼容已有存档，文件名仍为 `crypt-v1.json`，数据版本现为 3。版本 1/2 的已清房存档保留通关与通路；旧存档没有死亡锚点时沿用原精华位置，不产生新奖励。v2 增加的两处线索与回访封印状态继续保存。感染后重试出生点在 04 墓室、北侧门之前，尚未回访时不能用重试跳过回环。

仍需后续验证：完整实际键鼠路线、手感与观感审阅、当前机器性能和长时运行；02/03/06 双向区域门；全游戏谨慎路线污染预算；最终角色/敌人美术与完整形态系统。

## 来源与证据

- GDD §§2–6、9–10：R27/R29/R30/R47/R60/R66/R67/R70/R73/R75/R77/R82/R84。
- F02/F09/F11/F15/F16/F21/F24–F29/F34/F38；SCM N-04/N-05、C-02/C-03/C-04/C-07/C-10/C-11。
- [本轮授权](../03_Management/Review_Evidence/CRYPT_SCOPE_20261108.md)。
- [体验版 v2 授权](../03_Management/Review_Evidence/CRYPT_EXPERIENCE_V2_20261108.md)。
- [四项纠错授权](../03_Management/Review_Evidence/CRYPT_FOUR_FIXES_20261108.md)。
- [后续打磨授权](../03_Management/Review_Evidence/CRYPT_POLISH_20261108.md)。
- [三项视觉重点授权](../03_Management/Review_Evidence/CRYPT_VISUAL_FOCUS_20261108.md)。
- [四项输入纠错授权](../03_Management/Review_Evidence/CRYPT_INPUT_FIXES_20261108.md)。
- [三项体验补充授权](../03_Management/Review_Evidence/CRYPT_EXPERIENCE_HUD_20261108.md)。
- [画面打磨更新 Windows 包授权](../03_Management/Review_Evidence/CRYPT_ART_DELIVERY_20261115.md)。
- 初版证据在 `VampireHunter_Demo_Independent/Evidence/crypt-20261108`，v2 运行、测试与对照截图在 `VampireHunter_Demo_Independent/Evidence/crypt-v2-20261108`；T01–T16 不因局部检查自动标通过。
- 四项纠错的最新运行、命中范围截图、集成战斗、共享代码差异与构建记录在 `VampireHunter_Demo_Independent/Evidence/crypt-fixes-20261108/REPORT.md`。
- 后续打磨的最新运行、边缘脉冲/掉落存档回归、实渲染截图与前后性能采样在 `VampireHunter_Demo_Independent/Evidence/crypt-polish-20261108/REPORT.md`。
- 三项视觉专项、正确相机同机位对照、实际骨骼姿态采样及最新验证在 `VampireHunter_Demo_Independent/Evidence/crypt-visual-20261108/REPORT.md`。
- 最新输入组合、标记生命周期、共享代码差异与 Windows 构建在 `VampireHunter_Demo_Independent/Evidence/crypt-input-20261108/REPORT.md`。
- 最新技能状态、目标反馈、九场战斗原始数据、Windows 窗口审阅范围与失败取证说明在 `VampireHunter_Demo_Independent/Evidence/crypt-feedback-20261108/REPORT.md`。
- 画面打磨正式纳入本地试玩包的最新回归、后处理持久化与构建证据在 `VampireHunter_Demo_Independent/Evidence/crypt-artbuild-20261115/REPORT.md`。

# 文档变更日志

2026-12-07 — DEMO-CRYPT-TASK-SCOPE-REVIEW：按用户04/05截图逐条核对，核心功能已实现，状态为功能完成/待整合验收。读取当前代码/场景和既有运行证据，1625文件版本清单匹配、0变化；引用最新399项与历史55项，不声称本轮重跑。章节出入口和跨章状态仍未接；静态发现旧CryptVerification与CryptBalanceVerification的120HP假设未同步当前150HP，列为验证工具收尾。未改玩法/场景/素材/存档，Library未重建，无提交/推送，Testing及正式0/13保持。[核对记录](Review_Evidence/CRYPT_TASK_SCOPE_REVIEW_20261207.md)。

2026-12-07 — DEMO-CRYPT-LOCAL-CLEANUP：按用户“删了”清理Library与14个旧试玩包，约20.589GiB；保留最新CryptVisibilityBalance_20261207。旧音效版4个存档文件先备份并逐个校验；Assets/Packages/ProjectSettings/最新包5592文件前后SHA-256一致。目标绝对路径及重解析点检查通过，旧构建二进制删除、测试证据及源码保留；无新的Unity测试、无提交/推送，Testing和正式0/13不变。[清理与恢复记录](Review_Evidence/CRYPT_LOCAL_CLEANUP_20261207.md)。

2026-12-07 — DEMO-CRYPT-VISIBILITY-BALANCE：按用户反馈修复近物体零透明度与直接隐藏，真实遮挡最低45%不透明，实体镜头避障/过场隐藏恢复；守卫HP120→150、追击1.25/1.65→1.4/1.8m/s、恢复1.4→1.25s，0.9s前摇/18伤害/7s破盾保持。解释并核对喘息/低吼及Swish10，未换音效。399次Editor/Windows检查通过、0运行错误，构建0错误/6现有警告；首次无闪避脚本失败保留，补充正常闪避后实际AI获胜HP34。原场景/627Art/音频/共享模块/配置摘要不变，保留构建校验行为。Testing，正式0/13、T01–T16不变；主观难度、完整原生输入、长期性能及跨章整合未验收，无提交/推送。[报告与声音试听](../../VampireHunter_Demo_Independent/Evidence/visibility-balance-20261207/REPORT.html) · [授权](Review_Evidence/CRYPT_VISIBILITY_BALANCE_20261207.md)。

2026-12-07 · DEMO-CRYPT-PREMERGE-REVIEW：按用户要求仅查非画风玩法/功能与章节结合风险，确认四类整合问题：出入口仅提示试玩边界、无跨章状态移交（隔离HP67切旧序章后100）、CryptBuildProfile.Validate把临时2场景列表覆盖为Crypt单场景、当前远端共享脚本无本地所需TargetEligible/FeedbackAudio/ResolvePosition等接口。远端新版序章meta存在而本地缺文件，且本地无.git，应基于远端最新工作副本逐项整合。17条最终运行观察、0运行错误；正常开局/感染/开门/开战/释放/结算、Crypt重入读档与卸载音频/暂停指定探针正常。等待完整拔刀后Q恢复，早期夹具缺前置/等待日志保留，不误报故障。814依赖未见未恢复LFS，0缺脚本/未解析场景GUID/重复GUID；1618文件摘要不变，临时检查器及meta移除。仅审查、未修复、保存场景、重建、提交或推送，Testing、正式0/13与T01–T16不变。[报告与问题清单](../../VampireHunter_Demo_Independent/Evidence/premerge-review-20261207/REPORT.html) · [审查范围](Review_Evidence/CRYPT_PREMERGE_REVIEW_20261207.md)。

2026-12-07 · DEMO-CRYPT-AUDIO-PASS：按用户“优先使用仓库的音效，如果没有的就用网上的”，直接引用四条仓库脚步和Land.wav；Jump.wav保留未误用于翻滚。缺项补22条来自公开CC0包的环境、火焰、挥剑、碰撞、机关、液体与守卫音效，源页、作者、下载摘要及选段映射保留。动作按真实位移/攻击窗口/实际释放同步；近处火焰限并发并空间衰减，菜单/焦点/过场暂停恢复覆盖音源；共享战斗反馈用可选音频回调，原伤害/消耗/交互/存档规则不变。64项Editor、64项实际WindowsPlayer音效专项、75+54项Player既有功能回归通过，0运行错误；Windows构建0错误/10条既有警告。两段实际监听器混音录音非离线拼接，峰值约0.099/0.215；场景、627个Art与仓库原音频/meta摘要未变，5个原生产源码修改。导入旧接口、首轮录音与过场音源共用回调、重复过场已看标记等早期尝试保留并已修正重测。Testing、正式0/13与T01–T16保持；人工听感、完整OS键鼠、其它章节和长期性能未验收。无Git元数据、无提交或推送。[报告与试听](../../VampireHunter_Demo_Independent/Evidence/audio-pass-20261207/REPORT.html) · [授权](Review_Evidence/CRYPT_AUDIO_PASS_20261207.md)。

2026-12-07 · DEMO-CRYPT-FUNCTIONAL-FIXES：按用户“都修改一下”修复前次五项功能缺陷。守卫重击忽略交互Trigger而保留实体掩体；输入向量限幅使步行/冲刺斜向速度分别保持2.3/4.5m/s；未开战守卫从锁定/辅助/威胁/命中统一排除，无效近战/Q给准备提示且不扣BP/C，探索施法与正式破盾保留；Space/F/R不依赖鼠标捕获；存档校验补齐阶段及剧情/资源关系并保留旧版迁移、备份恢复和双坏档写保护。75项Editor、75项实际WindowsPlayer专项、54项Player旧修复回归通过，0运行错误；最终构建0错误/6条既有警告。场景及627个Art文件摘要未变，7个生产源码修改。首次受限许可证通信、探索Q测试点位及只读属性测试编译尝试均保留证据，最终重跑通过。Testing、正式0/13与T01–T16不变；完整OS键鼠路线、其它章节和长期性能未验收。无Git元数据、无提交或推送。[报告与原始结果](../../VampireHunter_Demo_Independent/Evidence/functional-fixes-20261207/REPORT.html) · [授权](Review_Evidence/CRYPT_FUNCTIONAL_FIXES_20261207.md)。

2026-12-07 · DEMO-CRYPT-FUNCTIONAL-REVIEW：按用户要求仅检查玩法/功能，记录4项游玩缺陷与1项故障存档校验缺口：NPC交互Trigger挡守卫重击（0/18伤害对照及正常出生点追击复现）、斜向步行/冲刺均快41%、未开战守卫可锁定且Q扣20BP并增加5永久C却不破盾、自由鼠标模式下Space/F/R静默无效，以及矛盾剧情坏档仍被接受。主审查19条、补查4条运行观察，0运行时错误；菜单冷却暂停、死亡重试、战斗读档回滚与坏主档备份恢复指定用例正常。1508个源码/配置文件摘要不变，临时检查器及meta已移除；未保存场景、修复、重建或推送。Testing、正式0/13与T01–T16不变。[报告与原始证据](../../VampireHunter_Demo_Independent/Evidence/functional-review-20261207/REPORT.html)。

2026-12-07 · DEMO-CRYPT-HUD-STONE-POLISH：按用户两项选择，合并重复HUD与键位说明、统一Rune Stone并动态显示准备/护盾/破盾/清房/出口阶段；入口塌石改三块断石、4座石棺分层与裂盖、60处碎石采用12个不规则共享变体。原碰撞、导航、交互位置/范围/action签名一致，627个既有美术文件摘要不变。34项Editor、34项实际Player专项及54项实际Player回归通过，0运行时错误，构建0错误/10条既有警告，7张含HUD真实呈现帧。首轮材质/状态夹具/隐藏黑帧诊断保留。Testing、正式0/13、T01–T16不变；完整人工路线和长期性能未验收。[报告与图片](../../VampireHunter_Demo_Independent/Evidence/hud-stone-polish-20261207/REPORT.html) · [授权](Review_Evidence/CRYPT_HUD_STONE_POLISH_20261207.md)。

2026-12-07 · DEMO-CRYPT-FOUR-PLAYTEST-REPAIRS：按用户逐项选择并要求先修改，修复道具实体碰撞、近柱/墙镜头、E屏幕目标选择与出口锚点。5个实体体积、4个导航雕刻障碍；侧柱镜距4.5m、墙边约3.92m且主角可见，淡出兼容原演出。Editor和实际WindowsPlayer各54项通过，0运行时错误；构建0错误/6条既有警告。627个美术文件摘要不变，清房/碎片/幸存者等条件保留；共享镜头为可选回调，其它章节未全量回归。首轮失败与修正记录保留；完整原生键鼠、长期性能未验收，Testing、正式0/13、T01–T16不变。[报告与前后实景](../../VampireHunter_Demo_Independent/Evidence/four-repairs-20261207/REPORT.html) · [授权](Review_Evidence/CRYPT_FOUR_REPAIRS_20261207.md)。

2026-12-07 · DEMO-CRYPT-PLAYTEST-REVIEW：按用户试玩并提出方案的要求，检查当前换模包原生入口/菜单/05开战/死亡及检查点恢复；Unity真实控制器、物理、相机和未改AI生成11条观察，运行时错误0，含一次6.17秒清房样本。记录9项发现与提案：道具穿透、近柱/墙镜头压缩、E选中竞争、出口提前触发、护盾可读性、HUD旧提示、灯光、剩余方块及待多样本验证的战斗节奏。1362个范围内源码/配置文件不变，临时检查器及meta已移除；未修复/保存场景/重建。完整原生键鼠通关与长期性能未验收，Testing、正式0/13、T01–T16不变。[报告与实景](../../VampireHunter_Demo_Independent/Evidence/playtest-review-20261207/REPORT.html)。

2026-12-07 · DEMO-CRYPT-UTILITY-PROPS：按用户A1＋B1＋C1＋D1＋E1选择替换四处积水、两个检查点、开战柱、准备台和出口。URP、透明水、局部暖光、C1暗苔藓与暗红符文适配；原交互、碰撞、导航序列化一致，既有美术源文件未改。137项检查通过，构建0错误/10警告，8张当前WindowsPlayer图片。独立Demo Testing、正式0/13与T01–T16不变。[报告](../../VampireHunter_Demo_Independent/Evidence/utility-props-20261207/REPORT.md) · [授权](Review_Evidence/CRYPT_UTILITY_PROPS_20261207.md)。


2026-12-07 · DEMO-CRYPT-WALL-TORCH：按用户A1＋B2选择，19段墙使用80片粗石墙，剔除8328个旧合并墙砖三角形，保留非墙部分；B2壁挂火把6处，去掉自带浅色墙块并保留铁托结构，URP/暖光/既有自然火焰适配。31项专项、33项场景、29项玩法及28项实际包内检查通过；构建0错误/10警告，保存新包截图。原碰撞、导航、互动和规则保留，独立Demo Testing、正式0/13与T01–T16不变。[报告](../../VampireHunter_Demo_Independent/Evidence/wall-torch-20261207/REPORT.md)；[授权](Review_Evidence/CRYPT_WALL_TORCH_20261207.md)。


2026-12-06 · DEMO-CRYPT-NATURAL-FIRE：按用户对黄色光团的反馈，九处火盆复用Viking现有32帧火焰图集、URP帧间插值，降低叠加、上升速度、火星大小和局部过曝。24项专项与22项WindowsPlayer检查通过；构建0错误/10警告，保存新包实际相机截图。模型、互动、碰撞、导航和规则保留。独立Demo Testing，正式0/13与T01–T16不变。[报告](../../VampireHunter_Demo_Independent/Evidence/natural-fire-20261206/REPORT.md)；[授权](Review_Evidence/CRYPT_NATURAL_FIRE_20261206.md)。


2026-12-06 · DEMO-CRYPT-BRAZIER-LECTERN：按用户免登录免费替代选择，替换9处旧火盆和1处阅读台，完成URP贴图、柔边火焰、灯光适配。21项换模、33项场景、29项玩法及20项WindowsPlayer检查通过；构建0错误/10警告。原Voss调查、碰撞、导航及既有换模保留。独立Demo Testing，正式0/13与T01–T16不变。[报告](../../VampireHunter_Demo_Independent/Evidence/brazier-lectern-20261206/REPORT.md)；[授权](Review_Evidence/CRYPT_BRAZIER_LECTERN_20261206.md)。


2026-12-06 · DEMO-CRYPT-FREE-ASSETS：按用户明确授权的方案B与同类免费CC0替代选择，在现有04/05场景接入20根石柱、雕刻祭坛、6座墓碑、108块扫描石地面网格和现有骷髅/符文/火把/木柱。原碰撞、导航、互动和玩法数据保留，新增装饰无碰撞及交互，兼容已有cutaway。131项场景/玩法回归和16项WindowsPlayer检查通过，构建0错误/10警告；新独立存档包CryptFreeAssets_20261206，旧包保留，正式0/13与T01–T16不变，独立Demo Testing。[报告](../../VampireHunter_Demo_Independent/Evidence/free-assets-20261206/REPORT.md)；[授权](Review_Evidence/CRYPT_FREE_ASSETS_20261206.md)。

2026-12-06 · DEMO-CRYPT-SCENE-FIX：用户明确要求“把这四项进行修改”。新增章节局部相机可见性：近距隐藏主角、遮挡时隐藏入口/NPC并自动还原，保留边界、对象和交互，演出独立接管原 cutaway；精华提示与吸收入口共用实体视线判断，隔柱不能启动或消耗，绕行后按原引导结算。33 项场景专项、29 项前轮玩法回归、55 项新人物集成、12 项实际包内效果检查通过，构建 0 错误 / 6 警告。场景和 260 个生成资源未变，旧包及存档保留，新包 Builds/CryptSceneFix_20261206。完整实体键鼠、全角度、长期性能和平衡待验；独立 Demo Testing，正式 0/13、T01–T16 不变，无发布/推送。[报告](../../VampireHunter_Demo_Independent/Evidence/scene-fix-20261206/REPORT.md)；[授权与恢复](Review_Evidence/CRYPT_SCENE_FIX_20261206.md)。

2026-12-06 · DEMO-CRYPT-SCENE-REVIEW：按用户“再检查一下有什么错误以及场景的问题”复查当前 04/05 修复版。实际 WindowsPlayer 观察入口、准备页、05 演出及恢复；Unity 走通 7 段主要路线，采样 59 个主镜头姿态并进行两组临时渲染对照。确认 4 项未修复问题：靠墙/柱镜头缩进主角身体、04 返回图书馆方块遮挡前景、05 幸存者挡镜头、精华可隔实体石柱吸收。缺失脚本 0、不支持/空材质 0、运行时错误 0 不代表缺陷已通过。201 个已交付源码/资源、260 个生成世界资源及 256 个修复包文件摘要不变；临时检查器已移出 Assets，无修复/重建/发布。[报告与截图](../../VampireHunter_Demo_Independent/Evidence/scene-review-20261206/REPORT.md)。独立 Demo Testing，正式 0/13 与 T01–T16 不变。

2026-12-06 · DEMO-CRYPT-GAMEPLAY-FIX：用户对四项已复现缺陷明确要求“都进行修改”。已修复 04 入口越界/跌落、Esc/故事页重置已提交攻击、F8 隐藏状态与攻击取消、E 调查和精华吸收不一致；增加精华长按启动及调查后的松键要求，保留原引导/资源规则，未调伤害/体能/BP/C/守卫参数。29 项真实 Unity 专项、55 项新人物集成回归及 12 项实际包内效果检查通过，Windows 构建 0 错误 / 6 警告；完整实体键鼠、自由镜头路线、平衡与长期性能待验收。新包 Builds/CryptGameplayFix_20261206，旧包/存档保留；Testing、正式 0/13、T01–T16 不变。[报告](../../VampireHunter_Demo_Independent/Evidence/gameplay-fix-20261206/REPORT.md)；[授权](Review_Evidence/CRYPT_GAMEPLAY_FIX_20261206.md)。

2026-12-06 · DEMO-CRYPT-GAMEPLAY-REVIEW：按用户“检查一下现在玩法之类的有没有什么问题”复查当前 04/05。真实 Unity 独立存档复现 4 项：入口边缘坠落但不死亡、Esc 取消普攻后摇并立即出刀、准备菜单内 F8 隐藏检查状态吞 Esc、E 碎片提示与精华优先执行冲突。原始结果和建议见 VampireHunter_Demo_Independent/Evidence/gameplay-review-20261206/REPORT.md。运行错误 0 不代表缺陷通过；临时检查器已移出 Assets。199 个交付源码/资源及 256 个包文件摘要不变，本轮没有修复或更新包。新动作平衡与完整自由镜头人工路线仍待验证，Testing、正式 0/13、T01–T16 不变。

2026-12-06 · DEMO-CRYPT-NEW-MOTION：按用户“把我现在的代码改成和github新动作模组一样”及“继续”，以提交 03741ed73c16193057a36b09813604dc133231d5 接入 04/05 新人物、真实刀刃、连招、格挡、翻滚、体能、装备、镜头和动作库。保留感染/血爆/BP/C/守卫/调查及持久化；旧移动器禁用，仅新 CharacterController 位移。55 项集成及 12 项实际包内效果检查通过；最终 Windows Development 构建 0 错误 / 6 警告。未将旧 370 项自动普攻回归或旧九场平衡脚本记作本轮通过，人工完整键鼠/视角/长期性能待验。报告 VampireHunter_Demo_Independent/Evidence/crypt-new-motion-20261206/REPORT.md，授权 Review_Evidence/CRYPT_NEW_MOTION_20261206.md，恢复 Backups/CryptNewMotion_20261206。独立 Demo Testing，正式 0/13、T01–T16 不变，无推送/发布。

2026-11-30 · DEMO-CRYPT-OPERATION-FIXES：按用户“这个都按照你的方案修改”落实 04/05 五项修复：坏档及写入失败保护、死亡 Esc、未开战守卫选择、清房后当前房间继续、失焦暂停与手动恢复。45 项专项和 370 项完整 Play Mode 检查通过（含九场真实 AI 战斗，运行时错误 0），Windows Development 构建成功（0 错误 / 6 条脚本及渲染配置警告），12 项实际包内效果检查通过。261 个生成场景资源摘要不变。可见窗口补查受工具超时及隐藏窗口未列出影响，没有记为原生键鼠/UI 通过。报告 VampireHunter_Demo_Independent/Evidence/crypt-operations-20261130/REPORT.md；授权 Review_Evidence/CRYPT_OPERATION_FIXES_20261130.md；恢复 Backups/CryptOperationFixes_20261130。独立 Demo 仍 Testing，正式 0/13 及 T01–T16 不变，无提交/推送/发布。

2026-11-20 · DEMO-CRYPT-PLAYTEST-FLOW。按用户“做1256”的范围更新 05 重试与战中读档、HUD 指针拦截、阶段目标和战后结算。129 项章节专项与 323 项回归通过。正式包和独立存档包原入口就地更新，独立启动通过。报告见 Evidence/crypt-playtest-flow-20261120/REPORT.md，授权见 Review_Evidence/CRYPT_PLAYTEST_FLOW_20261120.md。

2026-11-20 · 清理本机 04/05 旧试玩包。删除 14 个旧包，保留最新版正式与独立存档版。逐文件核对保留的 376 个构建文件摘要，旧包内的存档和说明按原目录结构另存至 `Backups/CryptLegacyPlaytestSaves_20261120`。更新现行试玩入口，保留历史测试记录。

2026-11-20 · DEMO-CRYPT-MASONRY。按用户对第二版样板的确认，制作 04 石灰岩棺盖断面、墙根潮痕和灰浆缝，05 砂岩祭坛断面、积烟与低对比战斗区地砖。调整局部光和软影。128 项章节专项与 303 项回归通过，两个 Windows 构建零错误、零警告，独立存档启动通过。主工程和验证工程的 615 个 Crypt 文件一致。报告见 Evidence/crypt-masonry-20261120/REPORT.md，授权见 Review_Evidence/CRYPT_MASONRY_20261120.md。独立 Demo 处于 Testing。

2026-11-20 · DEMO-CRYPT-RITUAL-ECHO。按用户确认的方案，在 04 添加不夺取控制的村民回声，旧封印可触发血光、四盏依序亮起的火把与分批抬升的北门。调谐立即保存，读档恢复北门开启。05 的亮相展示导管向血盾供能，同时破盾和打断预警时显示反向血流及双结果提示。128 项专项与 303 项回归通过，九场实际 AI 战斗通过。当前阶段为 Testing，正式批准 0/13，T01–T16 保持原状态。报告见 Evidence/crypt-ritual-echo-20261119/REPORT.md，授权见 Review_Evidence/CRYPT_RITUAL_ECHO_20261119.md。

2026-11-16 · DEMO-CRYPT-INTERACTION：用户明确反馈可移动但血印/旧封印点不到。真实射线复现血印圆柱台 CapsuleCollider 挡住隐藏交互框、可见环边未覆盖；修正为匹配台体的 MeshCollider 和映射原交互的扁平点击面，章节鼠标拾取只取最近表面/忽略自身，保留墙体和 HUD 阻挡。增加悬停、完成反馈及按实际载入进度生成提示，保留原单次事件和数值。新增 24 项生产鼠标输入检查，105 项专项＋303 项回归及九场 AI 战斗通过，两个构建零错误/零警告。原生实测点击血印触发感染及 BP20/C25，回程窗口激活失败两次后停止；不称原生完整通关。正常存档只读且原生前后摘要相同。增加 Play_From04.cmd 独立自由试玩入口；516 Crypt 文件主/隔离一致，234 共享/配置不变。报告 Evidence/crypt-interaction-20261116/REPORT.md，范围 Review_Evidence/CRYPT_INTERACTION_20261116.md；备份 Backups/CryptInteraction_20261116 与 DocsSync/20261116T220102827678。Testing/正式0/13/T01–T16不变，无提交/推送。

2026-11-16 · DEMO-CRYPT-POLISH-456：按用户“打磨 4–6”完善感染后的血脉回头脉冲、旧封印终点镜头和分阶段战斗提示；原 Humanoid 叠加弯腰/扶臂、手臂血纹、火把微颤和恢复；幸存者近景/暖光/定向前景切除，修正冻结时姿势累积，并增加石棺/祭坛/旧封印/药瓶/村民遗物造型细节。9/13/10 秒、第 7 秒感染结算、原数值和主动操作保留。81 项专项（前 61＋新增 20）、303 项回归及九场 AI 战斗通过；标准和预览包零错误/零警告。有限原生窗口确认幸存者字幕、暂停/继续、三步准备说明与目标排版；非真人完整路线验收。510 个 Crypt 文件主/隔离一致，234 个共享/配置摘要不变。报告 Evidence/crypt-polish456-20261116/REPORT.md，授权 Review_Evidence/CRYPT_POLISH_456_20261116.md；恢复 Backups/CryptPolish456_20261116、DocsSync/20261116T183250262072。其它章节/共享脚本未改，Testing、正式 0/13、T01–T16 不变，无提交/推送。

2026-11-16 · DEMO-CRYPT-FLOW-FIXES：按用户“先修 1–3”，在 Crypt 章节统一菜单/场景开战的门内准备区条件；暂停/恢复原有环境、心跳和事件音；缓存 04/05 已看标记，按存档切换刷新。61 项动画/流程专项（原 33＋新增 28）及 303 项完整回归通过，九场 AI 战斗通关；旧回归三处从 04 检查点直接开战的前置已改为先回到 05 准备位，增加一项正向重开检查，未放宽实际位置校验。456 个 Crypt 文件主/隔离一致，234 个共享/配置备份摘要保持不变。新包 CryptFlowFixes_20261116，独立预览 CryptFlowFixesPreview_20261116；报告见 Evidence/crypt-flow-fixes-20261116/REPORT.md。授权见 Review_Evidence/CRYPT_FLOW_FIXES_20261116.md；恢复 Backups/CryptFlowFixes_20261116 与 DocsSync/20261116T120905206515。未实施审阅 4–6 的视听打磨，未改其它章节、共享脚本或冻结数值；Testing、正式 0/13 和 T01–T16 不变，无提交/推送。

2026-11-16 · DEMO-CRYPT-FLOW-REVIEW：按用户检查 04→05 问题/改进的请求，复查章节流程、镜头与既有测试边界。Windows Unity 针对性复现确认：Z=31 门外准备菜单可开战，Z=33.4 封门后玩家到准备区路径变为 Partial；演出暂停后原有心跳仍播放并推进采样。另确认已看动画在区域内逐帧同步读盘的代码路径，未称为已测卡顿。给出初玩引导、感染动作、幸存者构图/入镜道具打磨建议，详见 Evidence/crypt-flow-review-20261116/REPORT.md。临时复现脚本移出 Assets，1142 个既有源/配置文件 SHA 不变，未改玩法/场景/包。文档快照 DocsSync/20261116T115809335138；Testing、正式 0/13 和 T01–T16 不变，无提交/推送。

2026-11-16 · DEMO-CRYPT-CINEMATICS：按用户“制作 04 开场＋感染＋05 守卫亮相，按照你的方案”实现 9/13/10 秒场景内演出，首次触发与回访记忆、暂停/跳过/取消恢复、独立预览入口。感染在第 7 秒沿原事件结算一次，05 仍由玩家主动开战；本次未改其它关卡或共享脚本。33 项动画专项与 302 项原有回归通过，九场 AI 战斗通关，标准及预览 Windows 构建零错误/零警告。证据见 Evidence/crypt-cinematics-20261116/REPORT.md；授权见 Review_Evidence/CRYPT_CINEMATICS_20261116.md，备份 Backups/CryptCinematics_20261116 与 DocsSync/20261116T075045299013。独立 Demo 仍 Testing，正式系统批准 0/13、T01–T16 不变，无提交/推送。

2026-11-16 · DEMO-CRYPT-FIXES：按用户修复六项问题并限定只做 04/05 的指令，修复两关构建入口、依赖完整性、开发存档隔离、安全房间继续、公共演出控制及已有感染暂停/跳过、agent 初始化。范围缩小前 582 个 LFS 文件已按原 size/SHA-256 还原，包含其它目录原始素材/场景；没有重做其它关卡。共享控制代码、构建配置、MicroAVL shader graph 与文档确有变化，其它关卡未全量回归。最终完整 Play Mode 302 PASS、0 FAIL，九场 AI 战斗通关；标准 Windows 包和检查包均 0 错误/0 警告，467 文件一致。另有 135 秒 Editor 三分辨率采样与有限独立窗口寻路/菜单/死亡/R重试检查，未扩大为完整真人或长期性能验收。报告位于主工程 Evidence/six-fixes-20261116/REPORT.md，授权边界见 Review_Evidence/CRYPT_FIX_SCOPE_20261116.md；恢复位置 Backups/SixFixes_20261116。未新增逐关开场内容、其它房间或冻结规则；正式审批/T01–T16 不变，无提交/推送。

2026-11-16 · DEMO-REVIEW-OPENINGS：按用户先检查项目并给出每关开场动画方案的要求，提交 Docs/06_Demo_Integration/PROJECT_REVIEW_AND_OPENINGS_20261116.md（提案 v0.1，未批准）。静态核实主工程存在无效/旧构建入口、582 个 LFS 指针，隔离工程 0 指针，两边 442 个 Crypt 文件一致；记录开发预设覆盖当前原型存档、章节联通和演出接入缺口。给出序章/八房分镜、04 感染与 08 最终确认边界、跳过/暂停/读档与公共接入建议。静态结果及关键文件 SHA-256 见 Evidence/PROJECT_STATIC_REVIEW_20261116.json。没有修改玩法/场景/包或重新运行 Unity，不将旧 274 PASS 当成本轮实测；正式审批和 T01–T16 不变。文档恢复快照 Backups/DocsSync/20261116T014043870888。

2026-11-15 · DEMO-CRYPT-ART-DELIVERY：按用户“更新进去”，把 11 月 9 日地砖/碎石、守卫照明与材质、暗色贴地雾、血脉和血爆打磨重新生成并纳入 Windows 包。修复 VolumeProfile 组件持久化和生成时旧管线引用；新增三项保存/引用/重载检查，完整局部回归 274 PASS、0 FAIL、Exit=0，九场 AI 战斗全部通关。Windows 构建 0 错误/2 条既有 MicroAVL 提示；实际窗口可见新版场景、目标括角及红色血爆碎片，未扩大为完整真人通关。447 个相关源/隔离文件一致，旧包 230 文件完整备份并校验，新包 231 文件清单归档。已有两条 NavMesh 初始化提示保留，随后导航正常。报告见独立工程 Evidence/crypt-artbuild-20261115/REPORT.md；恢复位置 Backups/Crypt_BeforeArtDelivery_20261115 与 DocsSync/20261115T162133535526。Testing、正式审批和 T01–T16 状态不变，无提交/推送。

2026-11-09 · DEMO-CRYPT-FEEDBACK：承接用户三项体验补充及继续完成指令，增加共享实际可用条件的技能状态卡、当前目标金色括角/状态与三种策略各三场真实 AI 比较；保持战斗数值及既有画风。修正 Fallen 费用提示、放大技能小字和调整底部排版。窗口复查发现旧生成场景缺目标组件，已重新生成并完整回归 271 PASS、0 FAIL、Exit=0，再构建 Windows 包；证据收集新增构建成功/组件 GUID 检查。隐藏导出黑帧排除，有限 Windows 操作不称为完整真人通关。报告见独立工程 Evidence/crypt-feedback-20261108/REPORT.md；恢复快照见报告。独立 Demo 仍 Testing，正式批准和 T01–T16 不变，本轮无提交/推送。

2026-11-07 · DOCS/GITHUB-SYNC：按用户明确要求记录所有变化并推送 GitHub 供 Mac 同步，整理血迹/断臂/徽章/检视 UI、原始测试证据与交接，新增 MAC_SETUP.md，更新 Demo README 与动态状态摘要，修正旧摘要仍称未建仓库的问题。文件清单更新与 Git/LFS/远端核验见 Evidence/GITHUB_SYNC_20261107.md；原清单及相关文件副本见同目录 GITHUB_SYNC_20261107_before。保留现有全部项目变更与素材署名，基准及正式审批不变。本轮不新增玩法改动或重测 Unity，Mac/完整序章/构建/性能仍待验证。

2026-11-06 · DEMO-INSPECTION-20261106：按本聊天用户要求，将 trail 交互中心及紧贴模型的触发范围移到断臂（原血迹视觉保留），提示改为 SEVERED ARM。徽章/断臂新增全屏检视、场景虚化、独立放大模型、拖动旋转、下方英文故事及按钮/Esc 退出，检视期间暂停并阻挡世界输入。故事为 Narrative III/F23/F27 约束内草稿。Unity 2022.3.62f3 Windows Play Mode 两物品选中/寻路/记录、暂停、恢复、重复打开和资源清理通过；实际鼠标旋转/返回按钮/点击断臂及 Esc 关闭通过。证据见独立工程 Evidence/evidence-inspection-20261106/REPORT.md，原文件备份在该目录 before 与 scene-before；管理快照 Backups/DocsSync/20261106T165922971690。未测独立构建、性能和完整序章回归；正式系统批准 0/13 与 T01–T16 不变，未提交推送。

2026-11-06 · DEMO-SEVERED-ARM-20261106：按用户“断肢已经下载好。加入”，导入 joshuagoldenburgh 的免费 CC BY 4.0 断臂，完成 URP 贴图、贴地摆放及 Prefab，保留 12 处血泊和十字徽章。Unity 2022.3.62f3 Windows 实际 Play Mode 直接射线选中断臂位置、寻路、调查记录、提示隐藏与材质检查通过；探针移除并重开已保存场景。报告/原始结果/截图/场景恢复副本位于独立工程 Evidence/severed-arm-20261106；管理快照 Backups/DocsSync/20261106T163728117213。完整序章、物理鼠标、构建和性能未回归；正式审批不变，未提交或推送。

2026-11-06 · DEMO-CLUE-DETAILS-20261106：按本聊天用户要求追加 12 处聚集而散落的血泊/飞溅，复用免费 CC BY 血迹；原创制作 620 三角面的十字猎人徽章及可复用 Prefab，无外部模型费用。接入原 emblem/2.6m 调查点并修正悬空，trail/2.8m 保留。Windows Unity 2022.3.62f3 实际 Play Mode 两线索选中、寻路、调查记录与材质检查通过；清理探针并保存重开。证据见独立工程 Evidence/clue-details-20261106/REPORT.md；编辑前场景和脚本副本在同目录，管理快照见报告。断臂暂缓、完整流程/性能/构建未测；正式审批不变，未提交或推送。

2026-11-06 · DEMO-BLOOD-CLUE-20261106：按本聊天用户指定的免费资源与后续“断臂先不管了”范围，在当前独立 Demo 起伏聚落场景接入两款 dohnjoe 血迹资源，替换圆盾与附近长方体拖痕表现，保留 trail/2.8m 调查流程。修复贴花矩形底色；Windows Unity 2022.3.62f3 真实 Play Mode 选中、寻路、调查记录和提示隐藏通过；保存重开并移除探针。证据见独立工程 Evidence/blood-clue-20261106/REPORT.md；授权边界见 Review_Evidence/DEMO_BLOOD_SCOPE_20261106.md。断臂与徽记未完成，完整序章/性能/独立构建未回归；正式 0/13 批准与 T01–T16 不变。编辑前场景副本在同一 Evidence，管理快照在 Backups/DocsSync/20261106T154215938205 与 20261106T160233223492。未提交或推送。

| 日期 | 记录 | 范围与依据 | 审批/实测 | 恢复位置 |
|---|---|---|---|---|
| 2026-10-28 | DOCS-BOOTSTRAP | 按本轮用户授权建立 AGENTS、状态、13 独立模板、S01 v0.1 初稿、动态覆盖、审阅/测试索引与本地工具 | 文档检查见 Evidence；S01 待审；没有 Unity 实测 | Backups/Bootstrap_2026-10-28；Backups/DocsSync 下的更新前快照 |

未修改冻结 R/F；无设计变更 CR；无用户系统批准；无 Git commit；无外部发布。DOCS-BOOTSTRAP 是文档变更标签，不是提前分配的开发 Task ID。
后续追加：日期、来源/用户决定、文件及版本、需求/契约/任务影响、验证证据、恢复位置。不得用已批准历史行代表未批准新版本。

| 2026-10-28 | DOCS-DEMO-01 | 增加待审 Demo 目标与第一步范围；记录 Unity 空白工程及云仓库未验证；同步项目状态 | 未批准；无玩法测试 | 更新前 DocsSync 快照 |

2026-10-28 · DEMO-MOVEMENT-01：用户确认范围与移动方案，并明确 Demo 独立于最终游戏；创建独立 Unity 项目和移动场景。Play Mode 烟雾测试见独立项目 Evidence；鼠标/WASD 人工测试未执行，云仓库未验证。

2026-10-28 · DEMO-INTERACTION-02：独立 Demo 增加证物靠近与查看；Unity 播放模式检查通过，真实鼠标/WASD 输入仍未验证；改动前文件见独立工程 Evidence/BeforeInteraction_20261028。

2026-10-28 · DEMO-COMBAT-03：独立 Demo 增加训练目标、追击和自动普攻。Unity 播放模式自动检查通过；鼠标/WASD 人工检查未执行；正式美术未确定，测试占位体不代表风格决定。改动前备份见独立工程 Evidence/BeforeCombat_20261028。

2026-10-28 · DEMO-COMBATLOOP-04：独立 Demo 增加敌人接近/攻击、HP、胜败与重试；Unity 播放模式及原功能回归自动检查通过，键鼠和画面体验未测；备份见独立工程 Evidence/BeforeCombatLoop_20261028。

2026-10-28 · DEMO-DODGE-05：用户报告 WASD 和鼠标已验证；独立 Demo 增加 Space 闪避、短暂无敌和冷却。Unity 自动播放与战斗回归检查通过；Space 实际操作未测。原文件备份见独立工程 Evidence/BeforeDodge_20261028。

2026-10-28 · DEMO-INVESTIGATION-06：用户报告上一轮闪避测试通过；独立 Demo 加入证物、证词和可重试推理。Unity 调查自动播放及战斗回归检查通过；界面和鼠标体验未测。原文件备份见独立工程 Evidence/BeforeInvestigation_20261028。

2026-10-28 · DEMO-PROLOGUE-07：在独立场景中串联调查、战斗、导师标记与重试；Unity 自动播放及战斗回归通过，实际完整试玩未执行。修改前备份在独立工程 Evidence/BeforePrologue_20261028。

2026-10-28 · DEMO-PROLOGUE-REVIEW：用户反馈序章整体流程通过，证据见独立工程 Evidence/user-prologue-feedback-20261028.md；不扩大为最终游戏或 T01–T16 测试通过。

2026-10-28 · DEMO-GREYBOX-08：根据用户要求扩大并细化村庄、林地入口与外围空间；加入分散的三线索调查。Unity 自动可达性/流程测试与旧原型回归通过；未人工走图、未验证时长或最终美术。备份见独立工程 Evidence/BeforeGreybox_20261028。

2026-10-28 · DEMO-FOREST-09：按用户要求加入森林战斗引导、检查点重试、导师标记与结尾提示，界面字体统一放大；Unity 脚本编译与场景生成完成，本轮未运行玩法测试。备份见独立工程 Evidence/BeforeForest_20261028。

2026-10-28 · DEMO-ATMOSPHERE-10：用户确认整体方向并要求黑色、灯光和雾、参考 INSIDE；记录方向概念并生成独立氛围场景。仅脚本编译和场景生成，未运行画面或玩法测试；原灰盒保留，备份见 Evidence/BeforeAtmosphere_20261028。

2026-10-28 · DEMO-FOG-SAMPLE-11：用户同意三包素材；从 CC0 公开镜像导入 Kenney 烟雾纹理并生成分层雾样片。Quaternius 下载配额限制，Unity 森林包尚未领取；本轮不做画面或玩法测试。备份见 Evidence/BeforeFogSample_20261028。

2026-10-28 · DEMO-SOFTFOG-12：用户反馈雾团太小且重复；生成独立连续分层地面雾场景并用 Unity 摄像机渲染静态预览，旧场景保留。角色仍偏暗；动态、键鼠和性能未测。备份见 Evidence/BeforeSoftFog_20261028。


- 2026-10-28：独立 Demo 新增 PrologueForestAtmosphereReview 预览，调整植被颗粒与边缘、冷色灯光和分层雾；实际播放截图及遮挡渐隐自动检查见 Demo Evidence。画面仍有树冠块状和地面边缘缺陷，待用户审阅；未验证实际走动或性能。不改变最终游戏设计审批。


- 2026-10-28：新增 AI_HANDOFF_VampireHunter_20261028.md，汇总独立 Demo、素材来源、已知问题、用户反馈及测试证据；不改变设计审批或开发状态。

- 2026-10-28 · DEMO-FOREST-SHADER-13：用户指出树叶/地面植被与素材商店展示差距大，要求聚焦灯光与柔和雾气。核对原素材确认其无贴图、外观由顶点色 alpha × UV 量化噪声决定；旧 URP 着色器阈值 0.66 与原版 1.5 不符，是树冠块状的直接原因。新增 ForestFoliageURP.shader、SoftMist.shader 与场景 PrologueForestFinalReview.unity（旧场景全部保留）。Unity Test Framework Play Mode 走动测试通过：出货机位遮挡渐隐 49.2% 帧、最小可见度 0.180、0 次突变、相机跟随误差 0.00；走动由脚本移动 Transform 驱动且关闭 NavMeshAgent，不代表导航或键鼠输入通过，性能未测，无虚化。证据见独立工程 Evidence/forest-final-review-20261028.md、forest-asset-inspect.log、forest-walk-playmode.log、forest-walk-results.xml。未获美术批准，不改变最终游戏设计审批。

- 2026-10-28 · DEMO-FOREST-LIGHTS-14：用户要求加强黄色光源并在森林必经目标附近加入暖黄照明。村庄与导师暖灯统一提升到强度 2.8 并放大范围；新增森林检查点、训练敌人、南北入口、古堡远景标记共 5 处暖黄点光，导师标记因已有专用灯未重复添加。工具 ForestObjectiveLights.cs 幂等且可撤销。预览图 Art_Direction/FinalReview/lights_01..06；日志 Evidence/forest-objective-lights.log；坐标表 Evidence/forest-objective-lights-20261028.md。仅有光效无灯体，实际走图引导效果与帧率未验证。

2026-10-29 · DEMO-SETTLEMENT-ATMOSPHERE：用户明确要求实施光雾与渐隐恢复计划，追加村庄灯默认开启。独立 Demo 迁移、局部验证及恢复位置见集中开发记录第三轮；未执行完整玩法测试或性能测试，正式设计审批状态不变。

2026-10-29 · DEMO-SETTLEMENT-STRIPES：按用户两张实机参考图修复植被点阵与体积雾叠加的运动条纹，改为连续透明渐隐。目标 PlayMode 测试修复前后各 1/1 PASS（修复前用于复现），原始证据位于独立工程 Evidence/settlement-stripes-20261029；雾配置及场景本体不变。正式设计批准与基准测试不变。

2026-10-29 · DEMO-GUNSLINGER-IMPORT：用户指定 Sketchfab 本地人物素材，已转换静态网格/URP 材质并生成独立预览与预制体，重载检查通过。源模型缺骨骼和蒙皮，动作尚未接通；用户确认后续配基础动作。未修改聚落玩家或正式审批；详情见集中人物导入记录。

2026-10-29 · DEMO-HUNTER-RIG-ATTEMPT：无 Blender 环境生成 OBJ/贴图 ZIP，Mixamo 完整模型自动绑定未成功，错误为 Unknown error while generating motion。Chrome 登录由用户完成。轻量副本已生成但未上传；用户明确停止，记录过程与未验证项。未取得骨骼 FBX，未验证 Unity Avatar/动作，原模型与场景不变。


- 2026-10-30：独立 Demo 猎人银甲黑袍外观按用户原话批准；新增 Quaternius CC0 动作、独立玩家兼容场景与真实 Play Mode 证据，状态 Testing。正式系统 0/13 批准保持不变。

- 2026-10-30：按用户要求放慢翻滚并接入聚落新场景，实际移动/翻滚验证及截图已记录；原场景保留，正式审批未变。

- 2026-10-30：完成左手肩前探路火把整合，按后续要求攻击时保留持握，实测并保存独立场景/玩家/Markdown，正式审批未变。


### 2026-10-30 — 独立 Demo 火把纠错
用户反馈暗火、旧位置点光、攻击脱握。手持火焰直接复用地面火把 HDR 材质；原主 Light 连同体积光/减雾/MicroAVL 移至火头，强度3.5范围9保留，辅助补光不动。新增 LeftHand 固定掌心挂点，火把同时继承位置与旋转，避免攻击时独立世界朝向脱握。真实 Play Mode 检查三面、移动、0.8秒翻滚、连续攻击与恢复；12次攻击采样挂点位置/旋转误差0，目标HP30→0。保存重开场景与玩家Prefab，测试驱动已移除，Console0错误/2警告。证据见独立工程 Evidence/hunter-torch-correction-20261030；完整键鼠/极限姿态仍待回归。未修改GDD、正式系统审批或原批准外观。

2026-10-30：举火把姿态细化，收回左手并屈肘，手/肘目标随实际步伐同步起伏，通过手腕校正竖直且保持掌心刚性绑定。真实Play Mode16次Run采样手高1.55–1.60m、倾角0度；12次攻击采样挂点误差0，目标HP30→0，0.8秒翻滚与恢复正常。Saved and reopened; probe removed; errors=0 warnings=2。证据 Evidence/hunter-torch-natural-20261030，观感待用户审阅；未改变GDD或正式审批。

2026-10-30：独立Demo任务窄路版已保存至 Assets/Demo/Scenes/PrologueSettlement_HunterTrails.unity，TerrainData独立副本。整理六类任务点的约1米窄土路，隐藏21处低矮植被，零散放18块石头/3段短栅栏，疏开拖拽痕迹视线中的9棵树。沿用玩家火把、灯光、任务状态和移动逻辑。真实PlayMode六处接近段均PathComplete/剩余0，保存游戏视角和细节截图；Saved and reopened  probe removed; errors=0 warnings=2。完整出生点连续键鼠流程与观感待用户试玩审阅，未改变GDD或正式审批。详情 Objective_Trail_Integration.md、Evidence/objective-trails-20261030。

2026-10-30：拖拽线索标识改为斜放圆盾（Viking Village pf_shield_03）+金色菱形及DRAG CLUE字样，位置仍(32,.1,-1.4)，保留clueId=trail和2.8m调查范围。Unity真实PlayMode射线选中通过，原BeginInteraction流程后examined/HasTrail为true，调查后提示隐藏。截图见Evidence/trail-clue-marker-20261030/gameplay.png和detail.png。saved and reopened=Assets/Demo/Scenes/PrologueSettlement_HunterTrails.unity; test probe removed; errors=0 warnings=2。未改变GDD或正式审批。

2026-10-30：新建起伏与室内窗光副本 PrologueSettlement_TerracedInteriors.unity，原HunterTrails及资源保留。村落房屋平台0.5–2.73m，道路增设最高1.05m连续坡顶，独立地形及导航重建。关闭32处室外环境灯、保留玩家火把/月光；11屋室内暖灯+25窗位投光，完整配置体积散射/去雾/窗面发光与Bloom。34环境贴图降一级副本、17材质副本，独立URP renderScale.9/阴影优化。真实PlayMode四线索PathComplete，出生点到村内道路实际步行高度0.637–2.625m，终点剩余0.380m；灯光去雾开关0/1通过。2940x1446编辑器三机位短测FPS12.69/14.27/10.75→17.66/19.20/12.73，不代表独立构建长期帧率。Saved and reopened=Assets/Demo/Scenes/PrologueSettlement_TerracedInteriors.unity; probe removed; errors=0 warnings=3。细节见 Terraced_Village_Integration.md 与Evidence/terraced-village-20261030；观感待审，未改变GDD或正式审批。

2026-10-30：按用户新指示恢复广场篝火（3循环粒子、闪烁灯、体积光及去雾），玩家火把强度3.5→6.5/范围9→13m。使用原Character Constructor模块组装村民证人第一版：灰绿布衣、棕裤、皮靴、露脸男性，独立Prefab和NPCVillagerReview场景。原Humanoid/66骨蒙皮保留，Idle实播，7启用模块无空骨；地图原证人调查流程实测HasWitness=True。Saved world=Assets/Demo/Scenes/PrologueSettlement_TerracedInteriors.unity probe removed Saved review=Assets/Demo/Scenes/NPCVillagerReview.unity probe removed; errors=0 warnings=2 。停在用户候选外观审阅，不继续AI或更多NPC，不改变正式审批。证据Evidence/villager-candidate-20261030，说明NPC_Villager_Candidate.md；本轮未重新测FPS。

2026-10-30：用户同意村民第一版并要求抱拳/交互指路。当前起伏村落证人接入原Humanoid IK与独立手指动作层，待机抱拳面向主角；原调查成功后0.45s放臂，双臂放下再等1.5s，左手指下个目标。原DemoInteractable仅加Activated通知，原记录/任务规则保留。真实PlayMode射线命中及BeginInteraction流程通过，Waiting采样确认，实际等待1.516s、左臂朝目标角差约0.51度，HasWitness=True；保存截图clasp/lowered/point.png。Saved and reopened=Assets/Demo/Scenes/PrologueSettlement_TerracedInteriors.unity; probe removed; errors=0 warnings=2。未回归全部目标分支、极端接近角度或完整序章。详情NPC_Villager_Gesture_Integration.md与Evidence/villager-gesture-20261030；正式审批不变。

- 2026-10-30 · 文档整理：按用户“很好。完善开发记录”，新增独立Demo当前交接记录及证据索引，更新最新试玩入口、NPC初版与当前手势状态、实测/未测边界、过期FPS说明及资源摘要。仅文档更新，无Unity功能变更、无新增功能实测；GDD及正式0/13批准保持不变。

## 2026-10-31：GitHub私有迁移准备

用户明确授权上传GitHub。已核对JeremiahTaorong登录，初始化本地Git及Git LFS，保留完整Demo/包配置/已导入素材/开发记录/历史工作文件，排除缓存和诊断日志。原始3GB可选地牢安装包未纳入；Windows可按原来源另下，当前Demo不依赖。新增WINDOWS_SETUP、文件校验工具与迁移记录，待推送和远程文件核验；未修改GDD或正式审批。

## 2026-10-31：GitHub工程与原始素材包上传完成

私有仓库：https://github.com/JeremiahTaorong/Vampire-Hunter 。完整Unity工程、已导入素材、Packages配置、原始保留工程、开发记录及旧角色制作文件已入库；忽略缓存、个人设置和诊断日志。1,019去重LFS对象远程全部可取，5个实际下载样本校验通过；独立克隆核验4,660普通文件及1,151 LFS指针与初始清单一致，文档check通过。原约3GB地牢安装包已分两卷上传同一私有Release，服务端三附件SHA-256与本地一致，合并流匹配原包。

根WINDOWS_SETUP.md提供D:\VH克隆、Git LFS拉取、校验和打开独立Demo的步骤；OptionalPackages保存原始分卷摘要，Tools/restore_optional_package.py负责无损合并。未声称Windows实际导入/玩法/FPS已验证，正式0/13批准不变。迁移证据见Docs/03_Management/Evidence/GITHUB_TRANSFER_20261031.md。Mac上保留原始资源与文件。


2026-11-07 · DEMO-ZOMBIE-INTEGRATION：按用户“Windows 更改已 git 下来，读取并把红色敌人换成我们的僵尸”要求，读取 4fc1b8f 并在最新 TerracedInteriors 场景保留原敌人对象/碰撞/任务引用，替换为 FREE Shirtless Zombie 及自制蹒跚、外张扣抓动画。Mac Unity 实播通过追击、检视暂停、命中/退开落空、检查点重试、选中、击杀解锁导师线索与完成状态机；API 驱动，不等于完整键鼠/Windows/构建通过。未提交或推送，不改变正式审批。参数、截图、原始失败与复测、恢复位置见 VampireHunter_Demo_Independent/Evidence/zombie-integration-20261107/REPORT.md。


2026-11-08 · DOCS-FOLDER-ORGANIZATION：按用户要求整理目录。外围工作区分为当前工程入口、项目资料、设计参考、独立验证和历史归档；47,342 个旧预览文件、14,386 个独立验证文件整包移动并逐文件核对 inode/大小/时间。当前 Git/Unity 工程原路径保留，Unity Assets 和 .meta 未移动。8 份零散说明归入 Docs/06_Demo_Integration 的 Characters/World/Lighting，修复链接及工作流地图索引，新增目录导航。移动摘要见 Docs/03_Management/Evidence/FOLDER_ORGANIZATION_20261108.json；整理前备份见 Backups/FolderOrganization_20261108。保留此前全部未提交改动，包括已存在的四个材质尾数差异；本轮不改玩法、不重新运行 Unity、不提交或推送。


2026-11-08 · DOCS/DEMO-GITHUB-SYNC：按用户明确要求将整个项目推送至现有私有 GitHub main。纳入僵尸整合、目录整理、文档/证据，以及独立验证、旧森林源码和参考资料；排除缓存、个人配置和诊断日志。授权、复制校验及推送后核验结果见 Docs/03_Management/Evidence/GITHUB_SYNC_20261108.md。正式审批和玩法验证范围不变。


2026-11-08 · DOCS-GITHUB-VERIFIED：完整项目源码提交 da392b5 已推送至 JeremiahTaorong/Vampire-Hunter 的 main；125 个 LFS 对象/约156MB 上传完成，远程分支 SHA 与本地完全一致。文件完整性和文档检查通过；仅同步交付，不改变正式系统审批与未测范围。实际核验见 Docs/03_Management/Evidence/GITHUB_SYNC_20261108.md。


2026-11-08 · DOCS-GITHUB-VISIBILITY：用户在了解原始素材与完整历史公开范围后明确确认公开当前整个仓库。已将 JeremiahTaorong/Vampire-Hunter 改为 Public，GitHub 返回 isPrivate=false / visibility=PUBLIC；未添加协作者或改变写权限。记录见 Docs/03_Management/Evidence/GITHUB_VISIBILITY_20261108.md。


2026-11-08 · DEMO-SHARED-PLAYER-MOTION：按用户要求单列跨章节人物运动模块。提取最新玩家的共享 Prefab，去掉序章任务/调查及场景相机引用，新增章节相机绑定和 A/B 两个独立示例。真实 Unity 双场景运行 28 项检查通过，涵盖导航、翻滚、攻击、火把、受击和死亡。原场景、玩家 Prefab 与控制脚本摘要不变。GitHub 入口 Modules/PlayerMotion/README.md；依赖和未测边界明确记录，不声明未来全部章节或通用 SDK 通过。证据见 VampireHunter_Demo_Independent/Evidence/player-motion-module-20261108/REPORT.md。


2026-11-08 · DEMO-CRYPT-04-05：按当前用户明确要求制作独立墓穴原型，复用原猎人/火把/村民，新增血印感染、BP/C、Blood Burst、血盾精英、检查点、一次性碎片/精华与独立 JSON 存档。Windows Unity 2022.3.62f3 / D3D11 实际 Play Mode API 检查 51 项通过，Windows x64 独立构建成功（0 errors / 2 个既有 shader 警告）。完整实际键鼠、性能和 02/03/06 联通未测；computer-use 启动授权等待超时。源码及证据见 VampireHunter_Demo_Independent/Evidence/crypt-20261108/REPORT.md，入口 Docs/06_Demo_Integration/CRYPT_04_05.md。原型状态 Testing，正式系统 0/13 批准不变；未提交或推送。


2026-11-08 · DEMO-CRYPT-EXPERIENCE-V2：按用户明确选定的 B 主线+A 视觉战斗反馈+C 单一场地机制改版。新增感染后血脉显露/回访旧封印开门，保存回环状态与迁移旧存档；改善墓道、圆形封印、守卫剪影、破盾效果及原创合成声音；增加可走位/Dodge 躲避且可用原血爆打断的仪式脉冲。Windows Unity Play Mode 88 项检查通过，Windows x64 独立包构建成功。完整实际键鼠/性能与美术验收待测，正式系统 0/13 批准不变；原型状态 Testing，无提交或推送。证据见 VampireHunter_Demo_Independent/Evidence/crypt-v2-20261108/REPORT.md；改版前快照 Backups/CryptV1_BeforeExperienceRevision_20261108。

2026-11-08 · DEMO-CRYPT-FOUR-FIXES：按用户“先按照你的要求优先修复四个问题”修复准备菜单开战失败后的隐藏暂停、守卫重击预警/伤害范围不一致、闪避到技能/治疗反向互斥缺失及普攻先结算后动作。普攻新增延迟命中与释放时距离/视线校验，并允许明确技能、闪避、走位和暂停接管；无接口章节保留原有分支。Unity WindowsEditor 最终 128 项检查通过，含守卫 AI/仪式同时运行的完整清房和旧普攻分支回归；Windows x64 包构建成功，0 errors / 2 个既有 shader 警告。完整 OS 键鼠、手感与性能仍待验收，正式系统与 T01–T16 状态不变。报告 VampireHunter_Demo_Independent/Evidence/crypt-fixes-20261108/REPORT.md；恢复 Backups/CryptV2_BeforeFourFixes_20261108 和证据目录 before/。无提交或推送。

2026-11-08 · DEMO-CRYPT-POLISH：按用户“另有几项值得一起处理。把你说的这几项也一起处理一下”继续处理打断反馈覆盖、寻路提示未进入 HUD、固定精华位置和场边脉冲绕过。增加独立提示/供能源熄灯和声音，精华死亡锚点持久化及 v1/v2→v3 迁移，脉冲覆盖实际可行走位置；调整贴缝血脉、暗红血爆与守卫冷侧光，装饰地砖/墙块按 6 米空间分组。真实 Unity WindowsEditor 162 项检查通过；同机 1440×900 显式渲染三段路线短测改善，启用 MeshRenderer 1841→410，非独立包 FPS 保证。最终 HUD 两行坐标微调后重新构建 Windows 包；完整 OS 键鼠、观感、冷启动/长期性能待测。报告 VampireHunter_Demo_Independent/Evidence/crypt-polish-20261108/REPORT.md；恢复 Backups/CryptV2_BeforePolish_20261108。正式审批与 T01–T16 不变，无提交或推送。

2026-11-08 · DEMO-CRYPT-VISUAL-FOCUS：用户明确要求落实“三个视觉重点”。血脉改贴面网格和暗色裂口、渐细分支与轻微脉动；血爆改暗红断弧前摇、暗色中心与不规则碎屑，危险区保留橙红整边；守卫冷灰黑甲/冠肩与刃边提亮，逐点原动画骨骼采样后映射抬刀/蓄力/落刀/恢复，保留原命中时点与规则，破盾清预警并播放受击。最终真实 Unity Play Mode 181 项检查通过、Windows 构建成功（0 errors / 2 个既有 shader 警告），11 对实渲染对照已保存。首轮骨骼姿态检查失败已纠正，诊断原始证据保留。

同轮取证更正：旧临时玩家回归曾遗留相机绑定，导致 POLISH 末段两张截图和修改后路线视野错误。已恢复绑定并新增检查，旧报告明确撤回该帧时间改善结论；装饰数量减少和独立功能检查保留。新视觉轮次重拍同机位并重新采样，不宣称总体性能提升。报告 VampireHunter_Demo_Independent/Evidence/crypt-visual-20261108/REPORT.md，离线画面对照 comparison.html；恢复 Backups/CryptV2_BeforeVisualFocus_20261108。完整 OS 键鼠/主观观感/独立包长期性能待测，正式审批与 T01–T16 不变，无提交或推送。

2026-11-08 · DEMO-CRYPT-INPUT-FIXES：按用户“修复四项输入与标记问题，先进行修复”，修复连续普攻阻塞鼠标接管、WASD+Q 同帧丢施法、HUD 后方瞄准透射与受击后断弧残留。Crypt 统一输入帧，经共享移动器执行位移；可选 IDemoInputHooks 保留无接口章节直接输入。瞄准标记随施法释放/中断/死亡/重试/预设/销毁清理，已释放效果不撤销。Unity 真实 Play Mode 217 项检查通过（181 原有+36 新增），新增帧输入注入同一 Update 路径、屏幕射线及实际 NavMesh 位移检查；未模拟 OS 键鼠。Windows 包构建成功，0 errors / 2 个既有 MicroAVL shader 警告。费用/数值/美术不改，正式审批与 T01–T16 不变，完整键鼠、全序章/A/B 与长期性能仍待测。报告 VampireHunter_Demo_Independent/Evidence/crypt-input-20261108/REPORT.md，恢复 Backups/CryptV2_BeforeInputFixes_20261108 与证据 before/，无提交或推送。


2026-11-23 · DEMO-CRYPT-VISUAL-FIXES：按用户“修复一下这些问题”，修复粒子 duration 配置错误，为预警材质建立持久化场景依赖并增加构建前检查，同步六组件后处理和粒子视觉回归。新增错误监测暴露批处理故事面板截图错误，现仅在批处理模式跳过截图。329 项 Play Mode 检查及九场 AI 战斗通过且运行时错误为 0；Windows Development 包构建成功（0 错误 / 14 条来自未修改代码的警告），12 项实际包内效果检查通过。场景仅增加材质引用，未重建地图或覆盖 11 月 20 日隔离包。记录 VampireHunter_Demo_Independent/Evidence/crypt-visual-fixes-20261123/REPORT.txt；恢复 Backups/CryptVisualFixes_20261123。完整人工路线和长期性能未测，Testing、正式 0/13 批准及 T01–T16 状态保持不变。

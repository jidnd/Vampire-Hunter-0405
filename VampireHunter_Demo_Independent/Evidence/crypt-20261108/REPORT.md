# 04 / 05 墓穴原型：实现与验证

2026-11-08，Asia/Taipei。独立 Demo 原型，状态 Testing；正式系统审批 0/13、基准 T01–T16 状态不变。

## 实际产物

- 主工程：`Assets/Crypt/Generated/Crypt_04_05.unity`，一个区域内连接 04 与 05。
- 隔离验证工程：仓库 `Validation/Crypt`，同一份代码与已恢复的原人物资产。
- 本机 Windows 构建：`Validation/Crypt/Builds/CryptPrototype/VampireHunter_Crypt.exe`。
- 说明：仓库 `Docs/06_Demo_Integration/CRYPT_04_05.md`；本轮授权 `Docs/03_Management/Review_Evidence/CRYPT_SCOPE_20261108.md`。

实际复用原猎人、动作、火把和原村民。新增程序化黑灰石室、石棺、尖拱、暖灯、低雾、血印、准备区、血盾守卫、主线碎片和幸存者记录。建筑与精英为原型表现，未获得最终美术验收。

## 实测与环境

Unity 2022.3.62f3，WindowsEditor，URP 14.0.12，AI Navigation 1.1.6，Direct3D 11，4 个工作线程。

`CryptVerification.RunAll` 先构建场景，再进入真实 Play Mode，通过 API 驱动检查，退出播放后执行 Windows x64 Development Build。

- **51 项检查 PASS**，完整原始结果 `playmode.txt`，退出码 0。
- **Windows 构建成功**，0 errors / 2 warnings；`build-player.txt`。两个构建警告来自既有 MicroAVL shadergraph 的 `pow` 负值提示，未擅自修改第三方 shader。
- 核对原游戏相机渲染图 `04-crypt.png`、`05-ritual.png`、`05-shield-broken.png`，这些不是概念图，也不含手工叠加 UI。
- 主原始日志 `unity-delivery.log`；失败与中间日志保留，不覆盖为通过。

51 项覆盖：Human 无血资源与 Fallen；感染幂等；装备检查与 BP=0 保底、不叠加；技能 Release 与临时污染；失败保留永久消耗；临时/永久 Fallen 的局部数值状态；唯一碎片与击杀奖励；原 Humanoid 与运动；单相机与单监听器；5 处完整导航和真实位移；实际血印感染；独立精英追击与重击；Burst 打空、普攻回 BP 后继续；前摇中断零成本；实际破盾与伤害；治疗互斥/中断；检查点重试；清房不误触序章胜利；幸存者故事；精华一次吸收且零 C；JSON 读回与损坏文件备份恢复。

## 排错记录

1. 原共享玩家 Prefab 含内嵌相机和 AudioListener，与文字说明有差异；本关实例删除该子相机，保留原 Prefab。守卫只实例化模型层，避免 RequireComponent 阻止删除玩家控制器而残留空相机引用。
2. 前景拱顶遮住角色：新增局部切除，保持固定镜头。地砖初版低于基础地面，已调整到可见表面并添加石材细节。
3. 扩展打空用例发现新技能 CD 在检查点重试后仍保留；已显式重置，复测通过。原失败结果 `previous-cooldown-failure.txt` 保留。
4. 最初默认图形导入过程异常退出；无图形导入后，以 D3D11/4 workers 完成真实播放与构建。未把第一次异常当作测试通过。

## 修改与保护

新增可选 `IDemoChapterHooks` / `IDemoEnemyHooks`，仅 Crypt 挂载相应实现。旧序章的无接口路径保留。修改的 4 个共享文件及前后摘要见 `implementation-manifest.json` / `shared-runtime.diff`；原文件在 `before`。现有序章场景与原共享 Prefab 未保存修改，GDD/F/Narrative/SCM 基准不变。

LFS 只恢复现有原资源，下载写入前按原指针大小和 SHA-256 验证；原指针在 `lfs-pointers`，依赖清单 `restored-assets.json`。不是新付费资源或重新替换资产。未提交、推送、发布。

## 未测与范围限制

Windows 独立包已构建，但未完成独立程序的连续键鼠流程或性能/长时运行验收。尝试使用 computer-use 启动独立程序时返回 `Computer Use app approval timed out`，因此未记录 UI 操作通过。通过项均是实际 Windows Unity Play Mode API 检查，不能扩大为完整键鼠测试。

02/03/06 接口为清楚标示的开发边界；完整回溯、全游戏污染预算、完整圣系 A/B、Blood Mist Dash、Fallen 专属完整动作与升级转换、多敌战中精华过期，尚未在此局部原型完成。存档是原型专用槽；未声称正式全游戏存档或旧序章回归通过。

英文叙事为草稿。后续先连续手动走完 04→05、审阅明暗/镜头/战斗手感，再接区域和提升美术。

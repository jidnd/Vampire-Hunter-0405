# 04/05 v2 四项纠错验证

2026-11-08；独立 Demo 状态仍为 Testing。授权见 `Docs/03_Management/Review_Evidence/CRYPT_FOUR_FIXES_20261108.md`。本轮不改变正式系统 0/13 批准或 T01–T16 状态。

## 修复结果

1. 准备菜单开战失败时保持可见与一致暂停，装备 Burst 后重试成功才关闭菜单、锁门和恢复时间。
2. 守卫重击固定预警开始时的位置和方向，图形与命中共用半径 2.4 米/120 度扇区；前方伤害仍为 18，背后不再被全向半径误伤。
3. 闪避、血爆、药剂、再生与精华引导互斥；有效受击有 0.18 秒硬直，并中断尚未释放的动作，无资源扣除。
4. Crypt 普攻先开始 Attack 动作，再于周期的 40% 结算一次伤害与 BP（默认 0.7 秒周期、0.28 秒释放）。释放时再次核验目标、距离、视线；中断和目标离开范围不命中。

连续自动普攻允许有效技能、Dodge、WASD 和准备菜单接管，取消不重置攻击间隔，避免操作请求被连续普攻阻塞；旧攻击时钟不再重复播放一次挥击。共享控制器通过可选接口启用该时序，旧无接口章节保留原行为。源共享玩家 Prefab 和旧序章场景未改。

## 实际执行

Unity 2022.3.62f3 / WindowsEditor / URP 14.0.12 / AI Navigation 1.1.6 / D3D11，4 workers。

执行 `CryptVerification.RunAll`：重新生成场景 → 真实 Play Mode API 驱动 → 停止播放 → Windows x64 Development Build。

- 最终 `playmode.txt`：**128 项 PASS、0 FAIL，Exit=0**，包含原 v2 的 88 项回归与本轮 40 项检查。
- `build-player.txt`：**Succeeded，Errors=0，Warnings=2**，为原有 MicroAVL shadergraph 的负数 pow 警告。
- `unity-final.log`：最终完整执行日志；未发现脚本编译错误或运行时异常。前轮 `unity-delivery.log` 为过程记录。
- `05-heavy-fan.png`：实渲染重击扇区，测试还逐点核对 66 个边界顶点与命中判断，并实际验证背后无伤、前方只受一次 18 伤害。
- `05-live-combat-cleared.png`：玩家控制器实际时序普攻、血爆、守卫 AI 与仪式同时运行，无强制扣敌人血量，实际完成清房并正确提交污染和清理场地机制。

本轮新增检查覆盖失败开战/重试/重复开战、Dodge 到技能与治疗的反向互斥、受击硬直与未释放治疗中断、普攻前摇/释放/单次 BP、技能与 Dodge 接管、暂停中取消攻击、恢复无残留伤害、超距落空、守卫范围与实际伤害，以及无接口共享玩家原有攻击行为。

## 源码与恢复

主工程和隔离工程 `Assets/Crypt` 完整文件逐字节核对一致；三份共享改动脚本也与验证工程一致。`implementation-manifest.json` 保存摘要，`shared-runtime.diff` 保存共享源码差异。

- 文档前置快照：`Backups/DocsSync/20261108T195352278605`。
- 修改前 Crypt：`Backups/CryptV2_BeforeFourFixes_20261108/Assets_Crypt`。
- 共享文件修改前：本证据目录 `before/`。
- v2 原有测试记录保留在相邻 `crypt-v2-20261108`。

当前工作目录为 ZIP 展开目录，无 Git 元数据；本轮未提交、推送或发布。生成场景、Unity GUID 与本轮测试证据已收回源工程。

## 试玩与未测边界

更新后的完整 Windows 包位于 `Validation/Crypt/Builds/CryptPrototype/`，运行 `VampireHunter_Crypt.exe`，请保留同目录数据文件与 DLL。Esc → `05 / Ready` 直接测试战斗；`No Burst` 预设可复查开战失败流程；`04 / Human` 可从感染前开始。

以上为真实 Unity API 驱动行为测试与构建结果，完整 OS 键鼠连续试玩、操作手感、声音主观试听、性能和长时运行仍待验收；本轮只回归了旧无接口普攻分支，未重跑完整序章。02/03/06 连通和完整游戏形态/成长/结局仍未完成。

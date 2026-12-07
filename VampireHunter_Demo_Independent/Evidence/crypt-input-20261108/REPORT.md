# 04/05 四项输入与标记纠错

2026-11-08；授权：`Docs/03_Management/Review_Evidence/CRYPT_INPUT_FIXES_20261108.md`。对应 GDD 输入优先级、R47/R74/R78/R81、SCM S01/S02/C-02。独立原型仍为 Testing；正式系统 0/13 批准与 T01–T16 未执行状态不变。

## 实现结果

1. **鼠标接管自动普攻**：Crypt 在共享移动器启动下一次自动攻击前处理世界点击。点击地面取消当前普攻并建立导航路径，点击另一敌人切换目标；旧未释放命中作废，已释放伤害保留，不重置普攻间隔。射线目标优先级仍为有效敌人、明确交互对象、地面；HUD、治疗等受保护状态继续阻挡。
2. **方向与 Q 同帧**：每帧只采样一次输入，显式施法/治疗先于移动分支；有效 Q 启动原有施法并停步，不再因 WASD 取消普攻后提前返回而丢失。输入仍由共享移动器执行移动/闪避，未加输入队列。无接口旧章节继续读取原 Unity Input。
3. **HUD 阻挡瞄准**：Q 与世界点击复用逻辑 HUD 区域和 EventSystem UI 检查，顶部、底部资源栏及右侧目标面板不透射施法；阻挡时没有前摇标记、费用或冷却。
4. **瞄准标记生命周期**：持有 `AimTelegraph` 返回对象；正常释放、受击、死亡、重试、预设重置和章节销毁时立即停用再销毁。已经释放的血爆效果/伤害不被回滚。

新增 `CryptInputFrame` 和可选 `IDemoInputHooks`，将正常 Unity Input 采样与处理分开。仅 Editor 构建中存在输入帧注入入口；Windows 包使用正常的 Unity Input。未修改技能冷却 HUD、选中目标外观、伤害/污染/技能费用/动作时长或三项视觉重点。

## 真实验证

Unity 2022.3.62f3 / WindowsEditor / URP 14.0.12 / AI Navigation 1.1.6 / D3D11，4 workers。执行 `CryptVerification.RunAll`：重建场景 → 真实 Play Mode → Windows x64 Development Build。

- `playmode.txt`：**217 PASS、0 FAIL、Exit=0**，原有 181 项回归加 36 项本轮组合与生命周期检查。
- `build-player.txt`：**Succeeded，Errors=0，Warnings=2**。既有 MicroAVL shadergraph 的负数 pow 提示，未发现脚本编译错误或运行时异常。
- `unity-delivery.log`：完整执行日志；`shared-runtime.diff` / `implementation-manifest.json`：修改前后差异与摘要。

新增输入测试不是单独调用 TryBurst/SelectEnemy 替代组合：Editor 将指定输入帧送入与实际采样相同的 Chapter.Update 路径，共享移动器也读取该帧的方向/闪避；世界点击和 Q 实际经过相机屏幕射线、碰撞、目标选择、NavMesh 路径/位移、动作时钟及费用结算。

覆盖：普攻前摇鼠标撤退及实际位移/无旧伤害、恢复期撤退保留已结算伤害、鼠标切换新目标且不重置攻击间隔、WASD+Q、WASD 单独移动、方向+Space、Q+Space 单一动作优先级、三个 HUD 区域和 EventSystem 阻挡、返回世界地面后施法、释放标记清理但效果保留、受击后立即清标/再施法唯一标记、重试/死亡/预设清理及无旧释放、治疗引导不可主动取消、Esc 暂停与恢复。旧无接口共享玩家的原有攻击分支也保留在回归中。

测试使用 Evidence 下独立 test-saves，没有模拟操作系统键盘/鼠标，也未完成真人连续试玩。原 181 项局部规则/视觉检查继续执行；本轮没有重做整套视觉前后对照或性能采样。既有画面对照仍见 `crypt-visual-20261108`。

## 文件与恢复

主工程与隔离验证工程 `Assets/Crypt` 和两份共享改动脚本逐字节一致；生成场景、资源与 Unity GUID 已收回主工程。改动共享文件：`DemoMovement.cs`、`DemoChapterHooks.cs`；原共享玩家 Prefab、旧序章场景、其余角色运动/火把资源本轮未改。当前目录没有 Git 元数据，未提交、推送或发布。

修改前 Crypt：`Backups/CryptV2_BeforeInputFixes_20261108/Assets_Crypt`；共享源码修改前在本目录 `before/`。文档前置快照：`Backups/DocsSync/20261108T214721112096`。

更新 Windows 完整包：`Validation/Crypt/Builds/CryptPrototype/`，运行 `VampireHunter_Crypt.exe` 并保留数据目录和 DLL。Esc → `05 / Ready` 可直测；`04 / Human` 从感染前开始。建议人工重点验收持续普攻时鼠标撤退/换目标、移动同时 Q、HUD 上 Q 和受击打断。完整 OS 键鼠、全序章/A/B 示例回归、各分辨率 UI 与独立包长期性能仍待测。

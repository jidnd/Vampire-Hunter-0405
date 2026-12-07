# 04/05 物体可见性与守卫小幅调难

日期：2026-12-07，Asia/Taipei。状态：Testing。

## 结果

修复原相机将遮挡物淡到零，以及入口、NPC、石棺和碎石直接隐藏的问题。现在仅在真实挡住角色时部分淡化，最低保留45%不透明度；缩小遮挡包围盒余量，附近没有遮挡的物体保持100%不透明。镜头侧移和抬高对实体柱子/物件做碰撞约束，过场隐藏标记由持有者负责释放。

## 小幅调难

守卫生命120→150；持盾追击1.25→1.4m/s、破盾追击1.65→1.8m/s；重击恢复1.4→1.25s。重击伤害仍18，前摇仍0.9s，破盾窗口仍7s；玩家伤害、血爆消耗/污染、药水和存档规则不变。

## 攻击声音

蓄力是GuardianBreath / GuardianGrunt，即喘息和低吼；挥击是Swish10武器破风音；打中与格挡分别使用身体受击和金属碰撞。它们来自前次补齐的CC0音效，本轮核对映射，没有替换音频和音量。

## 验证方式

Unity2022.3.62f3、URP14.0.12、Windows D3D11 / RTX5060 Laptop。真实控制器、物理、相机、材质、导航和守卫AI，脚本提供操作帧，各轮使用隔离存档。图片是实际运行相机Render，不含HUD；不是效果合成图，也不代表完整原生键鼠试玩。

## 战斗记录

最初只追近、连续普攻且不闪避的旧脚本在加强后失败，原始结果保留在four-repairs-regression。之后为同一实际AI回归加入正常侧向闪避，记录镜头角度、攻击朝向、距离和真实命中。Editor和最终Player均获胜：2次付费血爆、3次闪避、9次攻击输入，剩HP34。未调弱伤害、关闭AI或用直接扣血替代战斗；该记录只证明玩法可完成，主观难度待玩家体验。

## 文件保护

修改前备份Backups/CryptVisibilityBalance_20261207/manifest.json（1618文件），文档快照Backups/DocsSync/20261207T165456126448。生产改动仅3个Crypt相机脚本和CryptElite；2个旧回归脚本更新了参数断言/正常闪避，新增2个验证及构建脚本和meta。原场景、627个Art文件、音频库/素材、共享战斗模块、Packages、ProjectSettings及CryptBuildProfile.cs摘要均不变。遵守用户此前“不用修改”，未更改构建校验覆盖场景列表的行为。

## 当前版本入口

Builds/CryptVisibilityBalance_20261207/Play_From04.cmd。使用本包独立PlayFrom04Save；旧包和其他存档目录未动。请用新启动器体验，旧包没有本轮修改。

## 复现与原始证据

Editor执行CryptVisibilityBalancePass.Run或RunTraversal；构建执行BuildPlayerBatch。实际Windows包参数依次为--crypt-review-four-repairs、--crypt-review-visibility-balance、--crypt-review-functional-fixes、--crypt-review-audio，参数后给独立输出目录。verification.txt、player.log、combat-trace.txt和final-version-sha256.json均保留在本目录。

## 验证边界

Demo保持Testing，正式系统批准0/13，T01–T16未执行。完整原生键鼠、人类听感与难度验收、长时间性能和其他章节整合未验收。之前的出入口衔接、跨章状态、共享脚本依赖仍需整合时处理。本地没有Git元数据，没有提交、推送或发布；不宣称已经具备合并发布条件。

## 本轮验证

共399次检查（Editor130、WindowsPlayer269）通过，覆盖可见性、镜头避障、实体碰撞、E目标、出口距离、实际AI战斗、存档恢复和音效回归，运行错误0。构建成功：0错误 / 6个现有警告；原始构建日志保留。

| 检查 | 通过 | 运行错误 | 退出码 |
| --- | ---: | ---: | ---: |
| editor | 76 | 0 | 0 |
| editor-traversal | 54 | 0 | 0 |
| player | 76 | 0 | 0 |
| four-repairs-final | 54 | 0 | 0 |
| functional-regression | 75 | 0 | 0 |
| audio-regression | 64 | 0 | 0 |

## 游戏画面

![贴近符文石](player/images/near-rune.png)

![贴近石棺](player/images/near-coffin.png)

![入口塌石](player/images/near-collapsed.png)

另有受控遮挡图foreground-column-retained.png：为证明最低不透明度，暂时固定镜头并绕过避障解算器；不作为日常游玩视角。

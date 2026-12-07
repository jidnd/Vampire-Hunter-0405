from pathlib import Path
import json, re

out = Path(__file__).resolve().parent
src = out.parents[1]
root = src.parent
checks = (out/'playmode.txt').read_text(encoding='utf-8')
smoke = (out/'packaged/packaged-effects.txt').read_text(encoding='utf-8')
result = (out/'build-player-development.txt').read_text(encoding='utf-8')
assert checks.endswith('Exit=0') and '\nFAIL ' not in checks
assert '\nFAIL ' not in smoke and sum(x.startswith('PASS ') for x in smoke.splitlines()) == 12
assert result.startswith('Succeeded\nErrors=0\nWarnings=14\n')

p = out/'REPORT.txt'
s = p.read_text(encoding='utf-8').replace('构建及包内验证结果将在完成后附于此处。', '''Windows x64 Development 验证包构建成功，0 错误 / 14 警告。警告来源为未修改的水体、旧雾及 MicroAVL 等代码，诊断见 build-warnings.txt。
程序：VampireHunter_Demo_Independent/Builds/CryptVisualFixes_20261123/VampireHunter_Crypt.exe。
独立存档试玩入口：同目录 Play_From04.cmd。该 Development 验证包未覆盖 11 月 20 日正式/预览包。
独立程序实际启动：Exit=0；12 项包内检查全部通过。预警 Shader 在裁剪后仍受支持；圆/扇形填充存在；血爆、破盾、命中粒子实际发射；临时效果按时清理；运行时错误为 0。
原始结果 packaged/packaged-effects.txt，完整日志 packaged/player.log。命令见 reproduction.txt。''')
p.write_text(s, encoding='utf-8')
log = (out/'full-regression-build.log').read_text(encoding='utf-8', errors='replace')
warnings = sorted(set(x for x in log.splitlines() if re.search(r': warning CS|Shader warning in', x)))
(out/'build-warnings.txt').write_text('\n'.join(warnings)+'\n', encoding='utf-8')
build = src/'Builds/CryptVisualFixes_20261123'
(build/'Play_From04.cmd').write_bytes((root/'Validation/Crypt/Builds/CryptMasonryPreview_20261120/Play_From04.cmd').read_bytes())
(out/'reproduction.txt').write_text('''Editor executable: D:/新建文件夹 (2)/Editor/Unity.exe
Editor arguments: -batchmode -projectPath <absolute-main-project> -executeMethod CryptVisualFixVerification.PrepareAndRun -crypt-development -crypt-player-output <absolute-build-path>/VampireHunter_Crypt.exe -logFile <absolute-evidence-path>/full-regression-build.log
Player arguments: -batchmode --crypt-verify-effects <absolute-evidence-path>/packaged -logFile <absolute-evidence-path>/packaged/player.log
All paths containing spaces must be quoted. Both test modes use independent saves.
''', encoding='utf-8')

p = root/'Docs/03_Management/workflow_state.json'
state = json.loads(p.read_text(encoding='utf-8'))
state['updated_date'] = '2026-11-23'
state['next_action'] = 'Review the 2026-11-23 main-project visual-fix Development package using its Play_From04.cmd. Manual full-route keyboard/mouse testing remains pending; the 2026-11-20 Validation/Crypt packages are retained.'
state['demo_summary'] = '04/05 remains in Testing. The main project includes the 2026-11-23 particle, telegraph build-reference and visual-regression fixes. A separate Windows Development verification package passed its effects checks.'
state['environment_summary'] = 'Windows Unity 2022.3.62f3 / URP 14.0.12 / D3D11. 326 Play Mode checks passed, including nine real-AI battles, with no runtime errors. Windows Development build succeeded: 0 errors / 14 warnings from unchanged code. Twelve packaged effects checks passed. Manual full-route and long-term performance tests remain pending.'
d = state['demo_goal']
d.update(crypt_playmode='Passed326WindowsChecksIncludingNineRealAIBattles_NoRuntimeErrors',
         crypt_evidence='VampireHunter_Demo_Independent/Evidence/crypt-visual-fixes-20261123/REPORT.txt',
         crypt_scope_evidence='Docs/03_Management/Review_Evidence/CRYPT_VISUAL_FIXES_20261123.md',
         crypt_post_processing='SixCurrentVisualComponentsPersistedAndReloadChecked',
         crypt_visual_fixes_validation='Passed326PlayModeAnd12PackagedEffectsChecks',
         crypt_visual_fixes_build='VampireHunter_Demo_Independent/Builds/CryptVisualFixes_20261123/VampireHunter_Crypt.exe',
         crypt_visual_fixes_warnings='14FromUnchangedWaterFogAndThirdPartyCode',
         crypt_delivery_validation='MainProjectDevelopmentBuildAndPackagedEffectsPassed_ValidationCrypt20261120Retained')
p.write_text(json.dumps(state, ensure_ascii=False, indent=2)+'\n', encoding='utf-8')

notes = [
    (root/'README.md', '2026-11-20 最新 04/05 试玩。', '2026-11-23：主工程视觉更新的三项问题已修复，326 项回归和 12 项包内效果检查通过。新 **Development 验证包**入口为 `VampireHunter_Demo_Independent/Builds/CryptVisualFixes_20261123/Play_From04.cmd`，使用包内独立存档。[修复与验证记录](VampireHunter_Demo_Independent/Evidence/crypt-visual-fixes-20261123/REPORT.txt)。下方 11 月 20 日包保留。\n\n'),
    (root/'Docs/06_Demo_Integration/CRYPT_04_05.md', '2026-11-20 更新了', '2026-11-23：主工程已修复粒子初始化、预警着色器构建引用和视觉回归。326 项 Play Mode 检查及 12 项独立包效果检查通过；Windows Development 包构建 0 错误 / 14 条来自未修改代码的警告。[本轮修复记录](../../VampireHunter_Demo_Independent/Evidence/crypt-visual-fixes-20261123/REPORT.txt)。新包独立存档入口为 `VampireHunter_Demo_Independent/Builds/CryptVisualFixes_20261123/Play_From04.cmd`；下方 11 月 20 日隔离工程和包保留。\n\n'),
    (root/'Validation/Crypt/README.md', '用 Unity Hub 添加', '2026-11-23 的视觉修复和新 Development 验证包位于主工程 `VampireHunter_Demo_Independent`。从其 `Builds/CryptVisualFixes_20261123/Play_From04.cmd` 可用独立存档试玩。[本轮修复与验证](../../VampireHunter_Demo_Independent/Evidence/crypt-visual-fixes-20261123/REPORT.txt)。本隔离工程与下方包保留 11 月 20 日状态，尚未同步今天的视觉源码。\n\n')]
for p, marker, addition in notes:
    s = p.read_text(encoding='utf-8')
    if 'crypt-visual-fixes-20261123/REPORT.txt' not in s:
        assert marker in s
        p.write_text(s.replace(marker, addition+marker, 1), encoding='utf-8')
p = root/'Docs/03_Management/CHANGE_LOG.md'
s = p.read_text(encoding='utf-8')
if '2026-11-23 · DEMO-CRYPT-VISUAL-FIXES' not in s:
    p.write_text(s+'\n\n2026-11-23 · DEMO-CRYPT-VISUAL-FIXES：按用户“修复一下这些问题”，修复粒子 duration 配置错误，为预警材质建立持久化场景依赖并增加构建前检查，同步六组件后处理和粒子视觉回归。新增错误监测暴露批处理故事面板截图错误，现仅在批处理模式跳过截图。326 项 Play Mode 检查及九场 AI 战斗通过且运行时错误为 0；Windows Development 包构建成功（0 错误 / 14 条来自未修改代码的警告），12 项实际包内效果检查通过。场景仅增加材质引用，未重建地图或覆盖 11 月 20 日隔离包。记录 VampireHunter_Demo_Independent/Evidence/crypt-visual-fixes-20261123/REPORT.txt；恢复 Backups/CryptVisualFixes_20261123。完整人工路线和长期性能未测，Testing、正式 0/13 批准及 T01–T16 状态保持不变。\n', encoding='utf-8')
print('Finalized repair record, separate-save launcher and project documentation.')

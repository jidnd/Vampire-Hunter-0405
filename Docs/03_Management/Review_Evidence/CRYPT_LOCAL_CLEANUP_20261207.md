# 本地缓存与旧试玩包清理记录

日期：2026-12-07（Asia/Taipei）。用户在上一轮明确提出可清理缓存和旧试玩包约20.6GiB后，回复“删了”；本轮按该范围执行，没有扩展为删除源资源。

已确认Unity与游戏进程关闭、目标绝对路径均在指定独立Demo内且不含重解析点，然后使用PowerShell原生LiteralPath删除Library及明确列出的14个旧Builds子目录。保留最新CryptVisibilityBalance_20261207完整包。删除15个目录，文件逻辑大小22,107,638,814字节，约20.589GiB。

旧音效包CryptAudio_20261207/PlayFrom04Save中的4个文件复制到Backups/CryptCleanup_20261207_174107/SavedProgress/，逐个SHA-256核对后才删除旧包。最新包原有存档保持。Assets、Packages、ProjectSettings及最新包共5592文件删除前后SHA-256一致。

证据保留：同一备份目录下targets-before.json、saved-progress-sha256.json、protected-files-sha256.json、result.json。文档修改前快照Backups/DocsSync/20261207T174016948845。

没有删除Evidence、原有Backups、Docs、源码、美术或音效；Logs/UserSettings等小目录也未扩大清理。历史报告和构建路径作为记录保留，但对应旧二进制包已经按用户要求清理；当前可试玩入口为VampireHunter_Demo_Independent/Builds/CryptVisibilityBalance_20261207/Play_From04.cmd。

本次为文件清理和摘要核验，没有运行新的Unity功能测试；下次启动Unity需要重新导入缓存。原有399次功能检查属于清理前、且当前源码和最新版二进制摘要未变。Demo仍Testing，正式批准0/13、T01–T16不变。没有提交、推送或发布。

清理后更新章节交付文档：新增当前试玩入口，把7处已删除旧包的超链接改为标明已清理的历史路径，保留旧报告链接，避免失效入口。

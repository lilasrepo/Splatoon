# Splatoon（繁中服移植版）

在遊戲畫面上繪製自訂的標記、範圍與文字，讓重要的物件和機制更容易看清楚。

這是 [PunishXIV/Splatoon](https://github.com/PunishXIV/Splatoon) 的非官方移植版，供繁體中文版 FFXIV 使用。所有插件的安裝方式和說明請看[插件總覽](https://github.com/lilasrepo/DalamudPlugins#readme)。

## 功能

- 標記數量不限，可以分組管理
- 可標示地點、角色、物件與技能範圍
- 可匯入別人分享的標記與腳本

## 安裝

1. 在遊戲內輸入 `/xlsettings`，切到「實驗性功能」分頁。
2. 在「自訂插件存放庫」貼上下面的網址，按 **+**，再儲存。

   ```
   https://raw.githubusercontent.com/lilasrepo/DalamudPlugins/main/pluginmaster.json
   ```

3. 輸入 `/xlplugins`，搜尋 **Splatoon** 並安裝。

## 使用方式

輸入 `/splatoon` 開啟設定，自己建立標記，或匯入現成的標記。插件本身不附帶任何標記。

| 指令 | 說明 |
|---|---|
| `/splatoon` | 開啟設定 |
| `/splatoon enable <名稱>` | 啟用指定的標記組 |
| `/splatoon disable <名稱>` | 停用指定的標記組 |
| `/splatoon toggle <名稱>` | 切換指定的標記組 |
| `/sf <文字>` | 標示名稱含有這段文字的物件 |

## 繁中版差異

- 介面語言要在插件自己的設定裡選，不會跟著 Dalamud 切換：選「ChineseTraditional」。

## 問題回報

請到 [DalamudPlugins 的 Issues](https://github.com/lilasrepo/DalamudPlugins/issues) 回報，**不要回報給原作者**。

## 原作者與授權

- 原作者：NightmareXIV
- 原始 repo：[PunishXIV/Splatoon](https://github.com/PunishXIV/Splatoon)
- 授權依原始 repo 為準，著作權屬於原作者。
- 使用第三方插件可能違反遊戲規範，請自行評估並承擔風險。

---

**English**: Unofficial port of [PunishXIV/Splatoon](https://github.com/PunishXIV/Splatoon) for the Traditional Chinese FFXIV client. All original work belongs to its authors. Please report problems with this port [here](https://github.com/lilasrepo/DalamudPlugins/issues), not to the original authors.

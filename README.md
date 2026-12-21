# 整理房間 RoomSorter

一款放鬆的分類小遊戲：房間裡堆滿東西，點一下，它就自己飛進對應的箱子。箱子裝滿就收走、換下一箱，把房間清空就過關。

- **不會輸**：沒有時間限制、沒有步數限制。
- **不會卡死**：點到目前沒有箱子的東西，它會先放進「暫存籃」。暫存籃沒有上限，對應的箱子一出現，籃子裡的東西就自己飛過去。
- 目前有三個房間：小房間、書房、大掃除。

線上玩：<https://yuuta-tsubasa.studio/RoomSorter/>（合併到 main 後才會上線）

## 專案結構

| 專案 | 內容 |
| --- | --- |
| `RoomSorter.Core` | 遊戲規則（不可變的 `RoomState`，每次點擊回傳新狀態與事件）、關卡、Reactive 小工具、動畫時間軸與畫面繪製（只透過 `ICanvas`） |
| `RoomSorter.Core.Tests` | MSTest 測試：規則、關卡、「任何點擊順序都能清空」、動畫時間軸、畫面 |
| `RoomSorter.Web` | NetWasm 瀏覽器版，用 Canvas 2D 實作 `ICanvas` |
| `RoomSorter.Desktop` | SDL3 桌面版（開發用；物品先用色塊代替圖示） |

## 建置與測試

需要 .NET 11 SDK。

```powershell
dotnet test --project RoomSorter.Core.Tests
dotnet publish RoomSorter.Web -c Release -p:NetWasmPublishTarget=browser -o publish
node tools/serve.mjs publish 5177
```

本機若在 `../Codex/Analyzers` 有 Yts.Analyzers，建置時會自動套用；CI 沒有這份分析器，只跑測試與建置。

推到 `main` 後，GitHub Actions 會發布到 GitHub Pages。

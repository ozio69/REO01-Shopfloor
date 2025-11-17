# FIA01_ShopFloor_LocalController

## 專案簡介
FIA01_ShopFloor_LocalController 是一個用於管理和控制生產車間工作站的應用程式。該應用程式使用 .NET Framework 4.7.2 開發，並包含多個工作站類別，用於處理不同類型的數據和任務。

## 主要類別和功能

### Program.cs
應用程式進入點。

### Models/WorkStation.cs
抽象基底類別，定義所有工作站共用介面與生命週期（啟動、停止、資料採集、儲存、上傳、關閉等）。

### Models/CSVWorkStation.cs
繼承自 `WorkStation`，以 CSV 檔案為資料來源的工作站基底類別。

### Models/SocketWorkStation.cs
繼承自 `WorkStation`，以 Socket 為資料來源的工作站基底類別。

### Models/WorkStations/*
- **PCBATestWorkStation**：板測站，CSV 檔案採集。
- **CellTestWorkStation**：Cell 測試站，CSV 檔案採集，靠Config.ini自動帶入工單號碼。
- **GP12WorkStation**：GP12 工作站，CSV 檔案採集。
- **UltraSonicWorkStation**：音波測試站，Socket 採集。
- **LabelPasteWorkStation**：貼標站，Socket 採集。
- **LabelCheckWorkStation**：標籤檢查站，Socket 採集。
- **FinalTestWorkStation**：成測站，Socket 採集。
- **CartonWeighingWorkStation**：整箱秤重站，CSV 檔案採集。
- **ProductWeighingWorkStation**：成品秤重站，CSV 檔案採集。
- **PalletWorkStation**：打棧板 工作站，CSV 檔案採集。
- **NGWorkStation**：NG品記錄，CSV 檔案採集。

## 安裝與使用

### 系統需求
- .NET Framework 4.7.2
- Visual Studio 2022

### 安裝步驟
1. 克隆此專案到本地端：
2. 使用 Visual Studio 2022 開啟專案。
3. 還原 NuGet 套件。
4. 編譯並執行專案。

## 貢獻
歡迎對本專案進行貢獻。請遵循以下步驟：
1. Fork 此專案。
2. 創建一個新的分支：`git checkout -b feature-branch`
3. 提交您的更改：`git commit -am 'Add new feature'`
4. 推送到分支：`git push origin feature-branch`
5. 創建一個 Pull Request。

## IP分配
192.168.28.33 = API正式機
192.168.28.37 = API測試機

PCBA板測機(ID 1):  192.168.28.46
Cell測試機(ID 2):  192.168.28.49
雷射焊接機(ID 3):  192.168.28.57
音波機    (ID 4):  192.168.28.60
貼標機    (ID 5):  192.168.28.61
AOI       (ID 6):  192.168.28.64
成測      (ID 7):  192.168.28.69
GP12      (ID 9):  192.168.28.78
成品秤重   (ID 11): 192.168.28.83
影像辨識  (ID 8):  192.168.28.74
連接器辨識 (ID 12): 192.168.28.98
整箱磅秤   (ID 10): 192.168.28.93
NG站	   (ID 13): 192.168.28.100
打棧板站   (ID 14): 192.168.12.109

## 版本列表
- **V1.3**
  - 新增 打棧板站
	- 
- **V0.2**
  - 將工單號碼帶入 Cell 測試機
  - 加上心跳機制

- **V0.1**
  - 專案初始化
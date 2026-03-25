# REO01_ShopFloor_LocalController

## 專案簡介
REO01_ShopFloor_LocalController 是一個用於管理和控制生產車間工作站的應用程式。該應用程式使用 .NET Framework 4.7.2 開發，並包含多個工作站類別，用於處理不同類型的數據和任務。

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
- **CellTestWorkStation**：Cell 測試，CSV 檔案採集，靠Config.ini自動帶入工單號碼。
- **ModuleCellWorkStation**：模組綁電芯，CSV 檔案採集。
- **ModuleCellIRWorkStation**：鋁排焊後，CSV 檔案採集。
- **ModulePcbaWorkStation**：大小板綁定，CSV 檔案採集。
- **PackCellIRWorkStation**：Pcba焊後量電芯，CSV 檔案採集。
- **PackModuleWorkStation**：Pack綁模組，CSV 檔案採集。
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
192.168.28.33 = API正式機 N/A
192.168.28.37 = API測試機 N/A

Cell測試  (ID 1):  10.10.128.203(無線,MIS轉址)
模組綁電芯(ID 2):  10.10.128.191(無線,MIS轉址)
鋁排焊後  (ID 3):  10.10.128.198(無線,MIS轉址)
大小板綁定(ID 4):  10.10.128.192(無線,MIS轉址)
PCBA焊後  (ID 5):  10.10.128.202(無線,MIS轉址)
PACK組裝  (ID 6):  10.10.128.149(無線,MIS轉址)
NG站	   (ID 7): 10.10.32.121(有線)

## 版本列表
- **V1.14**
  - 新增LC無法多重開啟功能<br>
  - 按下停止生產後需停等15秒才能再開始生產<br>
	
- **V1.13**
  - 修正S2、S6型別錯誤<br>
- **V1.12**
  - S2、S6各新增1台操作電腦
- **V1.11**
  - 修改hearbeat IP http://10.10.32.106:8800/api/heartbeat
- **V1.11**
  - 修正第4、5站資料header解析錯誤問題<br>
- **V1.0**
  - 專案初始化


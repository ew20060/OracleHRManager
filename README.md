Markdown
# OracleHRManager｜C# WinForms + Oracle PL/SQL 人事薪資管理系統

以 C# (.NET WinForms) 串接 Oracle 資料庫的人事薪資管理工具，實作參數化安全查詢、呼叫 Oracle PL/SQL Package Function 進行薪資異動，並於前端精準攔截資料庫 Trigger 自訂業務邏輯錯誤。

## 使用技術
- **開發語言與框架**：C#, .NET Windows Forms
- **資料庫與驅動**：Oracle Database, `Oracle.ManagedDataAccess.Core` (ODP.NET)
- **資料庫程式設計**：Oracle PL/SQL Package (`emptools`), Trigger (`TRG_CHECK_SAL`), View (`v_emp_dept10`)

## 核心功能與實務設計
1. **參數化安全查詢**：使用 `OracleParameter` 綁定變數 (`BindByName = true`) 實作員工姓名模糊搜尋，防範 SQL Injection 並兼顧 Oracle 執行計畫快取效率。
2. **串接 PL/SQL 商業邏輯**：透過 `CommandType.StoredProcedure` 呼叫 `emptools.raiseSal` Function 執行調薪，讀取回傳值（`1` 成功／`0` 查無此人）並即時刷新表格。
3. **資料庫層級防呆與例外攔截**：透過 `OracleException` 精準攔截由 `TRG_CHECK_SAL` Trigger 拋出的自訂錯誤碼（`ORA-20001` 禁止降薪），轉換為友善的 UI 警示視窗。
4. **組態與資安分離**：將資料庫連線字串抽離至外部 `appsettings.json` 並以 `.gitignore` 排除，避免敏感憑證外洩；專案內附 `appsettings.example.json` 與 `emptools_and_trigger.sql` 供環境還原。

## 執行畫面展示

### 1. 員工資料總覽
<img width="790" height="469" alt="A" src="https://github.com/user-attachments/assets/b89bd3b6-134c-4277-a65d-292db7cc9feb" />

### 2. 員工姓名模糊搜尋（OracleParameter 防注入）
<img width="555" height="325" alt="B" src="https://github.com/user-attachments/assets/a706dcd8-4c72-4f94-a6b3-18b01e98a4bd" />

### 3. 呼叫 PL/SQL Package 執行調薪（`emptools.raiseSal`）
<img width="797" height="475" alt="C" src="https://github.com/user-attachments/assets/23494752-2df8-4ab3-b70a-95cc53718072" />

### 4. 攔截 Oracle Trigger 降薪防呆（`ORA-20001`）
<img width="799" height="473" alt="D" src="https://github.com/user-attachments/assets/b71efa76-dac5-4ded-a904-2df6a4a5efbc" />

## 環境設定方式
1. 於 Oracle 資料庫執行專案內的 `OracleHRManager/emptools_and_trigger.sql` 建立 Package 與 Trigger。
2. 複製 `OracleHRManager/appsettings.example.json` 並重新命名為 `appsettings.json`，填入本機 Oracle 連線帳密即可執行。

# OrderApi 訂單管理系統

以 **ASP.NET Core Web API** 開發的訂單管理系統後端，提供商品管理、建立訂單、訂單付款等功能。
專案同時使用 **Entity Framework Core** 與 **SQL Server 預存程序（Stored Procedure）**，依照功能特性選擇合適的資料存取方式。

---

## 使用技術

| 類別 | 技術 |
|---|---|
| 後端框架 | ASP.NET Core Web API（.NET 8） |
| ORM | Entity Framework Core 8（Database First） |
| 資料庫 | Microsoft SQL Server、T-SQL、Stored Procedure |
| 查詢 | LINQ |
| API 文件 | Swagger / OpenAPI |
| 前端 | React（開發中） |

---

## 專案架構

```
OrderApi
├── Controllers   // API 進入點，負責接收請求與回傳 HTTP 狀態碼
├── Interface     // Service 介面
├── Servers       // 商業邏輯，透過 DbContext 存取資料庫
├── Dtos          // 前後端傳輸用的資料物件
├── Models        // EF Core 由資料庫產生的 Entity
└── Enums         // 訂單狀態、付款方式
```

**分層設計**：Controller → Interface → Service → DbContext → SQL Server
- Controller 只依賴介面，透過**依賴注入（DI）**取得 Service 實作
- 回傳給前端的資料一律轉成 **DTO**，不直接回傳 Entity，避免暴露不必要的欄位與循環參照

---

## 資料表關聯

```mermaid
erDiagram
    Customers ||--o{ Orders : "下單"
    Orders ||--|{ OrderDetails : "包含"
    Products ||--o{ OrderDetails : "被購買"

    Customers {
        int Id PK
        nvarchar Name
        nvarchar UserName UK
        varchar Email UK
        bit IsActive "預設 1"
        varchar Password "只存雜湊值"
    }
    Orders {
        int Id PK
        int CustomerId FK
        datetime2 OrderDate
        decimal TotalAmount
        tinyint Status "0待付款 1已付款 2已取消"
        tinyint PaymentMethod "0現金 1信用卡"
    }
    OrderDetails {
        int Id PK
        int OrderId FK
        int ProductId FK
        int Quantity
        decimal UnitPrice
    }
    Products {
        int Id PK
        nvarchar Name
        decimal Price
        int Stock
    }
```

- **UK**：唯一索引（`UserName`、`Email` 不可重複）
- **Status**：0 = 待付款、1 = 已付款、2 = 已取消
- **PaymentMethod**：0 = 現金、1 = 信用卡

📄 [資料表關聯圖（PDF，含說明）](OrderDb_資料表關聯圖.pdf)

---

## API 功能

### 商品 Products
| 方法 | 路由 | 說明 |
|---|---|---|
| GET | `/api/Products/GetAllProduct` | 取得所有商品 |
| GET | `/api/Products/GetProductById/{id}` | 依編號查詢商品 |
| GET | `/api/Products/search?name=` | 依名稱模糊搜尋，依價格排序 |
| POST | `/api/Products/AddProduct` | 新增商品 |
| PUT | `/api/Products/UpdateProduct/{id}` | 修改商品 |
| DELETE | `/api/Products/DeleteProduct/{id}` | 刪除商品 |

### 訂單 Orders
| 方法 | 路由 | 說明 |
|---|---|---|
| POST | `/api/Orders/AddOrder` | 建立訂單（EF Core） |
| POST | `/api/Orders/Payment` | 訂單付款（呼叫 Stored Procedure），Body 傳入 `orderId`、`paymentMethod` |

---

## 設計重點

### 1. EF Core 與 Stored Procedure 的分工
- **一般 CRUD、建立訂單**：使用 EF Core，開發快速、易於維護
- **訂單付款**：使用 Stored Procedure `usp_CompleteOrderPayment`，因為需要同時更新多張資料表、檢查庫存，並處理併發問題，在資料庫端一次完成較安全

### 2. 建立訂單：主檔與明細在同一個交易
透過導覽屬性將明細加入訂單，只呼叫一次 `SaveChanges()`，EF Core 會自動處理外鍵並包在同一個交易中，避免產生沒有明細的訂單。

### 3. 金額由後端計算
前端只傳入商品編號與數量，**單價一律從資料庫查詢**，總金額由後端計算，防止價格被竄改。

### 4. 付款 SP：交易、重複付款與超賣
- `BEGIN TRAN` + `TRY...CATCH`，任何步驟失敗都會 `ROLLBACK`
- `SET XACT_ABORT ON`：發生錯誤時自動回復整筆交易
- 以 `UPDATE ... WHERE Status = 0` 搭配 `@@ROWCOUNT`，防止**同一張訂單重複付款**
- 檢查庫存時使用 `WITH (UPDLOCK, HOLDLOCK)` 鎖定商品，防止多筆訂單同時購買造成**超賣**
- 以 `THROW` 回傳自訂錯誤碼，C# 端以 `catch (SqlException ex) when (ex.Number == ...)` 判斷：50001（訂單不存在或已付款）回傳 400、50002（庫存不足）回傳 409

### 5. 訂單明細保存成交單價
`OrderDetails.UnitPrice` 記錄下單當時的價格，商品之後調價也不會影響歷史訂單金額。

### 6. 客戶帳號欄位設計
- `UserName`、`Email` 建立**唯一索引**，在資料庫層級防止重複註冊
- `IsActive` 使用 `BIT NOT NULL DEFAULT 1`，對應 C# 的 `bool`
- `Password` 欄位只存放**雜湊值**（預計使用 ASP.NET Core 的 `PasswordHasher`，PBKDF2 並自動加鹽），不存明碼，回傳給前端的 DTO 也不包含此欄位

---

## 執行方式

1. 在 SQL Server 建立資料庫 `OrderDb`，並建立資料表與預存程序
2. 修改 `appsettings.json` 的連線字串：
   ```json
   "ConnectionStrings": {
     "OrderDb": "Server=localhost\\SQLEXPRESS;Database=OrderDb;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```
3. 使用 Visual Studio 開啟專案，按 F5 執行
4. 瀏覽 `https://localhost:{port}/swagger` 測試 API

---

## 開發進度

- [x] 商品 CRUD 與搜尋
- [x] 付款 Stored Procedure（含交易、鎖定、錯誤處理）
- [x] 建立訂單 API
- [x] 付款 API（C# 呼叫 Stored Procedure）
- [ ] 客戶註冊／登入（密碼雜湊）
- [ ] 前端頁面（react）
- [ ] 月銷售報表 Stored Procedure

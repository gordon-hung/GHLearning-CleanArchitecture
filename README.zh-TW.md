# ghlearning-cleanarchitecture-sample

[![GitHub Actions](https://github.com/gordon-hung/ghlearning-cleanarchitecture-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-cleanarchitecture-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-cleanarchitecture-sample) [![codecov](https://codecov.io/gh/gordon-hung/ghlearning-cleanarchitecture-sample/graph/badge.svg?token=C8QLMXHVIO)](https://codecov.io/gh/gordon-hung/ghlearning-cleanarchitecture-sample)

[English](README.md) | **繁體中文**

以 C# 實作 **Clean Architecture** 的學習專案。Clean Architecture 是一種設計模式，旨在提高應用程式的可維護性、可測試性和可擴展性。它將商業邏輯與基礎設施分離，使各層之間高度解耦，更容易進行單元測試與維護。

範例領域包含 **Users**（註冊、JWT 登入、查詢）與 **Todo items**（建立、完成、刪除、查詢），以 MediatR 的 CQRS 風格請求實作。

## 技術堆疊

- .NET 11 / ASP.NET Core Web API
- MediatR 12（驗證、記錄、追蹤的 pipeline behavior）與 FluentValidation
- Entity Framework Core + MySQL（`Microting.EntityFrameworkCore.MySql`），採 snake_case 命名慣例
- JWT Bearer 驗證、以權限為基礎的授權、BCrypt 密碼雜湊
- OpenTelemetry（OTLP、Prometheus）與健康檢查
- 測試使用 xUnit + NSubstitute

## Clean Architecture 概覽

### 核心層（Core）
- **Entities（實體）**：代表業務邏輯的核心物件。
- **Use Cases（用例）**：應用程式的業務邏輯，負責處理使用者的請求並執行相應邏輯。
- **Interfaces（介面）**：定義與服務、資料庫等外部資源的互動，用來實現依賴反轉原則（DIP）。

### 應用層（Application）
- **Services（服務）**：執行具體的業務邏輯，並透過介面與核心層的實體互動。
- **DTOs（資料傳輸物件）**：在不同層之間傳遞資料的物件，通常用於 API 層與業務邏輯層之間。

### 基礎設施層（Infrastructure）
- 實現應用程式與外部系統（資料庫、網路服務、檔案系統等）的互動。
- 通常包含資料庫實作、API 用戶端與第三方服務整合。

### 介面層（Presentation）
- 使用者介面或 API 端點，接收使用者或用戶端的請求，並轉交給應用層。

### 優點
- **解耦**：核心商業邏輯不依賴具體的基礎設施或框架。
- **可測試性**：核心層的邏輯可以單獨進行單元測試，無需理會外部資源或框架。
- **可擴展性**：可以輕鬆新增服務或修改功能，而不影響核心業務邏輯。

## 專案結構

| 專案 | 層級 | 職責 |
|---|---|---|
| `GHLearning.CleanArchitectureSample.Core` | 核心層 | 實體、領域錯誤與 Repository 介面（`IUserRepository`、`ITodoItemRepository`），不依賴任何框架。 |
| `GHLearning.CleanArchitectureSample.Application` | 應用層 | 以 MediatR command/query 實作的用例（`Users/*`、`TodoItems/*`）、驗證器與 pipeline behavior；定義 `IPasswordHasher`、`ITokenProvider`、`IUserContext` 等抽象。 |
| `GHLearning.CleanArchitectureSample.Infrastructure` | 基礎設施層 | EF Core 持久化、Repository 實作、JWT token provider、密碼雜湊、權限授權、Correlation ID。 |
| `GHLearning.CleanArchitectureSample.SharedKernel` | 共享內核 | 跨層共用的程式碼：`Result`、`Error`、`ValidationError`、追蹤標頭、`ISequentialGuidGenerator`。 |
| `GHLearning.CleanArchitectureSample.Migrations` | 基礎設施層 | EF Core `SampleContext`、實體模型與設定、Migrations 與設計階段的 `DbContext` factory。 |
| `GHLearning.CleanArchitectureSample.WebApi` | 介面層 | Controller（`Users`、`TodoItems`、`Info`）、結果過濾器、中介軟體（Correlation、Trace）、驗證設定與 `Program.cs`。 |
| `test/*` | 測試 | 應用層、基礎設施層與 Web API 的隔離測試，不需要 MySQL 伺服器。 |

總結：
- **Core** 層包含最重要、最純粹的業務邏輯。
- **Application** 層處理具體的業務流程，與 **Core** 層協作。
- **Infrastructure** 層處理所有與外部系統的互動，並實作 **Core** 或 **Application** 層所需的介面。
- **WebApi** 層處理使用者輸入，並轉交給應用層。

## 快速開始

需求：[.NET 11 SDK](https://dotnet.microsoft.com/download) 與一個 MySQL 執行個體（連線字串見 `src/GHLearning.CleanArchitectureSample.WebApi/appsettings.json` 的 `ConnectionStrings:MySql`）。

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/GHLearning.CleanArchitectureSample.WebApi
```

Web API 啟動後即可使用 Swagger UI。

## 給 AI agent

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。

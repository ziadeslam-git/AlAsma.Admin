# ERD

The database as the code defines it: `AlAsma.Admin/Models/`, `Data/AppDbContext.cs`, the three migrations in
`Data/Migrations/` and the equivalent script `Data/schema.sql`. SQL Server; three tables plus
`__EFMigrationsHistory`. Business meaning: [BRD](BRD.md); design: [TRD](TRD.md).

## Conventions

- Every table inherits `BaseEntity`: `Id` int identity PK, `CreatedAt` and `UpdatedAt` `datetime2`, set in UTC by
  `AppDbContext.SaveChangesAsync`.
- Money `decimal(18,2)`; dates `datetime2` stored in UTC.
- Foreign keys `ON DELETE NO ACTION` (`DeleteBehavior.Restrict`).
- Computed values that are never stored: `Author.ContractStatus`, `Author.DaysRemaining` (`[NotMapped]`).
- Global query filter on `Authors`: `IsDeleted = 0`.

## Diagram

```mermaid
erDiagram
    Authors ||--o{ Sales : "AuthorId (nullable)"
    Authors ||--o{ Operations : "AuthorId (nullable)"
    Authors {
        int Id PK
        nvarchar100 Name
        nvarchar100 Code UK
        nvarcharmax Password "BCrypt hash"
        nvarcharmax Role "SuperAdmin | Admin | Author"
        datetime2 ContractStart "null"
        datetime2 ContractEnd "null"
        decimal BasicFees "default 0"
        bit IsDeleted "default 0"
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }
    Sales {
        int Id PK
        nvarchar200 BookTitle
        int AuthorId FK "null"
        decimal SalePrice
        decimal BasicExpenses
        decimal TotalAmount
        int Quantity
        nvarcharmax StoreLocation
        datetime2 SaleDate "default GETUTCDATE()"
        int CreatedById "null, no FK"
        nvarchar100 CreatedByName "null"
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }
    Operations {
        int Id PK
        nvarchar255 BookTitle "null"
        int AuthorId FK "null"
        nvarchar255 OperationName
        decimal ExpenseAmount
        int Quantity
        decimal TotalAmount
        datetime2 OperationDate "default GETUTCDATE()"
        int CreatedById "null, no FK"
        nvarchar100 CreatedByName "null"
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }
```

## Authors

Every account: SuperAdmin, Admins and authors (`Models/Author.cs`).

| Column | Type | Null | Default | Notes |
| --- | --- | --- | --- | --- |
| `Id` | int identity | no | | PK |
| `Name` | nvarchar(100) | no | | |
| `Code` | nvarchar(100) | no | | Login code; unique index `IX_Authors_Code`; DTO limits input to 50 |
| `Password` | nvarchar(max) | no | | BCrypt hash, never plain text |
| `Role` | nvarchar(max) | no | | `SuperAdmin`, `Admin` or `Author` (model default `Author`) |
| `ContractStart` | datetime2 | yes | | Authors only |
| `ContractEnd` | datetime2 | yes | | Drives contract status |
| `BasicFees` | decimal(18,2) | no | 0 (`DF_Authors_BasicFees`) | Subtracted once from author net profit |
| `IsDeleted` | bit | no | 0 (`DF_Authors_IsDeleted`) | Soft delete |
| `CreatedAt`, `UpdatedAt` | datetime2 | no | | |

## Sales

One sale of one book title (`Models/Sale.cs`).

| Column | Type | Null | Default | Notes |
| --- | --- | --- | --- | --- |
| `Id` | int identity | no | | PK |
| `BookTitle` | nvarchar(200) | no | | Free text |
| `AuthorId` | int | yes | | FK → `Authors.Id`, index `IX_Sales_AuthorId`; the form requires it |
| `SalePrice` | decimal(18,2) | no | | Per copy, > 0 |
| `BasicExpenses` | decimal(18,2) | no | | Per copy, ≥ 0 |
| `TotalAmount` | decimal(18,2) | no | | `max(0, (SalePrice − BasicExpenses) × Quantity)`, written by `SaleService` |
| `Quantity` | int | no | | ≥ 1 |
| `StoreLocation` | nvarchar(max) | no | | Free text; DTO limits input to 200 |
| `SaleDate` | datetime2 | no | `GETUTCDATE()` (`DF_Sales_SaleDate`) | Not changed on edit |
| `CreatedById` | int | yes | | Who registered it; no FK |
| `CreatedByName` | nvarchar(100) | yes | | Name snapshot |
| `CreatedAt`, `UpdatedAt` | datetime2 | no | | |

## Operations

One expense, linked to an author and a book or general (`Models/Operation.cs`).

| Column | Type | Null | Default | Notes |
| --- | --- | --- | --- | --- |
| `Id` | int identity | no | | PK |
| `BookTitle` | nvarchar(255) | yes | | Empty → «نفقة عامة» in lists |
| `AuthorId` | int | yes | | FK → `Authors.Id`, index `IX_Operations_AuthorId` |
| `OperationName` | nvarchar(255) | no | | |
| `ExpenseAmount` | decimal(18,2) | no | | Per unit, ≥ 0 |
| `Quantity` | int | no | | ≥ 1 |
| `TotalAmount` | decimal(18,2) | no | | `ExpenseAmount × Quantity`, written by `OperationService` |
| `OperationDate` | datetime2 | no | `GETUTCDATE()` (`DF_Operations_OperationDate`) | Set to now on create |
| `CreatedById` | int | yes | | No FK |
| `CreatedByName` | nvarchar(100) | yes | | Name snapshot |
| `CreatedAt`, `UpdatedAt` | datetime2 | no | | |

## Relations and indexes

| Name | On | Kind |
| --- | --- | --- |
| `PK_Authors`, `PK_Sales`, `PK_Operations` | `Id` | Primary key |
| `IX_Authors_Code` | `Authors.Code` | Unique (covers soft-deleted rows too) |
| `FK_Sales_Authors_AuthorId` + `IX_Sales_AuthorId` | `Sales.AuthorId` → `Authors.Id` | Many sales per author, `NO ACTION` |
| `FK_Operations_Authors_AuthorId` + `IX_Operations_AuthorId` | `Operations.AuthorId` → `Authors.Id` | Many operations per author, `NO ACTION` |

No other indexes: searches on book, store and name run as `LIKE` scans.

## Seed data

- `Data/Seeder/SuperAdminSeeder.cs` runs at startup after migrations and creates one seeded SuperAdmin (credentials
  kept outside the repo) from the `SuperAdmin` settings section, with a BCrypt hash and `Role = SuperAdmin`.
- It does nothing when a SuperAdmin already exists; when the settings are empty or still hold placeholder values it
  logs a warning and seeds nothing.
- No other seed data: Admins and authors are created in the app.

## Migrations

| Migration | Date | Change |
| --- | --- | --- |
| `20260322222609_InitialCreate` | 2026-03-22 | `Authors`, `Sales`, `IX_Authors_Code`, `IX_Sales_AuthorId`, FK |
| `20260404032208_AddOperationsTable` | 2026-04-04 | `Operations`, `IX_Operations_AuthorId`, FK |
| `20261104221111_AddCreatedByToSalesAndOperations` | 2026-11-04 | `CreatedById`, `CreatedByName` on `Sales` and `Operations` |

- The app applies pending migrations at startup (`Program.cs:106`). Applying one to the production database is the
  owner's step.
- `Data/schema.sql` is an idempotent T-SQL script of the same schema with named defaults and the three
  `__EFMigrationsHistory` rows; a schema change updates it in the same change.
- Namespaces: the first two migrations and the snapshot use `AlAsma.Admin.Migrations`, the third
  `AlAsma.Admin.Data.Migrations`.

## Proposed (V2 store integration)

**None of this exists in the code yet.** Proposed on 2026-12-14 for the store link ([integration.md](integration.md),
[tasks/v2](tasks/v2/README.md)); each change needs the owner's approval, is one additive migration (nullable or
defaulted columns, new tables only), updates `Data/schema.sql` and this file, and is applied to production by the owner.
When a task lands, its lines move from here into the sections above.

New columns:

| Table | Column | Type | Null | Default | Notes | Task |
| --- | --- | --- | --- | --- | --- | --- |
| `Sales` | `Source` | tinyint (enum `SaleSource`: Manual = 1, Store = 2) | no | 1 | Every existing row becomes Manual; Store only from the sync worker | [V2-A02](tasks/v2/phase-02-sale-source/V2-A02-sale-source-external-ref.md) |
| `Sales` | `ExternalRef` | nvarchar(100) | yes | | The store feed's `lineKey`; unique filtered index when not null | [V2-A02](tasks/v2/phase-02-sale-source/V2-A02-sale-source-external-ref.md) |
| `Authors` | `StoreAuthorId` | int | yes | | The store's `Catalog.Author.Id`; unique filtered index when not null; the only link between the two systems | [V2-A05](tasks/v2/phase-03-author-link/V2-A05-author-store-link-column.md) |
| `Authors` | `Email` | nvarchar (length set with V2-A05 Q1) | yes | | Only if V2-A05 Q1 allows the admin to keep the store email | [V2-A05](tasks/v2/phase-03-author-link/V2-A05-author-store-link-column.md) |

New tables ([V2-A08](tasks/v2/phase-05-store-sync/V2-A08-store-sales-sync-worker.md)); both on `BaseEntity` (`Id`,
`CreatedAt`, `UpdatedAt`):

| Table | Columns | Notes |
| --- | --- | --- |
| `StoreSyncStates` | `Feed`, `Cursor`, `LastRunAt`, `LastSuccessAt`, `LastError` | One row per feed; the cursor is opaque (the store encodes it); lengths of `Feed` and `Cursor` open (V2-A08 Q2) |
| `StoreSyncUnmapped` | `LineKey` (unique), `StoreAuthorId`, `AuthorName`, `BookTitle`, `Quantity`, `UnitPrice`, `SaleDate`, `FirstSeenAt` | Store lines whose author is not linked yet; moved into `Sales` on the next run after SuperAdmin links the author |

New indexes:

| Name (proposed) | On | Kind |
| --- | --- | --- |
| unique filtered index | `Sales.ExternalRef` | Unique where `ExternalRef IS NOT NULL` |
| unique filtered index | `Authors.StoreAuthorId` | Unique where `StoreAuthorId IS NOT NULL` (covers soft-deleted rows, as `IX_Authors_Code` does) |
| unique index | `StoreSyncUnmapped.LineKey` | Unique |

```mermaid
erDiagram
    Authors ||--o{ Sales : "AuthorId (nullable)"
    Authors {
        int StoreAuthorId "PROPOSED, null, unique when set"
        nvarchar Email "PROPOSED, only if V2-A05 Q1 allows"
    }
    Sales {
        tinyint Source "PROPOSED, default 1 Manual, 2 Store"
        nvarchar100 ExternalRef "PROPOSED, null, unique when set"
    }
    StoreSyncStates {
        int Id PK
        nvarchar Feed "PROPOSED"
        nvarchar Cursor "PROPOSED"
        datetime2 LastRunAt
        datetime2 LastSuccessAt
        nvarchar LastError
    }
    StoreSyncUnmapped {
        int Id PK
        nvarchar100 LineKey UK
        int StoreAuthorId
        nvarchar AuthorName
        nvarchar200 BookTitle
        int Quantity
        decimal UnitPrice
        datetime2 SaleDate
        datetime2 FirstSeenAt
    }
```

`StoreSyncUnmapped.StoreAuthorId` points to the store, not to `Authors.Id`: no foreign key. The mermaid types
without a length follow the [Contract](integration.md#contract) field types and are set in the task.

## Differences from the Notion ERD page

- Notion: `Sale.AuthorId` required; code: nullable since the first migration.
- Notion: `TotalAmount = SalePrice × Quantity − BasicExpenses`; code: per-copy expenses with a floor of 0.
- Notion has no `Operations` table and no `CreatedById`/`CreatedByName`.
- Notion: `SaleDate` default set in C#; code: database default `GETUTCDATE()`.

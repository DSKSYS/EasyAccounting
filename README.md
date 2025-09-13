# EasyAccounting - expanded scaffold

This archive contains an expanded Clean Architecture scaffold for EasyAccounting (.NET 9, Dapper).
It includes entities, DTOs, repository interfaces and repository templates for all detected tables.

Projects:
- src/EasyAccounting.API
- src/EasyAccounting.Application
- src/EasyAccounting.Domain
- src/EasyAccounting.Infrastructure
- src/EasyAccounting.CrossCutting
- src/EasyAccounting.SharedKernel

Database script (copied from upload): database_createtable.sql

Notes:
- Repository templates include TODO placeholders for actual INSERT/UPDATE SQL for many tables.
- Voucher repository is fully implemented to insert header + details within a transaction.
- Update SQL strings to match your exact schema if names differ (e.g. table/column names).

To build:
1. Ensure .NET 9 SDK is installed.
2. Open solution `EasyAccounting.sln` in Visual Studio 2022+ or use `dotnet build`.
3. Update `appsettings.json` connection string and secrets.
4. Run your SQL script to create database objects.

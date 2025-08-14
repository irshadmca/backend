# InsuranceBroker Backend (Clean Architecture)

This is a minimal, runnable starter using Clean Architecture:
- Domain
- Application
- Infrastructure
- API

It uses EF Core InMemory for quick run, and JWT auth with a demo user.
You can swap the InMemory provider for SQL Server later.

## Quick start
```bash
cd backend/src/InsuranceBroker.API
dotnet restore
dotnet run
```
API will start on http://localhost:5100 by default (can vary).

## Demo credentials
- username: admin@demo.com
- password: Pass@123

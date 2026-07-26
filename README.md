# TaskManager-Backend

A robust backend platform for Task Manager, built with .NET 8.0 and following clean architecture principles.

## Project Structure

```text
TaskManager.sln
│
├── Src/
│   ├── TaskManager.Api/
│   │   ├── AppMetaData/
│   │   ├── Controllers/
│   │   ├── MiddleWare/
│   │   ├── Validators/
│   │   ├── appsettings.json
│   │   └── Program.cs
│   │
│   ├── TaskManager.Core/
│   │   ├── Common/
│   │   ├── Dtos/
│   │   ├── Entites/
│   │   ├── Enums/
│   │   ├── Interfaces/
│   │   └── Validators/
│   │
│   └── TaskManager.Infrastructure/
│       ├── Data/
│       ├── Migrations/
│       ├── Repositories/
│       ├── Services/
│       └── DependencyInjection.cs
│
└── Test/

```

## Layer Descriptions

* **TaskManager.Api:** Presentation layer containing controllers, routing metadata, middleware, and API validators.
* **TaskManager.Core:** Domain layer with business entities, records/DTOs, common utilities (Result pattern), enums, domain interfaces, and validation rules.
* **TaskManager.Infrastructure:** Infrastructure layer handling database contexts, migrations, data repositories, business services, and dependency injection configurations.

---

## 🛠️ API Endpoints Summary

### 1. Projects

* **Get All Projects:** `GET /api/v1/Projects`
* **Get Project By ID:** `GET /api/v1/Projects/{id}`
* **Create Project:** `POST /api/v1/Projects/Create`
* **Update Project:** `PUT /api/v1/Projects/Update/{id}`
* **Delete Project:** `DELETE /api/v1/Projects/{id}`

### 2. Task Items

* **Get All Tasks:** `GET /api/v1/Tasks`
* **Get Task By ID:** `GET /api/v1/Tasks/{id}`
* **Create Task:** `POST /api/v1/Tasks/create item`
* **Update Task:** `PUT /api/v1/Tasks/Update/{id}`
* **Delete Task:** `DELETE /api/v1/Tasks/{id}`
* **Get Tasks By Project ID:** `GET /api/v1/Tasks/project/{projectId}`
* **Filter Tasks By Status:** `GET /api/v1/Tasks/status/{status}`
* **Update Task Status (Toggle):** `PATCH /api/v1/Tasks/UpdateStatus/{id}`

---

## ⚙️ How to Run the Project Locally

### Prerequisites

* [.NET SDK](https://dotnet.microsoft.com/)
* SQL Server / LocalDB

### Steps:

1. **Clone the repository:**
```bash
git clone https://github.com/KhaledGhazy1233/TaskManager-Backend.git
cd TaskManager-Backend

```


2. **Configure Connection String:**
Update `appsettings.json` inside `TaskManager.Api` with your SQL Server connection details.
3. **Apply Migrations & Run:**
```dotnetcli
dotnet ef database update --project Src/TaskManager.Infrastructure --startup-project Src/TaskManager.Api
dotnet run --project Src/TaskManager.Api/TaskManager.Api.csproj

```

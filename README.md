# CodeScope

**A C# Code Analysis Platform powered by Roslyn, ASP.NET Core, and Blazor.**

CodeScope is a software analysis platform designed to inspect C# source code, identify its internal structure, detect dependencies between types, and visualize analysis results through a web interface.

The project combines the power of the **Roslyn Compiler Platform** with **Clean Architecture**, **ASP.NET Core Web API**, **Entity Framework Core**, and **Blazor**.

---

## Overview

CodeScope analyzes C# source code and extracts structural and dependency information.

It uses Microsoft's Roslyn APIs to parse source code, inspect syntax trees, and perform semantic analysis.

The extracted information is returned as structured analysis results, which can be stored in a SQL Server database and explored through the Blazor frontend.

## Features

### C# Source Code Analysis

- Class and interface detection
- Method and constructor analysis
- Field and property detection
- Inheritance and interface implementation detection
- Dependency detection
- Enum, struct, and record analysis
- Attribute and generic parameter detection
- Indexer detection
- Delegate detection
- Extension method detection
- Nested type detection
- Async method and await expression analysis

### Dependency Analysis

CodeScope identifies dependencies between types, including:

- Field dependencies
- Property dependencies
- Constructor dependencies
- Method parameter dependencies
- Method return type dependencies
- Local variable dependencies
- Object creation dependencies

### Web API

The ASP.NET Core Web API provides endpoints for:

- Analyzing C# source code
- Retrieving analysis history
- Retrieving detailed analysis results
- Deleting saved analyses
- Retrieving paginated and filtered analysis history

### Blazor Frontend

The Blazor application provides a web interface for interacting with the analysis platform.

Current functionality includes:

- Dashboard
- Source code analysis
- Analysis history
- Analysis details
- Structured analysis result visualization
- Dependency and relationship visualization
- Raw JSON result inspection

### Data Persistence

- SQL Server integration
- Entity Framework Core
- Code First migrations
- Repository pattern
- Persistent analysis history
- Pagination, filtering, and sorting

---

## Technology Stack

| Category | Technologies |
|---|---|
| Language | C# |
| Framework | .NET 10 |
| Compiler Platform | Microsoft Roslyn |
| Backend | ASP.NET Core Web API |
| Frontend | Blazor Web App |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| API Documentation | Swagger / OpenAPI |
| Testing | xUnit |
| Architecture | Clean Architecture |

---

## Architecture

CodeScope follows Clean Architecture principles to separate business logic, infrastructure, analysis functionality, and presentation.

```text
CodeScope
│
├── CodeScope.Analyzer
│   ├── Abstractions
│   ├── Models
│   └── Services
│
├── CodeScope.Application
│   ├── Abstractions
│   ├── Models
│   └── Services
│
├── CodeScope.Domain
│   └── Entities
│
├── CodeScope.Infrastructure
│   ├── Persistence
│   └── Repositories
│
├── CodeScope.WebAPI
│   ├── Controllers
│   ├── Mapping
│   └── Models
│
├── CodeScope.Blazor
│   ├── Components
│   ├── Pages
│   └── Services
│
└── CodeScope.Tests
    └── Analyzer
```

### Project Responsibilities

| Project | Responsibility |
|---|---|
| `CodeScope.Analyzer` | Roslyn-based source code analysis |
| `CodeScope.Application` | Application services and abstractions |
| `CodeScope.Domain` | Core domain entities |
| `CodeScope.Infrastructure` | Database access and repositories |
| `CodeScope.WebAPI` | REST API and HTTP endpoints |
| `CodeScope.Blazor` | User interface |
| `CodeScope.Tests` | Automated unit tests |

The Blazor frontend communicates with the Web API through HTTP requests.

---

## API Endpoints

Base route: `/api/Analysis`

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/Analysis` | Analyze source code |
| GET | `/api/Analysis` | Retrieve analysis history |
| GET | `/api/Analysis/{id}` | Retrieve analysis details |
| DELETE | `/api/Analysis/{id}` | Delete an analysis |
| GET | `/api/Analysis/paged` | Retrieve paginated analysis history |

### Example: Analyze Source Code

**Request**

```http
POST /api/Analysis
Content-Type: application/json
```

```json
{
  "sourceCode": "public class Example { public void Run() { } }"
}
```

The API returns a structured analysis result containing detected types, methods, dependencies, relationships, and other code information.

---

## Getting Started

### Prerequisites

Make sure you have installed:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Visual Studio 2026](https://visualstudio.microsoft.com/) or another compatible .NET IDE
- Microsoft SQL Server
- SQL Server Management Studio (optional)

### 1. Clone the Repository

```bash
git clone https://github.com/alexander-mehandzhiyski/CodeScope.git
cd CodeScope
```

### 2. Configure the Database Connection

CodeScope uses SQL Server and Entity Framework Core.

The Web API reads its database connection string from configuration using the `DefaultConnection` key.

Configure it through .NET User Secrets:

```bash
dotnet user-secrets init --project CodeScope.WebAPI
```

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_CONNECTION_STRING" --project CodeScope.WebAPI
```

Do not commit connection strings, passwords, API keys, or other sensitive configuration values to source control.

For EF Core design-time operations, configure the environment variable:

```text
ConnectionStrings__DefaultConnection
```

The database connection must be configured before running migrations.

### 3. Apply Database Migrations

From the solution directory, run:

```bash
dotnet ef database update --project CodeScope.Infrastructure --startup-project CodeScope.WebAPI
```

### 4. Configure the Blazor API URL

Open:

```text
CodeScope.Blazor/Program.cs
```

Update the API base address to match the URL where your Web API is running:

```csharp
builder.Services.AddHttpClient("CodeScopeAPI", client =>
{
    client.BaseAddress = new Uri("https://localhost:7064/");
});
```

The URL above is an example development address. Adjust it to your actual API launch URL.

### 5. Run the Applications

Start both projects:

- `CodeScope.WebAPI`
- `CodeScope.Blazor`

In Visual Studio, configure both projects as startup projects.

Alternatively, run them in separate terminals:

```bash
dotnet run --project CodeScope.WebAPI
```

```bash
dotnet run --project CodeScope.Blazor
```

The Blazor application will communicate with the running Web API.

---

## Testing

CodeScope includes an xUnit test project:

```text
CodeScope.Tests
```

Run the tests using:

```bash
dotnet test
```

---

## Roadmap

Planned improvements and future development:

- Interactive dependency graph using Cytoscape.js
- Additional frontend visualizations
- SemanticModel caching and further analyzer optimizations
- Performance benchmarking
- Expanded integration and UI testing
- Docker and Docker Compose support
- Deployment and production configuration

---

## Project Goals

CodeScope is designed to explore practical applications of compiler platforms and modern .NET development.

The project focuses on:

- Understanding C# code through Roslyn
- Identifying dependencies and relationships between types
- Applying Clean Architecture principles
- Building RESTful APIs
- Working with relational databases and Entity Framework Core
- Creating interactive web applications with Blazor
- Writing maintainable and testable software

---

## License

No license has been specified yet.

If you intend to allow others to use, modify, and distribute this project, consider adding an appropriate open-source license.

---

**Built with C# and Microsoft Roslyn.**

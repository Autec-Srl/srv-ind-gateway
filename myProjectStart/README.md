# AutecProjectStart

> Enterprise MVC solution by AUTEC with role-based access control, multi-language support, and Active Directory integration.

##### Language and Tools
![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-10.0-239120?logo=csharp&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-10.0-512BD4?logo=dotnet&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/EF%20Core-10.0.3-512BD4?logo=dotnet&logoColor=white)
![ASP.NET MVC 5](https://img.shields.io/badge/ASP.NET%20MVC-5.3.0-512BD4?logo=dotnet&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-latest-CC2927?logo=microsoftsqlserver&logoColor=white)
![Bootstrap 5](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap&logoColor=white)
![jQuery](https://img.shields.io/badge/jQuery-3.7.1-0769AD?logo=jquery&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-latest-2496ED?logo=docker&logoColor=white)
![JWT](https://img.shields.io/badge/JWT-Auth-000000?logo=jsonwebtokens&logoColor=white)
![NLog](https://img.shields.io/badge/NLog-6.1.1-orange)
![MailKit](https://img.shields.io/badge/MailKit-4.14.1-blue)

##### IDE Company and Author
![Static Badge](https://img.shields.io/badge/VScode%20-%202022+%20-%20%2342ADDC)
![Static Badge](https://img.shields.io/badge/Company-%20AutecSafety%20-%20%23FFC300)

##### File types used
![Static Badge](https://img.shields.io/badge/cs-239120)
![Static Badge](https://img.shields.io/badge/cshtml-512BD4)
![Static Badge](https://img.shields.io/badge/json-C3B299)
![Static Badge](https://img.shields.io/badge/sql-CC2927)
![Static Badge](https://img.shields.io/badge/css-264DE4)
![Static Badge](https://img.shields.io/badge/js-F7DF1E)
![Static Badge](https://img.shields.io/badge/xml-lime)
![Static Badge](https://img.shields.io/badge/config-grey)
![Static Badge](https://img.shields.io/badge/Dockerfile-blue)

## ✅ Introduction
Enterprise MVC solution by **AUTEC** with role-based access control, multi-language support, and Active Directory integration.

The project contains two solutions:
- **myProjectStart (Legacy)**: ASP.NET MVC 5 (.NET Framework 4.8) with Entity Framework 6, Database First with EDMX
- **myProjectStartCore (Current)**: ASP.NET Core 10 (.NET 10) with Entity Framework Core, Code First with Fluent API

Key features:
- Multi-role authorization (ADMIN, SUPERVISOR, USER)
- JWT + Windows Auth (Negotiate) authentication
- Multi-language translation system via AppText table
- Automatic audit trail on all entities
- Soft delete (records are disabled instead of deleted)
- Dynamic menus generated from database based on user roles
- Consistent UI through Display/Editor templates

## 🔌 Hardware Requirements
- Server with access to SQL Server (same database for both projects)
- Corporate network connection for Active Directory integration
- .NET 10 SDK installed
- Docker (optional, for containerized deployment)

## 🧱 Architecture
> System architecture overview

```mermaid
flowchart LR
    browser[Browser] -->|HTTPS| core[ASP.NET Core 10]
    browser -->|HTTPS| legacy[ASP.NET MVC 5]
    core -->|EF Core| db[(SQL Server)]
    legacy -->|EF 6| db
    core -->|Negotiate| ad[Active Directory]
    legacy -->|Windows Auth| ad
    core -->|SMTP| mail[Mail Server]
```

## 🧮 File Structure

```
📁 myProjectStart/
├── 📁 myProjectStart/              # Legacy Project (.NET Framework 4.8)
│   ├── 📁 App_Start/
│   ├── 📁 AppsCore/
│   ├── 📁 Controllers/
│   ├── 📁 Models/
│   ├── 📁 Services/
│   ├── 📁 ViewModels/
│   ├── 📁 Views/
│   ├── 📁 Assets/
│   ├── ⚙️ Web.config
│   ├── 🔧 packages.config
│   └──  Global.asax.cs
├── 📁 myProjectStartCore/          # Current Project (.NET 10)
│   ├── 📁 AppsCore/                # Core utilities, attributes, session, extensions
│   │   └── 📁 Attributes/          # CodeAuthorize, CodeLabel, CodeRequired, Role
│   ├── 📁 Data/                    # EF Core DbContext and IDataUpdated
│   ├── 📁 Models/                  # Entity models (Code First)
│   ├── 📁 ViewModels/              # View models for controllers
│   ├── 📁 Controllers/             # MVC controllers with role-based auth
│   │   └── 📁 Api/                 # REST API controllers
│   ├── 📁 Services/                # JWT, notifications, security, HTTP helpers
│   ├── 📁 Views/                   # Razor views (Bootstrap 5 + Remix Icons)
│   │   └── 📁 Shared/              # Layout, templates, error pages
│   ├── 📁 wwwroot/                 # Static files (CSS, images, JS)
│   ├── 📁 SQL/                     # Database seed scripts
│   ├── 📁 AppData/                 # Application data
│   ├──  Program.cs                 # Startup and DI configuration
│   ├── 🔧 appsettings.json         # Connection strings, JWT, AD config
│   └── ⚙️ nlog.config              # NLog logging configuration
├── 🐋 Dockerfile
├── 📘 README.md
└──  myProjectStart.sln
```

## 🚀 Getting Started

```bash
# Clone the repository
git clone <repo-url>

# Configure the database connection
# Edit myProjectStartCore/appsettings.json -> ConnectionStrings:DbContext

# Seed the database
# Run the script myProjectStartCore/SQL/demodata.sql on your SQL Server

# Configure JWT
# In appsettings.json, update Jwt:Key with a strong secret key (at least 32 characters)

# Run the application
cd myProjectStartCore
dotnet run
```

### Demo Credentials

| User    | Password   | Roles                       |
|---------|------------|-----------------------------|
| admin   | admin123   | ADMIN, SUPERVISOR, USER     |

### Docker

```bash
docker build -t myprojectstartcore .
docker run -p 5063:5063 myprojectstartcore
```

### Developer Guide

See `myProjectStartCore/AutecDeveloperGuide.txt` for comprehensive development rules and conventions.

## 👥 Contributors

[<img src="https://avatars.githubusercontent.com/u/194484367?size=50" width="50">](https://github.com/MatteoValandro)

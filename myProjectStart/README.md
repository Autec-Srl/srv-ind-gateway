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
![Static Badge](https://img.shields.io/badge/Visual%20Studio%20-%202022+%20-%20%235C2D91)
![Static Badge](https://img.shields.io/badge/Company-%20AutecSafety%20-%20%23FFC300)
![Static Badge](https://img.shields.io/badge/Author-%20Filippo%20Ambrosi-%20%23FF6200)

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

## ✅ Introduzione
Enterprise MVC solution by **AUTEC** con controllo accessi basato su ruoli, supporto multi-lingua e integrazione Active Directory.

Il progetto contiene due soluzioni:
- **myProjectStart (Legacy)**: ASP.NET MVC 5 (.NET Framework 4.8) con Entity Framework 6, Database First con EDMX
- **myProjectStartCore (Current)**: ASP.NET Core 10 (.NET 10) con Entity Framework Core, Code First con Fluent API

Funzionalità principali:
- Autorizzazione multi-ruolo (ADMIN, SUPERVISOR, USER)
- Autenticazione JWT + Windows Auth (Negotiate)
- Sistema di traduzione multi-lingua via tabella AppText
- Audit trail automatico su tutte le entità
- Soft delete (disabilitazione record anziché eliminazione)
- Menu dinamici generati dal database in base ai ruoli utente
- UI consistente tramite Display/Editor templates

## 🔌 Requisiti Hardware
- Server con accesso a SQL Server (stesso database per entrambi i progetti)
- Collegamento a rete aziendale per integrazione Active Directory
- .NET 10 SDK installato
- Docker (opzionale, per deploy containerizzato)

## 🧱 Architettura
> Architettura generale del sistema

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

## 🧮 Strutturazione dei file

```
📁 myProjectStart/
├── 📁 myProjectStart/              # Progetto Legacy (.NET Framework 4.8)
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
├── 📁 myProjectStartCore/          # Progetto Corrente (.NET 10)
│   ├── 📁 AppsCore/                # Core utilities, attributi, sessione, estensioni
│   │   └── 📁 Attributes/          # CodeAuthorize, CodeLabel, CodeRequired, Role
│   ├── 📁 Data/                    # EF Core DbContext e IDataUpdated
│   ├── 📁 Models/                  # Entity models (Code First)
│   ├── 📁 ViewModels/              # View models per i controller
│   ├── 📁 Controllers/             # MVC controllers con auth basata su ruoli
│   │   └── 📁 Api/                 # REST API controllers
│   ├── 📁 Services/                # JWT, notifiche, security, HTTP helpers
│   ├── 📁 Views/                   # Razor views (Bootstrap 5 + Remix Icons)
│   │   └── 📁 Shared/              # Layout, templates, pagine errore
│   ├── 📁 wwwroot/                 # File statici (CSS, immagini, JS)
│   ├── 📁 SQL/                     # Script seed database
│   ├── 📁 AppData/                 # Dati applicazione
│   ├──  Program.cs                 # Startup e configurazione DI
│   ├── 🔧 appsettings.json         # Connection strings, JWT, AD config
│   └── ⚙️ nlog.config              # Configurazione logging NLog
├── 🐋 Dockerfile
├── 📘 README.md
└──  myProjectStart.sln
```

## 🚀 Getting started

```bash
# Clona il repository
git clone <repo-url>

# Configura la connessione al database
# Modifica myProjectStartCore/appsettings.json -> ConnectionStrings:DbContext

# Seed del database
# Esegui lo script myProjectStartCore/SQL/demodata.sql sul tuo SQL Server

# Configura JWT
# In appsettings.json, aggiorna Jwt:Key con una chiave segreta (almeno 32 caratteri)

# Avvia l'applicazione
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

Vedi `myProjectStartCore/AutecDeveloperGuide.txt` per le regole e convenzioni di sviluppo complete.

## 👥 Contributors

[![Filippo Ambrosi](https://avatars.githubusercontent.com/u/181224598?size=50)](https://github.com/autecFilippo)
[![Autec Lorenzo](https://avatars.githubusercontent.com/u/147401253?size=50)](https://github.com/LorenzoAutec)

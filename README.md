# zenCRM

A Windows desktop CRM for registering clients, scanning and storing identity documents, enrolling fingerprints, and printing client records. The interface is Arabic and right-to-left.

> **Project status:** a 2021-era prototype, not an actively maintained product. It targets .NET 5, which reached end of life in May 2022, and it has no tests, CI, or release pipeline. Treat it as a reference implementation or a starting point; review the [Known limitations](#known-limitations) before using it with real data.

## Table of contents

- [Features](#features)
- [Tech stack](#tech-stack)
- [Repository layout](#repository-layout)
- [Requirements](#requirements)
- [Getting started](#getting-started)
- [Configuration](#configuration)
- [How it works](#how-it-works)
- [Data on disk](#data-on-disk)
- [Troubleshooting](#troubleshooting)
- [Known limitations](#known-limitations)
- [Contributing](#contributing)
- [License](#license)

## Features

- **Client registry** — create, edit, search, suspend, and unsuspend client records (name, mobile, telephone, fax, address, notes).
- **Arabic-aware search** — query text and client names are normalized (alef/hamza forms, `ى`→`ي`, `ة`→`ه`) so searches match common spelling variations. Results are paged ten at a time.
- **Identity document capture** — scan one or more sides of an ID with any WIA-compatible scanner, attach document type, number, and issue/expiry dates, then view the scans in an image viewer.
- **Fingerprint enrollment and lookup** — enroll three impressions of a finger through a ZKTeco-compatible reader, store the resulting template with the client, detect duplicates, and open a client by scanning a finger.
- **Printing** — render a client record (details, documents, whether a fingerprint is on file) from an HTML template and send it to the Windows print preview.
- **Local-first storage** — all client data lives in a bundled SQLite database; the app starts and works without a network connection.
- **Cloud login (optional)** — authenticate against a Django REST Framework backend (`api-token-auth/`) when a local account is not available.
- **Session handling** — single-instance enforcement, splash screen, system tray icon, and automatic logout after a configurable idle period (15 minutes by default).
- **Connection indicator** — a background check pings the internet once a minute and reports status in the UI.

## Tech stack

| Area | Choice |
| --- | --- |
| Language / runtime | C# on .NET 5 (`net5.0-windows`) |
| UI | Windows Forms with a tabbed workspace via the vendored `JacksiroKe.MdiTabCtrl` control |
| Data access | Entity Framework Core 5.0.2 with SQLite (`Microsoft.EntityFrameworkCore.Sqlite`) |
| Serialization | Newtonsoft.Json 12.0.3 |
| Templating | Nustache 1.16.0.10 (Mustache for .NET) |
| Scanning | Windows Image Acquisition (WIA 1.0) via a COM reference |
| Biometrics | ZKTeco ZKFinger SDK wrapper (`libzkfpcsharp.dll`) over the native `libzkfp.dll` |
| Printing | Rendered HTML shown in the legacy `WebBrowser` control's print preview |

## Repository layout

```text
zenCRM/
├── zenCRM.sln
├── dlls/                          # Vendored third-party assemblies
│   ├── JacksiroKe.MdiTabCtrl.dll  # Tab control used by the main window
│   └── libzkfpcsharp.dll          # Managed wrapper for the ZKTeco fingerprint SDK
└── zenCRM/
    ├── Program.cs                 # Entry point: single instance, splash, login
    ├── Master.cs                  # Main shell: sidebar, tabs, logout
    ├── AddClientForm.cs           # Add/edit client, attach IDs and fingerprint
    ├── ClientsListForm.cs         # Searchable, paged client list
    ├── ClientDetailsForm.cs       # Read-only profile, print, suspend, edit
    ├── PrintTemplates/
    │   └── ClientPrintTemplate.html
    ├── Classes/                   # Auth, client persistence, printing, idle logout
    ├── Controls/                  # Custom list items, flat button, status bar
    ├── Helpers/                   # Crypto, hashing, HTTP, device, UI utilities
    ├── Migrations/                # EF Core migrations (January 2021)
    ├── Models/                    # Client, IdImage, IdType, User, DatabaseContext
    ├── Properties/                # Settings (server address, idle timeout)
    ├── Resources/                 # Icons and images
    ├── SubForms/                  # Login, splash, settings, fingerprint, scanning
    └── zencrmdb.db                # Pre-migrated, empty SQLite database
```

## Requirements

### Software

- **Windows 10 or 11** — the project depends on WinForms, a WIA COM reference, and the legacy `WebBrowser` control, so it does not build or run on macOS or Linux.
- **Visual Studio 2019 (16.8+) with the ".NET desktop development" workload**, or the **.NET 5 SDK** for command-line builds. If the SDK is no longer installed, it can still be downloaded from the .NET archive, or the project can be retargeted to a supported framework.
- **Windows SDK / WIA 1.0 typelib** — required to resolve the `WIA.dll` COM reference at build time.

### Hardware (optional)

- A **ZKTeco-compatible fingerprint reader** supported by the ZKFinger SDK, with its vendor driver installed. The managed wrapper `libzkfpcsharp.dll` is vendored, but the native runtime (`libzkfp.dll`) is not; install the SDK that matches your reader.
- A **WIA-compatible flatbed or document scanner** for capturing ID images. Without one, clients can still be created and printed.

## Getting started

### 1. Clone

```powershell
git clone https://github.com/ru4/zenCRM.git
cd zenCRM
```

### 2. Build

Open `zenCRM.sln` in Visual Studio and build, or use the CLI from the repository root:

```powershell
dotnet restore zenCRM.sln
dotnet build zenCRM.sln -c Release
```

If the fingerprint assembly fails to load at runtime with `BadImageFormatException` or `DllNotFoundException`, build for 32-bit to match the installed ZKFinger SDK:

```powershell
dotnet build zenCRM.sln -c Release -p:PlatformTarget=x86
```

### 3. Run

From Visual Studio press <kbd>F5</kbd>, or:

```powershell
dotnet run --project zenCRM\zenCRM.csproj
```

The process working directory matters: the SQLite connection string is `Data Source=zencrmdb.db`, so the database is resolved relative to where the app starts. Running from the project directory or from the build output both work, because `zencrmdb.db` and `PrintTemplates/` are copied to the output directory.

### 4. First login

The bundled database contains no user accounts, so pick one of these options:

**Option A — demo credentials (development only).** The login form accepts `test` / `test`. This is a hard-coded bypass in `Classes/AuthClass.cs` and is not tied to any database account; remove it before any real deployment.

**Option B — sign in through the backend.** Start a Django REST Framework service that exposes `POST /api-token-auth/` and point the app at it before the first launch, either by editing `ServerAddress` in `zenCRM/Properties/Settings.settings` or in the per-user `user.config` (the Settings dialog is only available once you are logged in). The default is `http://localhost:8002/`. Successful cloud logins provision a local user automatically. See [Authentication flow](#authentication-flow) for the expected request and response.

**Option C — seed a local user.** Passwords are unsalted SHA-256 hex digests in the `Users` table. From the repository root:

```powershell
python -c "import sqlite3,hashlib,uuid; db=sqlite3.connect(r'zenCRM/zencrmdb.db'); db.execute('INSERT INTO Users (UId,Password,AccessLevel,UserName,IsSuspended,IsDeleted,Name) VALUES (?,?,?,?,0,0,?)',(str(uuid.uuid4()),hashlib.sha256(b'ChangeMe123!').hexdigest(),1,'admin','Administrator')); db.commit()"
```

Then log in with `admin` / `ChangeMe123!` and change it immediately.

> In-app server address and idle timeout settings are only reachable **after** login (gear icon in the main window), so a first-time user with no backend must use `test`/`test` or a seeded local account.

## Configuration

Settings are stored per Windows user (`.NET` `user.config`) and edited from the **Settings** dialog in the main window.

| Setting | Default | Purpose |
| --- | --- | --- |
| `ServerAddress` | `http://localhost:8002/` | Base URL of the Django REST backend. A trailing slash is expected, because the app appends `api-token-auth/`. |
| `LogoutTimeOut` | `15` | Idle minutes before the app hides the main window and returns to the login screen. |

Defaults live in `zenCRM/Properties/Settings.settings`. Scanned images are always written to `%ProgramData%\zenCRM\IdImages\`; that path is not configurable.

## How it works

### Navigation

After login, the main window presents a sidebar with:

- **Add client** — opens a new tab with the client form.
- **Clients** — opens a searchable, paginated list.
- **Fingerprint check** — scans a finger and opens the matching client.
- **Settings** — server address and idle timeout.
- **Logout** — clears the in-memory user and returns to login.

Client list and detail screens open as tabs, so several records can stay open at once.

### Data model

| Entity | Key fields |
| --- | --- |
| `Client` | `UId` (GUID string), name, normalized Arabic name, contact fields, Base64 fingerprint template, `IsSynced`, `IsSuspended`, timestamps |
| `IdImage` | `UId`, document type (national ID, passport, family card, voter card), document number, issue/expiry dates, encrypted image file name, client foreign key |
| `User` | `UId`, username, SHA-256 password hash, cloud token, access level, suspension flags |

`IsSynced`, `IsDeleted`, and `User.AccessLevel` exist in the schema but are not used for behavior in the current UI: there is no delete-client action, no role enforcement, and no active synchronization.

### Authentication flow

1. Username and password are validated locally against `Users` using the SHA-256 hash.
2. If that fails, the app posts JSON credentials to `{ServerAddress}api-token-auth/`:

   ```http
   POST /api-token-auth/ HTTP/1.1
   Content-Type: application/json

   {"username": "alice", "password": "secret"}
   ```

3. A `200 OK` response is expected to contain `{"token": "..."}`. Errors are read from DRF's `non_field_errors` array and shown in the status bar.
4. A cloud-authenticated user is cached locally with the returned token.

### Printing

`Classes/PrintClass.cs` renders `PrintTemplates/ClientPrintTemplate.html` with Nustache and displays the result in a `WebBrowser` control. It temporarily clears the Internet Explorer page header/footer registry values so the printout has no browser chrome, then opens print preview. The template is RTL Arabic and expects `client`, `ids`, and `hasFingerPrint` in its context.

### Backend and sync

Only authentication talks to the server today. `Classes/Updater.cs` contains unfinished upload/download helpers that are not called from anywhere, and `Client.AddClients` is an empty stub. Clients are marked `IsSynced = false` on every save, but nothing consumes that flag. The practical result is a single-machine, local-only CRM.

## Data on disk

| Data | Location | Notes |
| --- | --- | --- |
| Client database | `zencrmdb.db` beside the running executable / working directory | SQLite. The repository ships a pre-migrated empty database; it is listed in `.gitignore` but tracked in Git. |
| ID scans | `%ProgramData%\zenCRM\IdImages\` | AES-CBC encrypted via `Helpers/DataEncryption.cs`; file names are GUID-based. |
| Settings | `%LOCALAPPDATA%\...\user.config` | Per-user, per-version .NET settings. |

Because the database is a working file, back it up before upgrades. If it is lost or damaged, restore the bundled copy with `git checkout -- zenCRM/zencrmdb.db`. Recreating it with EF Core tooling is also possible, but the project does not reference `Microsoft.EntityFrameworkCore.Design`, so that package (version 5.0.2) must be added first; then run, from the project directory:

```powershell
dotnet tool install --global dotnet-ef --version 5.0.2
dotnet ef database update
```

The app itself never calls `Database.Migrate()` or `EnsureCreated()`, so a missing `zencrmdb.db` produces a `no such table` error at startup rather than creating a new schema.

## Troubleshooting

| Symptom | Likely cause and fix |
| --- | --- |
| Build fails resolving `WIA.dll` | The WIA COM typelib is unavailable. Build on Windows with the Windows SDK installed, or temporarily remove the `COMReference` and the scanning form if you do not need scanning. |
| `BadImageFormatException` / `DllNotFoundException` mentioning `libzkfp` | The native ZKFinger runtime is missing or the wrong bitness. Install the matching ZKFinger SDK and rebuild for `x86`. |
| `no such table: Clients` at startup | The app was started outside a directory containing `zencrmdb.db`. Run from the project or output directory, or run `dotnet ef database update`. |
| Fingerprint reader not listed | Check the vendor driver and USB connection; the reader must be supported by the ZKFinger SDK. |
| Login always fails with no backend running | Use `test`/`test` or seed a local user; the app has no registration screen. |
| Print preview is blank or unstyled | The legacy `WebBrowser` control needs the template copied next to the executable and relies on the installed MSHTML/IE print engine. |
| `.NET 5 SDK not found` | Install the .NET 5 SDK (archive builds) or retarget the project to a supported framework such as `net8.0-windows`. |

## Known limitations

- **Unsupported runtime.** .NET 5 is end of life, and the UI relies on legacy WinForms/`WebBrowser`/WIA components.
- **No tests or CI.** There is no test project and no automation in `.github/`.
- **Development backdoor.** `test`/`test` bypasses authentication entirely in `AuthClass.LoginUser`.
- **Weak credential storage.** Passwords are unsalted SHA-256 hashes; tokens are stored in plaintext in SQLite.
- **Hard-coded cryptography keys.** The AES passphrase, salt, and IV used for ID scans are compiled into `Helpers/Utilities.cs`, so the encryption protects against casual file browsing only.
- **Incomplete synchronization.** Upload/download scaffolding exists but is not wired up; `IsSynced` has no effect.
- **Unused authorization fields.** `AccessLevel` and `IsDeleted` are stored but never enforced, and clients cannot be deleted from the UI (documents and fingerprints can).
- **First cloud login bug.** For a user who exists only on the server, `CheckUserByPasswordCloud` creates the local record but returns the stale `currentUser` reference (`null`), so the first attempt reports failure; a second attempt succeeds.
- **Connectivity check requires public internet.** Status pings `www.google.com`, which may report "offline" on restricted networks even when the CRM backend is reachable.
- **Arabic-only UI.** Labels, messages, and the print template are Arabic; there is no localization layer.

## Contributing

This repository has no contributing guide or issue templates. If you extend it, a practical workflow is:

1. Fork and create a topic branch.
2. Keep changes buildable on Windows with the .NET desktop workload.
3. Remove the `test`/`test` bypass and hard-coded keys before distributing a build.
4. Describe behavior changes in the pull request, including which hardware (if any) you tested with.

## License

No license file is included in this repository, so the code is provided without explicit reuse terms. Contact the repository owner before redistributing or using it commercially.

# CpaClientManager

Client management for a CPA (certified public accountant) office, built with Orchard Core 3.0.1 on .NET 10
as a university project.

## Features
- **Client content type** with legal name, tax ID and email, edited in the Orchard admin
- **Validation** of the required fields and the email format
- **Client list** at `/clients` and a **detail page** for each client
- **Permission** `ViewClients`: only roles that have it (by default the Administrator) can open the list
- **Custom theme** with navigation and styled client pages plus a custom **home page**
- **Client Handler** that sets the content item's display text from the legal name when a client is saved

## Getting started

Requirements: .NET 10 SDK

1. Start the application:

   ```powershell
   dotnet run --project src/CpaClientManager.Web
   ```
2. Open `https://localhost:5001` and complete the Orchard setup: choose the **SaaS** recipe and **SQLite** as the database..
3. In the admin, open **Tools -> Features** and enable **CpaClientManager.Core**. This creates the Client content type through its migration.
4. Open **Design -> Themes** and set **CpaClientManager.Theme** as the current site theme.
5. Create a new client under **Content -> Content Items -> New Client**, then open `/clients`.

## Project structure

| Project | Purpose |
|---|---|
| `src/CpaClientManager.Web` | Orchard Core host application |
| `src/Modules/CpaClientManager.Core` | Custom module |
| `src/Themes/CpaClientManager.Theme` | Custom theme |

## Notes
- The database lives in `App_Data` and is not part of the repository, so every new setup starts empty.
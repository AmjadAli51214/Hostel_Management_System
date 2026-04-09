
# Hostel Management System

A simple hostel management web application built with ASP.NET Core targeting .NET 8. It provides basic CRUD operations for Students, Rooms, and Bookings and uses Entity Framework Core for data access.

## Tech stack

- .NET 8
- ASP.NET Core (Razor views / MVC)
- Entity Framework Core 7 (SQL Server provider)
- Bootstrap 5 for UI

## Features

- Manage Students (create, read, update, delete)
- Manage Rooms (create, read, update, delete)
- Manage Bookings (create, read, update, delete)
- Responsive UI using Bootstrap

## Prerequisites

- .NET 8 SDK (install from [dotnet.microsoft.com](https://dotnet.microsoft.com))
- Visual Studio 2022 (or later) with ASP.NET and web development workload, or the CLI
- SQL Server or LocalDB for the database

## Quick start

1. Clone the repository

    ```bash
    git clone <REPO_URL>
    cd HostelManagement
    ```

2. Configure the database connection

    - Open `appsettings.json` and update the `ConnectionStrings:DefaultConnection` value to point to your SQL Server instance. If you prefer not to store secrets in source control, use the Secret Manager or environment variables.

3. Apply EF Core migrations (from project root)

    ```bash
    # install tools if not installed
    dotnet tool install --global dotnet-ef
    # add and run migrations
    dotnet ef migrations add InitialCreate --project HostelManagement
    dotnet ef database update --project HostelManagement
    ```

4. Run the app

    - From the command line:

    ```bash
    dotnet run --project HostelManagement
    ```

    - Or open the solution in Visual Studio and use __Build > Rebuild Solution__ then __Debug > Start Debugging__.

    Open a browser and navigate to `https://localhost:5001` (or the URL shown in the console).

## Project structure

- `Controllers/` — request handlers for Students, Rooms, and Bookings
- `Views/` — Razor views (UI)
- `Models/` — EF Core entities and `AppDbContext`
- `Models/ViewModels/` — view models such as `BookingViewModel`
- `wwwroot/` — static assets (CSS, JS)
- `Program.cs` — app startup
- `appsettings.json` — application configuration

## UI and styling

The project uses Bootstrap for a responsive, modern look. The shared layout is in `Views/Shared/_Layout.cshtml` and site-level styles are in `wwwroot/css/site.css`.

## Common tasks

- Add a new migration:

    ```bash
    dotnet ef migrations add <Name> --project HostelManagement
    ```

- Update the database:

    ```bash
    dotnet ef database update --project HostelManagement
    ```

## Troubleshooting

- If you see namespace or type resolution issues, check that model file namespaces match the project root namespace. For example, ensure files under `HostelManagement/Models` use `namespace HostelManagement.Models`.
- Ensure EF Core tools version is compatible with packages installed; this project uses EF Core 7 packages on .NET 8 — upgrade EF packages if you prefer full alignment with the runtime.

## Contributing

Contributions are welcome. Please follow the guidelines in `CONTRIBUTING.md` if present. Keep commits focused and provide clear messages.

## Security

Do not commit secrets (connection strings, API keys). Use __dotnet user-secrets__ for local secrets or environment variables in production.

## License

This project is provided under the MIT License. Replace with your preferred license if required.

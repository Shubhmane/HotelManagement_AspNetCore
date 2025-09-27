# Hotel Management - ASP.NET Core (Starter)

This is a starter ASP.NET Core MVC project scaffold for a Hotel Management System.
It includes simple user, room, and booking models, basic cookie authentication,
and example controllers and views.

## Requirements
- .NET 8 SDK (or change target framework in csproj to net7.0/net6.0 if needed)
- SQL Server (or change to another provider in ApplicationDbContext)

## Setup
1. Update connection string in `appsettings.json` or your environment with name `DefaultConnection`.
   Example: `Server=.;Database=HotelManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true`
2. Run EF Core migrations or execute `db/init.sql` to create database and seed data.
3. `dotnet restore`
4. `dotnet run`

## Notes
- This project uses plain-text password storage for demo. **Do NOT** use plain-text passwords in production.
- For production use, integrate ASP.NET Core Identity or hash passwords with a secure algorithm.
- Add validation, error handling, and unit tests as needed.

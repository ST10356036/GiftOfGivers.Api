
GiftOfGivers.Api - Starter project
=================================

This is a starter ASP.NET Core Web API scaffold for your Gift of the Givers assignment.

Prerequisites:
- .NET 7 SDK
- SQL Server (or LocalDB) for development
- Optional: Visual Studio 2022 / VS Code

Quick start:
1. Open a terminal in the GiftOfGivers.Api folder.
2. Restore packages: dotnet restore
3. Update connection string in appsettings.json.
4. Add EF migrations:
   dotnet ef migrations add InitialCreate
   dotnet ef database update
5. Run the app:
   dotnet run
6. Use Swagger available at https://localhost:5001/swagger to explore endpoints.

Notes:
- Auth uses a simple AuthService with PasswordHasher.
- This scaffold is intentionally minimal — expand per assignment requirements.

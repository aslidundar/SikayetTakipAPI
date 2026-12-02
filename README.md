# Complaint Tracking API

A complaint management system developed with **ASP.NET Core 8 Web API**.

### Technologies
- C#, ASP.NET Core 8
- Entity Framework Core 8
- Microsoft SQL Server
- JWT Authentication
- BCrypt Password Hashing
- Swagger / OpenAPI
- HTML, CSS, JavaScript

### Features
- User registration and authentication
- Complaint creation and tracking
- Department management
- Complaint assignment and status updates
- Complaint history tracking
- Department responses
- Role-based access and protected endpoints
- Web-based user interface

### Architecture
The project follows a layered architecture:

- **Controllers:** HTTP request handling
- **Services:** Business logic
- **Repositories:** Data access
- **Models:** Entities and DTOs
- **Data:** Database context and migrations

### Project Structure
```text
SikayetTakipAPI/
├── Controllers/
├── Data/
├── Helpers/
├── Middleware/
├── Migrations/
├── Models/
├── Repositories/
├── Services/
├── wwwroot/
└── Program.cs
```

### Getting Started
1. Clone the repository.
2. Copy `SikayetTakipAPI/appsettings.example.json` to `appsettings.json`.
3. Configure your SQL Server connection string and JWT key.
4. Run `dotnet restore`.
5. Run `dotnet ef database update`.
6. Start the application with `dotnet run --project SikayetTakipAPI`.

### Security
- Sensitive configuration files are excluded from version control.
- Passwords are hashed using BCrypt.
- JWT is used for authentication.

### Purpose
Developed as a practical project to gain experience in backend development, RESTful APIs, database management, and software architecture.

**Technologies:** C# · ASP.NET Core 8 · SQL Server · Entity Framework Core

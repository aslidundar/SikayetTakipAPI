# \# Complaint Tracking API

# 

# A complaint management system developed using \*\*ASP.NET Core 8 Web API\*\*. The application provides a structured platform for managing complaints, users, departments, and complaint status updates.

# 

# \## Technologies

# 

# \- \*\*Language:\*\* C#

# \- \*\*Framework:\*\* ASP.NET Core 8 Web API

# \- \*\*Database:\*\* Microsoft SQL Server

# \- \*\*ORM:\*\* Entity Framework Core 8 (Code First)

# \- \*\*Authentication:\*\* JWT Bearer Authentication

# \- \*\*Password Hashing:\*\* BCrypt

# \- \*\*API Documentation:\*\* Swagger / OpenAPI

# \- \*\*Frontend:\*\* HTML, CSS, JavaScript

# 

# \## Features

# 

# \- User registration and authentication

# \- JWT-based authentication

# \- Password hashing with BCrypt

# \- Complaint creation and management

# \- Department management

# \- Complaint assignment and status updates

# \- Complaint status history tracking

# \- Department responses to complaints

# \- Complaint support functionality

# \- Repository and Service layer architecture

# \- Web-based user interface

# \- API documentation with Swagger

# 

# \## Project Structure

# 

# ```text

# SikayetTakipAPI/

# ├── SikayetTakipAPI/

# │   ├── Controllers/

# │   ├── Data/

# │   ├── Helpers/

# │   ├── Middleware/

# │   ├── Migrations/

# │   ├── Models/

# │   │   ├── DTOs/

# │   │   └── Entities/

# │   ├── Repositories/

# │   │   ├── Implementations/

# │   │   └── Interfaces/

# │   ├── Services/

# │   │   ├── Implementations/

# │   │   └── Interfaces/

# │   ├── wwwroot/

# │   ├── Program.cs

# │   └── SikayetTakipAPI.csproj

# └── SikayetTakipAPI.slnx

# ```

# 

# \## Getting Started

# 

# \### Prerequisites

# 

# \- .NET 8 SDK

# \- Microsoft SQL Server

# \- Visual Studio or Visual Studio Code

# 

# \### Installation

# 

# 1\. Clone the repository:

# 

# &#x20;  ```bash

# &#x20;  git clone YOUR\_REPOSITORY\_URL

# &#x20;  ```

# 

# 2\. Navigate to the project directory:

# 

# &#x20;  ```bash

# &#x20;  cd SikayetTakipAPI

# &#x20;  ```

# 

# 3\. Copy `SikayetTakipAPI/appsettings.example.json` and rename the copy to `appsettings.json`.

# 

# 4\. Configure your SQL Server connection string and JWT settings in the new `appsettings.json` file.

# 

# 5\. Restore dependencies:

# 

# &#x20;  ```bash

# &#x20;  dotnet restore

# &#x20;  ```

# 

# 6\. Apply database migrations:

# 

# &#x20;  ```bash

# &#x20;  dotnet ef database update

# &#x20;  ```

# 

# 7\. Run the application:

# 

# &#x20;  ```bash

# &#x20;  dotnet run --project SikayetTakipAPI

# &#x20;  ```

# 

# 8\. Open the Swagger interface in your browser using the URL shown in the application output, followed by `/swagger`.

# 

# \## Security

# 

# \- Real database connection strings and secret keys are excluded from version control.

# \- Developers must provide their own local configuration.

# \- Passwords are hashed using BCrypt.

# \- JWT Bearer Authentication is used for protected API endpoints.

# 

# \## Architecture

# 

# The project follows a layered architecture to separate responsibilities:

# 

# \- \*\*Controllers:\*\* Handle HTTP requests and responses.

# \- \*\*Services:\*\* Contain business logic.

# \- \*\*Repositories:\*\* Manage data access operations.

# \- \*\*Models:\*\* Define entities and data transfer objects (DTOs).

# \- \*\*Data:\*\* Contains database context and configuration.

# 

# \## Purpose

# 

# This project was developed to gain practical experience in backend development, RESTful API design, database management, authentication, and layered software architecture.

# 

# \---

# 

# \*\*Note:\*\* This project is intended for educational and development purposes.


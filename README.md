# Secure Asset Management API

A RESTful Web API for managing organizational IT assets, built with **ASP.NET Core 10**, **Entity Framework Core** and **Microsoft SQL Server**.

## Overview

Secure Asset Management API provides endpoints for creating, retrieving, updating and deleting IT asset records. The application follows a layered structure, using DTOs to separate API contracts from internal data models.

## Technologies

- C# / .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- Microsoft SQL Server 2025
- Swagger / OpenAPI
- Data Annotations

## Features

- RESTful CRUD operations for IT assets.
- SQL Server database integration using Entity Framework Core.
- Code-first database migrations.
- DTO-based request and response handling.
- Server-side input validation.
- Custom validation for purchase dates.
- Duplicate AssetTag and SerialNumber checks.
- Database-level unique indexes.
- Appropriate HTTP response codes (200, 201, 204, 400, 404, 409).

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/Assets | Retrieve all assets |
| GET | /api/Assets/{id} | Retrieve an asset by ID |
| POST | /api/Assets | Create a new asset |
| PUT | /api/Assets/{id} | Update an existing asset |
| DELETE | /api/Assets/{id} | Delete an asset |

## Architecture

SecureAssetManagement.Api
├── Controllers
├── Contracts
│   ├── Requests
│   └── Responses
├── Data
│   └── AppDbContext.cs
├── Models
├── Validations
├── Migrations
└── Program.cs

## Database

The application uses Microsoft SQL Server with Entity Framework Core.

Database schema is managed through code-first migrations.

## Running Locally

1. Clone the repository.
2. Open the solution in Visual Studio.
3. Configure the SQL Server connection string.
4. Apply migrations using Entity Framework Core.
5. Run the application.
6. Access the Swagger UI to explore the API.

## Project Status

**In Development**

Planned enhancements:
- User authentication using ASP.NET Core Identity.
- JWT-based authentication.
- Role-based authorization.
- Security testing and hardening.
- Automated integration tests.

---

Developed as a personal Application Security and Secure API Development portfolio project.

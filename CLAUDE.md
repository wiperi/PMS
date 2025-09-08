# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

PMS is a Paint Management System built with .NET 8 and ASP.NET Core Web API. It follows Clean Architecture patterns with the following layers:

- **PMS.Domain**: Core domain entities, enums, and business logic
- **PMS.API**: Web API controllers and application entry point 
- **PMS.DataAccess**: Data access layer and repository patterns
- **PMS.Business**: Business logic and service layer
- **PMS.Tests**: Unit and integration tests using xUnit

## Essential Commands

### Build and Run
```bash
# Build entire solution
dotnet build

# Build specific projects
dotnet build PMS.API
dotnet build PMS.DataAccess

# Run the API
dotnet run --project PMS.API
```

### Testing
```bash
# Run all tests
dotnet test

# Run tests for specific project
dotnet test PMS.Tests
```

### Entity Framework Core Commands
```bash
# Install EF Core tools globally (if needed)
dotnet tool install --global dotnet-ef

# Create new migration
dotnet ef migrations add <MigrationName> --project PMS.DataAccess --startup-project PMS.API

# Apply migrations to database
dotnet ef database update --project PMS.DataAccess --startup-project PMS.API
```

### Development Certificates
```bash
# Trust development certificate
dotnet dev-certs https --trust

# Clean and recreate if needed (WSL)
dotnet dev-certs https --clean
dotnet dev-certs https --trust
```

### User Secrets Management
```bash
# Initialize user secrets
dotnet user-secrets init --project PMS.API

# Set connection string
dotnet user-secrets set "ConnectionStrings:Default" "Host=[];Port=[];Database=[];Username=[];Password=[]" --project PMS.API

# List all secrets
dotnet user-secrets list --project PMS.API
```

## Architecture Notes

### Domain Layer
- Contains paint-related entities (PaintProduct) with domain enums (PaintColor, GlossLevel, BaseType)
- Uses required properties for mandatory fields
- Navigation properties are commented out, suggesting they may be added later

### Current Domain Model
The system models paint products with properties like:
- Color, GlossLevel, BaseType (enums)
- Price per litre, stock tracking
- Category and Series relationships (entities deleted but references remain)

### Technology Stack
- .NET 8.0 with nullable reference types enabled
- ASP.NET Core Web API with Swagger/OpenAPI
- xUnit for testing with Visual Studio test runner
- Entity Framework Core (based on migration commands in common-commands.sh)
- PostgreSQL database (inferred from connection string format)

## Development Notes

- The project appears to be in early development stages with stub entities
- Some entities have been deleted but references remain in PaintProduct
- Common development commands are documented in `common-commands.sh`
- User secrets are configured for secure connection string management
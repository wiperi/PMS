# EF Core

    # Install EF Core tools globally (if not already installed)
    dotnet tool install --global dotnet-ef

    # Create new PostgreSQL migration
    dotnet ef migrations add InitialPostgreSQL --project PMS.DataAccess --startup-project PMS.API

    # Apply migration to database
    dotnet ef database update --project PMS.DataAccess --startup-project PMS.API

# Development certificate

    dotnet dev-certs https --trust

    # If that doesn't work in WSL, try:
    dotnet dev-certs https --clean
    dotnet dev-certs https --trust

# User Secrets Commands:

    # Initialize user secrets (was already done)
    dotnet user-secrets init --project PMS.API

    # Store connection string in user secrets
    dotnet user-secrets set "ConnectionStrings:Default"
    "Host=[];Port=[];Database=[];Username=[];Password=[]" --project PMS.API

    # List all user secrets (verification)
    dotnet user-secrets list --project PMS.API

# Build/Test Commands:

    # Build specific projects
    dotnet build PMS.DataAccess
    dotnet build PMS.API

    # Run the API project
    dotnet watch run --project ./PMS.API

    # Run tests
    dotnet test PMS.Tests
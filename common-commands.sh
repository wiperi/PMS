# EF Core

    # Install EF Core tools globally (if not already installed)
    dotnet tool install --global dotnet-ef

    # Create new PostgreSQL migration
    dotnet ef migrations add InitialPostgreSQL --project E-Commerce.DataAccess --startup-project E-Commerce.API

    # Apply migration to database
    dotnet ef database update --project E-Commerce.DataAccess --startup-project E-Commerce.API

# Development certificate

    dotnet dev-certs https --trust

    # If that doesn't work in WSL, try:
    dotnet dev-certs https --clean
    dotnet dev-certs https --trust

# User Secrets Commands:

    # Initialize user secrets (was already done)
    dotnet user-secrets init --project E-Commerce.API

    # Store connection string in user secrets
    dotnet user-secrets set "ConnectionStrings:Default"
    "Host=[];Port=[];Database=[];Username=[];Password=[]" --project E-Commerce.API

    # List all user secrets (verification)
    dotnet user-secrets list --project E-Commerce.API

# Build/Test Commands:

    # Build specific projects
    dotnet build E-Commerce.DataAccess
    dotnet build E-Commerce.API

    # Run the API project
    dotnet run --project E-Commerce.API
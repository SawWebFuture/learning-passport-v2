# Development Environment Setup Guide

This guide will help you set up the Learning Passport (MlxLearningWebSite) development environment on macOS.

## Prerequisites

You have the following installed:
- ✅ Docker 29.1.2
- ✅ .NET SDK 8.0.416
- ✅ Node.js v24.12.0 (Note: README suggests v16.19.1, but v24 should work)

## Project Overview

This is a .NET 8.0 ASP.NET Core web application with:
- **Backend**: ASP.NET Core MVC/Web API
- **Frontend**: React applications (admin and learner portals)
- **Database**: SQL Server (via Docker)
- **Storage**: Azure Storage Emulator (Azurite via Docker)

## Setup Options

### Option 1: Docker-Based Development (Recommended for macOS)

This is the easiest way to get started on macOS without needing IIS or Windows-specific tools.

#### Step 1: Build React Frontend Applications

Before running Docker, you need to build the React frontend bundles:

```bash
# Navigate to the admin React app
cd src/FrontEnd/WebSites/LearnerWebSite/MlxLearningWebSite/Scripts/react

# Install dependencies (Note: This may take a few minutes)
npm install

# Build the admin portal
npm run build-app

# Navigate to the learner React app
cd ../reactLearner

# Install dependencies
npm install

# Build the learner portal
npm run build-app
```

**Note**: The `generate-loc` script uses PowerShell, which won't work on macOS. You may need to skip that step or create a cross-platform alternative. For now, try building without it:

```bash
# In react folder
npm run clean && npm run build-app

# In reactLearner folder  
npm run clean && npm run build-app
```

#### Step 2: Start Docker Services

From the project root:

```bash
# Start SQL Server and Azurite (Azure Storage emulator)
docker-compose up -d sqlserver azurite

# Wait for SQL Server to be ready (about 30 seconds)
# You can check with: docker logs mlx-sqlserver
```

#### Step 3: Initialize Database

```bash
# Run the database initialization script
docker-compose up init-db
```

This will:
- Create the `MlxDevelopment` database
- Restore from backup if available, or apply schema from SQL scripts

#### Step 4: Build and Run the Web Application

You have two options:

**Option A: Run with Docker (Full Container)**
```bash
# Build and start the web application container
docker-compose up --build mlxweb
```

**Option B: Run Locally with .NET SDK (Recommended for Development)**
```bash
# Navigate to the web project
cd src/FrontEnd/WebSites/LearnerWebSite/MlxLearningWebSite

# Restore NuGet packages
dotnet restore

# Build the solution
dotnet build

# Run the application
dotnet run
```

The application will be available at `http://localhost:8080` (Docker) or `http://localhost:5000` (local .NET).

### Option 2: Local Development (Without Docker)

If you prefer to run everything locally:

#### Step 1: Install SQL Server

You'll need SQL Server running locally. On macOS, you can:
- Use Docker for SQL Server (recommended)
- Use Azure SQL Database
- Use SQL Server on a remote machine

#### Step 2: Install Azurite

```bash
npm install -g azurite
azurite --silent --location ~/azurite --debug ~/azurite/debug.log
```

#### Step 3: Configure Connection Strings

Update `appsettings.Development.json` with your local SQL Server connection string:

```json
{
  "ConnectionStrings": {
    "MlxContainer": "metadata=res://*/Mlx.csdl|res://*/Mlx.ssdl|res://*/Mlx.msl;provider=System.Data.SqlClient;provider connection string='Server=localhost;Database=MlxDevelopment;User Id=sa;Password=Your_password123;MultipleActiveResultSets=true;TrustServerCertificate=True;Encrypt=False'"
  }
}
```

#### Step 4: Build and Run

```bash
cd src/FrontEnd/WebSites/LearnerWebSite/MlxLearningWebSite
dotnet restore
dotnet build
dotnet run
```

## Building the Solution

To build the entire solution:

```bash
cd src/FrontEnd/WebSites/LearnerWebSite
dotnet build MlxLearningWebSite.sln
```

## Project Structure

- **MlxLearningWebSite**: Main web application
- **Scripts/react**: Admin portal React app
- **Scripts/reactLearner**: Learner portal React app
- **Scripts/reactTeams**: Teams integration React app
- **DataAbstractionLayer**: Data access layer
- **ServiceAbstractionLayer**: Business logic layer
- **MlxAuthentication**: Authentication providers
- **Models**: Data models

## Troubleshooting

### React Build Issues

If you encounter issues with the React builds:

1. **Node v24 Compatibility (FIXED)**: 
   - The `@squoosh/lib` package used by `image-minimizer-webpack-plugin` has compatibility issues with Node v24+
   - **Fix Applied**: The webpack config in `reactLearner/webpack.config.js` now automatically disables image minimization on Node v24+
   - Images will still be included in the build, just not optimized/minimized
   - If you need image optimization, use Node v16: `nvm install 16.19.1 && nvm use 16.19.1`

2. **Node Version**: The README suggests Node v16.19.1. While v24 works with the fix above, for full compatibility consider:
   ```bash
   nvm install 16.19.1
   nvm use 16.19.1
   ```

3. **PowerShell Scripts**: The `generate-loc` script uses PowerShell. On macOS, you may need to:
   - Install PowerShell: `brew install --cask powershell`
   - Or skip the localization step for initial development (build directly with `npm run build-app`)

4. **Missing Dependencies**: If npm install fails, try:
   ```bash
   rm -rf node_modules package-lock.json
   npm install
   ```

### Database Connection Issues

1. **SQL Server Not Ready**: Wait 30-60 seconds after starting the container
   ```bash
   docker logs mlx-sqlserver
   ```

2. **Connection String**: Verify the connection string in `appsettings.Development.json` matches your SQL Server setup

3. **Database Not Created**: Run the init-db container:
   ```bash
   docker-compose up init-db
   ```

### .NET Build Issues

1. **Missing Packages**: Restore packages:
   ```bash
   dotnet restore
   ```

2. **Signing Key**: The project uses a signing key. If you get signing errors, you may need to disable signing for local development (check the .csproj file)

3. **Project References**: Ensure all referenced projects are built:
   ```bash
   dotnet build src/FrontEnd/WebSites/LearnerWebSite/MlxLearningWebSite.sln
   ```

### Docker Issues

1. **Port Conflicts**: If ports 1433, 8080, or 10000-10002 are in use, update `docker-compose.yml`

2. **Platform Issues**: The SQL Server image uses `linux/amd64`. On Apple Silicon Macs, you may need to use Rosetta 2 or adjust the platform

3. **Volume Permissions**: If you have permission issues with Docker volumes, check Docker Desktop settings

## Next Steps

1. **Build React Apps**: Complete the React frontend builds
2. **Start Services**: Get SQL Server and Azurite running
3. **Initialize Database**: Run the database initialization
4. **Run Application**: Start the web application
5. **Access Application**: Open `http://localhost:8080` in your browser

## Additional Resources

- Main README: `src/FrontEnd/WebSites/LearnerWebSite/MlxLearningWebSite/README.md`
- React Admin README: `src/FrontEnd/WebSites/LearnerWebSite/MlxLearningWebSite/Scripts/react/Readme.md`
- React Learner README: `src/FrontEnd/WebSites/LearnerWebSite/MlxLearningWebSite/Scripts/reactLearner/Readme.md`

## Development Workflow

1. **Frontend Changes**: 
   - Edit React files in `Scripts/react` or `Scripts/reactLearner`
   - Run `npm run watch` for hot reloading during development
   - Run `npm run build-app` for production builds

2. **Backend Changes**:
   - Edit C# files in the project
   - Use `dotnet watch run` for hot reloading
   - Or use Visual Studio Code/Rider with debugging

3. **Database Changes**:
   - Modify SQL scripts in `src/Databases/MlxDatabase`
   - Re-run `docker-compose up init-db` to apply changes

## Environment Variables

Key environment variables (set in `docker-compose.yml` or `appsettings.Development.json`):

- `ASPNETCORE_ENVIRONMENT`: Set to "Development"
- `UseLocalSecrets`: Set to "true" for local development
- `KeyVaultIntegrated`: Set to "false" for local development
- `ConnectionStrings__MlxContainer`: SQL Server connection string
- `MlxStorageConnectionString`: Azure Storage connection string (uses Azurite locally)

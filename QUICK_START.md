# Quick Start Guide

## Current Status

✅ **Prerequisites Installed:**
- Docker 29.1.2
- .NET SDK 8.0.416  
- Node.js v24.12.0

✅ **React Admin App:** Built (Dec 19, 12:16)

✅ **React Learner App:** Built (Jan 8, 10:59) - Successfully built after Node v24 fix!

⚠️ **Docker Services:** Not accessible (check if Docker Desktop is running)

## Quick Setup (3 Steps)

### Step 1: Build React Learner App

```bash
cd src/FrontEnd/WebSites/LearnerWebSite/MlxLearningWebSite/Scripts/reactLearner
npm install
npm run clean
npm run build-app
```

**Note:** The `generate-loc` script uses PowerShell. On macOS, skip it and build directly with `build-app`.

### Step 2: Start Docker Services

Make sure Docker Desktop is running, then:

```bash
# From project root
docker-compose up -d sqlserver azurite

# Wait ~30 seconds for SQL Server to start
docker logs mlx-sqlserver
```

### Step 3: Initialize Database & Run

**Option A: Use the setup script**
```bash
./setup-dev.sh
```

**Option B: Manual steps**
```bash
# Initialize database
docker-compose up init-db

# Run the application (choose one):
# With Docker:
docker-compose up --build mlxweb

# Or locally:
cd src/FrontEnd/WebSites/LearnerWebSite/MlxLearningWebSite
dotnet restore
dotnet run
```

## Access the Application

- **Docker:** http://localhost:8080
- **Local .NET:** http://localhost:5000

## Common Issues

### Docker Permission Denied
- Make sure Docker Desktop is running
- You may need to grant Docker permissions in System Settings

### React Build Fails

**Node v24 Compatibility Issue (FIXED):**
- The `@squoosh/lib` package used by `image-minimizer-webpack-plugin` has compatibility issues with Node v24+
- **Solution Applied**: The webpack config now automatically disables image minimization on Node v24+
- If you still have issues, try using Node v16: `nvm use 16.19.1` (if you have nvm)
- Skip the `generate-loc` step (PowerShell script won't work on macOS)

### Database Connection Fails
- Wait longer for SQL Server to start (up to 60 seconds)
- Check logs: `docker logs mlx-sqlserver`
- Verify connection string in `appsettings.Development.json`

### Database Schema Errors (e.g., "Invalid object name 'MSLCatalog.OfferProduct'")
- Some tables may have failed to create during schema initialization
- **Quick Fix:** Run the fix script to add missing tables:
  ```bash
  # Use the mssql-tools container to run the SQL fix
  docker run --rm --network learning-passport_default \
    -v "$(pwd)/docker/fix-offer-tables.sql:/fix-offer-tables.sql:ro" \
    mcr.microsoft.com/mssql-tools \
    /opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "Your_password123" -d MlxDevelopment -i /fix-offer-tables.sql
  ```
- **Alternative:** Re-run database initialization:
  ```bash
  docker-compose stop mlxweb
  docker-compose rm -f init-db
  docker-compose up init-db
  docker-compose up mlxweb
  ```
- See `TROUBLESHOOTING.md` for more details

## Next Steps (After Database Initialization)

✅ **Database:** Initialized successfully with 37+ tables

### Step 4: Start the Web Application

You have two options:

**Option A: Run with Docker (Recommended)**
```bash
# Start the web application container
docker-compose up --build mlxweb

# Or run in detached mode:
docker-compose up -d --build mlxweb
```

**Option B: Run Locally with .NET SDK**
```bash
cd src/FrontEnd/WebSites/LearnerWebSite/MlxLearningWebSite
dotnet restore
dotnet run
```

### Step 5: Access the Application

- **Docker:** http://localhost:8080
- **Local .NET:** http://localhost:5000 or http://localhost:5001

### Step 6: Verify Everything Works

1. **Refresh your browser** at http://localhost:8080
   - The white screen should be gone
   - You should see the Learning Passport landing page or login page

2. **Check the application logs** for any errors:
   ```bash
   # If using Docker:
   docker logs mlx-learning-website -f
   
   # Or check recent logs:
   docker logs mlx-learning-website --tail 50
   
   # If running locally, check the console output
   ```

3. **If you still see errors**, check which tables might be missing:
   ```bash
   docker run --rm --network learning-passport_default \
     -v "$(pwd)/docker/check-tables.sql:/check-tables.sql:ro" \
     mcr.microsoft.com/mssql-tools \
     /opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "Your_password123" -d MlxDevelopment -i /check-tables.sql
   ```

### Troubleshooting Application Startup

**White Screen / Database Errors:**
- If you see "Invalid object name 'MSLCatalog.OfferProduct'" or "Invalid object name 'MSLCatalog.Course'" errors:
  ```bash
  # First, check which tables exist
  docker run --rm --network learning-passport_default \
    -v "$(pwd)/docker/check-tables.sql:/check-tables.sql:ro" \
    mcr.microsoft.com/mssql-tools \
    /opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "Your_password123" -d MlxDevelopment -i /check-tables.sql
  
  # Quick fix: Run comprehensive fix for all common missing tables
  docker run --rm --network learning-passport_default \
    -v "$(pwd)/docker/fix-all-missing-tables.sql:/fix-all-missing-tables.sql:ro" \
    mcr.microsoft.com/mssql-tools \
    /opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "Your_password123" -d MlxDevelopment -i /fix-all-missing-tables.sql
  
  # Or fix individual tables:
  # Fix CourseUsers (most recent common issue)
  docker run --rm --network learning-passport_default \
    -v "$(pwd)/docker/fix-courseusers-table.sql:/fix-courseusers-table.sql:ro" \
    mcr.microsoft.com/mssql-tools \
    /opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "Your_password123" -d MlxDevelopment -i /fix-courseusers-table.sql
  ```
- Verify SQL Server is running: `docker ps | grep mlx-sqlserver`
- Check connection string matches your setup
- Some foreign key constraints may be missing (this is expected and shouldn't prevent basic functionality)

If you see authentication errors:
- The app uses Azure AD B2C for authentication
- For local development, you may need to configure authentication or use a test mode

## Additional Resources

1. Read `DEVELOPMENT_SETUP.md` for detailed information
2. Check `src/FrontEnd/WebSites/LearnerWebSite/MlxLearningWebSite/README.md` for project-specific docs
3. Review React READMEs in `Scripts/react/` and `Scripts/reactLearner/`
4. See `TROUBLESHOOTING.md` for common issues and solutions
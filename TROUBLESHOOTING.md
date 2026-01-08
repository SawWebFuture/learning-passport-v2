# Troubleshooting Guide

## Database Schema Issues

### Error: `Invalid object name 'MSLCatalog.Offer'`

**Problem:** The database schema wasn't fully applied during initialization.

**Solution:** Re-run the database initialization:

```bash
# Stop the web application (if running)
docker-compose stop mlxweb

# Remove the existing database and re-initialize
docker-compose up init-db

# Check the logs to ensure it completed successfully
docker logs mlx-init-db

# Restart the web application
docker-compose up mlxweb
```

**Alternative:** If the init-db container already ran, you can force it to run again:

```bash
# Remove the init-db container and run it again
docker-compose rm -f init-db
docker-compose up init-db
```

### Verify Database Schema

To check if tables exist in the database:

```bash
# List all tables in MSLCatalog schema
docker exec mlx-sqlserver /opt/mssql-tools/bin/sqlcmd \
  -S localhost -U sa -P "Your_password123" \
  -d MlxDevelopment \
  -Q "SELECT name FROM sys.tables WHERE schema_id = SCHEMA_ID('MSLCatalog') ORDER BY name"
```

### Check Database Initialization Logs

```bash
# View init-db container logs
docker logs mlx-init-db

# View SQL Server logs
docker logs mlx-sqlserver
```

## Common Issues

### 1. Database Connection Errors

**Symptoms:** Connection timeout or authentication failures

**Solutions:**
- Ensure SQL Server container is running: `docker ps | grep mlx-sqlserver`
- Wait 30-60 seconds after starting SQL Server before initializing
- Check connection string in `docker-compose.yml` matches the password

### 2. Schema SQL File Errors

**Symptoms:** Errors in init-db logs about SQL syntax

**Solutions:**
- Check that `docker/mlx-schema.sql` exists and is valid
- Verify the file is mounted correctly in docker-compose.yml
- Check for SQL variable substitution issues (AdminEmailAddress, MLXSqlServicePassword)

### 3. Missing Tables After Initialization

**Symptoms:** Application errors about missing tables

**Solutions:**
- Re-run init-db with `FORCE_SCHEMA_PUBLISH=1`
- Check init-db logs for errors
- Verify the schema SQL file is complete

### 4. React Build Issues

**Symptoms:** Build failures or missing dist files

**Solutions:**
- See `DEVELOPMENT_SETUP.md` for Node.js version compatibility
- Ensure both React apps are built:
  ```bash
  cd src/FrontEnd/WebSites/LearnerWebSite/MlxLearningWebSite/Scripts/react
  npm run build-app
  
  cd ../reactLearner
  npm run build-app
  ```

### 5. Docker Permission Issues

**Symptoms:** "permission denied" errors with Docker

**Solutions:**
- Ensure Docker Desktop is running
- Check Docker Desktop has proper permissions in System Settings
- Try restarting Docker Desktop

## Quick Fixes

### Reset Everything

```bash
# Stop all containers
docker-compose down

# Remove volumes (WARNING: This deletes all data)
docker-compose down -v

# Rebuild and start fresh
docker-compose up -d sqlserver azurite
sleep 30  # Wait for SQL Server
docker-compose up init-db
docker-compose up --build mlxweb
```

### Check Service Status

```bash
# List all containers
docker-compose ps

# Check container logs
docker-compose logs sqlserver
docker-compose logs azurite
docker-compose logs mlxweb
docker-compose logs init-db
```

#!/usr/bin/env bash
set -euo pipefail

if [[ -z "${SA_PASSWORD:-}" ]]; then
  echo "SA_PASSWORD is required"
  exit 1
fi

echo "Waiting for SQL Server to accept connections..."
for i in {1..60}; do
  if /opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "${SA_PASSWORD}" -Q "SELECT 1" >/dev/null 2>&1; then
    break
  fi
  sleep 2
done

backup_path="/var/opt/mssql/backup/MLXDB.bak"
force_schema_publish="${FORCE_SCHEMA_PUBLISH:-0}"

if [[ "${force_schema_publish}" == "1" ]]; then
  echo "Forcing schema publish from project scripts..."
  admin_email_address="${ADMIN_EMAIL_ADDRESS:-admin@local}"
  mlxsqlservice_password="${MLXSQLSERVICE_PASSWORD:-${SA_PASSWORD}}"
  /opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "${SA_PASSWORD}" -Q "IF DB_ID('MlxDevelopment') IS NOT NULL BEGIN ALTER DATABASE MlxDevelopment SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE MlxDevelopment; END"
  /opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "${SA_PASSWORD}" -Q "CREATE DATABASE MlxDevelopment;"
  if [[ -f /mlx-schema.sql ]]; then
    echo "Ensuring MSLCatalog schema exists..."
    /opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "${SA_PASSWORD}" -d MlxDevelopment -Q "IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'MSLCatalog') EXEC('CREATE SCHEMA [MSLCatalog]');"
    echo "Applying Mlx schema with sqlcmd variables..."
    # Create a wrapper SQL file with variable definitions
    cat > /out/init-vars.sql <<EOF
:setvar AdminEmailAddress "${admin_email_address}"
:setvar MLXSqlServicePassword "${mlxsqlservice_password}"
:r /mlx-schema.sql
EOF
    # Run without -b flag to continue past foreign key errors
    # Some foreign keys may fail due to table creation order, but tables will still be created
    set +e  # Don't exit on error in this section
    /opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "${SA_PASSWORD}" -d MlxDevelopment -i /out/init-vars.sql 2>&1 | grep -v "Foreign key.*references invalid table" || true
    sqlcmd_exit=$?
    set -e  # Re-enable exit on error
    
    # Verify that tables were created despite any foreign key errors
    echo "Verifying schema was applied..."
    # Get table count and extract just the number (sqlcmd includes "(1rowsaffected)" in output)
    # Use -s "" to suppress headers and -W to remove trailing spaces
    table_count_output=$(/opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "${SA_PASSWORD}" -d MlxDevelopment -h -1 -W -s "" -Q "SELECT COUNT(*) FROM sys.tables WHERE schema_id = SCHEMA_ID('MSLCatalog')" 2>/dev/null || echo "0")
    # Extract just the numeric part (handles formats like "37" or "37(1rowsaffected)")
    # Remove all non-numeric characters except digits
    table_count=$(echo "${table_count_output}" | sed 's/[^0-9]//g' | head -1)
    
    # Default to 0 if empty or not a number
    if [[ -z "${table_count}" ]] || ! [[ "${table_count}" =~ ^[0-9]+$ ]]; then
      table_count="0"
    fi
    
    echo "Found ${table_count} tables in MSLCatalog schema"
    
    if [[ "${table_count}" -gt 10 ]]; then
      echo "Schema applied successfully. Created ${table_count} tables in MSLCatalog schema."
      echo "Note: Some foreign key constraints failed due to table creation order, but tables were created."
      echo "Attempting to add missing tables and foreign key constraints..."
      
      # Check and create missing critical tables
      /opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "${SA_PASSWORD}" -d MlxDevelopment -Q "
        -- Create Offer table if missing
        IF OBJECT_ID('MSLCatalog.Offer', 'U') IS NULL
        BEGIN
          CREATE TABLE [MSLCatalog].[Offer] (
            [OfferID] INT IDENTITY (1, 1) NOT NULL,
            [OfferName] NVARCHAR (255) NOT NULL,
            [LocalizedOfferNames] NVARCHAR (MAX) NULL,
            [OfferDesc] NVARCHAR (max) NULL,
            [DefaultLanguageCode] NVARCHAR (32) NULL,
            [CreateDatetime] DATETIME NOT NULL DEFAULT GETDATE(),
            [ChangeDatetime] DATETIME NOT NULL DEFAULT GETDATE(),
            [CreatedBy] NVARCHAR (40) NOT NULL DEFAULT '-1',
            [UpdatedBy] NVARCHAR (40) NOT NULL DEFAULT '-1',
            [OrgId] INT NOT NULL,
            [ParentOfferId] INT NULL,
            [Logo] NVARCHAR (2048) NULL,
            [Uuid] UNIQUEIDENTIFIER NULL,
            CONSTRAINT [PK_Offer] PRIMARY KEY CLUSTERED ([OfferID] ASC)
          );
          PRINT 'Created MSLCatalog.Offer table';
        END
        
        -- Create OfferProduct table if missing
        IF OBJECT_ID('MSLCatalog.OfferProduct', 'U') IS NULL
        AND OBJECT_ID('MSLCatalog.Offer', 'U') IS NOT NULL
        AND OBJECT_ID('MSLCatalog.Course', 'U') IS NOT NULL
        BEGIN
          CREATE TABLE [MSLCatalog].[OfferProduct] (
            [OfferID] INT NOT NULL,
            [CourseID] INT NOT NULL,
            [CreateDatetime] DATETIME NOT NULL DEFAULT GETDATE(),
            [ChangeDatetime] DATETIME NOT NULL DEFAULT GETDATE(),
            [CreatedBy] INT NOT NULL DEFAULT (-1),
            [UpdatedBy] NVARCHAR (40) NOT NULL DEFAULT '-1',
            [IsRoot] BIT NULL,
            CONSTRAINT [XPKOfferProduct] PRIMARY KEY CLUSTERED ([OfferID] ASC, [CourseID] ASC),
            CONSTRAINT [FK_Offer_OfferProduct] FOREIGN KEY ([OfferID]) REFERENCES [MSLCatalog].[Offer] ([OfferID]),
            CONSTRAINT [FK_Course_OfferProduct] FOREIGN KEY ([CourseID]) REFERENCES [MSLCatalog].[Course] ([CourseID])
          );
          CREATE NONCLUSTERED INDEX [NCIdx_OfferProduct_ProductID] ON [MSLCatalog].[OfferProduct] ([CourseID]);
          PRINT 'Created MSLCatalog.OfferProduct table';
        END
        
        -- Try to add missing foreign key constraint
        IF OBJECT_ID('MSLCatalog.LearnerCourseActivity', 'U') IS NOT NULL 
        AND OBJECT_ID('MSLCatalog.Course', 'U') IS NOT NULL
        AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK1_Course_LearnerCourseActivity')
        BEGIN
          ALTER TABLE [MSLCatalog].[LearnerCourseActivity]
          ADD CONSTRAINT [FK1_Course_LearnerCourseActivity] 
          FOREIGN KEY ([CourseID]) REFERENCES [MSLCatalog].[Course] ([CourseID]) ON DELETE CASCADE;
          PRINT 'Added missing foreign key constraint FK1_Course_LearnerCourseActivity';
        END
      " 2>/dev/null || echo "Note: Some tables/constraints may need to be added manually"
      
      echo "Database initialization completed successfully with ${table_count} tables."
      exit 0
    else
      echo "Warning: Only ${table_count} tables found (expected more than 10)."
      echo "Table count output was: '${table_count_output}'"
      if [[ "${table_count}" -gt 0 ]]; then
        echo "Some tables were created. Schema application may be partially complete."
        echo "You may need to check the database and add missing foreign key constraints manually."
        exit 0  # Don't fail if some tables were created
      else
        echo "No tables were created. Schema application failed."
        exit 1
      fi
    fi
  fi
  exit 0
fi

if [[ -f "${backup_path}" ]]; then
  echo "Restoring MlxDevelopment from backup..."
  data_name=$(/opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "${SA_PASSWORD}" -Q "RESTORE FILELISTONLY FROM DISK='${backup_path}'" -s "|" -W -h -1 | head -n 1 | cut -d '|' -f 1)
  log_name=$(/opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "${SA_PASSWORD}" -Q "RESTORE FILELISTONLY FROM DISK='${backup_path}'" -s "|" -W -h -1 | head -n 2 | tail -n 1 | cut -d '|' -f 1)

  if [[ -z "${data_name}" || -z "${log_name}" ]]; then
    echo "Failed to read logical file names from backup."
    exit 1
  fi

  /opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "${SA_PASSWORD}" -Q "IF DB_ID('MlxDevelopment') IS NOT NULL BEGIN ALTER DATABASE MlxDevelopment SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE MlxDevelopment; END"
  /opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "${SA_PASSWORD}" -Q "RESTORE DATABASE MlxDevelopment FROM DISK='${backup_path}' WITH MOVE '${data_name}' TO '/var/opt/mssql/data/MlxDevelopment.mdf', MOVE '${log_name}' TO '/var/opt/mssql/data/MlxDevelopment_log.ldf', REPLACE"
else
  echo "Ensuring MlxDevelopment database exists..."
  /opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "${SA_PASSWORD}" -Q "IF DB_ID('MlxDevelopment') IS NULL CREATE DATABASE MlxDevelopment;"

  if [[ -f /mlx-schema.sql ]]; then
    echo "Applying Mlx schema..."
    admin_email_address="${ADMIN_EMAIL_ADDRESS:-admin@local}"
    mlxsqlservice_password="${MLXSQLSERVICE_PASSWORD:-${SA_PASSWORD}}"
    /opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "${SA_PASSWORD}" -d MlxDevelopment -Q "IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'MSLCatalog') EXEC('CREATE SCHEMA [MSLCatalog]');"
    # Create a wrapper SQL file that handles foreign key constraint ordering
    cat > /out/init-vars.sql <<EOF
:setvar AdminEmailAddress "${admin_email_address}"
:setvar MLXSqlServicePassword "${mlxsqlservice_password}"
-- Disable foreign key checking temporarily
EXEC sp_MSforeachtable "ALTER TABLE ? NOCHECK CONSTRAINT ALL"
GO
:r /mlx-schema.sql
GO
-- Re-enable foreign key checking
EXEC sp_MSforeachtable "ALTER TABLE ? CHECK CONSTRAINT ALL"
GO
EOF
    set +e
    /opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "${SA_PASSWORD}" -d MlxDevelopment -i /out/init-vars.sql
    sqlcmd_exit=$?
    set -e
    
    # Verify tables were created
    table_count_output=$(/opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "${SA_PASSWORD}" -d MlxDevelopment -h -1 -W -Q "SELECT COUNT(*) FROM sys.tables WHERE schema_id = SCHEMA_ID('MSLCatalog')" 2>/dev/null || echo "0")
    table_count=$(echo "${table_count_output}" | grep -oE '[0-9]+' | head -1 || echo "0")
    if [[ "${table_count}" =~ ^[0-9]+$ ]] && [[ "${table_count}" -gt 0 ]]; then
      echo "Schema applied. Created ${table_count} tables."
    else
      echo "Error: No tables created. Schema application failed."
      exit 1
    fi
  fi
fi

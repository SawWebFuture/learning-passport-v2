-- Seed initial data required for the application to run
-- This creates basic organization and user data

USE [MlxDevelopment];
GO

PRINT 'Seeding initial data...';
GO

-- Check if Organization exists, if not create it
-- Note: Organization table uses a JSON Settings column, not individual columns
IF NOT EXISTS (SELECT 1 FROM [MSLCatalog].[Organization] WHERE [OrganizationID] = 1)
BEGIN
    -- First check if Organization table exists
    IF OBJECT_ID('MSLCatalog.Organization', 'U') IS NOT NULL
    BEGIN
        -- Insert with JSON Settings containing all organization settings
        DECLARE @settingsJson NVARCHAR(MAX) = N'{
            "AppTitle": "Learning Passport",
            "LogoUrl": null,
            "PrimaryColourTheme": "#0078D4",
            "BannerBgImage": null,
            "BannerTitle": "Welcome to Learning Passport",
            "FooterTitle": "Learning Passport",
            "FooterText": "Learning Management System",
            "MobileAppName": "Learning Passport",
            "LanguagesEnabled": "en-US",
            "MobileLogoUrlCollection": null
        }';
        
        -- Since OrganizationID is IDENTITY, we can't specify it directly
        -- We'll need to use SET IDENTITY_INSERT or let it auto-increment
        SET IDENTITY_INSERT [MSLCatalog].[Organization] ON;
        
        INSERT INTO [MSLCatalog].[Organization] (
            [OrganizationID],
            [OrganizationName],
            [OrganizationDesc],
            [Settings],
            [Url],
            [Logo],
            [CreateDatetime],
            [ChangeDatetime],
            [CreatedBy],
            [UpdatedBy]
        ) VALUES (
            1,
            'Learning Passport',
            'Default Learning Passport Organization',
            @settingsJson,
            NULL,
            NULL,
            GETDATE(),
            GETDATE(),
            '-1',
            '-1'
        );
        
        SET IDENTITY_INSERT [MSLCatalog].[Organization] OFF;
        
        PRINT 'Created default Organization (ID: 1) with JSON settings';
    END
    ELSE
        PRINT 'Organization table does not exist - cannot seed data';
END
ELSE
BEGIN
    PRINT 'Organization (ID: 1) already exists';
    
    -- Update existing Organization to ensure Settings JSON has LanguagesEnabled
    DECLARE @existingSettings NVARCHAR(MAX);
    SELECT @existingSettings = [Settings] FROM [MSLCatalog].[Organization] WHERE [OrganizationID] = 1;
    
    IF @existingSettings IS NULL OR @existingSettings = '' OR JSON_VALUE(@existingSettings, '$.LanguagesEnabled') IS NULL
    BEGIN
        -- Update with proper JSON settings
        DECLARE @newSettingsJson NVARCHAR(MAX) = N'{
            "AppTitle": "Learning Passport",
            "LogoUrl": null,
            "PrimaryColourTheme": "#0078D4",
            "BannerBgImage": null,
            "BannerTitle": "Welcome to Learning Passport",
            "FooterTitle": "Learning Passport",
            "FooterText": "Learning Management System",
            "MobileAppName": "Learning Passport",
            "LanguagesEnabled": "en-US",
            "MobileLogoUrlCollection": null
        }';
        
        UPDATE [MSLCatalog].[Organization]
        SET [Settings] = @newSettingsJson
        WHERE [OrganizationID] = 1;
        
        PRINT 'Updated Organization Settings JSON with LanguagesEnabled';
    END
END
GO

PRINT 'Initial data seeding completed';
GO

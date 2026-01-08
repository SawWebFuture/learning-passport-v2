-- Fix missing CourseUsers table

USE [MlxDevelopment];
GO

-- Create CourseUsers table if missing
IF OBJECT_ID('MSLCatalog.CourseUsers', 'U') IS NULL
BEGIN
    -- Check if dependencies exist
    IF OBJECT_ID('MSLCatalog.Course', 'U') IS NOT NULL AND OBJECT_ID('MSLCatalog.MLXUser', 'U') IS NOT NULL
    BEGIN
        CREATE TABLE [MSLCatalog].[CourseUsers]
        (
            [CourseId] INT NOT NULL, 
            [UserId] INT NOT NULL, 
            [CreatedDate] DATETIME NOT NULL DEFAULT GETUTCDATE(), 
            PRIMARY KEY ([CourseId], [UserId]),
            CONSTRAINT [FK_Course_CourseUsers_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [MSLCatalog].[Course] ([CourseID]) ON DELETE CASCADE,
            CONSTRAINT [FK_MLXUser_CourseUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE CASCADE
        );
        
        CREATE NONCLUSTERED INDEX [NCIdx_CourseUsers_UserId] ON [MSLCatalog].[CourseUsers] ([UserId]);
        
        PRINT 'Created MSLCatalog.CourseUsers table';
    END
    ELSE
    BEGIN
        -- Create without foreign keys if dependencies missing
        CREATE TABLE [MSLCatalog].[CourseUsers]
        (
            [CourseId] INT NOT NULL, 
            [UserId] INT NOT NULL, 
            [CreatedDate] DATETIME NOT NULL DEFAULT GETUTCDATE(), 
            PRIMARY KEY ([CourseId], [UserId])
        );
        
        CREATE NONCLUSTERED INDEX [NCIdx_CourseUsers_UserId] ON [MSLCatalog].[CourseUsers] ([UserId]);
        
        PRINT 'Created MSLCatalog.CourseUsers table without foreign keys (dependencies missing)';
        
        -- Try to add foreign keys if tables exist
        IF OBJECT_ID('MSLCatalog.Course', 'U') IS NOT NULL
        BEGIN
            ALTER TABLE [MSLCatalog].[CourseUsers]
            ADD CONSTRAINT [FK_Course_CourseUsers_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [MSLCatalog].[Course] ([CourseID]) ON DELETE CASCADE;
            PRINT 'Added FK_Course_CourseUsers_CourseId';
        END
        
        IF OBJECT_ID('MSLCatalog.MLXUser', 'U') IS NOT NULL
        BEGIN
            ALTER TABLE [MSLCatalog].[CourseUsers]
            ADD CONSTRAINT [FK_MLXUser_CourseUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE CASCADE;
            PRINT 'Added FK_MLXUser_CourseUsers_UserId';
        END
    END
END
ELSE
BEGIN
    PRINT 'MSLCatalog.CourseUsers table already exists';
    
    -- Try to add missing foreign keys
    IF OBJECT_ID('MSLCatalog.Course', 'U') IS NOT NULL
    AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Course_CourseUsers_CourseId')
    BEGIN
        ALTER TABLE [MSLCatalog].[CourseUsers]
        ADD CONSTRAINT [FK_Course_CourseUsers_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [MSLCatalog].[Course] ([CourseID]) ON DELETE CASCADE;
        PRINT 'Added missing FK_Course_CourseUsers_CourseId';
    END
    
    IF OBJECT_ID('MSLCatalog.MLXUser', 'U') IS NOT NULL
    AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_MLXUser_CourseUsers_UserId')
    BEGIN
        ALTER TABLE [MSLCatalog].[CourseUsers]
        ADD CONSTRAINT [FK_MLXUser_CourseUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [MSLCatalog].[MLXUser] ([UserID]) ON DELETE CASCADE;
        PRINT 'Added missing FK_MLXUser_CourseUsers_UserId';
    END
END
GO

PRINT 'CourseUsers table fix completed';
GO

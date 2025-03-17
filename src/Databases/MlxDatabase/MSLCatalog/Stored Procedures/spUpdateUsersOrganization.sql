CREATE PROCEDURE MSLCatalog.spUpdateUsersOrganization 
    @userIds varchar(max),
    @toOrgId int,
    @isGlobalContent bit
AS
BEGIN
  SET NOCOUNT ON
  BEGIN TRY
    DECLARE @UserId int

    -- Create a temp table with user ids.
    DECLARE @UserIds_Table TABLE (
      UserId int
    )
    
    INSERT INTO @UserIds_Table
      SELECT value
        FROM MSLCatalog.FnSplit(@userIds, ',')

    DECLARE @UserIds_Table_Cursor CURSOR
    SET @UserIds_Table_Cursor = CURSOR FOR
      SELECT UserId
        FROM @UserIds_Table

    OPEN @UserIds_Table_Cursor
    FETCH NEXT FROM @UserIds_Table_Cursor INTO @UserId
    WHILE @@FETCH_STATUS = 0
    BEGIN
      DECLARE @fromOrgId int = NULL
      SELECT @fromOrgId = OrganizationID
        FROM MSLCatalog.MLXUser
        WHERE UserID = @UserId

      -- Moving user from
      --    1. Default org
      --        a. Global content switched on
      --            Do not deassign any course - Do nothing
      --        b. Global content switched off
      --            Deassign all the courses
      --    2. Custom org
      --        a. Global content switched on
      --            Do not deassign courses from default org
      --        b. Global content switched off
      --            Deassign all the courses

      -- 1.b and 2.b
      IF @isGlobalContent != 1
        DELETE FROM MSLCatalog.CourseUsers
          WHERE UserId = @UserId;
        
        DELETE FROM [MSLCatalog].[UserCourseEnrollments]
          WHERE [UserId] = @UserId;

      -- 2.a
      IF @fromOrgId != 1 AND @isGlobalContent = 1
        
        -- [todo: scaling] remove after march23 release
        DELETE FROM MSLCatalog.CourseUsers
          WHERE CourseId IN
            (SELECT CourseId 
               FROM MSLCatalog.Course
               WHERE OrgId != 1
               AND OrgId = @fromOrgId)
          AND UserId = @UserId

        DELETE FROM [MSLCatalog].[UserCourseEnrollments]
          WHERE CourseId IN
            (SELECT CourseId 
               FROM [MSLCatalog].[Course]
               WHERE OrgId != 1
               AND OrgId = @fromOrgId)
          AND UserId = @UserId

      FETCH NEXT FROM @UserIds_Table_Cursor INTO @UserId
    END

    -- Remove user entries from all assigned learning paths.
    DELETE FROM MSLCatalog.LearningPathUserActivity
      WHERE LearningPathId IN
        (SELECT LearningPathId
          FROM MSLCatalog.LearningPath
          WHERE OrgId = @fromOrgId)
      AND UserId IN
        (SELECT UserId 
          FROM @UserIds_Table)

    -- Remove user entries from all assigned groups.
    DELETE FROM MSLCatalog.GroupUser
    WHERE GroupId IN 
      (SELECT GroupId
        FROM MSLCatalog.[Group]
        WHERE OrgId = @fromOrgId)
      AND UserId IN 
       (SELECT UserId
         FROM @UserIds_Table)

    UPDATE MSLCatalog.MLXUser
      SET OrganizationID = @toOrgId
      WHERE UserId IN 
        (SELECT UserId
          FROM @UserIds_Table)

    -- Cleaning up.
    DELETE @UserIds_Table
    CLOSE @UserIds_Table_Cursor
    DEALLOCATE @UserIds_Table_Cursor
  END TRY
  BEGIN CATCH
    -- Log the error into ErrorLog table
    DECLARE @ErrorLogIDOut INT
    EXECUTE MSLCatalog.spLogError @ErrorLogID = @ErrorLogIDOut OUTPUT;

    -- Call the procedure to raise the original error.
    EXEC MSLCatalog.spRethrowError;

    RETURN -1
  END CATCH
END
GO

GRANT EXECUTE
ON OBJECT :: MSLCatalog.spUpdateUsersOrganization TO MLXSQLService AS MLXOwner;

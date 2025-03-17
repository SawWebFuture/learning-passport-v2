CREATE PROCEDURE [MSLCatalog].[spCheckValidCourseAndUserAccess]  
 @courseId INT,  
 @userId INT,  
 @errorCode INT = 0 OUTPUT  
AS  
BEGIN  
 DECLARE @dbCourseId INT, @CourseRegistrationFlow TINYINT, @IsPublished BIT, @dbUserId INT, @EmailAddress NVARCHAR(1024), @RoleTypeBitMask BIGINT  
 SELECT @dbCourseId = CourseID, @CourseRegistrationFlow = CourseRegistrationFlow, @IsPublished = IsPublished FROM MSLCatalog.Course WHERE CourseID = @courseId  
 SELECT @dbUserId = UserID, @RoleTypeBitMask = RoleTypeBitMaskList, @EmailAddress = EmailAddress FROM MSLCatalog.MLXUser WHERE UserID = @userId  
  
 IF @dbCourseId IS NULL  
 BEGIN  
  SET @errorCode = 1310  -- ErrorResourceCode.ErrorCourseNotFound  
  RETURN @errorCode  
 END  
  
 IF @dbUserId IS NULL  
 BEGIN  
  SET @errorCode = 1312  -- ErrorResourceCode.ErrorInvalidUser  
  RETURN @errorCode  
 END  
  
 BEGIN TRY  
 DECLARE @parentCourseId INT  
 SELECT @parentCourseId = ParentCourseId FROM MSLCatalog.Course WHERE CourseID = @courseId  
  
 IF ((@IsPublished = 1 AND (@CourseRegistrationFlow = 1 OR EXISTS(SELECT 1 FROM MSLCatalog.CourseUsers WHERE CourseId = @parentCourseId AND UserId = @userId)))  
  OR EXISTS (SELECT 1 FROM MSLCatalog.CourseInstructors WHERE InstructorEmailId = @EmailAddress AND CourseId = @parentCourseId) OR (@RoleTypeBitMask & 64 = 64)) -- SuperAdmin role bit - 64    
  OR EXISTS (SELECT 1 FROM MSLCatalog.Course WHERE CourseID = @courseID AND OrgID = 1 AND @RoleTypeBitMask & 100 > 0) --  Using  01100100 bitmask filter to check for Course Admin, Category Admin and Super Admin
 BEGIN  
  SET @errorCode = 0  
 END  
 ELSE  
 BEGIN  
  SET @errorCode = 1313  -- ErrorResourceCode.ErrorUserCoursePermissionDenied  
 END  
 END TRY  
 BEGIN CATCH  
  -- Call the procedure to raise the original error.  
  EXEC [MSLCatalog].[spRethrowError];  
  RETURN -1    
 END CATCH   
END  
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spCheckValidCourseAndUserAccess] TO [MLXSQLService]
    AS [MLXOwner];
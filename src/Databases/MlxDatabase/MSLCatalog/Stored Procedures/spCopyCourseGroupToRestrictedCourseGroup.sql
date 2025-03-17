/* This SP is used to copy courses from courseGroup.sql to restrictedCourseGroup.sql
This SP is in place to maintain consistency.
When the "Restricted Course Assignment Access" feature is enabled from UI, 
we also want to copy courseId and groupId from CourseGroup to RestrictedCouresGroup, 
so that the course that are initially allowed, remains enabled by default.*/
CREATE PROCEDURE [MSLCatalog].[spCopyCourseGroupToRestrictedCourseGroup]
	@LoggedInId int
AS
BEGIN
	BEGIN TRY
BEGIN TRANSACTION;

-- Audit the attempt
	declare @LogId int
	exec MSLCatalog.spAddAuditLog @LoggedInId, 'Copy Courses from CourseGroup to RestrictedCourseGroup', 'The restricted course option has been selected', null, null, null, null, null, null, @LogId out       


	--Copying Courses from CoursGroup to RestrictedCourseGroup
	insert into [MSLCatalog].[RestrictedCourseGroup](GroupID, CourseID)
	select CG.GroupID , CG.CourseId
	from [MSLCatalog].[CourseGroup] CG left join [MSLCatalog].[RestrictedCourseGroup] RCG
	on CG.CourseId = RCG.CourseID and CG.GroupID = RCG.GroupID
	where RCG.CourseID is null and RCG.GroupID is null

	COMMIT TRANSACTION;
	RETURN 0

END TRY
 BEGIN CATCH
		-- Audit failure
		declare @error nvarchar(max)
		select @error = FORMATMESSAGE('%d: %s', error_number(), error_message())
		update MSLCatalog.AuditLog set ErrorText = @error where id = @LogId
		
        -- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
			ROLLBACK TRANSACTION; 

		RETURN -1		
   END CATCH
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spCopyCourseGroupToRestrictedCourseGroup] TO [MLXSQLService]
    AS [MLXOwner];
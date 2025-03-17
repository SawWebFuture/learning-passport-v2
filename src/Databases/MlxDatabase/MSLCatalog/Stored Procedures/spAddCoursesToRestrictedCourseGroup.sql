/* This SP is used to add courses to restrictedCourseGroup*/
CREATE PROCEDURE [MSLCatalog].[spAddCoursesToRestrictedCourseGroup]
	@LoggedInId int, 
	@CourseIdsToBeAdded varchar(max),
	@GroupId int
AS
BEGIN         
BEGIN TRY
BEGIN TRANSACTION;

-- Audit the attempt
	declare @LogId int
	exec MSLCatalog.spAddAuditLog @LoggedInId, 'Add Courses To RestrictedCourseGroup', 'CourseIdsToBeAdded', @CourseIdsToBeAdded, 'GroupId', @GroupId, null, null, null, @LogId out       

	DECLARE @CourseId_Table TABLE  (Course_ID INT) 
	INSERT INTO @CourseId_Table
	SELECT Value FROM MSLCatalog.FnSplit(@CourseIdsToBeAdded, ',')

	--Inserting Restricted Course Group mapping
	insert into [MSLCatalog].[RestrictedCourseGroup](GroupID, CourseID)
	select @GroupID, CIT.Course_ID
	from
	@CourseId_Table CIT left join [MSLCatalog].[RestrictedCourseGroup] RCG
	on CIT.Course_ID = RCG.CourseID and RCG.GroupID = @GroupId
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
    ON OBJECT::[MSLCatalog].[spAddCoursesToRestrictedCourseGroup] TO [MLXSQLService]
    AS [MLXOwner];
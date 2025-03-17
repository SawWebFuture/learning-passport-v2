/* This SP is used to add courses to a group with Priority, it maps cousrse to group and also maps courses to users*/
CREATE PROCEDURE [MSLCatalog].[spAddCourseGroupMapping]
	@LoggedInId int, 
	@CoursePriorityMap XML,
	@GroupId int
AS
BEGIN         
BEGIN TRY
BEGIN TRANSACTION;

-- Audit the attempt
	declare @LogId int
	declare @xmlString nvarchar(max) = CAST(@CoursePriorityMap AS NVARCHAR(max));
	exec MSLCatalog.spAddAuditLog @LoggedInId, 'Add Courses To Group', 'CourseIdsToBeAdded', @xmlString, 'GroupId', @GroupId, null, null, null, @LogId out       

	DECLARE @CoursePriorityMapCursor CURSOR
	SET @CoursePriorityMapCursor = CURSOR FOR
	SELECT
	CoursePriorityMap.value('(CourseId)[1]', 'INT') as 'Course_ID',
	CoursePriorityMap.value('(Priority)[1]', 'NVARCHAR(25)') as 'Priority'
	FROM
	@CoursePriorityMap.nodes('/ArrayOfCoursePriorityDataHolder/CoursePriorityDataHolder') as Import(CoursePriorityMap)

	DECLARE @CourseIdPriorityMap_Table TABLE  (Course_ID INT, Course_Priority NVARCHAR(25))
    INSERT INTO @CourseIdPriorityMap_Table
    SELECT
    CoursePriorityMap.value('(CourseId)[1]', 'INT') as 'Course_ID',
    CoursePriorityMap.value('(Priority)[1]', 'NVARCHAR(25)') as 'Priority'
    FROM
	@CoursePriorityMap.nodes('/ArrayOfCoursePriorityDataHolder/CoursePriorityDataHolder') as Import(CoursePriorityMap)

	DECLARE @CID INT
	DECLARE @CPriority nvarchar(25)

	Open @CoursePriorityMapCursor
		Fetch NEXT FROM @CoursePriorityMapCursor INTO @CID, @CPriority
		WHILE @@FETCH_STATUS = 0

		BEGIN
			DECLARE @SelectedPriority nvarchar(25) = null
			select @SelectedPriority = [Priority] from [MSLCatalog].[CourseGroup] where CourseId = @CID and GroupID = @GroupId
			IF (@SelectedPriority is null)
				begin
					INSERT into [MSLCatalog].[CourseGroup](GroupID, CourseId, Priority) values(@GroupId, @CID, @CPriority)
				end
				ELSE
				begin 
					UPDATE [MSLCatalog].[CourseGroup] SET [Priority] = @CPriority where GroupID = @GroupId and CourseId = @CID
				end
			Fetch NEXT FROM @CoursePriorityMapCursor INTO @CID, @CPriority
		END
	ClOSE @CoursePriorityMapCursor
	DEALLOCATE @CoursePriorityMapCursor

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
    ON OBJECT::[MSLCatalog].[spAddCourseGroupMapping] TO [MLXSQLService]
    AS [MLXOwner];
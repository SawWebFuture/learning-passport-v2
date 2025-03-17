CREATE PROCEDURE [MSLCatalog].[spUpdateItemsOrder]
	@courseId int,
	@courseItemsOrderCsv varchar(MAX),
	@byUserId int
AS 
BEGIN
	-- Audit the attempt
	declare @auditLogId int
	exec MSLCatalog.spAddAuditLog @byUserId, 'Update Lessons order', 'New Order', @courseItemsOrderCsv, null, null, null, null, @courseId, @auditLogId out

	-- Check access
	declare @canAdmin bit
	exec MSLCatalog.spCanEditCourse @byUserId, @courseId, @canAdmin out 
	if @canAdmin != 1
	begin
		RAISERROR (60000, 16, 1) -- access denied
		return
	end
	DECLARE @cursorCounter INT = 0
	DECLARE @courseItem int
	DECLARE @CourseItemsCursor CURSOR
	SET @CourseItemsCursor = CURSOR FOR
	SELECT CAST(Value AS INT) from MSLCatalog.FnSplit(@courseItemsOrderCsv,',')
		Open @CourseItemsCursor
		Fetch NEXT FROM @CourseItemsCursor INTO @courseItem
		WHILE @@FETCH_STATUS = 0
		BEGIN
			set @cursorCounter += 1
			UPDATE MSLCatalog.CourseItems set DisplayOrder=@cursorCounter where CourseItemId = @courseItem and CourseId=@courseId 
			Fetch NEXT FROM @CourseItemsCursor INTO @courseItem
		END
	ClOSE @CourseItemsCursor
	DEALLOCATE @CourseItemsCursor
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spUpdateItemsOrder] TO [MLXSQLService]
    AS [MLXOwner];
GO
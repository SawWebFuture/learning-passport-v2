/* This SP is used to insert XML input notification recipients data to database*/
CREATE PROCEDURE [MSLCatalog].[spImportNotificationRecipients]
	@input XML
AS 
BEGIN
	BEGIN TRY
	insert into [MSLCatalog].[NotificationRecipient] (Notificationid, UserId, Status, CreateDateTime)
	SELECT
	Users.value('(NotificationId)[1]', 'int'),
	Users.value('(UserId)[1]', 'int'),
	Users.value('(Status)[1]', 'tinyint') ,
	Users.value('(CreateDateTime)[1]', 'datetime') 
	FROM
	@input.nodes('/ArrayOfNotificationRecipientEntity/NotificationRecipientEntity') as Import(Users)

	RETURN 0
	END TRY

	BEGIN CATCH
		DECLARE @error NVARCHAR(MAX)
		SELECT @error = FORMATMESSAGE('%d: %s', ERROR_NUMBER(), ERROR_MESSAGE())
		
		-- log the error into ErrorLog table
		DECLARE @ErrorLogIDOut INT
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;

		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
		
		RETURN -1		
	END CATCH 
END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spImportNotificationRecipients] TO [MLXSQLService]
    AS [MLXOwner];
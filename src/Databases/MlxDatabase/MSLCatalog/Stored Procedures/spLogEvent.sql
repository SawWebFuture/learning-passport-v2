
CREATE PROCEDURE [MSLCatalog].[spLogEvent]
	@UserId INT,
	@SessionId varchar(100),
	@Type varchar(100),
	@SubType VARCHAR(100),
	@CourseId INT,
	@LessonId INT,
	@Message1 VARCHAR(200),
	@Message2 VARCHAR(2000),
	@MessageText NTEXT 
AS
BEGIN
	SET NOCOUNT ON;

	INSERT [MSLCatalog].[EventLog] 
	(
			[UserId],
			[SessionId],
			[Type],
			[SubType],
			[CourseId],
			[LessonId],
			[Message1],
			[Message2],
			[MessageText]
		) 
	VALUES 
	(
		@UserId,
		@SessionId,
		@Type,
		@SubType,
		@CourseId,
		@LessonId,
		@Message1,
		@Message2,
		@MessageText
	);
		
END;
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spLogEvent] TO [MLXSQLService]
    AS [MLXOwner];


CREATE PROCEDURE [MSLCatalog].[spGetAllQuestionDetailsKCId]
	@KCId int
AS
BEGIN
	SELECT Q.QuestionId AS QuestionId, Q.Answer AS Answer
	FROM
	MSLCatalog.KCQuestion as KCQ
	JOIN MSLCatalog.Question as Q
	on KCQ.QuestionId = Q.QuestionId
	AND KCQ.KCId = @KCId
END
GO
GRANT EXECUTE
	ON OBJECT::[MSLCatalog].[spGetAllQuestionDetailsKCId] TO [MLXSQLService]
	AS [MLXOwner];
GO
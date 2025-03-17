/* This stored procedure will be used to get Average Group Completion.*/
CREATE PROCEDURE [MSLCatalog].[spGetAverageGroupCompletionPercentageForCourse]
	@groupId INT,
	@courseId INT,
	@AverageGroupCompletion FLOAT output

AS
BEGIN
SET NOCOUNT ON

SET @AverageGroupCompletion = (SELECT ROUND((CASE WHEN COUNT(GU.UserId)= 0 THEN 0 
			ELSE CAST(COUNT(LCA.UserID) AS float) / COUNT(GU.UserId) END) * 100, 2)
           FROM       MSLCatalog.GroupUser GU 
           INNER JOIN MSLCatalog.MLXUser MU 
           ON         GU.UserId = MU.UserID AND GroupID = @groupId
		   LEFT JOIN MSLCatalog.LearnerCourseActivity LCA
		   ON		  MU.UserID = LCA.UserID and LCA.CourseID = @courseId and LCA.CompletionStatus =1)
		   
END
GO

GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetAverageGroupCompletionPercentageForCourse] TO [MLXSQLService]
    AS [MLXOwner];
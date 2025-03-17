/* This stored procedure will be used to get the Module Name, Average Quiz Score, Module Completion Percentage, Number of Quizzes Taken and Enrollment Date
 for each module (course) in which the specified user is enrolled . */
CREATE PROCEDURE[MSLCatalog].[spGetLearnerReportCardModuleDetails]
	@userId int
AS
	BEGIN
SET NOCOUNT ON
	
DECLARE @userRegistrationTime DATETIME = (SELECT CreateDatetime FROM MSLCatalog.MLXUser WHERE UserID = @userId)

--cte1 to get ModuleNames and EnrollmentDate
;WITH cte1 AS (select C.CourseID as CourseId, C.CourseName as ModuleName, 
					CASE WHEN C.CourseRegistrationFlow <> 1 THEN CU.CreatedDate
						ELSE CASE WHEN C.CreateDatetime > @userRegistrationTime THEN C.CreateDatetime
								ELSE @userRegistrationTime END
						END AS EnrolledOn
FROM
[MSLCatalog].[Course] C LEFT JOIN [MSLCatalog].[CourseUsers] CU
ON
CU.CourseId = C.CourseID and CU.UserId = @userId
WHERE (CU.UserId = @userId or (C.CourseRegistrationFlow = 1 and @userId > 0)) and C.IsPublished = 1),

--cte2 to get Average Quiz Score, Number of Quizzes Taken and NumberModulesCompleted to be used to calculate ModuleCompletionPercentage in cte4
cte2 AS (SELECT C.CourseId as CourseId, C.CourseName AS ModuleName, C.ParentCourseId AS ParentCourseId, cte1.EnrolledOn AS EnrolledOn, LCA.CourseEndDatetime AS CompletionDateTime,
COUNT(CASE WHEN LMP.IsComplete = 1 THEN LMP.CourseItemId END) AS NumberModulesCompleted,
COUNT(KC.KCId) AS NumberOfQuizzesTaken,
ROUND(CASE WHEN COUNT(KC.KCId) = 0 THEN 0 
ELSE ISNULL(SUM(lmp.Score), 0) / Count(KC.KCId) END, 2) as AvgQuizScore
from cte1
INNER JOIN [MsLCatalog].Course C ON cte1.CourseId = C.CourseID OR cte1.CourseId = C.ParentCourseId
LEFT JOIN [MSLCatalog].[LearnerCourseActivity] LCA ON C.CourseID = LCA.CourseID and LCA.UserID = @userId
LEFT JOIN [MSLCatalog].[LearnerModuleProgress] LMP
ON LMP.CourseId = C.CourseId AND LMP.UserId = @userId
LEFT JOIN MSLCatalog.KC KC ON LMP.CourseItemId = KC.CourseItemId
GROUP BY C.CourseId, C.CourseName, C.ParentCourseId, cte1.ModuleName, cte1.EnrolledOn, LCA.CourseEndDatetime)

-- select ModuleCompletionPercentage, NumberQuizzesInModule and other computed values in avove ctes
SELECT cte2.CourseId, cte2.ModuleName, cte2.ParentCourseId, cte2.EnrolledOn, cte2.CompletionDateTime, cte2.AvgQuizScore, cte2.NumberOfQuizzesTaken,
ROUND((CAST(cte2.NumberModulesCompleted as float) / COUNT(CI.CourseItemId)) * 100, 2) AS ModuleCompletionPercentage,
COUNT(KC.KCId)  AS NumberQuizzesInModule
FROM
cte2 JOIN [MSLCatalog].[CourseItems] CI
ON cte2.CourseId = CI.CourseId and CI.IsPublished = 1
LEFT JOIN [MSLCatalog].[KC] KC on CI.CourseItemId = kC.CourseItemId
GROUP BY cte2.CourseId, cte2.ModuleName, cte2.EnrolledOn, cte2.CompletionDateTime, cte2.ParentCourseId, cte2.AvgQuizScore, cte2.NumberOfQuizzesTaken, cte2.NumberModulesCompleted

END
GO

GRANT EXECUTE
    ON OBJECT::MSLCatalog.spGetLearnerReportCardModuleDetails TO [MLXSQLService]
    AS [MLXOwner];
GO
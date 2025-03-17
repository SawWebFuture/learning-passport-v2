
	DECLARE @baseCourseId INT, @userId int,	@courseId int,	@referralCode nvarchar(255)
	set @userId = 127271
	set @courseId = 31161
	set @referralCode = ''

	select * from mslcatalog.courseusers where userid = @userid
exec MSLCatalog.spGetMyCoursesReportForUser @userid


	SELECT TOP 1 @baseCourseId = MasterCourseId FROM MSLCatalog.Course WHERE CourseId = @courseId
	IF @baseCourseId IS NULL SET @baseCourseId = @courseId

	DECLARE @rootCourseId INT
	SELECT TOP 1 @rootCourseId = RootCourseID from MSLCatalog.RootCourseProduct WHERE ProductID = @baseCourseId

	-- Check for same root course restriction
	SELECT * FROM MSLCatalog.CourseUsers WHERE UserID = @userId AND CourseId IN 
			(SELECT CourseId FROM MSLCatalog.Course  WHERE MasterCourseID IN
				(SELECT ProductID FROM MSLCatalog.RootCourseProduct WHERE RootCourseID = @rootCourseId)
			UNION SELECT @baseCourseId)




	select * from mslcatalog.product where productid = 29944

	select * from mslcatalog.offer where offerid in (
	select offerid from mslcatalog.offerproduct where productid = 29944
	)

	
-- Today's Enrollments
--declare @startdate varchar(max); set @startdate =  cast( GETDATE() as date); select count(*) from MSLCatalog.LearningPlanUserMap where createdatetime>=@startdate

declare @coursename varchar(max), @rootcourseid int
declare @cnt int, @id int=1
declare @@CTbl table (coursename varchar(max),rootcourseid int)
insert into @@CTbl values ('Computer Networks',2), ('Algorithms',3),('Data Structures',4),('Theory of Computation',5)
set @cnt = (select count(*) from @@CTbl)

-- global
select 'MEC', (SELECT count(distinct (emailaddress)) from MSLCatalog.MLXUser) as 'Users',
(select count(*) from mslcatalog.offerproduct) as 'Courses',
(select count(distinct (userid)) from MSLCatalog.LearningPlanUserMap where LearningPlanID in
(select LearningPlanID from MSLCatalog.LearningPlanProducts)) as 'Registrations',
(select count(*) from MSLCatalog.LearningPlanUserMap where LearningPlanID in
(select LearningPlanID from MSLCatalog.LearningPlanProducts)) as 'Total-Registrations',
(select count(*) from MSLCatalog.LearnerModuleProgress where iskc=0) as 'Viewed-Lessons', 
(select count(*) from MSLCatalog.LearnerModuleProgress where iskc=1 and courseid!=5214) as 'Completed-Quizzes'

-- fall 2014
select 'Fall-2014', (select count(distinct (userid)) from MSLCatalog.LearningPlanUserMap where LearningPlanID in
(select LearningPlanID from MSLCatalog.LearningPlanProducts where ProductID in
(select ProductID from MSLCatalog.Product where IsActive=1  )) and isdeleted=0) as 'Unique-Registrations',
(select count(*) from MSLCatalog.LearningPlanUserMap where LearningPlanID in
(select LearningPlanID from MSLCatalog.LearningPlanProducts where ProductID in
(select ProductID from MSLCatalog.Product where IsActive=1  )) and isdeleted=0) as 'Total-Registrations',
(select count(*) from MSLCatalog.LearnerModuleProgress where (CourseID in 
(select ProductID from MSLCatalog.RootCourseProduct where RootCourseid>=2) or CourseID in
(select CourseID from MSLCatalog.Course where MasterCourseID in (select ProductID from MSLCatalog.RootCourseProduct where RootCourseid>=2))) and iskc=0) as 'Viewed-Lessons', 
(select count(*) from MSLCatalog.LearnerModuleProgress where (CourseID in 
(select ProductID from MSLCatalog.RootCourseProduct where RootCourseid>=2) or CourseID in
(select CourseID from MSLCatalog.Course where MasterCourseID in (select ProductID from MSLCatalog.RootCourseProduct where RootCourseid>=2))) and iskc=1) as 'Completed-Quizzes'

while (@id<=@cnt)
begin
set @coursename = (select coursename from (select  row_number() over (order by Rand() desc) as Rno,* from @@CTbl) T where T.Rno=@id)
set @rootcourseid = (select rootcourseid from (select  row_number() over (order by Rand() desc) as Rno,* from @@CTbl) T where T.Rno=@id)
SELECT @coursename as 'Course', 
(select count(*) from MSLCatalog.LearningPlanUserMap where LearningPlanID in
(select LearningPlanID from MSLCatalog.LearningPlanProducts where ProductID in
(select CourseID from MSLCatalog.Course where CourseID in (select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid) or MasterCourseID in (select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid)))
) as 'Total-Users', 
count( distinct activity.UserID) as 'Active-Users', --sum(activity.NumberCompletedModules) as 'Lessons-Count', sum(activity.NumCompletedAssessments) as 'Quiz-Count',
(select count(*) from MSLCatalog.LearnerModuleProgress where ModuleId in
(select LessonId from MSLCatalog.Lesson) and (CourseID in 
(select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid) or CourseID in
(select CourseID from MSLCatalog.Course where MasterCourseID in (select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid) and iskc=0 and iscomplete=1))) as 'Lesson-Count',
(select count(*) from MSLCatalog.LearnerModuleProgress where ModuleId in
(select KCId from MSLCatalog.KC) and (CourseID in 
(select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid) or CourseID in
(select CourseID from MSLCatalog.Course where MasterCourseID in (select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid) and iskc=1 and iscomplete=1))) as 'Quiz-Count',
(select count(*) from MSLCatalog.LearnerModuleProgress where ModuleId in
(select KCId from MSLCatalog.KC where Title like '%Quiz-1%') and (CourseID in 
(select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid) or CourseID in
(select CourseID from MSLCatalog.Course where MasterCourseID in (select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid) and iskc=1 and iscomplete=1))) as 'Quiz-1-Count',
(select count(*) from MSLCatalog.LearnerModuleProgress where ModuleId in
(select KCId from MSLCatalog.KC where Title like '%Quiz-2%') and (CourseID in 
(select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid) or CourseID in
(select CourseID from MSLCatalog.Course where MasterCourseID in (select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid) and iskc=1 and iscomplete=1))) as 'Quiz-2-Count',
(select count(*) from MSLCatalog.LearnerModuleProgress where ModuleId in
(select KCId from MSLCatalog.KC where Title like '%Quiz-3%') and (CourseID in 
(select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid) or CourseID in
(select CourseID from MSLCatalog.Course where MasterCourseID in (select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid) and iskc=1 and iscomplete=1))) as 'Quiz-3-Count',
(select count(*) from MSLCatalog.LearnerModuleProgress where ModuleId in
(select KCId from MSLCatalog.KC where Title like '%Quiz-4%') and (CourseID in 
(select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid) or CourseID in
(select CourseID from MSLCatalog.Course where MasterCourseID in (select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid) and iskc=1 and iscomplete=1))) as 'Quiz-4-Count',
(select sum(score)/count(score) from MSLCatalog.LearnerModuleProgress where ModuleId in 
(select kcid from MSLCatalog.kc where Title like '%QUIZ-1%') and iskc=1 and IsComplete=1 and IsKC=1 and (CourseID in 
(select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid) or CourseID in
(select CourseID from MSLCatalog.Course where MasterCourseID in (select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid)))) as 'Quiz-1-Average',
(select sum(score)/count(score) from MSLCatalog.LearnerModuleProgress where ModuleId in 
(select kcId from MSLCatalog.kc where Title like '%QUIZ-2%') and iskc=1 and IsComplete=1 and IsKC=1 and (CourseID in 
(select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid) or CourseID in
(select CourseID from MSLCatalog.Course where MasterCourseID in (select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid)))) as 'Quiz-2-Average',  
(select sum(score)/count(score) from MSLCatalog.LearnerModuleProgress where ModuleId in 
(select kcId from MSLCatalog.kc where Title like '%QUIZ-3%') and iskc=1 and IsComplete=1 and IsKC=1 and (CourseID in 
(select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid) or CourseID in
(select CourseID from MSLCatalog.Course where MasterCourseID in (select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid)))) as 'Quiz-3-Average', 
(select sum(score)/count(score) from MSLCatalog.LearnerModuleProgress where ModuleId in 
(select kcId from MSLCatalog.kc where Title like '%QUIZ-4%') and iskc=1 and IsComplete=1 and IsKC=1 and (CourseID in 
(select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid) or CourseID in
(select CourseID from MSLCatalog.Course where MasterCourseID in (select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid)))) as 'Quiz-4-Average' 
FROM     MSLCatalog.MLXUser AS mlxuser INNER JOIN
                  MSLCatalog.LearnerCourseActivity AS activity ON mlxuser.UserID = activity.UserID INNER JOIN
                  MSLCatalog.Product AS product ON activity.CourseID = product.ProductID where ProductID in
				  (select CourseID from MSLCatalog.Course where CourseID in (select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid) or MasterCourseID in (select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid))

-- full list
/*
SELECT activity.UserID, mlxuser.FirstName + ' ' + mlxuser.LastName AS Name, mlxuser.EmailAddress, activity.NumberCompletedModules, activity.CreateDatetime AS JoiningDate, activity.NumCompletedAssessments, 
activity.Score, (SELECT OrganizationName from MSLCatalog.Organization
WHERE   (OrganizationID = (SELECT OrganizationID FROM MSLCatalog.LearningPlan WHERE   (LearningPlanID =
(SELECT LearningPlanID FROM      MSLCatalog.LearningPlanProducts WHERE   (ProductID = course.CourseID)))))) AS OrganizationName
FROM     MSLCatalog.MLXUser AS mlxuser INNER JOIN MSLCatalog.LearnerCourseActivity AS activity ON mlxuser.UserID = activity.UserID INNER JOIN
MSLCatalog.Course AS course ON activity.CourseID = course.CourseID where course.CourseID in 
(select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid) or MasterCourseID in (select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid)
*/
set @id+=1
end

-- Registration Trend
declare @@RTbl table (reg_date nvarchar(max), reg_count int, vid_count int, kc_count int)
declare @stdate datetime='2014-08-8', @eddate datetime, @tdate datetime= CONVERT (date, SYSDATETIME())
set @eddate=@stdate+1
while (@eddate<=@tdate+1)
begin
Insert into @@RTbl 
select convert(date,@stdate), 
(select count(*) from mslcatalog.learningplanusermap where createdatetime>=@stdate and createdatetime<@eddate),
(select count(*) from MSLCatalog.LearnerModuleProgress where AddedDate>=@stdate and AddedDate<@eddate and IsKC=0 and CourseId!=5214),
(select count(*) from MSLCatalog.LearnerModuleProgress where AddedDate>=@stdate and AddedDate<@eddate and IsKC=1 and CourseId!=5214)
--select convert(date,@stdate), count(*) from mslcatalog.learningplanusermap where createdatetime>=@stdate and createdatetime<@eddate
set @stdate+=1; set @eddate=@stdate+1
end
select * from @@RTbl


-- Univ wise Enrollment & Activity
--declare @id int
declare @totalcnt int
declare @ListQ table ( University varchar(100), StartDate varchar(1000), EndDate varchar(1000), COURSE int, USERS int, QUIZ int, VIDEO int, ALLVIDEO int )
declare @univ varchar(100), @univname varchar(100), @countc int, @countr int, @countk int, @countv int, @countvv int, @startdate varchar(100), @enddate varchar(100), @curdate varchar(100)
declare @UnivDate table ( UniversityName varchar(100), University varchar(100), startdate varchar(100), enddate varchar(100))

-- Set UnivTab Table with Name/Code
declare @UnivTab table ( UniversityName varchar(100), UniversityCode varchar(100))
insert into @UnivTab values 
('GTU', '24063'),('PUNE', '24067'),('MEC','24327'),('MHRD', '24328'),('ANNA', '24329'),('RTU', '24330'),
('VTU', '24331'),('UPTU', '24332'),('RGPV', '24333'),('PTU', '24334'),
('ED-VANTAGE', '24335'),('MIC', '24336'),('BABA', '24337'),('MUMB', '24338');
set @totalcnt = ( select count(*) from @UnivTab)
set @id = 1
while (@id <= @totalcnt)
begin
set @univname = (select UniversityName from (select row_number() over (order by Rand() desc) as Rno,* from @UnivTab) T where T.Rno = @id)
set @univ = (select UniversityCode from (select row_number() over (order by Rand() desc) as Rno,* from @UnivTab) T where T.Rno = @id)

--Set UnivDate Table with Name/Code/Dates
set @curdate = cast((SELECT GETDATE()) as date)
set @startdate =  cast((SELECT DATEADD(yy,DATEDIFF(yy,0,GETDATE()),0) 'First Day of Current Year') as date) 
set @startdate = cast(CONVERT(datetime, '20140801') as date) --Starting from 01-Aug-2014
WHILE (@startdate<=@curdate)
BEGIN
SET @enddate = cast((select dateadd(DAY,+7,@startdate)) as date)
insert into @UnivDate values (@univname, @univ, @startdate, @enddate)
SET @startdate = cast((select dateadd(DAY,+7,@startdate)) as date)
END

set @id = (@id + 1)
end

set @totalcnt = ( select count(*) from @UnivDate)
set @id = 1
while @id <= @totalcnt
begin
set @univ = (select University from (select row_number() over (order by Rand() desc) as Rno,* from @UnivDate) T where T.Rno = @id)
set @univname = (select UniversityName from (select row_number() over (order by Rand() desc) as Rno,* from @UnivDate) T where T.Rno = @id)
set @startdate = (select startdate from (select row_number() over (order by Rand() desc) as Rno,* from @UnivDate) T where T.Rno = @id)
set @enddate = (select enddate from (select row_number() over (order by Rand() desc) as Rno,* from @UnivDate) T where T.Rno = @id)

set @countc =
(select count(*) from [MSLCatalog].[LearningPlanUserMap] inner join [MSLCatalog].LearningPlan
on [MSLCatalog].LearningPlan.LearningPlanID = [LearningPlanUserMap].LearningPlanID
where OrganizationID=@univ and MSLCatalog.LearningPlanUserMap.CreateDatetime >= @startdate and MSLCatalog.LearningPlanUserMap.CreateDatetime <= @enddate)
set @countr = 
(select count(*) from mslcatalog.MLXUser where UserId in 
(select UserID from [MSLCatalog].[LearningPlanUserMap] inner join [MSLCatalog].LearningPlan
on [MSLCatalog].LearningPlan.LearningPlanID = [LearningPlanUserMap].LearningPlanID
where OrganizationID = @univ ) and CreateDatetime >= @startdate and CreateDatetime <= @enddate)
set @countv = 
(select count(*) from mslcatalog.LearnerModuleProgress where UserId in 
(select UserID from [MSLCatalog].[LearningPlanUserMap] inner join [MSLCatalog].LearningPlan
on [MSLCatalog].LearningPlan.LearningPlanID = [LearningPlanUserMap].LearningPlanID
where OrganizationID = @univ ) and IsKC=0 and AddedDate >= @startdate and AddedDate <= @enddate)
set @countvv =
(select count(userid) from
(
select userid from MSLCatalog.eventlog where userid in (
select userid from MSLCatalog.LearningPlanUserMap where learningplanid in (select learningplanid from org where OrganizationID = @univ)
) and type='video' and subtype='play' and EventTime >= @startdate and EventTime <= @enddate
) users)
set @countk = 
(select count(*) from mslcatalog.LearnerModuleProgress where UserId in 
(select UserID from [MSLCatalog].[LearningPlanUserMap] inner join [MSLCatalog].LearningPlan
on [MSLCatalog].LearningPlan.LearningPlanID = [LearningPlanUserMap].LearningPlanID
where OrganizationID = @univ ) and IsKC=1 and courseid!=5214 and AddedDate >= @startdate and AddedDate <= @enddate)

insert into @ListQ values (@univname, @startdate, @enddate, @countc, @countr, @countk, @countv, @countvv)
set @id = @id + 1;
end

select * from @ListQ
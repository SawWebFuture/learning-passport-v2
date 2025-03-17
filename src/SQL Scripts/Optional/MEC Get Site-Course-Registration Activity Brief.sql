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
(select CourseID from MSLCatalog.Course where MasterCourseID in (select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid)))) as 'Quiz-4-Average',
(select sum(score)/count(score) from MSLCatalog.LearnerModuleProgress where ModuleId in 
(select kcId from MSLCatalog.kc where Title like '%QUIZ-5%') and iskc=1 and IsComplete=1 and IsKC=1 and (CourseID in 
(select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid) or CourseID in
(select CourseID from MSLCatalog.Course where MasterCourseID in (select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootcourseid)))) as 'Quiz-5-Average' 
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

select count(*) as referralcount from mslcatalog.referral
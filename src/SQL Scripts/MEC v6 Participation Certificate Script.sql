-- MEC v4 Participation SQL Script
declare @score int, @rootid int, @rid int = 0, @rcnt int = 0, @quizcount int = 0, @quizscore int = 0
declare @courseTab table (rootid int, coursename varchar(1000), quizcount int, quizscore int)
declare @courseid int, @coursename varchar(100), @totalcnt int, @id int
declare @userid int, @cid int = 0, @ccnt int = 0
declare @Table1 table (coursename varchar(1000), course int, moduleid int, userid int, countq int, score int)
declare @Table2 table (userid int, firstname varchar(1000), lastname varchar(1000), email varchar(1000), coursename varchar(1000), courseid int, rootid int, score int, qcnt int, vcnt int, nregc varchar(1000), regc varchar(1000))
declare @Table3 table (userid int, firstname varchar(1000), lastname varchar(1000), email varchar(1000), coursename varchar(1000), courseid int, rootid int, score int, qcnt int, vcnt int, nregc varchar(1000), regc varchar(1000))

--insert into @courseTab values (11,'Computer Networks', 4, 400),(12,'Design and Analysis of Algorithms', 4, 400),(13,'Data Structures', 4, 400),(14,'Theory of Computation', 4, 400)
insert into @courseTab values (11,'Computer Networks', 4, 280),(12,'Design and Analysis of Algorithms', 4, 280),(13,'Data Structures', 4, 280),(14,'Theory of Computation', 4, 280),(15,'Linear Algebra', 4, 280)
--insert into @courseTab values (15,'Linear Algebra', 4, 280),(16,'Advanced Machine Learning', 4, 280),(17,'Discrete Mathematics', 4, 280)
--insert into @courseTab values (11,'Computer Networks', 4, 200),(12,'Design and Analysis of Algorithms', 4, 200),(13,'Data Structures', 4, 200),(14,'Theory of Computation', 4, 200)
--insert into @courseTab values (11,'Computer Networks', 4, 100),(12,'Design and Analysis of Algorithms', 4, 100),(13,'Data Structures', 4, 100),(14,'Theory of Computation', 4, 100)
--insert into @courseTab values (11,'Computer Networks', 4, 000),(12,'Design and Analysis of Algorithms', 4, 000),(13,'Data Structures', 4, 000),(14,'Theory of Computation', 4, 00)
insert into @Table1 select  CourseId,courseid,moduleid,userid,count(CourseId) as countq,sum(Score) as score from MSLCatalog.LearnerModuleProgress where iskc=1 and CourseId in (select ProductID from MSLCatalog.Product where IsActive=1) group by Moduleid,CourseId,UserId order by countq desc
SET NOCOUNT ON

--Loop thru courseTab
set @rcnt = (select count (*) from @courseTab)
set @rid = 1
while @rid <= @rcnt
begin
set @rootid = (select rootid from (select row_number() over (order by Rand() desc) as Rno,* from @courseTab) T where T.Rno = @rid)
set @quizcount = (select quizcount from (select row_number() over (order by Rand() desc) as Rno,* from @courseTab) T where T.Rno = @rid)
set @quizscore = (select quizscore from (select row_number() over (order by Rand() desc) as Rno,* from @courseTab) T where T.Rno = @rid)

insert into @Table2 (userid,courseid) select UserId, course from @Table1 group by UserId, course having course!=5214 and course in (select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootid) OR course in (select CourseID from MSLCatalog.course where MasterCourseID in (select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@rootid))
UPDATE @Table2 set firstname= i.FirstName, lastname= i.lastname, email = i.EmailAddress, regc=i.College FROM (SELECT userid, FirstName, lastname, EmailAddress,College FROM  MSLCatalog.MLXUser) i WHERE i.UserID=[@Table2].userid
UPDATE @Table2 set coursename= i.ProductName FROM (SELECT productid,ProductName FROM  MSLCatalog.Product) i WHERE i.ProductID=[@Table2].courseid
update @Table2 set nregc=(select subscriptionname from mslcatalog.subscription where offerid in (select offerid from mslcatalog.offerproduct where productid=[@Table2].courseid)) 
UPDATE @Table2 set rootid= i.RootCourseID FROM (SELECT RootCourseID,ProductID FROM  MSLCatalog.RootCourseProduct) i WHERE i.ProductID=[@Table2].courseid or i.ProductID=(select MasterCourseID from MSLCatalog.Course where CourseID=[@Table2].courseid)
UPDATE @Table2 set vcnt=(select count(*) from MSLCatalog.LearnerModuleProgress where IsKC=0 and userid=[@Table2].userid and CourseId=[@Table2].courseid)
UPDATE @Table2 set qcnt=(select count(*) from MSLCatalog.LearnerModuleProgress where IsKC=1 and userid=[@Table2].userid and CourseId=[@Table2].courseid)
if (@quizcount=4)
UPDATE @Table2 set score=(select sum(a.score) from (select top 4 score from MSLCatalog.LearnerModuleProgress where IsKC=1 and userid=[@Table2].userid and CourseId=[@Table2].courseid order by Score desc) as a)
if (@quizcount=5)
UPDATE @Table2 set score=(select sum(a.score) from (select top 5 score from MSLCatalog.LearnerModuleProgress where IsKC=1 and userid=[@Table2].userid and CourseId=[@Table2].courseid order by Score desc) as a)

--select * from @Table2 where qcnt>=@quizcount and score>=@quizscore and regc!='' order by score desc
--select * from @Table2 order by score desc
--select count(*) as Total from @Table2 
--select count(*) as Eligible from @Table2 where qcnt>=@quizcount and score>=@quizscore 
insert into @Table3 select * from @Table2 where qcnt>=@quizcount and score>=@quizscore order by userid
delete from @Table2
set @rid+=1
end

select * from @Table3 
--select count(*) from @Table3 --where regc != ''
--select count(*) from @Table3 where regc is NULL
SET NOCOUNT OFF
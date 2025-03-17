declare @rootcourseid int=2, @CourseName varchar(2000)='Computer Networks (Spring 2015)', @CourseNameTop varchar(2000)='Computer Networks', @courseid int=11114, @courseid_new int=11118, @userid int=133, @univid int=24339, @courseicon varchar(max)='https://mlxstorage.blob.core.windows.net/images/CN_Icon.JPG', @qid int=630, @quiztitle varchar(max)='CN-QUIZ-2 Due 10.Dec - Framing,LinkLayer,Ethernet', @qid2 int=637, @quiztitle2 varchar(max)='CN-QUIZ-3 Due 10.Dec - Switching'
--declare @rootcourseid int=3, @CourseName varchar(2000)='Design and Analysis of Algorithms (Spring 2015)',@CourseNameTop varchar(2000)='Design and Analysis of Algorithms', @courseid int=11115, @courseid_new int=11119, @userid int=133, @univid int=24339, @courseicon varchar(max)='https://mlxstorage.blob.core.windows.net/images/algoDesign.jpg', @Qid int=167, @quiztitle varchar(max)='DAA-QUIZ-3 Due 10.Dec - Analysis of recursive/non-recursive, Brute Force Methods', @qid2 int=213, @quiztitle2 varchar(max)='DAA-QUIZ-4 Due 10.Dec - Greedy algorithms: Job sequencing, Intro to dynamic programming'
--declare @rootcourseid int=4, @CourseName varchar(2000)='Data Structures (Spring 2015)', @CourseNameTop varchar(2000)='Data Structures', @courseid int=11116, @courseid_new int=11120, @userid int=133, @univid int=24339, @courseicon varchar(max)='https://mlxstorage.blob.core.windows.net/images/DS_Icon.jpg', @Qid int=616, @quiztitle varchar(max)='DS-QUIZ-2 Due 10.Dec - Stacks,Queues', @qid2 int=644, @quiztitle2 varchar(max)='DS-QUIZ-3 Due 10.Dec - Trees'
--TODO FIX coursename, Qid, declare @rootcourseid int=5, @CourseName varchar(2000)='Theory of Computation (Spring 2015)', @CourseNameTop varchar(2000)='Theory of Computation', @courseid int=11117, @courseid_new int=11121, @userid int=133, @univid int=24327, @courseicon varchar(max)='https://mlxstorage.blob.core.windows.net/images/TOC_Icon.jpg', @Qid int=616, @quiztitle varchar(max)='TOC-QUIZ-2 Due 10.Dec - Stacks,Queues', @qid2 int=644, @quiztitle2 varchar(max)='TOC-QUIZ-3 Due 10.Dec - Trees'

declare @Cid int, @Kid int
declare @Exist_OrgId int, @Exist_BaseCollegeId int
declare @itemid int, @totalcnt int, @id int, @row int, @item1 varchar(max), @item2 varchar(max)
declare @@Course_List table (LessonId int, Title varchar(max), Url varchar(max), P1 varchar(max), P2 varchar(max), P3 varchar(max), P4 varchar(max), P5 varchar(max), DisplayOrder int)
DECLARE @OrgId INT, @CNBaseCourseId INT, @CNOfferName VARCHAR(1024), @CNBaseOfferName VARCHAR(1024), @CNOfferID INT
declare @P1 VARCHAR(1024), @P2 VARCHAR(1024), @P3 VARCHAR(1024), @P4 VARCHAR(1024), @P5 VARCHAR(1024), @DOrder int

--Add new course to Univ, Already done
--exec mslcatalog.spCreateMasterCourse @CourseName, @univid, NULL, @CourseNameTop, @courseid_new
--set @courseid_new=(select top 1 ProductID from MSLCatalog.Product order by ProductID desc)

-- TODO: Populate derived courses here, if needed
-- Read current non-KC course items 
set @totalcnt = (select count(*) from MSLCatalog.CourseItems where CourseId=@Courseid and IsKC=0 and IsPublished=1)
set @id = 1
while @id <= @totalcnt
begin

set @row= (select itemid from (select row_number() over (order by Rand() desc) as Rno,* from MSLCatalog.CourseItems where CourseId=@Courseid and IsKC=0 and IsPublished=1) T where T.Rno = @id)
insert into @@Course_List (LessonId,Title,Url,P1,P2,P3,P4,P5,DisplayOrder) 
SELECT
@row,
(select Title from MSLCatalog.Lesson where LessonId in (select ItemId from MSLCatalog.CourseItems where CourseId=@Courseid and LessonId=@row)),
(select Url from MSLCatalog.Lesson where LessonId in (select ItemId from MSLCatalog.CourseItems where CourseId=@Courseid and LessonId=@row)),
(select AuxPptUrl from MSLCatalog.Lesson where LessonId in (select ItemId from MSLCatalog.CourseItems where CourseId=@Courseid and LessonId=@row)),
(select AuxVideoUrl from MSLCatalog.Lesson where LessonId in (select ItemId from MSLCatalog.CourseItems where CourseId=@Courseid and LessonId=@row)),
(select AuxWordUrl from MSLCatalog.Lesson where LessonId in (select ItemId from MSLCatalog.CourseItems where CourseId=@Courseid and LessonId=@row)),
(select AuxZipUrl from MSLCatalog.Lesson where LessonId in (select ItemId from MSLCatalog.CourseItems where CourseId=@Courseid and LessonId=@row)),
(select AuxPdfUrl from MSLCatalog.Lesson where LessonId in (select ItemId from MSLCatalog.CourseItems where CourseId=@Courseid and LessonId=@row)),
(select top 1 DisplayOrder from MSLCatalog.CourseItems where CourseId=@Courseid and ItemId=@row)
set @id = @id + 1;
end
select * from @@Course_List

-- Populate new course contents
set @totalcnt = (select count (*) from @@Course_List)
set @id = 1
while @id <= @totalcnt
begin
set @item1 = (select Title from (select row_number() over (order by Rand() desc) as Rno,* from @@Course_List) T where T.Rno = @id)
set @item2 = (select url from (select row_number() over (order by Rand() desc) as Rno,* from @@Course_List) T where T.Rno = @id)
set @P1 = (select P1 from (select row_number() over (order by Rand() desc) as Rno,* from @@Course_List) T where T.Rno = @id)
set @P2 = (select P2  from (select row_number() over (order by Rand() desc) as Rno,* from @@Course_List) T where T.Rno = @id)
set @P3 = (select P3  from (select row_number() over (order by Rand() desc) as Rno,* from @@Course_List) T where T.Rno = @id)
set @P4 = (select P4  from (select row_number() over (order by Rand() desc) as Rno,* from @@Course_List) T where T.Rno = @id)
set @P5 = (select P5  from (select row_number() over (order by Rand() desc) as Rno,* from @@Course_List) T where T.Rno = @id)
set @DOrder = (select DisplayOrder from (select row_number() over (order by Rand() desc) as Rno,* from @@Course_List) T where T.Rno = @id)

--select @item1 as item, @item2 as url
INSERT INTO [MSLCatalog].[Lesson] ([AuthorId],[Title],[Description],[Url],[AuxPptUrl],[AuxVideoUrl],[AuxWordUrl],[AuxZipUrl],[AuxPdfUrl]) VALUES (@userid,@item1,'',@item2,@P1,@P2,@P3,@P4,@P5)
set @itemid = SCOPE_IDENTITY()
INSERT INTO [MSLCatalog].[CourseItems] ([CourseId],[ItemId],[DisplayOrder],[IsKC],[IsPublished]) VALUES (@courseid_new,@itemid,@DOrder,0,1)

set @id = @id + 1;
end

insert into MSLCatalog.RootCourseProduct values (@rootcourseid,@courseid_new,SYSDATETIME())
update MSLCatalog.Product set courseimage=@courseicon where ProductID=@courseid_new

/*
-------------------- NEW KC SECTION -------------------

-- Insert Qs into KC for selecte courses
--select * from MSLCatalog.CourseItems where CourseId=@courseid and IsKC=1 and isPublished=1
--select * from MSLCatalog.KCQuestion where KCId=335
set @Cid =@courseid_new
select @Cid as COURSE
INSERT INTO [MSLCatalog].[KC] ([AuthorId],[TotalScore],[TotalQuestions],[CreateDatetime],[StartDatetime],[EndDatetime],[Title],[Description])
     VALUES (133,100,7,'2014-12-01 14:15:14.1730000','2014-12-01 00:00:00.0000000','2014-12-12 23:59:00.0000000',@quiztitle,'')
set @Kid = SCOPE_IDENTITY()

INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,0)

set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,1)

set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,2)

set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,3)

set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,4)

set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,5)

set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,6)

-- Add to course
INSERT INTO [MSLCatalog].[CourseItems] ([CourseId],[ItemId],[DisplayOrder],[IsKC],[IsPublished]) VALUES (@Cid,@Kid,0,1,1)


set @Qid=@qid2
set @quiztitle=@quiztitle2
INSERT INTO [MSLCatalog].[KC] ([AuthorId],[TotalScore],[TotalQuestions],[CreateDatetime],[StartDatetime],[EndDatetime],[Title],[Description])
     VALUES (133,100,7,'2014-12-01 14:15:14.1730000','2014-12-01 00:00:00.0000000','2014-12-12 23:59:00.0000000',@quiztitle,'')
set @Kid = SCOPE_IDENTITY()

INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,0)

set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,1)

set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,2)

set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,3)

set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,4)

set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,5)

set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,6)

-- Add to course
INSERT INTO [MSLCatalog].[CourseItems] ([CourseId],[ItemId],[DisplayOrder],[IsKC],[IsPublished]) VALUES (@Cid,@Kid,0,1,1)
*/

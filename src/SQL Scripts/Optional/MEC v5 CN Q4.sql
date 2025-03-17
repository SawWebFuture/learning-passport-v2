declare @tagid int=81 -- 55/daa, 81/computernetworks, 83/datastructures, 82/theoryofcomputation
declare @RootCourseID int=6 --3/daa, 2/cn, 4/ds, 5/toc
declare @Cid int, @Kid int, @Qid int, @cnt int, @id int;
declare @@CTbl table (courseid int)
insert into @@CTbl select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@RootCourseID

set @cnt=(select count(*) from @@CTbl)
set @id=1
while (@id<=@cnt)
begin
set @Cid = (select courseid from (select row_number() over (order by Rand() desc) as Rno,* from @@CTbl) T where T.Rno = @id)
select @Cid as COURSE
set @Qid = 658; 

INSERT INTO [MSLCatalog].[KC] ([AuthorId],[TotalScore],[TotalQuestions],[CreateDatetime],[StartDatetime],[EndDatetime],[Title],[Description])
	 VALUES (133,100,7,'2015-05-28 14:15:14.1730000','2015-05-31 00:00:00.0000000','2015-07-01 23:59:00.0000000','CN-QUIZ-4 Due 30.June - Network Layer','')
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

set @id+=1
end

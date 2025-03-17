declare @tagid int=55 -- 55/daa, 81/computernetworks, 83/datastructures, 82/theoryofcomputation
declare @RootCourseID int=7
declare @Cid int, @Kid int, @Qid int, @cnt int, @id int;
declare @@CTbl table (courseid int)
--insert into @@CTbl select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@RootCourseID

-- gtu,pune,rtu,vtu,mec,mhrd,edv,mic,msp,mscc
delete @@CTbl 
insert into @@CTbl values (20726),(20829),(21355),(21593),(23006),(20894),(22840),(22919),(23007),(28992)
set @cnt=(select count(*) from @@CTbl)
set @id=1
while (@id<=@cnt)
begin
set @Cid = (select courseid from (select row_number() over (order by Rand() desc) as Rno,* from @@CTbl) T where T.Rno = @id)
select @Cid as COURSE
set @Qid = 220; 

INSERT INTO [MSLCatalog].[KC] ([AuthorId],[TotalScore],[TotalQuestions],[CreateDatetime],[StartDatetime],[EndDatetime],[Title],[Description])
	 VALUES (133,100,7,'2015-06-11 14:15:14.1730000','2015-06-10 00:00:00.0000000','2015-07-01 23:59:00.0000000','SPRING2015-DAA-QUIZ-5 Due 15.Jan.2015 - P,NP,NP complete,RabinKarps algorithm and N queens problem','')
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


-- ptu,uptu					
delete @@CTbl 
insert into @@CTbl values (22749),(21800)

set @cnt=(select count(*) from @@CTbl)
set @id=1
while (@id<=@cnt)
begin
set @Cid = (select courseid from (select row_number() over (order by Rand() desc) as Rno,* from @@CTbl) T where T.Rno = @id)
select @Cid as COURSE
set @Qid = 220; 

INSERT INTO [MSLCatalog].[KC] ([AuthorId],[TotalScore],[TotalQuestions],[CreateDatetime],[StartDatetime],[EndDatetime],[Title],[Description])
	 VALUES (133,100,7,'2015-06-11 14:15:14.1730000','2015-06-10 00:00:00.0000000','2015-07-01 23:59:00.0000000','SPRING2015-DAA-QUIZ-5 Due 15.Jan.2015 - P,NP,NP complete,Prims and Kruskals algorithms','')
set @Kid = SCOPE_IDENTITY()

INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,0)

set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,1)

set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,2)

set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,3)

set @Qid=227
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,4)

set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,5)

set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,6)

-- Add to course
INSERT INTO [MSLCatalog].[CourseItems] ([CourseId],[ItemId],[DisplayOrder],[IsKC],[IsPublished]) VALUES (@Cid,@Kid,0,1,1)

set @id+=1
end



-- anna,rgpv,baba					
delete @@CTbl 
insert into @@CTbl values (21029),(22524),(22985)

set @cnt=(select count(*) from @@CTbl)
set @id=1
while (@id<=@cnt)
begin
set @Cid = (select courseid from (select row_number() over (order by Rand() desc) as Rno,* from @@CTbl) T where T.Rno = @id)
select @Cid as COURSE
set @Qid = 220; 

INSERT INTO [MSLCatalog].[KC] ([AuthorId],[TotalScore],[TotalQuestions],[CreateDatetime],[StartDatetime],[EndDatetime],[Title],[Description])
	 VALUES (133,100,7,'2015-06-11 14:15:14.1730000','2015-06-10 00:00:00.0000000','2015-07-01 23:59:00.0000000','SPRING2015-DAA-QUIZ-5 Due 15.Jan.2015 - P,NP,NP complete,N queens problem,Prims and Kruskals algorithms','')
set @Kid = SCOPE_IDENTITY()

INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,0)

set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,1)

set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,2)

set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,3)

set @Qid=227
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,4)

set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,5)

set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,6)

-- Add to course
INSERT INTO [MSLCatalog].[CourseItems] ([CourseId],[ItemId],[DisplayOrder],[IsKC],[IsPublished]) VALUES (@Cid,@Kid,0,1,1)

set @id+=1
end


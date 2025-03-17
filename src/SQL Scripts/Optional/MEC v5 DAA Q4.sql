/*
select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=2
CN:6183,6365,5218,8730,5544,5751,5958,6286,6452,10906							- gtu,mhrd,anna,rtu,vtu-1,vtu-2,rgpv,edv,mic,baba
--insert into @@CTbl select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=2

select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=3
DAA:6504,6607,6672,6759,7085,7323,7530,8254,8479,8570,8649,8701					- gtu,pune,mhrd,anna,rtu,vtu,uptu,rgpv,ptu,edv,mic,baba
--insert into @@CTbl select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=3
--insert into @@CTbl values (6504),(6607),(6672),(6759),(7085),(7323),(7530),(8254),(8479),(8570),(8649),(8701) --DAA

select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=4
DS:10244,10685,8969,10347,9520,9295,10606,10554,11028							- gtu,mhrd,anna,vtu,uptu,rgpv,edv,mic,baba
--insert into @@CTbl select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=4

select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=5
TOC:5189																		- mec
--insert into @@CTbl select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=5
*/

declare @tagid int=55 -- 55/daa, 81/computernetworks, 83/datastructures, 82/theoryofcomputation
declare @RootCourseID int=7 --3/daa, 2/cn, 4/ds, 5/toc
declare @Cid int, @Kid int, @Qid int, @cnt int, @id int;
declare @@CTbl table (courseid int)
--insert into @@CTbl select ProductID from MSLCatalog.RootCourseProduct where RootCourseID=@RootCourseID

-- gtu,pune,rtu,vtu,mec,mhrd,edv,mic,ptu,uptu,anna,rgpv,baba,msp,mscc
delete @@CTbl 
insert into @@CTbl values (20726),(20829),(21355),(21593),(23006),(20894),(22840),(22919),(22749),(21800),(21029),(22524),(22985),(23007),(28992)
set @cnt=(select count(*) from @@CTbl)
set @id=1
while (@id<=@cnt)
begin
set @Cid = (select courseid from (select row_number() over (order by Rand() desc) as Rno,* from @@CTbl) T where T.Rno = @id)
select @Cid as COURSE
set @Qid = 213; 

INSERT INTO [MSLCatalog].[KC] ([AuthorId],[TotalScore],[TotalQuestions],[CreateDatetime],[StartDatetime],[EndDatetime],[Title],[Description])
	 VALUES (133,100,7,'2015-05-28 14:15:14.1730000','2015-05-31 15:00:00.0000000','2015-07-01 23:59:00.0000000','DAA-QUIZ-4 Due 30.Jun - Greedy algorithms: Job sequencing, Intro to dynamic programming','')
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

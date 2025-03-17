declare @@KC_List table ( item varchar(max),q1 int,q2 int,q3 int,q4 int,q5 int,q6 int,q7 int,q8 int,q9 int, q10 int,q11 int,q12 int,q13 int, q14 int,q15 int,q16 int)
declare @@KC_List2 table ( item varchar(max),q1 int,q2 int,q3 int,q4 int,q5 int,q6 int,q7 int,q8 int,q9 int, q10 int,q11 int,q12 int,q13 int, q14 int,q15 int,q16 int, q17 int)
declare @CreateDatetime varchar(1000)='2015-08-08 14:15:14.1730000'
declare @StartDatetime varchar(1000)='2015-09-19 8:29:00.0000000'
declare @EndDatetime varchar(1000)='2015-09-19 11:29:00.0000000'
declare @userid int, @itemid int, @totalcnt int, @id int
declare @item1 varchar(max), @item2 varchar(max)
declare @Cid int, @Kid int, @Qid int;
set @userid = 133; set @Cid = 5214

-- No HC
delete @@KC_List
Insert Into @@KC_List Values
('MEC CN Exam (Spring 2015)',	869,	862,	851,	852,	866,	858,	861,	864,	863,	859,	867,	865,	860,	856,	857,	868),
('MEC CN Exam (Spring 2015)',	869,	866,	865,	852,	851,	867,	859,	857,	862,	864,	858,	868,	863,	856,	861,	860),
('MEC CN Exam (Spring 2015)',	869,	858,	861,	860,	868,	851,	867,	863,	862,	857,	866,	865,	864,	856,	859,	852),
('MEC CN Exam (Spring 2015)',	869,	858,	862,	859,	866,	851,	868,	864,	865,	863,	852,	857,	867,	861,	860,	856),
('MEC CN Exam (Spring 2015)',	869,	851,	857,	863,	865,	856,	862,	859,	866,	864,	852,	861,	860,	868,	867,	858),
('MEC CN Exam (Spring 2015)',	869,	866,	856,	862,	864,	857,	852,	859,	867,	860,	851,	865,	858,	863,	861,	868),
('MEC CN Exam (Spring 2015)',	869,	857,	852,	865,	860,	867,	866,	864,	856,	861,	858,	868,	863,	859,	851,	862),
('MEC CN Exam (Spring 2015)',	869,	860,	865,	857,	852,	862,	867,	851,	859,	866,	863,	868,	864,	861,	858,	856)
;

set @totalcnt = (select count (*) from @@KC_List)
set @id = 1
while @id <= @totalcnt
begin
set @item1 = (select item from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List) T where T.Rno = @id)
--select @item1 as item, @item2 as url
-- Create KC
 INSERT INTO [MSLCatalog].[KC] ([AuthorId],[TotalScore],[TotalQuestions],[CreateDatetime],[StartDatetime],[EndDatetime],[Title],[Description]) VALUES (133,100,16,@CreateDatetime,@StartDatetime,@EndDatetime,@item1,'')
set @Kid = SCOPE_IDENTITY()

-- Insert New Q into KC
set @item2 = (select q1 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q2 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q3 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q4 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q5 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q6 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q7 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q8 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q9 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q10 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q11 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q12 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q13 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q14 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q15 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q16 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)

-- Insert KC into Course
INSERT INTO [MSLCatalog].[CourseItems] ([CourseId],[ItemId],[DisplayOrder],[IsKC],[IsPublished]) VALUES (@Cid,@Kid,0,1,1)
update MSLCatalog.CourseItems set IsPublished = 1 where CourseId IN (select ProductID from MSLCatalog.Product where ProductTypeID = 7)
update MSLCatalog.KC set IsExamMode = 1 where KCId IN (select CI.ItemId from MSLCatalog.CourseItems as CI where CI.CourseId in (select ProductID from MSLCatalog.Product where ProductTypeID = 7))
set @id = @id + 1;
end

/*
-- HC1
delete @@KC_List2
Insert Into @@KC_List2 Values
('MEC DAA Exam (Fall 2014)', 	726,	584,	736,	746,	733,	741,	729,	750,	756,	752,	760,	764,	768,	773,	778,	782,	727),
('MEC DAA Exam (Fall 2014)', 	726,	584,	741,	730,	733,	745,	736,	756,	750,	760,	752,	764,	768,	776,	774,	782,	727),
('MEC DAA Exam (Fall 2014)', 	726,	584,	735,	741,	745,	736,	730,	760,	752,	756,	750,	764,	768,	773,	779,	782,	727),
('MEC DAA Exam (Fall 2014)', 	726,	584,	729,	736,	747,	742,	734,	752,	756,	749,	760,	764,	768,	775,	777,	781,	727),
('MEC DAA Exam (Fall 2014)', 	726,	584,	745,	736,	741,	730,	733,	749,	752,	760,	756,	764,	768,	772,	776,	783,	727),
('MEC DAA Exam (Fall 2014)', 	726,	584,	736,	741,	730,	732,	746,	760,	752,	751,	756,	764,	768,	774,	777,	782,	727),
('MEC DAA Exam (Fall 2014)', 	726,	584,	747,	733,	729,	741,	736,	752,	750,	760,	756,	764,	768,	775,	783,	778,	727),
('MEC DAA Exam (Fall 2014)', 	726,	584,	742,	746,	732,	728,	736,	752,	756,	760,	749,	764,	768,	775,	782,	778,	727)
;

set @totalcnt = (select count (*) from @@KC_List2)
set @id = 1
while @id <= @totalcnt
begin
set @item1 = (select item from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
--select @item1 as item, @item2 as url
-- Create KC
INSERT INTO [MSLCatalog].[KC] ([AuthorId],[TotalScore],[TotalQuestions],[CreateDatetime],[StartDatetime],[EndDatetime],[Title],[Description])
VALUES (133,100,17,@CreateDatetime,@StartDatetime,@EndDatetime,@item1,'')
set @Kid = SCOPE_IDENTITY()

-- Insert New Q into KC
set @item2 = (select q1 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q2 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q3 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q4 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q5 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q6 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q7 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q8 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q9 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q10 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q11 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q12 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q13 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q14 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q15 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q16 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q17 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)

-- Insert KC into Course
INSERT INTO [MSLCatalog].[CourseItems] ([CourseId],[ItemId],[DisplayOrder],[IsKC],[IsPublished]) VALUES (@Cid,@Kid,0,1,1)
update MSLCatalog.CourseItems set IsPublished = 1 where CourseId IN (select ProductID from MSLCatalog.Product where ProductTypeID = 7)
update MSLCatalog.KC set IsExamMode = 1 where KCId IN (select CI.ItemId from MSLCatalog.CourseItems as CI where CI.CourseId in (select ProductID from MSLCatalog.Product where ProductTypeID = 7))
set @id = @id + 1;
end


-- HC2
delete @@KC_List2
Insert Into @@KC_List2 Values
('MEC DAA Exam (Fall 2014)', 	726,	585,	736,	746,	733,	741,	729,	750,	756,	752,	760,	764,	768,	773,	778,	782,	727),
('MEC DAA Exam (Fall 2014)', 	726,	585,	741,	730,	733,	745,	736,	756,	750,	760,	752,	764,	768,	776,	774,	782,	727),
('MEC DAA Exam (Fall 2014)', 	726,	585,	735,	741,	745,	736,	730,	760,	752,	756,	750,	764,	768,	773,	779,	782,	727),
('MEC DAA Exam (Fall 2014)', 	726,	585,	729,	736,	747,	742,	734,	752,	756,	749,	760,	764,	768,	775,	777,	781,	727),
('MEC DAA Exam (Fall 2014)', 	726,	585,	745,	736,	741,	730,	733,	749,	752,	760,	756,	764,	768,	772,	776,	783,	727),
('MEC DAA Exam (Fall 2014)', 	726,	585,	736,	741,	730,	732,	746,	760,	752,	751,	756,	764,	768,	774,	777,	782,	727),
('MEC DAA Exam (Fall 2014)', 	726,	585,	747,	733,	729,	741,	736,	752,	750,	760,	756,	764,	768,	775,	783,	778,	727),
('MEC DAA Exam (Fall 2014)', 	726,	585,	742,	746,	732,	728,	736,	752,	756,	760,	749,	764,	768,	775,	782,	778,	727)
;

set @totalcnt = (select count (*) from @@KC_List2)
set @id = 1
while @id <= @totalcnt
begin
set @item1 = (select item from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
--select @item1 as item, @item2 as url
-- Create KC
INSERT INTO [MSLCatalog].[KC] ([AuthorId],[TotalScore],[TotalQuestions],[CreateDatetime],[StartDatetime],[EndDatetime],[Title],[Description])
VALUES (133,100,17,@CreateDatetime,@StartDatetime,@EndDatetime,@item1,'')
set @Kid = SCOPE_IDENTITY()

-- Insert New Q into KC
set @item2 = (select q1 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q2 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q3 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q4 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q5 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q6 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q7 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q8 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q9 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q10 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q11 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q12 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q13 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q14 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q15 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q16 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)
set @item2 = (select q17 from (select row_number() over (order by Rand() desc) as Rno,* from @@KC_List2) T where T.Rno = @id)
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@item2,0)

-- Insert KC into Course
INSERT INTO [MSLCatalog].[CourseItems] ([CourseId],[ItemId],[DisplayOrder],[IsKC],[IsPublished]) VALUES (@Cid,@Kid,0,1,1)
update MSLCatalog.CourseItems set IsPublished = 1 where CourseId IN (select ProductID from MSLCatalog.Product where ProductTypeID = 7)
update MSLCatalog.KC set IsExamMode = 1 where KCId IN (select CI.ItemId from MSLCatalog.CourseItems as CI where CI.CourseId in (select ProductID from MSLCatalog.Product where ProductTypeID = 7))
set @id = @id + 1;
end

*/
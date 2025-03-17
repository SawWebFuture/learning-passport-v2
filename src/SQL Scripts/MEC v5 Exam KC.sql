declare @@KC_List table ( item varchar(max),q1 int,q2 int,q3 int,q4 int,q5 int,q6 int,q7 int,q8 int,q9 int, q10 int,q11 int,q12 int,q13 int, q14 int,q15 int,q16 int)
declare @@KC_List2 table ( item varchar(max),q1 int,q2 int,q3 int,q4 int,q5 int,q6 int,q7 int,q8 int,q9 int, q10 int,q11 int,q12 int,q13 int, q14 int,q15 int,q16 int, q17 int)
declare @CreateDatetime varchar(1000)='2015-08-21 14:15:14.1730000'
declare @StartDatetime varchar(1000)='2015-08-20 8:29:00.0000000'
declare @EndDatetime varchar(1000)='2015-09-20 11:29:00.0000000'
declare @userid int, @itemid int, @totalcnt int, @id int
declare @item1 varchar(max), @item2 varchar(max)
declare @Cid int, @Kid int, @Qid int;
set @userid = 133; set @Cid = 5214

-- No HC
delete @@KC_List
Insert Into @@KC_List Values
('MEC DAA Exam (Spring 2015)',	850,	836,	839,	837,	838,	835,	840,	844,	842,	843,	841,	847,	849,	848,	846,	845),
('MEC DAA Exam (Spring 2015)',	850,	838,	836,	835,	839,	837,	842,	844,	843,	841,	840,	848,	845,	847,	846,	849),
('MEC DAA Exam (Spring 2015)',	850,	839,	836,	838,	837,	835,	841,	843,	844,	840,	842,	847,	849,	845,	846,	848),
('MEC DAA Exam (Spring 2015)',	850,	835,	836,	837,	839,	838,	844,	843,	840,	841,	842,	849,	845,	848,	846,	847),
('MEC DAA Exam (Spring 2015)',	850,	835,	836,	838,	837,	839,	841,	843,	840,	844,	842,	846,	847,	845,	849,	848),
('MEC DAA Exam (Spring 2015)',	850,	837,	839,	835,	838,	836,	842,	841,	844,	843,	840,	845,	848,	847,	849,	846),
('MEC DAA Exam (Spring 2015)',	850,	835,	839,	836,	838,	837,	840,	843,	842,	841,	844,	849,	846,	848,	847,	845),
('MEC DAA Exam (Spring 2015)',	850,	835,	838,	837,	839,	836,	842,	840,	844,	841,	843,	849,	848,	847,	845,	846)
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
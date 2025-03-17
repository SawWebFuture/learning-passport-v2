-- TRANSITION COURSES
SET NOCOUNT ON

-- IMPORTANT: CHANGE THESE VALUES!!!
declare @adminuserid int = 133, @lid varchar(max), @instructorid int, @quiztitle varchar(max)='SPRING2016-QUIZ'
declare @CurrDateTime varchar(max)='2016-02-28 11:11:35.000', @CurrDate varchar(max)='2016-02-28', @QSDateTime varchar(max)='2016-03-01 00:00:00.000', @QEDateTime varchar(max)='2016-07-31 23:59:59.000'
declare @LastSemester varchar(max)='(Fall 2015)', @NextSemester varchar(max)='(Spring 2016)', @MECUniv int = 24327

declare @rootcourseid int, @userid int=133, @courseid_new int, @Delete_rootcourseid int, @Delete_totalcnt int, @Delete_id int, @Delete_univ int, @Delete_college int, @Delete_course int
declare @courseid int, @Exist_OrgId int, @Exist_BaseCollegeId int
declare @itemid int, @totalcnt int, @id int, @row int, @item1 varchar(max), @item2 varchar(max)
declare @insTab table (insid int)
declare @@Course_List table (LessonId int, Title varchar(max), Url varchar(max), P1 varchar(max), P2 varchar(max), P3 varchar(max), P4 varchar(max), P5 varchar(max), DisplayOrder int)
DECLARE @OrgId INT, @CNBaseCourseId INT, @CNOfferName VARCHAR(1024), @CNBaseOfferName VARCHAR(1024), @CNOfferID INT
declare @P1 VARCHAR(1024), @P2 VARCHAR(1024), @P3 VARCHAR(1024), @P4 VARCHAR(1024), @P5 VARCHAR(1024), @DOrder int
declare @@Delete_Course_List table (courseid int, collegeid int, univid int)
DECLARE @OfferName VARCHAR(1024), @subs CURSOR, @emailid varchar(max), @Kid int, @newKid int
declare @CourseTitle varchar(max), @Delete_CourseName varchar(max), @CourseName varchar(max), @courseicon varchar(max)


--Delete CN course for Spring 2016!
set @CourseTitle ='Computer Networks'; set @Delete_CourseName=@CourseTitle+' '+@LastSemester; set @CourseName=@CourseTitle+' '+@NextSemester; set @courseicon='https://mlxstorage.blob.core.windows.net/images/CN_Icon.JPG'
print  'Transition Course: ' + @CourseTitle
insert into MSLCatalog.RootCourse values (@CourseName, @CourseName, @courseicon,'','','',SYSDATETIME())
set @rootcourseid=(select RootCourseID from MSLCatalog.RootCourse where Name=@CourseName)
set @Delete_rootcourseid = (select RootCourseID from MSLCatalog.RootCourse where Name=@Delete_CourseName)
set @Delete_totalcnt = (select count(*) from MSLCatalog.RootCourseProduct where RootCourseID=@Delete_rootcourseid)
set @Delete_id = 1

--- Loop thru base courses, Read course, Populate new course, Delete old course
while @Delete_id <= @Delete_totalcnt
begin
set @courseid= (select productid from (select row_number() over (order by Rand() desc) as Rno,* from MSLCatalog.RootCourseProduct where RootCourseID = @Delete_rootcourseid) T where T.Rno = @Delete_id)
-- Set old courses to inactive state. 
update MSLCatalog.Product set IsActive=0 where ProductID in (select CourseID from MSLCatalog.Course where MasterCourseID=@courseid or courseid=@courseid)
set @Delete_id+=1
end
--select * from @@Delete_Course_List

set @CourseTitle ='Design and Analysis of Algorithms'; set @Delete_CourseName=@CourseTitle+' '+@LastSemester; set @CourseName=@CourseTitle+' '+@NextSemester; set @courseicon='https://mlxstorage.blob.core.windows.net/images/algoDesign.jpg'
print  'Transition Course: ' + @CourseTitle
insert into MSLCatalog.RootCourse values (@CourseName, @CourseName, @courseicon,'','','',SYSDATETIME())
set @rootcourseid=(select RootCourseID from MSLCatalog.RootCourse where Name=@CourseName)
set @Delete_rootcourseid = (select RootCourseID from MSLCatalog.RootCourse where Name=@Delete_CourseName)
set @Delete_totalcnt = (select count(*) from MSLCatalog.RootCourseProduct where RootCourseID=@Delete_rootcourseid)
set @Delete_id = 1

--- Loop thru base courses, Read course, Populate new course, Delete old course
while @Delete_id <= @Delete_totalcnt
begin
set @courseid= (select productid from (select row_number() over (order by Rand() desc) as Rno,* from MSLCatalog.RootCourseProduct where RootCourseID = @Delete_rootcourseid) T where T.Rno = @Delete_id)
set @Exist_BaseCollegeId=(select OfferID from MSLCatalog.OfferProduct where ProductID=@courseid)
set @Exist_OrgId=(select OrganizationID from MSLCatalog.Subscription where OfferID=@Exist_BaseCollegeId)
set @CourseName = (select ProductName from MSLCatalog.Product where ProductID=@courseid)
set @CourseName = REPLACE(@CourseName, @LastSemester, @NextSemester)
insert into @@Delete_Course_List values (@courseid,@Exist_BaseCollegeId,@Exist_OrgId)

-- Create NEW course under existing college id & university id, example:
exec MSLCatalog.spCreateMasterCourse @coursename, '', @Exist_OrgId, @Exist_BaseCollegeId, @OfferName, @adminuserid, @courseicon, @courseid_new out
--select @courseid_new
print @courseid_new
insert into MSLCatalog.RootCourseProduct values (@rootcourseid,@courseid_new,SYSDATETIME())
update MSLCatalog.Product set courseimage=@courseicon where ProductID in (select CourseID from MSLCatalog.Course where MasterCourseID=@courseid_new or courseid=@courseid_new)

if (@Exist_OrgId!=@MECUniv) -- No derived courses for MEC Univ
begin
SET @subs = CURSOR FOR SELECT OrganizationID, offerId From MSLCatalog.Subscription
Open @subs
Fetch NEXT FROM @subs INTO @OrgId, @OfferName
WHILE @@FETCH_STATUS = 0
BEGIN
set @CNOfferID = (select OfferID from MSLCatalog.Offer where OfferID=@OfferName)
set @CNOfferName = (select OfferName from MSLCatalog.Offer where OfferID=@OfferName)
if (@OrgId = @Exist_OrgId and @CNOfferID != @Exist_BaseCollegeId)
begin
--select @CourseName,@Exist_OrgId,@@CNOfferID,@CNOfferName,@courseid_new
exec mslcatalog.spCreateAuxiliaryCourse  @CourseName,'',@Exist_OrgId,@CNOfferID,@CNOfferName,@courseid_new,@adminuserid,@courseicon
end
Fetch NEXT FROM @subs INTO @OrgId, @OfferName
END
ClOSE @subs
DEALLOCATE @subs
update MSLCatalog.Product set courseimage=@courseicon where ProductID in (select CourseID from MSLCatalog.Course where MasterCourseID=@courseid_new or courseid=@courseid_new)
end

-- Read current course items 
set @totalcnt = (select count(*) from MSLCatalog.CourseItems where CourseId=@Courseid and IsKC=0)
set @id = 1
while @id <= @totalcnt
begin

set @row= (select itemid from (select row_number() over (order by Rand() desc) as Rno,* from MSLCatalog.CourseItems where CourseId=@Courseid and IsKC=0) T where T.Rno = @id)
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
--select * from @@Course_List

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
delete from @@Course_List

--Copy KC/quiz from old course
set @totalcnt=(select count(*) from MSLCatalog.KC where KCId in (select ItemId from MSLCatalog.CourseItems where CourseId=@courseid and IsKC=1))
set @row = 1
while @row <= @totalcnt
begin
set @Kid = (select KCId from (select row_number() over (order by Rand() desc) as Rno,* from MSLCatalog.KC where KCId in (select ItemId from MSLCatalog.CourseItems where CourseId=@courseid and IsKC=1)) T where T.Rno = @row)
set @quiztitle = (select Title from MSLCatalog.KC where KCId=@Kid)
set @quiztitle = replace(@quiztitle,'DUE 31.JAN','DUE 31.JUL');
INSERT INTO [MSLCatalog].[KC] ([AuthorId],[TotalScore],[TotalQuestions],[CreateDatetime],[StartDatetime],[EndDatetime],[Title],[Description]) VALUES (133,100,7,@CurrDateTime,@QSDateTime,@QEDateTime,@quiztitle,'')
set @newKid = SCOPE_IDENTITY()
update mslcatalog.kc set title=replace(Title,'FALL2015','SPRING2016')  where KCId=@newKid
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) select @newKid,QuestionId,DisplayOrder from MSLCatalog.KCQuestion where KCId=@Kid
INSERT INTO [MSLCatalog].[CourseItems] ([CourseId],[ItemId],[DisplayOrder],[IsKC],[IsPublished]) VALUES (@courseid_new,@newKid,0,1,1)
set @row+=1
end

-- Set old courses to inactive state. 
update MSLCatalog.Product set IsActive=0 where ProductID in (select CourseID from MSLCatalog.Course where MasterCourseID=@courseid or courseid=@courseid)
set @Delete_id+=1
end
--select * from @@Delete_Course_List


set @CourseTitle='Data Structures'; set @Delete_CourseName=@CourseTitle+' '+@LastSemester; set @CourseName=@CourseTitle+' '+@NextSemester; set @courseicon='https://mlxstorage.blob.core.windows.net/images/DS_Icon.jpg'
print  'Transition Course: ' + @CourseTitle
insert into MSLCatalog.RootCourse values (@CourseName, @CourseName, @courseicon,'','','',SYSDATETIME())
set @rootcourseid=(select RootCourseID from MSLCatalog.RootCourse where Name=@CourseName)
set @Delete_rootcourseid = (select RootCourseID from MSLCatalog.RootCourse where Name=@Delete_CourseName)
set @Delete_totalcnt = (select count(*) from MSLCatalog.RootCourseProduct where RootCourseID=@Delete_rootcourseid)
set @Delete_id = 1

--- Loop thru base courses, Read course, Populate new course, Delete old course
while @Delete_id <= @Delete_totalcnt
begin
set @courseid= (select productid from (select row_number() over (order by Rand() desc) as Rno,* from MSLCatalog.RootCourseProduct where RootCourseID = @Delete_rootcourseid) T where T.Rno = @Delete_id)
set @Exist_BaseCollegeId=(select OfferID from MSLCatalog.OfferProduct where ProductID=@courseid)
set @Exist_OrgId=(select OrganizationID from MSLCatalog.Subscription where OfferID=@Exist_BaseCollegeId)
set @CourseName = (select ProductName from MSLCatalog.Product where ProductID=@courseid)
set @CourseName = REPLACE(@CourseName, @LastSemester, @NextSemester)
insert into @@Delete_Course_List values (@courseid,@Exist_BaseCollegeId,@Exist_OrgId)

-- Create NEW course under existing college id & university id, example:
exec MSLCatalog.spCreateMasterCourse @coursename, '', @Exist_OrgId, @Exist_BaseCollegeId, @OfferName, @adminuserid, @courseicon, @courseid_new out
--select @courseid_new
print @courseid_new
insert into MSLCatalog.RootCourseProduct values (@rootcourseid,@courseid_new,SYSDATETIME())
update MSLCatalog.Product set courseimage=@courseicon where ProductID in (select CourseID from MSLCatalog.Course where MasterCourseID=@courseid_new or courseid=@courseid_new)

if (@Exist_OrgId!=@MECUniv) -- No derived courses for MEC Univ
begin
SET @subs = CURSOR FOR SELECT OrganizationID, offerId From MSLCatalog.Subscription
Open @subs
Fetch NEXT FROM @subs INTO @OrgId, @OfferName
WHILE @@FETCH_STATUS = 0
BEGIN
set @CNOfferID = (select OfferID from MSLCatalog.Offer where OfferID=@OfferName)
set @CNOfferName = (select OfferName from MSLCatalog.Offer where OfferID=@OfferName)
if (@OrgId = @Exist_OrgId and @CNOfferID != @Exist_BaseCollegeId)
begin
--select @CourseName,@Exist_OrgId,@@CNOfferID,@CNOfferName,@courseid_new
exec mslcatalog.spCreateAuxiliaryCourse  @CourseName,'',@Exist_OrgId,@CNOfferID,@CNOfferName,@courseid_new,@adminuserid,@courseicon
end
Fetch NEXT FROM @subs INTO @OrgId, @OfferName
END
ClOSE @subs
DEALLOCATE @subs
update MSLCatalog.Product set courseimage=@courseicon where ProductID in (select CourseID from MSLCatalog.Course where MasterCourseID=@courseid_new or courseid=@courseid_new)
end

-- Read current course items 
set @totalcnt = (select count(*) from MSLCatalog.CourseItems where CourseId=@Courseid and IsKC=0)
set @id = 1
while @id <= @totalcnt
begin

set @row= (select itemid from (select row_number() over (order by Rand() desc) as Rno,* from MSLCatalog.CourseItems where CourseId=@Courseid and IsKC=0) T where T.Rno = @id)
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
--select * from @@Course_List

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
delete from @@Course_List

--Copy KC/quiz from old course
set @totalcnt=(select count(*) from MSLCatalog.KC where KCId in (select ItemId from MSLCatalog.CourseItems where CourseId=@courseid and IsKC=1))
set @row = 1
while @row <= @totalcnt
begin
set @Kid = (select KCId from (select row_number() over (order by Rand() desc) as Rno,* from MSLCatalog.KC where KCId in (select ItemId from MSLCatalog.CourseItems where CourseId=@courseid and IsKC=1)) T where T.Rno = @row)
set @quiztitle = replace(@quiztitle,'DUE 31.JAN','DUE 31.JUL');
INSERT INTO [MSLCatalog].[KC] ([AuthorId],[TotalScore],[TotalQuestions],[CreateDatetime],[StartDatetime],[EndDatetime],[Title],[Description]) VALUES (133,100,7,@CurrDateTime,@QSDateTime,@QEDateTime,@quiztitle,'')
set @newKid = SCOPE_IDENTITY()
update mslcatalog.kc set title=replace(Title,'FALL2015','SPRING2016')  where KCId=@newKid
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) select @newKid,QuestionId,DisplayOrder from MSLCatalog.KCQuestion where KCId=@Kid
INSERT INTO [MSLCatalog].[CourseItems] ([CourseId],[ItemId],[DisplayOrder],[IsKC],[IsPublished]) VALUES (@courseid_new,@newKid,0,1,1)
set @row+=1
end

-- Set old courses to inactive state. 
update MSLCatalog.Product set IsActive=0 where ProductID in (select CourseID from MSLCatalog.Course where MasterCourseID=@courseid or courseid=@courseid)
set @Delete_id+=1
end
--select * from @@Delete_Course_List

set @CourseTitle='Theory of Computation'; set @Delete_CourseName=@CourseTitle+' '+@LastSemester; set @CourseName=@CourseTitle+' '+@NextSemester; set @courseicon='https://mlxstorage.blob.core.windows.net/images/ToC_Icon.jpg'
print  'Transition Course: ' + @CourseTitle
insert into MSLCatalog.RootCourse values (@CourseName, @CourseName, @courseicon,'','','',SYSDATETIME())
set @rootcourseid=(select RootCourseID from MSLCatalog.RootCourse where Name=@CourseName)
set @Delete_rootcourseid = (select RootCourseID from MSLCatalog.RootCourse where Name=@Delete_CourseName)
set @Delete_totalcnt = (select count(*) from MSLCatalog.RootCourseProduct where RootCourseID=@Delete_rootcourseid)
set @Delete_id = 1

--- Loop thru base courses, Read course, Populate new course, Delete old course
while @Delete_id <= @Delete_totalcnt
begin
set @courseid= (select productid from (select row_number() over (order by Rand() desc) as Rno,* from MSLCatalog.RootCourseProduct where RootCourseID = @Delete_rootcourseid) T where T.Rno = @Delete_id)
set @Exist_BaseCollegeId=(select OfferID from MSLCatalog.OfferProduct where ProductID=@courseid)
set @Exist_OrgId=(select OrganizationID from MSLCatalog.Subscription where OfferID=@Exist_BaseCollegeId)
set @CourseName = (select ProductName from MSLCatalog.Product where ProductID=@courseid)
set @CourseName = REPLACE(@CourseName, @LastSemester, @NextSemester)
insert into @@Delete_Course_List values (@courseid,@Exist_BaseCollegeId,@Exist_OrgId)

-- Create NEW course under existing college id & university id, example:
exec MSLCatalog.spCreateMasterCourse @coursename, '', @Exist_OrgId, @Exist_BaseCollegeId, @OfferName, @adminuserid, @courseicon, @courseid_new out
--select @courseid_new
print @courseid_new
insert into MSLCatalog.RootCourseProduct values (@rootcourseid,@courseid_new,SYSDATETIME())
update MSLCatalog.Product set courseimage=@courseicon where ProductID in (select CourseID from MSLCatalog.Course where MasterCourseID=@courseid_new or courseid=@courseid_new)

if (@Exist_OrgId!=@MECUniv) -- No derived courses for MEC Univ
begin
SET @subs = CURSOR FOR SELECT OrganizationID, offerId From MSLCatalog.Subscription
Open @subs
Fetch NEXT FROM @subs INTO @OrgId, @OfferName
WHILE @@FETCH_STATUS = 0
BEGIN
set @CNOfferID = (select OfferID from MSLCatalog.Offer where OfferID=@OfferName)
set @CNOfferName = (select OfferName from MSLCatalog.Offer where OfferID=@OfferName)
if (@OrgId = @Exist_OrgId and @CNOfferID != @Exist_BaseCollegeId)
begin
--select @CourseName,@Exist_OrgId,@@CNOfferID,@CNOfferName,@courseid_new
exec mslcatalog.spCreateAuxiliaryCourse  @CourseName,'',@Exist_OrgId,@CNOfferID,@CNOfferName,@courseid_new,@adminuserid,@courseicon
end
Fetch NEXT FROM @subs INTO @OrgId, @OfferName
END
ClOSE @subs
DEALLOCATE @subs
update MSLCatalog.Product set courseimage=@courseicon where ProductID in (select CourseID from MSLCatalog.Course where MasterCourseID=@courseid_new or courseid=@courseid_new)
end

-- Read current course items 
set @totalcnt = (select count(*) from MSLCatalog.CourseItems where CourseId=@Courseid and IsKC=0)
set @id = 1
while @id <= @totalcnt
begin

set @row= (select itemid from (select row_number() over (order by Rand() desc) as Rno,* from MSLCatalog.CourseItems where CourseId=@Courseid and IsKC=0) T where T.Rno = @id)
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
--select * from @@Course_List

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
delete from @@Course_List

--Copy KC/quiz from old course
set @totalcnt=(select count(*) from MSLCatalog.KC where KCId in (select ItemId from MSLCatalog.CourseItems where CourseId=@courseid and IsKC=1))
set @row = 1
while @row <= @totalcnt
begin
set @Kid = (select KCId from (select row_number() over (order by Rand() desc) as Rno,* from MSLCatalog.KC where KCId in (select ItemId from MSLCatalog.CourseItems where CourseId=@courseid and IsKC=1)) T where T.Rno = @row)
set @quiztitle = replace(@quiztitle,'DUE 31.JAN','DUE 31.JUL');
INSERT INTO [MSLCatalog].[KC] ([AuthorId],[TotalScore],[TotalQuestions],[CreateDatetime],[StartDatetime],[EndDatetime],[Title],[Description]) VALUES (133,100,7,@CurrDateTime,@QSDateTime,@QEDateTime,@quiztitle,'')
set @newKid = SCOPE_IDENTITY()
update mslcatalog.kc set title=replace(Title,'FALL2015','SPRING2016')  where KCId=@newKid
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) select @newKid,QuestionId,DisplayOrder from MSLCatalog.KCQuestion where KCId=@Kid
INSERT INTO [MSLCatalog].[CourseItems] ([CourseId],[ItemId],[DisplayOrder],[IsKC],[IsPublished]) VALUES (@courseid_new,@newKid,0,1,1)
set @row+=1
end

-- Set old courses to inactive state. 
update MSLCatalog.Product set IsActive=0 where ProductID in (select CourseID from MSLCatalog.Course where MasterCourseID=@courseid or courseid=@courseid)
set @Delete_id+=1
end
--select * from @@Delete_Course_List

-- TODO Rename LA from Fall back to Spring first! 
--update MSLCatalog.RootCourse set Name = 'Linear Algebra (Spring 2015)' where Name = 'Linear Algebra (Fall 2015)'
--update MSLCatalog.Product set ProductName= 'Linear Algebra (Spring 2015)' where ProductName = 'Linear Algebra (Fall 2015)'
set @CourseTitle='Linear Algebra'; set @Delete_CourseName=@CourseTitle+' '+@LastSemester; set @CourseName=@CourseTitle+' '+@NextSemester; set @courseicon='https://mlxstorage.blob.core.windows.net/images/LA_Icon.jpg'
print  'Transition Course: ' + @CourseTitle
insert into MSLCatalog.RootCourse values (@CourseName, @CourseName, @courseicon,'','','',SYSDATETIME())
set @rootcourseid=(select RootCourseID from MSLCatalog.RootCourse where Name=@CourseName)
set @Delete_rootcourseid = (select RootCourseID from MSLCatalog.RootCourse where Name=@Delete_CourseName)
set @Delete_totalcnt = (select count(*) from MSLCatalog.RootCourseProduct where RootCourseID=@Delete_rootcourseid)
set @Delete_id = 1

--- Loop thru base courses, Read course, Populate new course, Delete old course
while @Delete_id <= @Delete_totalcnt
begin
set @courseid= (select productid from (select row_number() over (order by Rand() desc) as Rno,* from MSLCatalog.RootCourseProduct where RootCourseID = @Delete_rootcourseid) T where T.Rno = @Delete_id)
set @Exist_BaseCollegeId=(select OfferID from MSLCatalog.OfferProduct where ProductID=@courseid)
set @Exist_OrgId=(select OrganizationID from MSLCatalog.Subscription where OfferID=@Exist_BaseCollegeId)
set @CourseName = (select ProductName from MSLCatalog.Product where ProductID=@courseid)
set @CourseName = REPLACE(@CourseName, @LastSemester, @NextSemester)
insert into @@Delete_Course_List values (@courseid,@Exist_BaseCollegeId,@Exist_OrgId)

-- Create NEW course under existing college id & university id, example:
exec MSLCatalog.spCreateMasterCourse @coursename, '', @Exist_OrgId, @Exist_BaseCollegeId, @OfferName, @adminuserid, @courseicon, @courseid_new out
--select @courseid_new
print @courseid_new
insert into MSLCatalog.RootCourseProduct values (@rootcourseid,@courseid_new,SYSDATETIME())
update MSLCatalog.Product set courseimage=@courseicon where ProductID in (select CourseID from MSLCatalog.Course where MasterCourseID=@courseid_new or courseid=@courseid_new)

if (@Exist_OrgId!=@MECUniv) -- No derived courses for MEC Univ
begin
SET @subs = CURSOR FOR SELECT OrganizationID, offerId From MSLCatalog.Subscription
Open @subs
Fetch NEXT FROM @subs INTO @OrgId, @OfferName
WHILE @@FETCH_STATUS = 0
BEGIN
set @CNOfferID = (select OfferID from MSLCatalog.Offer where OfferID=@OfferName)
set @CNOfferName = (select OfferName from MSLCatalog.Offer where OfferID=@OfferName)
if (@OrgId = @Exist_OrgId and @CNOfferID != @Exist_BaseCollegeId)
begin
--select @CourseName,@Exist_OrgId,@@CNOfferID,@CNOfferName,@courseid_new
exec mslcatalog.spCreateAuxiliaryCourse  @CourseName,'',@Exist_OrgId,@CNOfferID,@CNOfferName,@courseid_new,@adminuserid,@courseicon
end
Fetch NEXT FROM @subs INTO @OrgId, @OfferName
END
ClOSE @subs
DEALLOCATE @subs
update MSLCatalog.Product set courseimage=@courseicon where ProductID in (select CourseID from MSLCatalog.Course where MasterCourseID=@courseid_new or courseid=@courseid_new)
end

-- Read current course items 
set @totalcnt = (select count(*) from MSLCatalog.CourseItems where CourseId=@Courseid and IsKC=0)
set @id = 1
while @id <= @totalcnt
begin

set @row= (select itemid from (select row_number() over (order by Rand() desc) as Rno,* from MSLCatalog.CourseItems where CourseId=@Courseid and IsKC=0) T where T.Rno = @id)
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
--select * from @@Course_List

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
delete from @@Course_List

--Copy KC/quiz from old course
set @totalcnt=(select count(*) from MSLCatalog.KC where KCId in (select ItemId from MSLCatalog.CourseItems where CourseId=@courseid and IsKC=1))
set @row = 1
while @row <= @totalcnt
begin
set @Kid = (select KCId from (select row_number() over (order by Rand() desc) as Rno,* from MSLCatalog.KC where KCId in (select ItemId from MSLCatalog.CourseItems where CourseId=@courseid and IsKC=1)) T where T.Rno = @row)
set @quiztitle = replace(@quiztitle,'DUE 31.JAN','DUE 31.JUL');
INSERT INTO [MSLCatalog].[KC] ([AuthorId],[TotalScore],[TotalQuestions],[CreateDatetime],[StartDatetime],[EndDatetime],[Title],[Description]) VALUES (133,100,7,@CurrDateTime,@QSDateTime,@QEDateTime,@quiztitle,'')
set @newKid = SCOPE_IDENTITY()
update mslcatalog.kc set title=replace(Title,'FALL2015','SPRING2016')  where KCId=@newKid
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) select @newKid,QuestionId,DisplayOrder from MSLCatalog.KCQuestion where KCId=@Kid
INSERT INTO [MSLCatalog].[CourseItems] ([CourseId],[ItemId],[DisplayOrder],[IsKC],[IsPublished]) VALUES (@courseid_new,@newKid,0,1,1)
set @row+=1
end

-- Set old courses to inactive state. 
update MSLCatalog.Product set IsActive=0 where ProductID in (select CourseID from MSLCatalog.Course where MasterCourseID=@courseid or courseid=@courseid)
set @Delete_id+=1
end
--select * from @@Delete_Course_List

--update MSLCatalog.RootCourse set Name = 'Linear Algebra (Spring 2015)' where Name = 'Linear Algebra (Fall 2015)'
--update MSLCatalog.Product set ProductName= 'Linear Algebra (Spring 2015)' where ProductName = 'Linear Algebra (Fall 2015)'
set @CourseTitle='Advanced Machine Learning'; set @Delete_CourseName=@CourseTitle+' '+@LastSemester; set @CourseName=@CourseTitle+' '+@NextSemester; set @courseicon='https://mlxstorage.blob.core.windows.net/images/AML_CourseIcon.JPG'
print  'Transition Course: ' + @CourseTitle
insert into MSLCatalog.RootCourse values (@CourseName, @CourseName, @courseicon,'','','',SYSDATETIME())
set @rootcourseid=(select RootCourseID from MSLCatalog.RootCourse where Name=@CourseName)
set @Delete_rootcourseid = (select RootCourseID from MSLCatalog.RootCourse where Name=@Delete_CourseName)
set @Delete_totalcnt = (select count(*) from MSLCatalog.RootCourseProduct where RootCourseID=@Delete_rootcourseid)
set @Delete_id = 1

--- Loop thru base courses, Read course, Populate new course, Delete old course
while @Delete_id <= @Delete_totalcnt
begin
set @courseid= (select productid from (select row_number() over (order by Rand() desc) as Rno,* from MSLCatalog.RootCourseProduct where RootCourseID = @Delete_rootcourseid) T where T.Rno = @Delete_id)
set @Exist_BaseCollegeId=(select OfferID from MSLCatalog.OfferProduct where ProductID=@courseid)
set @Exist_OrgId=(select OrganizationID from MSLCatalog.Subscription where OfferID=@Exist_BaseCollegeId)
set @CourseName = (select ProductName from MSLCatalog.Product where ProductID=@courseid)
set @CourseName = REPLACE(@CourseName, @LastSemester, @NextSemester)
insert into @@Delete_Course_List values (@courseid,@Exist_BaseCollegeId,@Exist_OrgId)

-- Create NEW course under existing college id & university id, example:
exec MSLCatalog.spCreateMasterCourse @coursename, '', @Exist_OrgId, @Exist_BaseCollegeId, @OfferName, @adminuserid, @courseicon, @courseid_new out
--select @courseid_new
print @courseid_new
insert into MSLCatalog.RootCourseProduct values (@rootcourseid,@courseid_new,SYSDATETIME())
update MSLCatalog.Product set courseimage=@courseicon where ProductID in (select CourseID from MSLCatalog.Course where MasterCourseID=@courseid_new or courseid=@courseid_new)

if (@Exist_OrgId!=@MECUniv) -- No derived courses for MEC Univ
begin
SET @subs = CURSOR FOR SELECT OrganizationID, offerId From MSLCatalog.Subscription
Open @subs
Fetch NEXT FROM @subs INTO @OrgId, @OfferName
WHILE @@FETCH_STATUS = 0
BEGIN
set @CNOfferID = (select OfferID from MSLCatalog.Offer where OfferID=@OfferName)
set @CNOfferName = (select OfferName from MSLCatalog.Offer where OfferID=@OfferName)
if (@OrgId = @Exist_OrgId and @CNOfferID != @Exist_BaseCollegeId)
begin
--select @CourseName,@Exist_OrgId,@@CNOfferID,@CNOfferName,@courseid_new
exec mslcatalog.spCreateAuxiliaryCourse  @CourseName,'',@Exist_OrgId,@CNOfferID,@CNOfferName,@courseid_new,@adminuserid,@courseicon
end
Fetch NEXT FROM @subs INTO @OrgId, @OfferName
END
ClOSE @subs
DEALLOCATE @subs
update MSLCatalog.Product set courseimage=@courseicon where ProductID in (select CourseID from MSLCatalog.Course where MasterCourseID=@courseid_new or courseid=@courseid_new)
end

-- Read current course items 
set @totalcnt = (select count(*) from MSLCatalog.CourseItems where CourseId=@Courseid and IsKC=0)
set @id = 1
while @id <= @totalcnt
begin

set @row= (select itemid from (select row_number() over (order by Rand() desc) as Rno,* from MSLCatalog.CourseItems where CourseId=@Courseid and IsKC=0) T where T.Rno = @id)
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
--select * from @@Course_List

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
delete from @@Course_List

--Copy KC/quiz from old course
set @totalcnt=(select count(*) from MSLCatalog.KC where KCId in (select ItemId from MSLCatalog.CourseItems where CourseId=@courseid and IsKC=1))
set @row = 1
while @row <= @totalcnt
begin
set @Kid = (select KCId from (select row_number() over (order by Rand() desc) as Rno,* from MSLCatalog.KC where KCId in (select ItemId from MSLCatalog.CourseItems where CourseId=@courseid and IsKC=1)) T where T.Rno = @row)
set @quiztitle = replace(@quiztitle,'DUE 31.JAN','DUE 31.JUL');
INSERT INTO [MSLCatalog].[KC] ([AuthorId],[TotalScore],[TotalQuestions],[CreateDatetime],[StartDatetime],[EndDatetime],[Title],[Description]) VALUES (133,100,7,@CurrDateTime,@QSDateTime,@QEDateTime,@quiztitle,'')
set @newKid = SCOPE_IDENTITY()
update mslcatalog.kc set title=replace(Title,'FALL2015','SPRING2016')  where KCId=@newKid
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) select @newKid,QuestionId,DisplayOrder from MSLCatalog.KCQuestion where KCId=@Kid
INSERT INTO [MSLCatalog].[CourseItems] ([CourseId],[ItemId],[DisplayOrder],[IsKC],[IsPublished]) VALUES (@courseid_new,@newKid,0,1,1)
set @row+=1
end

-- Set old courses to inactive state. 
update MSLCatalog.Product set IsActive=0 where ProductID in (select CourseID from MSLCatalog.Course where MasterCourseID=@courseid or courseid=@courseid)
set @Delete_id+=1
end
--select * from @@Delete_Course_List


--update MSLCatalog.RootCourse set Name = 'Linear Algebra (Spring 2015)' where Name = 'Linear Algebra (Fall 2015)'
--update MSLCatalog.Product set ProductName= 'Linear Algebra (Spring 2015)' where ProductName = 'Linear Algebra (Fall 2015)'
set @CourseTitle='Discrete Mathematics'; set @Delete_CourseName=@CourseTitle+' '+@LastSemester; set @CourseName=@CourseTitle+' '+@NextSemester; set @courseicon='https://mlxstorage.blob.core.windows.net/images/DM_CourseIcon.JPG'
print  'Transition Course: ' + @CourseTitle
insert into MSLCatalog.RootCourse values (@CourseName, @CourseName, @courseicon,'','','',SYSDATETIME())
set @rootcourseid=(select RootCourseID from MSLCatalog.RootCourse where Name=@CourseName)
set @Delete_rootcourseid = (select RootCourseID from MSLCatalog.RootCourse where Name=@Delete_CourseName)
set @Delete_totalcnt = (select count(*) from MSLCatalog.RootCourseProduct where RootCourseID=@Delete_rootcourseid)
set @Delete_id = 1

--- Loop thru base courses, Read course, Populate new course, Delete old course
while @Delete_id <= @Delete_totalcnt
begin
set @courseid= (select productid from (select row_number() over (order by Rand() desc) as Rno,* from MSLCatalog.RootCourseProduct where RootCourseID = @Delete_rootcourseid) T where T.Rno = @Delete_id)
set @Exist_BaseCollegeId=(select OfferID from MSLCatalog.OfferProduct where ProductID=@courseid)
set @Exist_OrgId=(select OrganizationID from MSLCatalog.Subscription where OfferID=@Exist_BaseCollegeId)
set @CourseName = (select ProductName from MSLCatalog.Product where ProductID=@courseid)
set @CourseName = REPLACE(@CourseName, @LastSemester, @NextSemester)
insert into @@Delete_Course_List values (@courseid,@Exist_BaseCollegeId,@Exist_OrgId)

-- Create NEW course under existing college id & university id, example:
exec MSLCatalog.spCreateMasterCourse @coursename, '', @Exist_OrgId, @Exist_BaseCollegeId, @OfferName, @adminuserid, @courseicon, @courseid_new out
--select @courseid_new
print @courseid_new
insert into MSLCatalog.RootCourseProduct values (@rootcourseid,@courseid_new,SYSDATETIME())
update MSLCatalog.Product set courseimage=@courseicon where ProductID in (select CourseID from MSLCatalog.Course where MasterCourseID=@courseid_new or courseid=@courseid_new)

if (@Exist_OrgId!=@MECUniv) -- No derived courses for MEC Univ
begin
SET @subs = CURSOR FOR SELECT OrganizationID, offerId From MSLCatalog.Subscription
Open @subs
Fetch NEXT FROM @subs INTO @OrgId, @OfferName
WHILE @@FETCH_STATUS = 0
BEGIN
set @CNOfferID = (select OfferID from MSLCatalog.Offer where OfferID=@OfferName)
set @CNOfferName = (select OfferName from MSLCatalog.Offer where OfferID=@OfferName)
if (@OrgId = @Exist_OrgId and @CNOfferID != @Exist_BaseCollegeId)
begin
--select @CourseName,@Exist_OrgId,@@CNOfferID,@CNOfferName,@courseid_new
exec mslcatalog.spCreateAuxiliaryCourse  @CourseName,'',@Exist_OrgId,@CNOfferID,@CNOfferName,@courseid_new,@adminuserid,@courseicon
end
Fetch NEXT FROM @subs INTO @OrgId, @OfferName
END
ClOSE @subs
DEALLOCATE @subs
update MSLCatalog.Product set courseimage=@courseicon where ProductID in (select CourseID from MSLCatalog.Course where MasterCourseID=@courseid_new or courseid=@courseid_new)
end

-- Read current course items 
set @totalcnt = (select count(*) from MSLCatalog.CourseItems where CourseId=@Courseid and IsKC=0)
set @id = 1
while @id <= @totalcnt
begin

set @row= (select itemid from (select row_number() over (order by Rand() desc) as Rno,* from MSLCatalog.CourseItems where CourseId=@Courseid and IsKC=0) T where T.Rno = @id)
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
--select * from @@Course_List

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
delete from @@Course_List

--Copy KC/quiz from old course
set @totalcnt=(select count(*) from MSLCatalog.KC where KCId in (select ItemId from MSLCatalog.CourseItems where CourseId=@courseid and IsKC=1))
set @row = 1
while @row <= @totalcnt
begin
set @Kid = (select KCId from (select row_number() over (order by Rand() desc) as Rno,* from MSLCatalog.KC where KCId in (select ItemId from MSLCatalog.CourseItems where CourseId=@courseid and IsKC=1)) T where T.Rno = @row)
set @quiztitle = replace(@quiztitle,'DUE 31.JAN','DUE 31.JUL');
INSERT INTO [MSLCatalog].[KC] ([AuthorId],[TotalScore],[TotalQuestions],[CreateDatetime],[StartDatetime],[EndDatetime],[Title],[Description]) VALUES (133,100,7,@CurrDateTime,@QSDateTime,@QEDateTime,@quiztitle,'')
set @newKid = SCOPE_IDENTITY()
update mslcatalog.kc set title=replace(Title,'FALL2015','SPRING2016')  where KCId=@newKid
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) select @newKid,QuestionId,DisplayOrder from MSLCatalog.KCQuestion where KCId=@Kid
INSERT INTO [MSLCatalog].[CourseItems] ([CourseId],[ItemId],[DisplayOrder],[IsKC],[IsPublished]) VALUES (@courseid_new,@newKid,0,1,1)
set @row+=1
end

-- Set old courses to inactive state. 
update MSLCatalog.Product set IsActive=0 where ProductID in (select CourseID from MSLCatalog.Course where MasterCourseID=@courseid or courseid=@courseid)
set @Delete_id+=1
end
--select * from @@Delete_Course_List


-- TRANSITION COURSE INSTRUCTORS 
declare @newrootid int, @rootid int, @offerid int, @newcourseid int, @plan int
declare @userTab table (courseId int, InstructorEmailId varchar(max), CreatedDate datetime, CreatedBy varchar(max))
-- Delete new instructors as ALL new courses will add instructors!
delete mslcatalog.CourseInstructors where createddate > @CurrDate
insert into @userTab select * from MSLCatalog.CourseInstructors
set @totalcnt=(select count(*) from @userTab)

set @row = 1
while @row <= @totalcnt
begin
set @courseid = (select CourseId from (select row_number() over (order by Rand() desc) as Rno,* from @userTab) T where T.Rno = @row)
set @emailid = (select InstructorEmailId from (select row_number() over (order by Rand() desc) as Rno,* from @userTab) T where T.Rno = @row)
set @userid = (select userid from mslcatalog.MLXUser where EmailAddress=@emailid)
set @offerid = (select offerid from mslcatalog.OfferProduct where ProductID=@courseid)
set @rootid = (select rootcourseid from mslcatalog.rootcourseproduct where productid in (select mastercourseid from mslcatalog.course where courseid=@courseid))
select @newcourseid = (select top 1 ProductID from MSLCatalog.OfferProduct where OfferID=@offerid order by ProductID desc)

if ((@courseid != @newcourseid) and (@newcourseid != NULL)) -- new course mapping test, and check if transitioned course already exists.
begin
if not exists ( select * from mslcatalog.courseusers where courseid=@newcourseid and userid=@userid)
insert into MSLCatalog.CourseUsers values (@newcourseid,@userid, @CurrDateTime,'dbo')  
if not exists ( select * from mslcatalog.CourseInstructors where courseid=@newcourseid and InstructorEmailId=@emailid)
insert into MSLCatalog.CourseInstructors values (@newcourseid, @emailid, @CurrDateTime,'dbo')
end

set @row+=1
end

-- RETIRE OLD COURSE ROOTID 11-17
delete MSLCatalog.RootCourseProduct where RootCourseID=11
delete MSLCatalog.RootCourse where RootCourseID=11
delete MSLCatalog.RootCourseProduct where RootCourseID=12
delete MSLCatalog.RootCourse where RootCourseID=12
delete MSLCatalog.RootCourseProduct where RootCourseID=13
delete MSLCatalog.RootCourse where RootCourseID=13
delete MSLCatalog.RootCourseProduct where RootCourseID=14
delete MSLCatalog.RootCourse where RootCourseID=14
delete MSLCatalog.RootCourseProduct where RootCourseID=15
delete MSLCatalog.RootCourse where RootCourseID=15
delete MSLCatalog.RootCourseProduct where RootCourseID=16
delete MSLCatalog.RootCourse where RootCourseID=16
delete MSLCatalog.RootCourseProduct where RootCourseID=17
delete MSLCatalog.RootCourse where RootCourseID=17


SET NOCOUNT OFF


--update quiz deadlines
update mslcatalog.kc set startdatetime='2016-03-1 00:00:00.0000000' where title like '%SPRING2016%' and title like '%QUIZ1%'
update mslcatalog.kc set startdatetime='2016-04-1 00:00:00.0000000' where title like '%SPRING2016%' and title like '%QUIZ2%'
update mslcatalog.kc set startdatetime='2016-05-1 00:00:00.0000000' where title like '%SPRING2016%' and title like '%QUIZ3%'
update mslcatalog.kc set startdatetime='2016-06-1 00:00:00.0000000' where title like '%SPRING2016%' and title like '%QUIZ4%'
update mslcatalog.kc set startdatetime='2016-07-1 00:00:00.0000000' where title like '%SPRING2016%' and title like '%QUIZ5%'
select * from mslcatalog.kc where title like '%FALL2015%' 
select * from mslcatalog.kc where title like '%SPRING2016%' 

/*
select * from MSLCatalog.RootCourse
select * from MSLCatalog.Product where IsActive=1
select * from MSLCatalog.CourseInstructors
select * from MSLCatalog.Product 
select * from MSLCatalog.Product where ProductName like '%Linear%'
select * from MSLCatalog.courseitems where courseid=41552 and iskc=1
select * from mslcatalog.kcquestion where kcid in (select itemid from MSLCatalog.courseitems where courseid=41552 and iskc=1)
*/

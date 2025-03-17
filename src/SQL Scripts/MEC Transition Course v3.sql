-- TRANSITION 4 COURSES
SET NOCOUNT ON
declare @lid varchar(max), @instructorid int, @CurrDateTime varchar(max)='2015-01-20 11:11:35.000'
declare @rootcourseid int, @userid int=133, @courseid_new int, @Delete_rootcourseid int, @Delete_totalcnt int, @Delete_id int, @Delete_univ int, @Delete_college int, @Delete_course int
declare @LastSemester varchar(max)='(Fall 2014)', @NextSemester varchar(max)='(Spring 2015)', @MECUniv int = 24327, @TOCRootId int = 5
declare @courseid int, @Exist_OrgId int, @Exist_BaseCollegeId int
declare @itemid int, @totalcnt int, @id int, @row int, @item1 varchar(max), @item2 varchar(max)
declare @insTab table (insid int)
declare @@Course_List table (LessonId int, Title varchar(max), Url varchar(max), P1 varchar(max), P2 varchar(max), P3 varchar(max), P4 varchar(max), P5 varchar(max), DisplayOrder int)
DECLARE @OrgId INT, @CNBaseCourseId INT, @CNOfferName VARCHAR(1024), @CNBaseOfferName VARCHAR(1024), @CNOfferID INT
declare @P1 VARCHAR(1024), @P2 VARCHAR(1024), @P3 VARCHAR(1024), @P4 VARCHAR(1024), @P5 VARCHAR(1024), @DOrder int
declare @@Delete_Course_List table (courseid int, collegeid int, univid int)
DECLARE @OfferName VARCHAR(1024), @subs CURSOR
declare @CourseTitle varchar(max), @Delete_CourseName varchar(max), @CourseName varchar(max), @courseicon varchar(max)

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
set @Exist_BaseCollegeId=(select OfferID from MSLCatalog.OfferProduct where ProductID=@courseid)
set @Exist_OrgId=(select OrganizationID from MSLCatalog.Subscription where OfferID=@Exist_BaseCollegeId)
set @CourseName = (select ProductName from MSLCatalog.Product where ProductID=@courseid)
set @CourseName = REPLACE(@CourseName, @LastSemester, @NextSemester)
insert into @@Delete_Course_List values (@courseid,@Exist_BaseCollegeId,@Exist_OrgId)

-- Create NEW course under existing college id & university id, example:
exec mslcatalog.spCreateMasterCourse @CourseName, @Exist_OrgId, @Exist_BaseCollegeId, NULL, @courseid_new out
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
exec mslcatalog.spCreateAuxiliaryCourse  @CourseName,@Exist_OrgId,@CNOfferID,@CNOfferName,@courseid_new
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

-- Set old courses to inactive state. Leave TOC course till course ends
if (@Delete_rootcourseid != @TOCRootId)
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
exec mslcatalog.spCreateMasterCourse @CourseName, @Exist_OrgId, @Exist_BaseCollegeId, NULL, @courseid_new out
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
exec mslcatalog.spCreateAuxiliaryCourse  @CourseName,@Exist_OrgId,@CNOfferID,@CNOfferName,@courseid_new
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

-- Set old courses to inactive state. Leave TOC course till course ends
if (@Delete_rootcourseid != @TOCRootId)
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
exec mslcatalog.spCreateMasterCourse @CourseName, @Exist_OrgId, @Exist_BaseCollegeId, NULL, @courseid_new out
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
exec mslcatalog.spCreateAuxiliaryCourse  @CourseName,@Exist_OrgId,@CNOfferID,@CNOfferName,@courseid_new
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

-- Set old courses to inactive state. Leave TOC course till course ends
if (@Delete_rootcourseid != @TOCRootId)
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
exec mslcatalog.spCreateMasterCourse @CourseName, @Exist_OrgId, @Exist_BaseCollegeId, NULL, @courseid_new out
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
exec mslcatalog.spCreateAuxiliaryCourse  @CourseName,@Exist_OrgId,@CNOfferID,@CNOfferName,@courseid_new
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

-- Set old courses to inactive state. Leave TOC course till course ends
if (@Delete_rootcourseid != @TOCRootId)
update MSLCatalog.Product set IsActive=0 where ProductID in (select CourseID from MSLCatalog.Course where MasterCourseID=@courseid or courseid=@courseid)

set @Delete_id+=1
end
--select * from @@Delete_Course_List

-- TRANSITION COURSE INSTRUCTORS 
--declare @CurrDateTime varchar(max)='2015-01-22 11:11:35.000'
declare @newrootid int, @rootid int, @offerid int, @newcourseid int, @plan int
declare @userTab table (cid int)
set @totalcnt=(select count(*) from [MSLCatalog].[CourseInstructors])

set @row = 1
while @row <= @totalcnt
begin
set @courseid = (select CourseId from (select row_number() over (order by Rand() desc) as Rno,* from MSLCatalog.CourseInstructors) T where T.Rno = @row)
set @userid = (select InstructorID from (select row_number() over (order by Rand() desc) as Rno,* from MSLCatalog.CourseInstructors) T where T.Rno = @row)
set @plan = (select LearningPlanID from MSLCatalog.LearningPlanProducts where ProductID=@courseid)
set @offerid = (select OfferID from MSLCatalog.LearningPlanOffer where LearningPlanID=@plan)
set @rootid = (select rootcourseid from mslcatalog.rootcourseproduct where productid in (select mastercourseid from mslcatalog.course where courseid=@courseid))

insert into @userTab (cid) select ProductID from MSLCatalog.OfferProduct where OfferID=@offerid
while exists (select * from @userTab)
begin
select @newcourseid = (select top 1 cid from @userTab order by cid)
set @newrootid = (select rootcourseid from mslcatalog.rootcourseproduct where productid in (select mastercourseid from mslcatalog.course where courseid=@newcourseid))
if (@newrootid=@rootid+4)
break;
delete @userTab where cid=@newcourseid
end

if (@courseid != @newcourseid) -- in case new course mapping doesn't exist
begin
set @lid = (select LearningPlanID from MSLCatalog.LearningPlanProducts where ProductID=@newcourseid)
insert into MSLCatalog.LearningPlanUserMap values (@lid, @CurrDateTime, @CurrDateTime, 'dbo', 'dbo', @userid,1,0)
insert into MSLCatalog.CourseInstructors values (@newcourseid, @userid)
end
set @row+=1
end


-- RETIRE OLD COURSE ROOTID 2,3,4. Leave TOC open
delete MSLCatalog.RootCourseProduct where RootCourseID=2
delete MSLCatalog.RootCourse where RootCourseID=2
delete MSLCatalog.RootCourseProduct where RootCourseID=3
delete MSLCatalog.RootCourse where RootCourseID=3
delete MSLCatalog.RootCourseProduct where RootCourseID=4
delete MSLCatalog.RootCourse where RootCourseID=4


SET NOCOUNT OFF

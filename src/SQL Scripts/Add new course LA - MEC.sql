declare @UnivIcon varchar(max) = 'http://mlxstorage.blob.core.windows.net/images/LA_Icon.jpg', @courseid int

exec mslcatalog.spCreateMasterCourse 'Linear Algebra (Fall 2015)',24327,null,'Linear Algebra',@courseid
set @courseid = (select top 1 productid from mslcatalog.product order by productid desc)
print @courseid
insert into MSLCatalog.RootCourse values ('Linear Algebra (Fall 2015)', 'Linear Algebra', @UnivIcon,'','','',SYSDATETIME())
insert into  MSLCatalog.RootCourseProduct values (10,@courseid,'2015-01-29 18:58:36.540')
update MSLCatalog.Product set courseimage=@UnivIcon where ProductID = @courseid

-- Populate LA
declare @userid int, @itemid int, @totalcnt int, @id int
set @userid = 133
declare @item1 varchar(max), @item2 varchar(max)

declare @@Course_List table ( item varchar(max), url varchar(max) )
Insert Into @@Course_List
Values
('Lesson 1: Introduction', 'https://mlxstorage.blob.core.windows.net/mec-v2/LA_1%20Introduction.mp4'),
('Lesson 2: Vectors', 'https://mlxstorage.blob.core.windows.net/mec-v2/LA_2%20Vectors.mp4')
--('Lesson 3: ', 'https://mlxstorage.blob.core.windows.net/mec-v2/LA_2%20Vectors.mp4')
;

set @totalcnt = (select count (*) from @@Course_List)
set @id = 1
while @id <= @totalcnt
begin
set @item1 = (select item from (select row_number() over (order by Rand() desc) as Rno,* from @@Course_List) T where T.Rno = @id)
set @item2 = (select url from (select row_number() over (order by Rand() desc) as Rno,* from @@Course_List) T where T.Rno = @id)
--select @item1 as item, @item2 as url
INSERT INTO [MSLCatalog].[Lesson] ([AuthorId],[Title],[Description],[Url],[AuxPptUrl],[AuxVideoUrl],[AuxWordUrl],[AuxZipUrl],[AuxPdfUrl])
     VALUES (@userid,@item1,'',@item2,'','','','','')
set @itemid = SCOPE_IDENTITY()

INSERT INTO [MSLCatalog].[CourseItems] ([CourseId],[ItemId],[DisplayOrder],[IsKC],[IsPublished])
     VALUES (@courseId,@itemid,0,0,1)

set @id = @id + 1;
end

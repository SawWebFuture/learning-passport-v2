DECLARE @ProductId int
INSERT INTO [MSLCatalog].[Product] 
              ([ProductName],
              [CreateDatetime],
              [ChangeDatetime],
              [CreatedBy],
              [UpdatedBy],
              [ProductDesc],
              [ProductTypeID])
       VALUES 
              ('MEC Exam', getdate(), getdate(), -1, -1, 'Exam', 7)
		SET @ProductID = SCOPE_IDENTITY()
		
		  INSERT INTO [MSLCatalog].[Course]
        ([CreateDatetime],
              [ChangeDatetime],
              [CreatedBy],
              [UpdatedBy],
              [CourseStatusID],
              [CourseContentURL],
              [CourseIconFileURL],
              [CourseID],
              [MasterCourseID],
			  [IsPublished])
     VALUES
              (getutcdate(), getutcdate(),-1, -1, 6,
              NULL, NULL, @ProductID, NULL, 1)
			  Select @ProductId as [ID]


-- Publish any changes to the exams.
-- Need to run the below two statements after any new KC is created or updated in an Exam. It marks all KC's under all Courses marked as Exam to be Published and as ExamMode
update mlx.MSLCatalog.CourseItems set IsPublished = 1 where CourseId IN (select ProductID from MSLCatalog.Product where ProductTypeID = 7)
update KC set IsExamMode = 1 from MSLCatalog.KC  KC join MSLCatalog.CourseItems CI on CI.CourseItemId =KC.CourseItemId where CI.CourseId in (select ProductID from MSLCatalog.Product where ProductTypeID = 7)


-- Below block block of statements is not necessary for the functioning of the system as QuestionType is used in any constraint from other tables
	--TRUNCATE TABLE [MSLCatalog].[QuestionType]
	--INSERT INTO MSLCatalog.QuestionType (QuestionTypeName) VALUES('Multiple Choice')
	--INSERT INTO MSLCatalog.QuestionType (QuestionTypeName) VALUES('Text')
	--INSERT INTO MSLCatalog.ProductType (ProductTypeName, IsInternal, CreatedBy, UpdatedBy, CreateDatetime, ChangeDatetime) VALUES ('ExamCourse',1, -1, -1,GETDATE(), GETDATE())

CREATE PROCEDURE MSLCatalog.spGetELearningLibraryContent
				@eLearningLibraryID int
AS
BEGIN
    DECLARE
        -- Generic 
         @RowCount int,
         @ReturnCode int,
         @CurrentDatetime datetime,
		 @CurrentUser nvarchar(129),
		-- specific
		 @RoleID int,
		 @CollectionType NVARCHAR(50)
		  
    -- Improve performance
    SET NOCOUNT ON
    
    BEGIN TRY

		SELECT cc.CourseCollectionID AS CourseOrCollectionID,
				cc.CourseCollectionName AS CourseOrCollectionName,
				cc.CourseCollectionDesc AS CourseOrCollectionDesc,
				N'CourseCollection' AS CourseOrCollectionType
		FROM MSLCatalog.eLearningLibraryContent e
		INNER JOIN MSLCatalog.CourseCollection cc ON e.LibraryComponentID = cc.CourseCollectionID
		INNER JOIN MSLCatalog.AdminLanguagePreference lp1
		ON cc.LanguageID = lp1.LanguageID
		WHERE e.eLearningLibraryID = @eLearningLibraryID AND e.LibraryComponentType = N'CourseCollection'
		UNION ALL
		SELECT c.CourseID AS CourseOrCollectionID,
				c.CourseTitle AS CourseOrCollectionName,
				c.CourseDesc AS CourseOrCollectionDesc,
				N'Course' AS CourseOrCollectionType
		FROM MSLCatalog.eLearningLibraryContent e
		INNER JOIN MSLCatalog.Course c ON e.LibraryComponentID = c.CourseID
		INNER JOIN MSLCatalog.AdminLanguagePreference lp2
		ON c.LanguageID = lp2.LanguageID
		WHERE e.eLearningLibraryID = @eLearningLibraryID AND e.LibraryComponentType <> N'CourseCollection'

		RETURN 0
	END TRY

  BEGIN CATCH
  
		-- Error occured so rollback
        IF @@TRANCOUNT > 0
        BEGIN
            ROLLBACK TRANSACTION;
        END
  
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
        
        -- log the error into LOGErrors table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
		
		RETURN -1		
   END CATCH
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetELearningLibraryContent] TO [MLXAdmin]
    AS [MLXOwner];


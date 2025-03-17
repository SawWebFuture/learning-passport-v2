
CREATE PROCEDURE MSLCatalog.spGetLearningPlanContentByLPID
	@LearningPlanID int, -- required
	@LearningPlanName nvarchar(50) OUTPUT,
	@eLearningLibraryID int OUTPUT
AS
BEGIN
    DECLARE
        -- Generic 
         @RowCount int,
         @ReturnCode int,
         @CurrentDatetime datetime,
		 @CurrentUser nvarchar(129)
		-- specific
		  
    -- Improve performance
    SET NOCOUNT ON
    
    BEGIN TRY
    	SET @CurrentDatetime = GETUTCDATE()
		SET @CurrentUser = CURRENT_USER
    
    
    -- check for required parameter
		IF @LearningPlanID IS NULL 
		BEGIN
			RAISERROR (N'ERROR: Required input parameter (LearningPlanID) is missing at Module(MLX-Core) SP(spGetLearningPlanContentByLPID)', 16, 1)
		END
		
		-- First result set : Learning plan attributes
		SELECT TOP 1
			@LearningPlanName = LP.LearningPlanName
		FROM
			MSLCatalog.LearningPlan LP
		WHERE
			LP.LearningPlanID = @LearningPlanID
			
		SELECT TOP 1
			@eLearningLibraryID = LPC.eLearningLibraryID
		FROM	
			MSLCatalog.LearningPlanContent LPC
		WHERE
			LPC.LearningPlanID = @LearningPlanID
			
		-- Retrieve courses through CourseCollection
		SELECT
			C.CourseTitle,
			C.CourseDesc,
			C.CourseID
		FROM
			MSLCatalog.LearningPlanContent LPC
		INNER JOIN
			MSLCatalog.CourseCollection CC
		ON
			LPC.LibraryComponentID = CC.CourseCollectionID
		INNER JOIN
			MSLCatalog.CourseCollectionCourse CCC
		ON
			CC.CourseCollectionID = CCC.CourseCollectionID
		INNER JOIN
			MSLCatalog.Course C
		ON
			CCC.CourseID = C.CourseID
		WHERE
			LPC.LearningPlanID = @LearningPlanID
			AND LPC.LibraryComponentType = 'CourseCollection'
		
		UNION ALL
		
		-- Union with retrieved courses through Courses
		SELECT
			C.CourseTitle,
			C.CourseDesc,
			C.CourseID
		FROM
			MSLCatalog.LearningPlanContent LPC
		INNER JOIN
			MSLCatalog.Course C
		ON
			LPC.LibraryComponentID = C.CourseID
		WHERE
			LPC.LearningPlanID = @LearningPlanID
			AND LPC.LibraryComponentType = 'Course'
		
	RETURN 0
  END TRY

  BEGIN CATCH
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
    ON OBJECT::[MSLCatalog].[spGetLearningPlanContentByLPID] TO [MLXAdmin]
    AS [MLXOwner];


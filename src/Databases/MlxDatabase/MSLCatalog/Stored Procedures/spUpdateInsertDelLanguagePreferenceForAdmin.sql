
CREATE PROCEDURE MSLCatalog.spUpdateInsertDelLanguagePreferenceForAdmin
	@AdminMLXUserID int, -- required
	@LanguagePreferenceList xml -- required, list of the langauge preference for this Admin
--- The format for @LanguagePreferenceList is:
-- <LanguagePreferenceList>
-- <Language LanguageID="5"/>
-- <Language LanguageID="6"/>
-- <Language LanguageID="8"/>
-- <Language LanguageID="10"/>
-- </LanguagePreferenceList>

AS
BEGIN
    DECLARE
        -- Generic 
         @RowCount int,
         @ReturnCode int,
         @CurrentDatetime datetime,
		 @CurrentUser nvarchar(129),
		-- specific
		 @AdminManagedUserID int,
		 @LanguageID int
		
		  
	DECLARE @LoadValues TABLE 
	(
		ManagedUserID int,
		LanguageID int
	)

    -- Improve performance
    SET NOCOUNT ON
    
    BEGIN TRY
    	SET @CurrentDatetime = GETUTCDATE()
		SET @CurrentUser = CURRENT_USER
    
    -- check for required parameter
	IF @AdminMLXUserID IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (AdminMLXUserID) is missing at Module(MLX-Core) SP(spUpdateInsertDelLanguagePreferenceForAdmin)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertDelLanguagePreferenceForAdmin', 1,  N'LearnerToken') -- WITH LOG
	END
	
	IF @LanguagePreferenceList IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (LanguagePreferenceList) is missing at Module(MLX-Core) SP(spUpdateInsertDelLanguagePreferenceForAdmin)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertDelLanguagePreferenceForAdmin', 1,  N'LearnerToken') -- WITH LOG
	END
    
    SELECT TOP 1
		@AdminManagedUserID = AdminManagedUserID
	FROM MSLCatalog.AdministratorOrganizationRole
	WHERE AdminMLXUserID = @AdminMLXUserID
	
	-- parse through @LanguagePreferenceList xml file to get languages
	IF(@LanguagePreferenceList IS NOT NULL)
    BEGIN /*{*/
		-- Create the internal representation of the XML document.
		
        DECLARE LangP_xml_cursor CURSOR LOCAL FOR
		SELECT  doc.col.value('@LanguageID', 'int') LanguageID
		FROM    @LanguagePreferenceList.nodes(N'/LanguagePreferenceList/Language') doc(col)
        ORDER BY LanguageID

        OPEN    LangP_xml_cursor
        
		-- Get the first row
        FETCH NEXT FROM LangP_xml_cursor INTO  @LanguageID

        WHILE (@@FETCH_STATUS <> -1)
        BEGIN /*{*/
            IF (@@FETCH_STATUS <> -2)
            BEGIN /*{*/
				-- load values into @LoadValue
				INSERT @LoadValues
				(
					ManagedUserID,
					LanguageID
				)
				VALUES
				(
					@AdminManagedUserID,
					@LanguageID
				)
             END /*}*/ --IF (@@FETCH_STATUS <> -2)
                
			 -- Get the next row
			 FETCH NEXT FROM LangP_xml_cursor INTO  @LanguageID                
       END /*}*/ --WHILE (@@FETCH_STATUS <> -1)
    
		-- Close the cursor if it is opened earlier
        IF(CURSOR_STATUS(N'local', N'LangP_xml_cursor') <> -3)
        BEGIN /*{*/
            CLOSE LangP_xml_cursor
            DEALLOCATE LangP_xml_cursor
        END /*}*/

    END
	
	-- delete records associated with AdminUserID and not in the new list
	DELETE FROM MSLCatalog.AdminLanguagePreference
	WHERE ManagedUserID = @AdminMLXUserID
	AND LanguageID NOT IN (SELECT LanguageID FROM @LoadValues)
	
	-- now Update/Insert Course table
	MERGE MSLCatalog.AdminLanguagePreference l 
	USING @LoadValues lv
	ON (l.ManagedUserID = lv.ManagedUserID
	AND l.LanguageID = lv.LanguageID
	)
	WHEN MATCHED THEN
			UPDATE SET 
			     [UpdatedBy] = @CurrentUser
           	    ,[ChangeDatetime] = @CurrentDatetime
	WHEN NOT MATCHED BY TARGET THEN
			INSERT 
			(    LanguageID
				,ManagedUserID
			    ,[CreatedBy]
			    ,[UpdatedBy]
			    ,[CreateDatetime]
           	    ,[ChangeDatetime]
			)
			VALUES
			(
				 lv.LanguageID
				,lv.ManagedUserID
				,@CurrentUser
				,@CurrentUser
				,@CurrentDatetime
				,@CurrentDatetime
			);
	
		SELECT @RowCount = @@ROWCOUNT
	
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
    ON OBJECT::[MSLCatalog].[spUpdateInsertDelLanguagePreferenceForAdmin] TO [MLXAdmin]
    AS [MLXOwner];


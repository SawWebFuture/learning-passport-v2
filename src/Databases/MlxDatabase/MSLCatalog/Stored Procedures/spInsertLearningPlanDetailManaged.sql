
CREATE PROCEDURE MSLCatalog.spInsertLearningPlanDetailManaged
	@OrganizationID int, -- required
	@CreatedByAdminMLXUserID int, -- required
	@LearningPlanName nvarchar(50), -- required
	@eLearningLibraryID int, -- required
	@LearningPlanContent xml, -- required, the schema is LibraryComponentID (either CourseCollectionID or CourseID) and LibraryComponentType (CourseCollection or Course)
	@AssignedManagedUserIDList xml, -- optional, the schema is: ManagedUserID
	@OrgWhrValue nvarchar(255) OUTPUT, -- output value
	@LearningPlanID int OUTPUT
	
--- The format for @LearningPlanContent is:
-- <LearningPlanContent>
-- <LibraryComponent LibraryComponentType="CourseCollection" LibraryComponentID="100"/>
-- <LibraryComponent LibraryComponentType="CourseCollection" LibraryComponentID="101"/>
-- <LibraryComponent LibraryComponentType="Course" LibraryComponentID="100"/>
-- <LibraryComponent LibraryComponentType="Course" LibraryComponentID="200"/>
-- </LearningPlanContent>


--- The format for @AssignedManagedUserIDList is:
-- <AssignedManagedUserIDList>
-- <User ManagedUserID="300"/>
-- <User ManagedUserID="301"/>
-- <User ManagedUserID="302"/>
-- <User ManagedUserID="303"/>
-- </AssignedManagedUserIDList>

-- return result set is: EmailAddress, AccessCode

AS
BEGIN
    DECLARE
        -- Generic 
         @RowCount int,
         @ReturnCode int,
         @CurrentDatetime datetime,
		 @CurrentUser nvarchar(129),
		 @TransactionIsOurs int,
		-- specific
		 @LibraryComponentType nvarchar(50),
		 @LibraryComponentID int,
		 @ManagedUserID int,
		 @AccessCode nvarchar(50),
		 @AccessCodeID int,
		 @EmailAddress nvarchar(200)
	
	
	DECLARE @ResultSet TABLE 
	(
		EmailAddress nvarchar(200),
		AccessCode nvarchar(50)
	)	 
		  
    -- Improve performance
    SET NOCOUNT ON
    
    BEGIN TRY
    	SET @CurrentDatetime = GETUTCDATE()
		SET @CurrentUser = CURRENT_USER
    
     -- check for required parameter
	IF @OrganizationID IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (OrganizationID) is missing at Module(MLX-Core) SP(spInsertLearningPlanDetailManaged)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
	END
	
	IF @CreatedByAdminMLXUserID IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (CreatedByAdminMLXUserID) is missing at Module(MLX-Core) SP(spInsertLearningPlanDetailManaged)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
	END
	
	IF @LearningPlanName IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (LearningPlanName) is missing at Module(MLX-Core) SP(spInsertLearningPlanDetailManaged)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
	END
	
	IF @eLearningLibraryID IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (eLearningLibraryID) is missing at Module(MLX-Core) SP(spInsertLearningPlanDetailManaged)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
	END
	
	IF @LearningPlanContent IS NULL 
	BEGIN
		RAISERROR (N'ERROR: Required input parameter (LearningPlanContent) is missing at Module(MLX-Core) SP(spInsertLearningPlanDetailManaged)', 16, 1)
		--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
	END
	
	
    -- init 
    SET @TransactionIsOurs = 0
    IF @@TRANCOUNT = 0
    BEGIN -- only if @@TRANCOUNT is 0, we do BEGIN TRAN
        BEGIN TRANSACTION
        SET @TransactionIsOurs = 1
    END
    
    -- make sure there is no existing record with the same LP Name within this Org
    IF EXISTS (SELECT * FROM MSLCatalog.LearningPlan
							WHERE OrganizationID = @OrganizationID
							AND LearningPlanName = @LearningPlanName)
	BEGIN
		-- OrgID + LPName has existed in the table, error case
		RAISERROR (N'ERROR: LearningPlanName has to be unique within this Organization at Module(MLX-Core) SP(spInsertLearningPlanDetailManaged)', 16, 1)
	END
				
	-- insert a record into LearningPlan table
	INSERT MSLCatalog.LearningPlan
	(
		OrganizationID,
		LearningPlanName,
		LearningPlanDesc,
		CreatedByMLXUserID,
		CreateDatetime,
		ChangeDatetime,
		CreatedBy,
		UpdatedBy
	)
	VALUES
	(
		@OrganizationID,
		@LearningPlanName,
		NULL,
		@CreatedByAdminMLXUserID,
		@CurrentDatetime,
		@CurrentDatetime,
		@CurrentUser,
		@CurrentUser
	)
	
	-- save LearningPlanID generated
	SELECT @LearningPlanID = @@IDENTITY
	
	-- walk through the xml file, insert a set of records into LearningPlanContent table
	-- handle @LearningPlanContent now
    IF(@LearningPlanContent IS NOT NULL)
    BEGIN /*{*/
		-- Create the internal representation of the XML document.
		
        DECLARE LPContent_xml_cursor CURSOR LOCAL FOR
        SELECT  doc.col.value('@LibraryComponentType', 'nvarchar(50)') LibraryComponentType,
        doc.col.value('@LibraryComponentID', 'int') LibraryComponentID
        FROM    @LearningPlanContent.nodes(N'/LearningPlanContent/LibraryComponent') doc(col)
        ORDER BY LibraryComponentType, LibraryComponentID

        OPEN    LPContent_xml_cursor
        
		-- Get the first row
        FETCH NEXT FROM LPContent_xml_cursor INTO  @LibraryComponentType, @LibraryComponentID

        WHILE (@@FETCH_STATUS <> -1)
        BEGIN /*{*/
            IF (@@FETCH_STATUS <> -2)
            BEGIN /*{*/
				-- make sure no duplicate record for this unique key
				IF EXISTS (SELECT * FROM MSLCatalog.LearningPlanContent
							WHERE LearningPlanID = @LearningPlanID
							AND eLearningLibraryID = @eLearningLibraryID
							AND LibraryComponentID = @LibraryComponentID
							AND LibraryComponentType = @LibraryComponentType
							)
				BEGIN
					-- this record has existed in the table, error case, unique key violation will be triggered, here we catch this error before it is triggered 
					RAISERROR (N'ERROR: LearningPlanID+eLearningLibraryID+LibraryComponentID+LibraryComponentType has to be unique at Module(MLX-Core) SP(spInsertLearningPlanDetailManaged)', 16, 1)
				END
				
				-- insert a record into this table, we can change to call a SP later
				INSERT MSLCatalog.LearningPlanContent
				(
					LearningPlanID,
					eLearningLibraryID,
					LibraryComponentID,
					LibraryComponentType,
					CreateDatetime,
					ChangeDatetime,
					CreatedBy,
					UpdatedBy	
				)
				VALUES
				(
					@LearningPlanID,
					@eLearningLibraryID,
					@LibraryComponentID,
					@LibraryComponentType,
					@CurrentDatetime,
					@CurrentDatetime,
					@CurrentUser,
					@CurrentUser
				)
             END /*}*/ --IF (@@FETCH_STATUS <> -2)
                
			 -- Get the next row
             FETCH NEXT FROM LPContent_xml_cursor INTO  @LibraryComponentType, @LibraryComponentID
                
       END /*}*/ --WHILE (@@FETCH_STATUS <> -1)
    
		-- Close the cursor if it is opened earlier
        IF(CURSOR_STATUS(N'local', N'LPContent_xml_cursor') <> -3)
        BEGIN /*{*/
            CLOSE LPContent_xml_cursor
            DEALLOCATE LPContent_xml_cursor
        END /*}*/

    END
    -- done with @LearningPlanContent xml handling
	
	
	-- handle @AssignedManagedUserIDList now
    IF(@AssignedManagedUserIDList IS NOT NULL)
    BEGIN /*{*/
		-- Create the internal representation of the XML document.

        DECLARE User_xml_cursor CURSOR LOCAL FOR
		SELECT  doc.col.value('@ManagedUserID', 'int') ManagedUserID
		FROM    @AssignedManagedUserIDList.nodes(N'/AssignedManagedUserIDList/User') doc(col)
        ORDER BY ManagedUserID

        OPEN    User_xml_cursor
        
		-- Get the first row
        FETCH NEXT FROM User_xml_cursor INTO  @ManagedUserID

        WHILE (@@FETCH_STATUS <> -1)
        BEGIN /*{*/
            IF (@@FETCH_STATUS <> -2)
            BEGIN /*{*/
				-- generate an access code for this user
GenerateAccessCode:		
				-- RAND can't be used inside a SQL user definied function, so has to use SP here
				EXEC MSLCatalog.spGenerateAccessCodeManaged
					@AccessCode = @AccessCode OUTPUT

				-- check the newly generated access code is unique in the table
				IF EXISTS (SELECT * FROM MSLCatalog.AccessCode
							WHERE AccessCode = @AccessCode)
				BEGIN
					-- access code has existed in the table
					-- generate another one	
					GOTO GenerateAccessCode
				END
				
				-- insert a record into AccessCode table
				INSERT MSLCatalog.AccessCode
				(
					AccessCode,
					CreatedByMLXUserID,
					CreateDatetime,
					ChangeDatetime,
					CreatedBy,
					UpdatedBy	
				)
				VALUES
				(	
					@AccessCode,
					@CreatedByAdminMLXUserID,
					@CurrentDatetime,
					@CurrentDatetime,
					@CurrentUser,
					@CurrentUser
				)
				
				SET @AccessCodeID = @@IDENTITY
				
				-- insert a record into this table, we can change to call a SP later
				INSERT MSLCatalog.ManagedLearningPlanAccessCodeUser
				(	
					LearningPlanID,
					AssignedManagedUserID,
					AccessCodeID,
					AcceptEULAVersion,
					RedeemMLXUserID,
					RedeemDate,
					CreateDatetime,
					ChangeDatetime,
					CreatedBy,
					UpdatedBy	
				)
				VALUES
				(
					@LearningPlanID,
					@ManagedUserID,
					@AccessCodeID,
					NULL, -- this will be updated during redeem process
					NULL, -- this will be updated during redeem process
					NULL, -- this will be updated during redeem process
					@CurrentDatetime,
					@CurrentDatetime,
					@CurrentUser,
					@CurrentUser
				)
				
				-- get EmailAddress by UserID
				SELECT @EmailAddress = EmailAddress
				FROM MSLCatalog.ManagedUser
				WHERE ManagedUserID = @ManagedUserID
				
				-- insert into a table variable for result set
				INSERT @ResultSet
				(
					EmailAddress,
					AccessCode
				)
				VALUES
				(
					@EmailAddress,
					@AccessCode
				)
				
             END /*}*/ --IF (@@FETCH_STATUS <> -2)
                
			 -- Get the next row
			 FETCH NEXT FROM User_xml_cursor INTO  @ManagedUserID                
       END /*}*/ --WHILE (@@FETCH_STATUS <> -1)
    
		-- Close the cursor if it is opened earlier
        IF(CURSOR_STATUS(N'local', N'User_xml_cursor') <> -3)
        BEGIN /*{*/
            CLOSE User_xml_cursor
            DEALLOCATE User_xml_cursor
        END /*}*/

    END
    -- done with @AssignedManagedUserIDList xml handling
    
    IF @TransactionIsOurs = 1
    BEGIN
        COMMIT TRANSACTION
        -- SET @TransactionIsOurs = 0
    END
    
   -- set the output value
   SELECT @OrgWhrValue = SSOWhrParameter 
   FROM MSLCatalog.Organization
   WHERE OrganizationID = @OrganizationID
   
    -- return result set values
   SELECT * FROM @ResultSet
    
	RETURN 0
  END TRY

  BEGIN CATCH
  
		IF @TransactionIsOurs = 1 AND @@TRANCOUNT > 0
            ROLLBACK TRANSACTION
            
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
    ON OBJECT::[MSLCatalog].[spInsertLearningPlanDetailManaged] TO [MLXAdmin]
    AS [MLXOwner];


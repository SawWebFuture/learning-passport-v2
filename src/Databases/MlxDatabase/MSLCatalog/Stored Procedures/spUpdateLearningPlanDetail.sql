
CREATE PROCEDURE MSLCatalog.spUpdateLearningPlanDetail
	@LearningPlanID int, -- required
	@LearningPlanName nvarchar(50), -- required
	@CreatedByAdminMLXUserID int, -- required
	@eLearningLibraryID int, -- required
	@LearningPlanContent xml, -- required, the schema is LibraryComponentID (either CourseCollectionID or CourseID) and LibraryComponentType (CourseCollection or Course)
	@AssignedManagedUserIDList xml, -- optional, the schema is: ManagedUserID
	@OrgWhrValue nvarchar(255) OUTPUT -- output value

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

AS
BEGIN
    DECLARE
        -- Generic 
         @RowCount int,
         @ReturnCode int,
         @CurrentDatetime datetime,
		 @CurrentUser nvarchar(129),
		-- specific
		 @AccessCode nvarchar(50),
		 @AccessCodeID int,
		 @InsertUserID int
		
		DECLARE @ResultSet TABLE (EmailAddress NVARCHAR(200), AccessCode NVARCHAR(50))
		  
    -- Improve performance
    SET NOCOUNT ON
    
    BEGIN TRY
    	SET @CurrentDatetime = GETUTCDATE()
		SET @CurrentUser = CURRENT_USER
    
		IF @LearningPlanID IS NULL 
		BEGIN
			RAISERROR (N'ERROR: Required input parameter (LearningPlanID) is missing at Module(MLX-Core) SP(spUpdateLearningPlanDetail)', 16, 1)
			--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
		END
		
		IF @eLearningLibraryID IS NULL 
		BEGIN
			RAISERROR (N'ERROR: Required input parameter (eLearningLibraryID) is missing at Module(MLX-Core) SP(spUpdateLearningPlanDetail)', 16, 1)
			--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
		END
		
		IF @LearningPlanName IS NULL 
		BEGIN
			RAISERROR (N'ERROR: Required input parameter (LearningPlanName) is missing at Module(MLX-Core) SP(spUpdateLearningPlanDetail)', 16, 1)
			--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
		END
		
		IF @LearningPlanContent IS NULL 
		BEGIN
			RAISERROR (N'ERROR: Required input parameter (LearningPlanContent) is missing at Module(MLX-Core) SP(spUpdateLearningPlanDetail)', 16, 1)
			--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
		END
		
		IF @CreatedByAdminMLXUserID IS NULL 
		BEGIN
			RAISERROR (N'ERROR: Required input parameter (CreatedByAdminMLXUserID ) is missing at Module(MLX-Core) SP(spUpdateLearningPlanDetail)', 16, 1)
			--RAISERROR (50003, 16, 1, N'MLX', N'spUpdateInsertLearner', 1,  N'LearnerToken') -- WITH LOG
		END
		
		BEGIN TRANSACTION
		
			UPDATE 
				MSLCatalog.LearningPlan
			SET
				LearningPlanName = @LearningPlanName,
				ChangeDatetime = @CurrentDatetime,
				UpdatedBy = @CurrentUser
			WHERE
				LearningPlanID = @LearningPlanID;
	
			MERGE
				MSLCatalog.LearningPlanContent LPC
			USING ( 			
			SELECT 
				LearningPlanContent.LibraryComponentNode.value('@LibraryComponentType', 'NVARCHAR(50)') AS LibraryComponentType,
				LearningPlanContent.LibraryComponentNode.value('@LibraryComponentID', 'INT') AS LibraryComponentID
			FROM   @LearningPlanContent.nodes('/LearningPlanContent/LibraryComponent') as LearningPlanContent(LibraryComponentNode)) NewLPC
			ON (LPC.LibraryComponentID = NewLPC.LibraryComponentID AND LPC.LibraryComponentType = NewLPC.LibraryComponentType)
			WHEN NOT MATCHED BY TARGET THEN
				INSERT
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
					NewLPC.LibraryComponentID,
					NewLPC.LibraryComponentType,
					@CurrentDateTime,
					@CurrentDateTime,
					@CurrentUser,
					@CurrentUser
				)
			WHEN NOT MATCHED BY SOURCE THEN
				DELETE;
				
				
		-- handle @AssignedManagedUserIDList now
		IF(@AssignedManagedUserIDList IS NOT NULL)
		BEGIN 
		
			DECLARE @UsersInput TABLE (ID INT)
			INSERT INTO @UsersInput (ID)
			SELECT 
				AssignedManagedUserIDList.U.value('@ManagedUserID', 'INT') as ManagedUserId
			FROM
			@AssignedManagedUserIDList.nodes('/AssignedManagedUserIDList/User') AS AssignedManagedUserIDList(U)
			
			-- To be inserted users
			DECLARE Insert_Users CURSOR LOCAL FOR
			SELECT 
				ID 
			FROM 
				@UsersInput U
			LEFT OUTER JOIN
				MSLCatalog.ManagedLearningPlanAccessCodeUser MLPAC
			ON (MLPAC.LearningPlanID = @LearningPlanID AND U.ID = MLPAC.AssignedManagedUserID)
			WHERE
				MLPAC.AccessCodeID IS NULL
				
			OPEN Insert_Users
			
			FETCH NEXT FROM Insert_Users INTO @InsertUserID
			
			WHILE (@@FETCH_STATUS = 0)
			BEGIN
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
					@InsertUserID,
					@AccessCodeID,
					NULL, -- this will be updated during redeem process
					NULL, -- this will be updated during redeem process
					NULL, -- this will be updated during redeem process
					@CurrentDatetime,
					@CurrentDatetime,
					@CurrentUser,
					@CurrentUser
				)
				
				INSERT INTO @ResultSet (EmailAddress, AccessCode)
				SELECT 
					MU.EmailAddress, 
					@AccessCode 
				FROM
					MSLCatalog.ManagedUser MU
				WHERE
					MU.ManagedUserID = @InsertUserID

				FETCH NEXT FROM Insert_Users INTO @InsertUserID
			END
			
			CLOSE Insert_Users
            DEALLOCATE Insert_Users
		END
		
		-- To be deleted users
		DELETE FROM MLPAC
		FROM 
			MSLCatalog.ManagedLearningPlanAccessCodeUser MLPAC
		LEFT OUTER JOIN 
			@UsersInput U
		ON
			(MLPAC.LearningPlanID = @LearningPlanID AND MLPAC.AssignedManagedUserID = U.ID)
		WHERE
			U.ID IS NULL 
			AND MLPAC.RedeemDate IS NULL
			
		-- To be updated users
		UPDATE MLPAC
		SET
			MLPAC.NotInLearningPlan = 1
		FROM 
			MSLCatalog.ManagedLearningPlanAccessCodeUser MLPAC
		LEFT OUTER JOIN 
			@UsersInput U
		ON
			(MLPAC.LearningPlanID = @LearningPlanID AND MLPAC.AssignedManagedUserID = U.ID)
		WHERE
			U.ID IS NULL 
			AND MLPAC.RedeemDate IS NOT NULL
		-- done with @AssignedManagedUserIDList xml handling
   
		IF @@TRANCOUNT > 0
		BEGIN
			COMMIT TRANSACTION;
		END
		
		-- set the output value
		SELECT @OrgWhrValue = SSOWhrParameter 
		FROM MSLCatalog.Organization O
		INNER JOIN MSLCatalog.LearningPlan LP
		ON O.OrganizationID = LP.OrganizationID
		Where LP.LearningPlanID = @LearningPlanID
		
		SELECT EmailAddress, AccessCode FROM @ResultSet
		
		RETURN 0
  END TRY

  BEGIN CATCH
		-- Call the procedure to raise the original error.
		EXEC MSLCatalog.spRethrowError;
		
		RETURN -1;
        
        -- log the error into LOGErrors table
		DECLARE @ErrorLogIDOut int
		EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut OUTPUT;
   END CATCH
END
;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spUpdateLearningPlanDetail] TO [MLXAdmin]
    AS [MLXOwner];


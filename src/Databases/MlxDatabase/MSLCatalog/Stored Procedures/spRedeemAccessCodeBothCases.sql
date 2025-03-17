
CREATE PROCEDURE MSLCatalog.spRedeemAccessCodeBothCases
	@AccessCode nvarchar(50), -- required
	@AssignedUserEmailAddress nvarchar(200), -- required
	@AcceptEULAVersion smallint, -- required
	@RedeemedUserToken nvarchar(100), -- required
	@IsManaged bit OUTPUT, 
	@CanBeRedeemed bit OUTPUT, -- verify if the usage count is still valid, if the code has been redeemed
	@IsAccessCodeValid bit OUTPUT,
	@IsLearningPlanAvailable bit OUTPUT, -- if LP was deleted before the access code associated with it was redeemed
	@IsLearningPlanExpired bit OUTPUT, -- if LP has expired
	@IsRedeemedByOthers bit OUTPUT -- this is only applicable for managed user case, if the SignInToken from redeemed user does not match the SignInToken	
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
		
		
		DECLARE @AccessCodeID							INT
		DECLARE @RemainingUsagesForAccessCode			SMALLINT
		DECLARE @MlxUserID								INT
		DECLARE @CurrentMlxUserIDForRedeem				INT
		DECLARE @UnmanagedUserID						INT
		DECLARE @LearningPlanID							INT
		DECLARE @LearningPlanSubscriptionExpirationDate DATETIME
		DECLARE @OrganizationID							INT
		DECLARE @UnmanagedPLAccessCodeID				INT
		DECLARE @LearnerRoleID							INT
		DECLARE @ManagedUserID							INT
		DECLARE @AlreadyRedeemedMLXUserID				INT
		DECLARE @AlreadyRedeemedMLXUserToken			NVARCHAR(100)
		DECLARE @MLPACID								INT
		
		-- check for required parameters
		IF @AccessCode IS NULL 
		BEGIN
			RAISERROR (N'ERROR: Required input parameter (AccessCode) is missing at Module(MLX-Core) SP(spRedeemAccessCodeBothCases)', 16, 1)
		END
		
		IF @AssignedUserEmailAddress IS NULL 
		BEGIN
			RAISERROR (N'ERROR: Required input parameter (AssignedUserEmailAddress) is missing at Module(MLX-Core) SP(spRedeemAccessCodeBothCases)', 16, 1)
		END
		
		IF @AcceptEULAVersion IS NULL 
		BEGIN
			RAISERROR (N'ERROR: Required input parameter (AcceptEULAVersion) is missing at Module(MLX-Core) SP(spRedeemAccessCodeBothCases)', 16, 1)
		END

		IF @RedeemedUserToken IS NULL 
		BEGIN
			RAISERROR (N'ERROR: Required input parameter (RedeemedUserToken) is missing at Module(MLX-Core) SP(spRedeemAccessCodeBothCases)', 16, 1)
		END
		
		-- init value
		SET @IsManaged = 0
		
		-- check if the Access Code is valid or not
		IF NOT EXISTS (SELECT * FROM MSLCatalog.AccessCode WHERE AccessCode = @AccessCode)
		BEGIN
			SET @CanBeRedeemed = 0
			SET @IsAccessCodeValid = 0
			SET @IsLearningPlanAvailable = NULL
			SET @IsLearningPlanExpired = NULL
			SET @IsRedeemedByOthers = NULL
			RETURN	
		END
		
		-- Get the MlxUserID
		SELECT TOP 1 
			@MlxUserID = UserID
		FROM 
			MSLCatalog.MLXUser 
		WHERE 
			UserToken = @RedeemedUserToken

		IF @MlxUserID IS NULL
		BEGIN
			INSERT INTO MSLCatalog.MLXUser (UserToken
				,[CreatedBy]
				,[UpdatedBy]
				,[CreateDatetime]
   				,[ChangeDatetime]
			)
			VALUES(@RedeemedUserToken
				,@CurrentUser
				,@CurrentUser
				,@CurrentDatetime
				,@CurrentDatetime
			)
			SELECT @MlxUserID = @@IDENTITY
		END

		-- find out it is redeeming access code for managed user case or unmanaged case, based on AccessCode
		IF EXISTS (SELECT * FROM MSLCatalog.ManagedLearningPlanAccessCodeUser
						WHERE AccessCodeID = (SELECT AccessCodeID FROM MSLCatalog.AccessCode
											WHERE AccessCode = @AccessCode))
		BEGIN
						SET @IsManaged = 1
		END			
		
		IF @IsManaged = 1
		BEGIN
			-- Get the Access Code ID
			SELECT TOP 1
				@AccessCodeID = AC.AccessCodeID
			FROM
				MSLCatalog.AccessCode AC
			WHERE
				AC.AccessCode = @AccessCode
				
			-- Check if access code is available 

			IF (@AccessCodeID IS NULL)
			BEGIN
				SET @CanBeRedeemed = 0
				SET @IsAccessCodeValid = 0
				RETURN;
			END
			
			-- Get Managed User Info from the token
			SELECT 
				@ManagedUserID = MLPAC.AssignedManagedUserID,
				@MLPACID = MLPAC.ManagedLearningPlanACUserID,
				@AlreadyRedeemedMLXUserID = MLPAC.RedeemMLXUserID,
				@AlreadyRedeemedMLXUserToken = U.UserToken,
				@LearningPlanID = MLPAC.LearningPlanID
			FROM 
				MSLCatalog.ManagedLearningPlanAccessCodeUser MLPAC
			INNER JOIN
				MSLCatalog.ManagedUser MU
			ON
				MLPAC.AssignedManagedUserID = MU.ManagedUserID
			LEFT OUTER JOIN
				MSLCatalog.MLXUser U
			ON
				MLPAC.RedeemMLXUserID = U.UserID
			WHERE
				MLPAC.AccessCodeID = @AccessCodeID
			AND
				MU.EmailAddress = @AssignedUserEmailAddress
				
			-- Check if Learning plan is available

			-- IF @ManagedUserID Is NULL, it means the AccessCode is not valid or it was not assigned to a Managed User 
			-- If @AlreadyRemeededMLXUserID IS NOT NULL, it means the AccessCode was already redeemed
			IF (@ManagedUserID IS NULL OR @AlreadyRedeemedMLXUserID IS NOT NULL)
			BEGIN
				SET @CanBeRedeemed = 0
				SET @IsLearningPlanAvailable = 0
		
				-- If the current sign in token is different from the one that already redeemed the token
				-- set the IsRedeemedByOthers to 1			
				IF (@AlreadyRedeemedMLXUserID IS NOT NULL AND @AlreadyRedeemedMLXUserToken <> @RedeemedUserToken)
				BEGIN
					SET @IsRedeemedByOthers = 1
				END
				RETURN;
			END
			
			-- Check if Learning plan is expired
			SELECT
				@LearningPlanSubscriptionExpirationDate = ELL.SubscriptionExpirationDate
			FROM
				MSLCatalog.LearningPlanContent LPC
			LEFT OUTER JOIN
				MSLCatalog.eLearningLibrary ELL
			ON
				LPC.eLearningLibraryID = ELL.eLearningLibraryID
			WHERE
				LPC.LearningPlanID = @LearningPlanID
				
			IF (@LearningPlanSubscriptionExpirationDate IS NOT NULL AND @LearningPlanSubscriptionExpirationDate < @CurrentDatetime)
			BEGIN
				SET @CanBeRedeemed = 0
				SET @IsLearningPlanExpired = 1
				RETURN;
			END
			
			-- Update the record
			UPDATE
				MLPAC
			SET
				MLPAC.AcceptEULAVersion = ISNULL(@AcceptEULAVersion, MLPAC.AcceptEULAVersion),
				MLPAC.RedeemMLXUserID = @MlxUserID,
				RedeemDate = @CurrentDatetime,
				ChangeDatetime = @CurrentDatetime,
				UpdatedBy = @CurrentUser
			FROM
				MSLCatalog.ManagedLearningPlanAccessCodeUser MLPAC
			WHERE
				MLPAC.ManagedLearningPlanACUserID = @MLPACID
				
			SET @CanBeRedeemed = 1	
			SET @IsAccessCodeValid = 1
			SET @IsLearningPlanAvailable = 1
			SET @IsLearningPlanExpired = 0
			SET @IsRedeemedByOthers = 0
		END -- end of managed users case
		ELSE 
		BEGIN -- unmanaged users case
			-- for unmanaged users cases, this output has no meaning, set its value now.
			SET @IsRedeemedByOthers = 0
			
			-- Get the Access Code ID and remaining usages
			SELECT TOP 1
				@AccessCodeID = AC.AccessCodeID,
				@RemainingUsagesForAccessCode = (ULPAC.TotalUsages - ULPAC.UsagesRedeemed),
				@CurrentMlxUserIDForRedeem = ULPACU.RedeemMLXUserID
			FROM
				MSLCatalog.AccessCode AC
			INNER JOIN
				MSLCatalog.UnmanagedLearningPlanAccessCode ULPAC
			ON
				AC.AccessCodeID = ULPAC.AccessCodeID
			INNER JOIN
				MSLCatalog.AccessCodeStatus ACS
			ON
				ULPAC.AccessCodeStatusID = ACS.AccessCodeStatusID
			LEFT OUTER JOIN
				MSLCatalog.UnmanagedLearningPlanAccessCodeUser ULPACU
			ON
				(AC.AccessCodeID = ULPACU.AccessCodeID AND ULPACU.RedeemMLXUserID = @MlxUserID)
			WHERE
				AC.AccessCode = @AccessCode
				AND ACS.AccessCodeStatusName = N'Active'
				
			-- Check if access code is available and if it has not been redeemed by the same user
			IF (@AccessCodeID IS NULL OR @RemainingUsagesForAccessCode < 1 OR @CurrentMlxUserIDForRedeem IS NOT NULL)
			BEGIN
				SET @CanBeRedeemed = 0
				SET @IsAccessCodeValid = 0
				RETURN;
			END
			
			-- Check for learning plan availability and expiration
			SELECT 
				@LearningPlanID = ULPAC.LearningPlanID,
				@UnmanagedPLAccessCodeID = ULPAC.UnmanagedLPAccessCodeID,
				@OrganizationID = LP.OrganizationID,
				@LearningPlanSubscriptionExpirationDate = ELL.SubscriptionExpirationDate
			FROM
				MSLCatalog.UnmanagedLearningPlanAccessCode ULPAC
			INNER JOIN
				MSLCatalog.LearningPlan LP
			ON
				ULPAC.LearningPlanID = LP.LearningPlanID
			INNER JOIN
				MSLCatalog.LearningPlanContent LPC
			ON
				ULPAC.LearningPlanID = LPC.LearningPlanID
			LEFT OUTER JOIN
				MSLCatalog.eLearningLibrary ELL
			ON
				LPC.eLearningLibraryID = ELL.eLearningLibraryID
			WHERE
				ULPAC.AccessCodeID = @AccessCodeID
				
			IF (@LearningPlanID IS NULL)
			BEGIN
				SET @CanBeRedeemed = 0
				SET @IsLearningPlanAvailable = 0
				RETURN;
			END
			
			IF (@LearningPlanSubscriptionExpirationDate IS NOT NULL AND @LearningPlanSubscriptionExpirationDate < @CurrentDatetime)
			BEGIN
				SET @CanBeRedeemed = 0
				SET @IsLearningPlanAvailable = 1
				SET @IsLearningPlanExpired = 1
				RETURN;
			END
			
			-- Get the role id for learner
			SELECT TOP 1
				@LearnerRoleID = RoleID
			FROM
				MSLCatalog.MLXRole
			WHERE
				RoleName = N'ITA Learner'
			
			BEGIN TRANSACTION
			
				-- Insert into UnmanagedUser table if a row does not exist for the current user
				IF NOT EXISTS(
				SELECT
					1
				FROM
					MSLCatalog.UnmanagedUser UU
				WHERE
					UU.OrganizationID = @OrganizationID
					AND UU.EmailAddress = @AssignedUserEmailAddress)
				BEGIN
					INSERT INTO MSLCatalog.UnmanagedUser
					(
						OrganizationID,
						EmailAddress,
						CreatedBy,
						UpdatedBy,
						CreateDatetime,
						ChangeDatetime,
						RoleID
					)
					VALUES
					(
						@OrganizationID,
						@AssignedUserEmailAddress,
						@CurrentUser,
						@CurrentUser,
						@CurrentDatetime,
						@CurrentDatetime,
						@LearnerRoleID -- ITA Learner role
					)
					
					SET @UnmanagedUserID = @@IDENTITY
				END
				ELSE
				BEGIN
					SELECT TOP 1 
						@UnmanagedUserID = UU.UnmanagedUserID
					FROM
						MSLCatalog.UnmanagedUser UU
					WHERE
						UU.EmailAddress = @AssignedUserEmailAddress
						AND UU.OrganizationID = @OrganizationID
				END
				
				-- Insert into UnmanagedLearningPlanAccessCodeUser
				INSERT INTO MSLCatalog.UnmanagedLearningPlanAccessCodeUser
				(
					UnmanagedLPAccessCodeID,
					AccessCodeID,
					RedeemUnmanagedUserID,
					RedeemMLXUserID,
					RedeemDate,
					AcceptEULAVersion,
					CreateDatetime,
					ChangeDatetime,
					CreatedBy,
					UpdatedBy
				)
				VALUES
				(
					@UnmanagedPLAccessCodeID,
					@AccessCodeID,
					@UnmanagedUserID,
					@MlxUserID,
					@CurrentDatetime,
					@AcceptEULAVersion,
					@CurrentDatetime,
					@CurrentDatetime,
					@CurrentUser,
					@CurrentUser
				)
				
				-- Update usage count for unmanaged access code
				UPDATE 
					UnmanagedLearningPlanAccessCode
				SET
					UsagesRedeemed = UsagesRedeemed + 1,
					ChangeDatetime = @CurrentDatetime,
					UpdatedBy = @CurrentUser
				WHERE
					UnmanagedLPAccessCodeID = @UnmanagedPLAccessCodeID
					
			-- Commit transaction
			IF @@TRANCOUNT > 0
			BEGIN
				COMMIT TRANSACTION;
			END
			
		SET @CanBeRedeemed = 1
		SET @IsAccessCodeValid = 1
		SET @IsLearningPlanAvailable = 1
		SET @IsLearningPlanExpired = 0
	END
		
	RETURN 0
  END TRY

  BEGIN CATCH
  
	-- Rollback transaction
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
    ON OBJECT::[MSLCatalog].[spRedeemAccessCodeBothCases] TO [MLXLearner]
    AS [MLXOwner];


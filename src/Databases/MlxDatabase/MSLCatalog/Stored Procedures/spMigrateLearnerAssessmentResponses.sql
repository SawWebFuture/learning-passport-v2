create procedure MSLCatalog.spMigrateLearnerAssessmentResponses
	@migrationCodeNotMigrated int,
	@migrationCodeSuccess int,
	@migrationCodeFailure int,
	@errorCode1 int = 0 OUTPUT,
	@errorCode2 int = 0 OUTPUT
AS
BEGIN
  SET NOCOUNT ON
	begin try
	set @errorCode1 = 0
	set @errorCode2 = 0
	while (1 = 1)
	begin
		declare @courseIdIter int;
		set @courseIdIter = null
		select top 1 @courseIdIter = CourseId from MSLCatalog.LearnerKCAnswers where MigrationStatus = @migrationCodeNotMigrated
		if (@courseIdIter is null)
		begin
			break;
		end

		while exists ((select 1 from MSLCatalog.LearnerKCAnswers where CourseId = @courseIdIter and MigrationStatus = @migrationCodeNotMigrated))
		begin
			begin try
			begin tran

				;with mycte as(
				select distinct (select
				QuestionId as QuestionId,
				Answer as Answer,
				IsCorrect as IsCorrect,
				CorrectAnswer as CorrectAnswer
					from
						(select
						LKCA1.CourseId, LKCA1.UserId, LKCA1.ModuleId, LKCA1.QuestionId, LKCA1.IsCorrect, LKCA1.Answer, LKCA1.CorrectAnswer
						from MSLCatalog.LearnerKCAnswers LKCA1
						inner join
						(
							select distinct top 2000 CourseId, UserId
							from MSLCatalog.LearnerKCAnswers
							where courseId = @courseIdIter and MigrationStatus = @migrationCodeNotMigrated
							order by CourseId,UserId
						) LKCA2
						on LKCA1.CourseId = @courseIdIter and LKCA1.UserId = LKCA2.UserId) temp1
						where temp1.UserId = temp2.UserId and temp1.CourseId = temp2.CourseId and temp1.ModuleId = temp2.ModuleId
						for json path) 
				as Combinedjson, UserId, CourseId, ModuleId, MAX(AddedTime) as AddedTime
					from 
						(select
						LKCA1.CourseId, LKCA1.UserId, LKCA1.ModuleId, LKCA1.QuestionId, LKCA1.IsCorrect, LKCA1.Answer, LKCA1.CorrectAnswer, LKCA1.AddedTime
						from MSLCatalog.LearnerKCAnswers LKCA1
						inner join
						(
							select distinct top 2000 CourseId, UserId
							from MSLCatalog.LearnerKCAnswers
							where courseId = @courseIdIter and MigrationStatus = @migrationCodeNotMigrated
							order by CourseId,UserId
						) LKCA2
						on LKCA1.CourseId = @courseIdIter and LKCA1.UserId = LKCA2.UserId) temp2
						group by UserId, CourseId, ModuleId)


				insert into MSLCatalog.LearnerAssessmentResponses (UserId, CourseId, ModuleId, Answer, MigratedTime, AddedTime)
				select mycte.UserId, mycte.CourseId, mycte.ModuleId, mycte.combinedjson, GETUTCDATE(), mycte.AddedTime
				from
				mycte left join
				MSLCatalog.LearnerAssessmentResponses lar
				on mycte.UserId = lar.UserId and mycte.CourseId = lar.CourseId and mycte.ModuleId = lar.ModuleId
				where lar.UserId IS NULL and lar.CourseId IS NULL and lar.ModuleId IS NULL


				update lkca
				set lkca.MigrationStatus = @migrationCodeSuccess
				from MSLCatalog.LearnerKCAnswers AS lkca
				inner join MSLCatalog.LearnerAssessmentResponses as lar
				on lkca.UserId = lar.UserId and lkca.CourseId = lar.CourseId and lkca.ModuleId = lar.ModuleId
				where lkca.MigrationStatus = @migrationCodeNotMigrated;

			commit tran
			end try
			begin catch

				set @errorCode1 = 1509;

				IF(@@TRANCOUNT > 0)
					rollback tran;

				-- Audit failure
				declare @error1 nvarchar(max)
				select @error1 = FORMATMESSAGE('%d: %s', error_number(), error_message())
		
				-- log the error into ErrorLog table
				DECLARE @ErrorLogIDOut1 int
				EXECUTE [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut1 OUTPUT;

				-- Update Migration Status to indicate that this batch of rows could not be migrated
				update lkca1
				set lkca1.MigrationStatus = @migrationCodeFailure
				from MSLCatalog.LearnerKCAnswers AS lkca1
				inner join (
				select distinct top 2000 CourseId, UserId
				from MSLCatalog.LearnerKCAnswers
				where courseId = @courseIdIter and MigrationStatus = @migrationCodeNotMigrated
				order by CourseId,UserId
				) lkca2
				on lkca1.UserId = lkca2.UserId and lkca1.CourseId = lkca2.CourseId 

			end catch
		end
	end 
	end try
	begin catch

		set @errorCode2 = 1510;

		-- Audit failure
		declare @error2 nvarchar(max)
		select @error2 = FORMATMESSAGE('%d: %s', error_number(), error_message())
		
		-- log the error into ErrorLog table
		declare @ErrorLogIDOut2 int
		execute [MSLCatalog].[spLogError] @ErrorLogID = @ErrorLogIDOut2 OUTPUT;

	end catch	  
END
;
GO
GRANT EXECUTE
    ON OBJECT::MSLCatalog.spMigrateLearnerAssessmentResponses TO [MLXSQLService]
    AS [MLXOwner];

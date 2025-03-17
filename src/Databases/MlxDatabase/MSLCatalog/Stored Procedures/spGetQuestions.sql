CREATE PROCEDURE [MSLCatalog].[spGetQuestions]
@byUserId int
AS
BEGIN
	-- Check access
	-- Roles: 1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 16 ReportsAdministrator, 32 Admin, 64 Super Admin
	-- Error Codes: 60000 access denied
	declare @roleTypeBitMaskList int
	select @roleTypeBitMaskList = RoleTypeBitMaskList from MSLCatalog.MLXUser where userid = @byUserId 

	if (@roleTypeBitMaskList & 4) = 0 and (@roleTypeBitMaskList & 64) = 0-- must be instructor, or admin or site admin
	begin
		RAISERROR (60000, 16, 1)
		return
	end

	select q.*, 
	stuff((select ',' + cast(t.name as varchar(50)) from mslcatalog.QuestionTags qt, mslcatalog.tags t where qt.questionid = q.questionid and qt.tagid = t.tagid  for xml path('')),
	1,1,'') as tagList from mslcatalog.question q where q.IsActive = 1 and (IsPrivate = 0 OR (IsPrivate = 1 AND AuthorId=@byUserId)) order by q.CreateDatetime desc

END
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetQuestions] TO [MLXSQLService]
    AS [MLXOwner];
GO
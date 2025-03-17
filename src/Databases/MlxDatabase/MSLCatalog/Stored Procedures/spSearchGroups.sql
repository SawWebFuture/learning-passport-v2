/****** Object:  StoredProcedure [MSLCatalog].[spSearchGroups]******/

CREATE PROCEDURE [MSLCatalog].[spSearchGroups]
	@adminId int,
	@isSuperAdministrator bit,
	@searchTerm nvarchar(1000)
AS
BEGIN
	DECLARE
		@searchSubString nvarchar(1000)
		SET @searchSubString = '%' + @searchTerm + '%'
	if @isSuperAdministrator = 1
	BEGIN
	SELECT DISTINCT G.GroupID, G.GroupName, G.GroupType, G.Rules, G.OrgId, O.OrganizationName
	FROM
		[MSLCatalog].[Group] G join MSLCatalog.Organization O on G.OrgId = O.OrganizationID		
	WHERE		 
		G.GroupName LIKE @searchSubString
	END
	else
	BEGIN
	 SELECT DISTINCT G.GroupID, G.GroupName, G.GroupType, G.Rules, G.OrgId, O.OrganizationName
	FROM
		[MSLCatalog].[GroupAdmin] GA join MSLCatalog.[Group] G on GA.GroupId = G.GroupID
	    join MSLCatalog.[Organization] O on G.OrgId = O.OrganizationID
		where GA.AdminId = @adminId and G.GroupName LIKE @searchSubString
		group by G.GroupID, G.GroupName, G.Description, G.GroupType, G.Rules, G.OrgId, O.OrganizationName 
	END
END
GO
GRANT EXECUTE
	ON OBJECT::[MSLCatalog].[spSearchGroups] TO [MLXSQLService]
	AS [MLXOwner];
GO
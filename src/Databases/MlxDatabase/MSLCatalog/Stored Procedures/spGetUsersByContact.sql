/*The SP takes as input a string of concatenated user contacts and returns the list of corresponding user objects. Useful when fetching users in BULK.*/
CREATE PROCEDURE [MSLCatalog].[spGetUsersByContact]
	@UserContactsToBeAdded nvarchar(max)
AS 
BEGIN
                
DECLARE @UserContact_Table TABLE (user_contact nvarchar(max)) 

INSERT INTO @UserContact_Table
SELECT Value FROM MSLCatalog.FnSplit(@UserContactsToBeAdded, ',')


select [UserID], [EmailAddress], [CustomProfileFields]
from [MSLCatalog].[MLXUser] as usertbl inner join
@UserContact_Table AS UU on usertbl.EmailAddress = UU.user_contact and usertbl.isActive = 1
END;
GO
GRANT EXECUTE
    ON OBJECT::[MSLCatalog].[spGetUsersByContact] TO [MLXSQLService]
    AS [MLXOwner];
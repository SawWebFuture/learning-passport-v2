CREATE PROCEDURE mslcatalog.spGetReferralLeaderboard
AS
BEGIN
	select r.UserId, r.Points, r.UsersReferred, r.Registrations, r.ActiveRegistrations, r.AddedDate, u.FirstName, u.LastName, u.College
	from mslcatalog.referralpoints r
	inner join mslcatalog.mlxuser u on u.userid = r.userid
	order by r.Points desc
END
GO
GRANT EXECUTE
    ON OBJECT::mslcatalog.spGetReferralLeaderboard TO [MLXSQLService]
    AS [MLXOwner];
GO
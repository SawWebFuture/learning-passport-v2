declare @email varchar(255)

set @email = 'devesh9494@outlook.com'

select * from mslcatalog.referral
where referralcode = @email
order by addeddate desc


select * from mslcatalog.referralpoints
where emailaddress = @email
order by addeddate desc


select top 1000 * from mslcatalog.courseusers
order by createddate desc

exec mslcatalog.[spUpdateReferrerPoints]   null, 'ganeshraskar@outlook.com'
exec mslcatalog.[spUpdateReferrerPoints]   null, 'wassup.ruchir@gmail.com'
exec mslcatalog.[spUpdateReferrerPoints]   null, 'mectutorials@hotmail.com'
exec mslcatalog.[spUpdateReferrerPoints]   null, 'manisharamesh95@outlook.com'

	
select * from mslcatalog.referralpoints
order by addeddate desc


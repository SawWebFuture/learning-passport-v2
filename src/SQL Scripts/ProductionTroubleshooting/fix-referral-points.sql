	declare @email varchar(255)
	set @email = 'madarajasree@gmail.com'

	select userid from mslcatalog.mlxuser
	where emailaddress = @email


	//1	133	msri.mec@outlook.com	16	5	21	0	2015-10-12 05:30:15.860
	select * from mslcatalog.referralpoints
	where emailaddress = @email

	select * from mslcatalog.referral
	where ReferralCode = @email


	select * from mslcatalog.learnercourseactivity where userid = 87887

select * from mslcatalog.referral
--where ReferralCode like '%rajas%'
order by addeddate desc


select userid, emailaddress, points, round(registrations * 1.0/usersreferred,2) as 'PerUserReg', 
round(points * 1.0/usersreferred,2) as 'PerUserPoints', registrations, usersreferred, activeregistrations, addeddate  
from mslcatalog.referralpoints
order by registrations desc


151438
151438

select * from mslcatalog.courseusers
where userid in
(
select userid from mslcatalog.mlxuser
where emailaddress = 'cool.sorthiya@rediffmail.com' or emailaddress = 'ppriyankati@yahoo.in' or emailaddress = 'mr.patelkartik@rediffmail.com'
)

select * from mslcatalog.referral
order by addeddate desc
 

insert into mslcatalog.referral (userid, courseid, referralcode)
select userid, courseid, 'sunilkatariya@live.com' from mslcatalog.courseusers
where userid in
(
select userid from mslcatalog.mlxuser
where emailaddress = 'cool.sorthiya@rediffmail.com' or emailaddress = 'ppriyankati@yahoo.in' or emailaddress = 'mr.patelkartik@rediffmail.com'
)

exec mslcatalog.spupdatereferrerPoints null, 'mail@glassworld.org'
exec mslcatalog.spupdatereferrerPoints null, 'msri.mec@outlook.com'

select top 100 * from mslcatalog.mlxuser
order by createdatetime desc

select P.UserId,concat(U.FirstName,' ',U.LastName) as Name, P.EmailAddress,P.Points,P.UsersReferred,P.ActiveRegistrations from MSLCatalog.ReferralPoints P join MSLCatalog.MLXUser U on P.emailaddress=U.emailaddress  
where p.Points>=100 and ActiveRegistrations/UsersReferred>=0.8  order by P.Points desc

select count(*) from mslcatalog.referral where addeddate>'2015-06-01' and AddedDate<'2016-01-16' 
select distinct(referralcode) from mslcatalog.referral where addeddate>'2015-06-01' and AddedDate<'2016-01-16' and ReferralCode in (select EmailAddress from MSLCatalog.MLXUser)

select * from mslcatalog.referral where AddedDate<'2016-01-16' order by AddedDate desc

select count(*) from mslcatalog.referral 
select concat(mlx.firstname,' ', mlx.lastname) as name, ref.points,ref.usersreferred,ref.registrations,ref.activeregistrations from mslcatalog.referralpoints as ref
inner join
mslcatalog.mlxuser as mlx on ref.emailaddress=mlx.emailaddress 
order by ref.points desc 

declare @w1 varchar(max)='2015-1-3'; declare @w2 varchar(max)='2016-1-14'; 
select count(*) from mslcatalog.referral where addeddate>@w1 and addeddate<@w2
select concat(mlx.firstname,' ', mlx.lastname) as name, mlx.emailaddress as email, count(*) as weeklycount, pts.activeregistrations as activeregs, @w1 as startweek, @w2 as endweek from mslcatalog.referral as refe 
inner join 
mslcatalog.mlxuser as mlx on refe.referralcode=mlx.emailaddress 
inner join
mslcatalog.referralpoints as pts on pts.emailaddress=mlx.emailaddress 
where refe.addeddate>@w1 and refe.addeddate<@w2 group by mlx.firstname, mlx.lastname,mlx.emailaddress,pts.activeregistrations order by weeklycount desc

-- Weekly Referral Count
declare @w1 varchar(max)='2016-1-10'; declare @w2 varchar(max)='2016-1-17'; 
select count(*) from mslcatalog.referral where addeddate>@w1 and addeddate<@w2
select concat(mlx.firstname,' ', mlx.lastname) as name, mlx.emailaddress as email, count(*) as weeklycount, pts.activeregistrations as activeregs, @w1 as startweek, @w2 as endweek from mslcatalog.referral as refe 
inner join 
mslcatalog.mlxuser as mlx on refe.referralcode=mlx.emailaddress 
inner join
mslcatalog.referralpoints as pts on pts.emailaddress=mlx.emailaddress 
where refe.addeddate>@w1 and refe.addeddate<@w2 group by mlx.firstname, mlx.lastname,mlx.emailaddress,pts.activeregistrations order by weeklycount desc

declare @w1 varchar(max)='2016-1-3'; declare @w2 varchar(max)='2016-1-10'; 
select count(*) from mslcatalog.referral where addeddate>@w1 and addeddate<@w2
select concat(mlx.firstname,' ', mlx.lastname) as name, mlx.emailaddress as email, count(*) as weeklycount, pts.activeregistrations as activeregs, @w1 as startweek, @w2 as endweek from mslcatalog.referral as refe 
inner join 
mslcatalog.mlxuser as mlx on refe.referralcode=mlx.emailaddress 
inner join
mslcatalog.referralpoints as pts on pts.emailaddress=mlx.emailaddress 
where refe.addeddate>@w1 and refe.addeddate<@w2 group by mlx.firstname, mlx.lastname,mlx.emailaddress,pts.activeregistrations order by weeklycount desc

declare @w1 varchar(max)='2015-12-27'; declare @w2 varchar(max)='2016-1-3'; 
select count(*) from mslcatalog.referral where addeddate>@w1 and addeddate<@w2
select concat(mlx.firstname,' ', mlx.lastname) as name, mlx.emailaddress as email, count(*) as weeklycount, pts.activeregistrations as activeregs, @w1 as startweek, @w2 as endweek from mslcatalog.referral as refe 
inner join 
mslcatalog.mlxuser as mlx on refe.referralcode=mlx.emailaddress 
inner join
mslcatalog.referralpoints as pts on pts.emailaddress=mlx.emailaddress 
where refe.addeddate>@w1 and refe.addeddate<@w2 group by mlx.firstname, mlx.lastname,mlx.emailaddress,pts.activeregistrations order by weeklycount desc

declare @w1 varchar(max)='2015-12-20'; declare @w2 varchar(max)='2015-12-27'; 
select count(*) from mslcatalog.referral where addeddate>@w1 and addeddate<@w2
select concat(mlx.firstname,' ', mlx.lastname) as name, mlx.emailaddress as email, count(*) as weeklycount, pts.activeregistrations as activeregs, @w1 as startweek, @w2 as endweek from mslcatalog.referral as refe 
inner join 
mslcatalog.mlxuser as mlx on refe.referralcode=mlx.emailaddress 
inner join
mslcatalog.referralpoints as pts on pts.emailaddress=mlx.emailaddress 
where refe.addeddate>@w1 and refe.addeddate<@w2 group by mlx.firstname, mlx.lastname,mlx.emailaddress,pts.activeregistrations order by weeklycount desc

declare @w1 varchar(max)='2015-12-13'; declare @w2 varchar(max)='2015-12-20'; 
select count(*) from mslcatalog.referral where addeddate>@w1 and addeddate<@w2
select concat(mlx.firstname,' ', mlx.lastname) as name, mlx.emailaddress as email, count(*) as weeklycount,@w1 as startweek, @w2 as endweek from mslcatalog.referral as refe 
inner join 
mslcatalog.mlxuser as mlx on refe.referralcode=mlx.emailaddress 
where addeddate>@w1 and addeddate<@w2 group by mlx.firstname, mlx.lastname,mlx.emailaddress order by weeklycount desc

declare @w1 varchar(max)='2015-11-28'; declare @w2 varchar(max)='2015-12-05'; declare @em varchar(max)='hanynarayan@outlook.com'
select ref.addeddate as refdate,ref.referralcode,ref.courseid,mlx.emailaddress from mslcatalog.referral as ref 
inner join
mslcatalog.mlxuser as mlx on ref.userid=mlx.userid
where ref.referralcode=@em and ref.addeddate>@w1 and ref.addeddate<@w2 order by refdate

select count(*) from mslcatalog.referral where addeddate>@w1 and addeddate<@w2
select concat(mlx.firstname,' ', mlx.lastname) as name, mlx.emailaddress as email, count(*) as weeklycount,@w1 as startweek, @w2 as endweek from mslcatalog.referral as refe 
inner join 
mslcatalog.mlxuser as mlx on refe.referralcode=mlx.emailaddress 
where addeddate>@w1 and addeddate<@w2 group by mlx.firstname, mlx.lastname,mlx.emailaddress order by weeklycount desc

declare @w1 varchar(max)='2015-11-13'; declare @w2 varchar(max)='2015-11-20'
select * from mslcatalog.referral where addeddate>@w1 and addeddate<@w2
select concat(mlx.firstname,' ', mlx.lastname) as name, mlx.emailaddress as email, count(*) as weeklycount,@w1 as startweek, @w2 as endweek from mslcatalog.referral as refe 
inner join 
mslcatalog.mlxuser as mlx on refe.referralcode=mlx.emailaddress 
where addeddate>@w1 and addeddate<@w2 group by mlx.firstname, mlx.lastname,mlx.emailaddress order by weeklycount desc

select top 10 * from mslcatalog.referralpoints order by points desc


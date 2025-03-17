declare @user varchar(max)='roligupta1994@hotmail.com'
declare @refer varchar(max)='priyanshu'
select * from mslcatalog.mlxuser where emailaddress like '%' + @user + '%'
select * from mslcatalog.referral where userid in (select userid from mslcatalog.mlxuser where emailaddress like '%' + @user + '%') and referralcode like '%' + @refer + '%'
select * from mslcatalog.referral where userid in (select userid from mslcatalog.mlxuser where emailaddress like '%' + @user + '%')

/* 
select * from MSLCatalog.KC where KCId=536
select * from MSLCatalog.learnertoexammap where kcid=536
select * from MSLCatalog.KCQuestion where KCId=536
update MSLCatalog.KC set startdatetime='2015-02-21 8:29:00.0000000' where KCId=536
update MSLCatalog.KC set enddatetime='2015-02-21 11:29:00.0000000' where KCId=536
*/

declare @em varchar(max)='abhi4pesit@gmail.com' --'msri.mec@outlook.com'
select userid from mslcatalog.mlxuser where emailaddress=@em
select * from mslcatalog.learnertoexammap where kcid=536 and userid in (select userid from mslcatalog.mlxuser where emailaddress=@em)
select * from mslcatalog.learnermoduleprogress where moduleid=536 and iskc=1 and userid in (select userid from mslcatalog.mlxuser where emailaddress=@em)

declare @em varchar(max)='msri.mec@outlook.com'
select * from mslcatalog.learnertoexammap where kcid=536 and userid in (select userid from mslcatalog.mlxuser where emailaddress=@em)
select * from mslcatalog.learnermoduleprogress where moduleid=536 and iskc=1 and userid in (select userid from mslcatalog.mlxuser where emailaddress=@em)

select count(*) as cnt from mslcatalog.learnertoexammap where kcid=536 
select count(*) as KCcomplete from mslcatalog.learnermoduleprogress where moduleid=536 and iskc=1
select count(*) as Qcomplete from mslcatalog.learnerkcanswers where moduleid=536 

select * from mslcatalog.learnermoduleprogress where moduleid=536  and iskc=1


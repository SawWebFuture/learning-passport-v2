--CN, KC=566
declare @kid int = 566
update MSLCatalog.KC set startdatetime='2015-02-28 8:29:00.0000000' where KCId=@kid
update MSLCatalog.KC set enddatetime='2015-02-28 12:00:00.0000000' where KCId=@kid
select * from mslcatalog.kc where title = 'MEC CN Exam (Fall 2014)'
delete mslcatalog.learnertoexammap where userid=133
insert into mslcatalog.learnertoexammap values (133,5214,@kid,1)

-- Track
declare @kid int = 566
declare @em varchar(max)='pratik.adi@outlook.com' --'msri.mec@outlook.com'
select userid from mslcatalog.mlxuser where emailaddress=@em
select * from mslcatalog.learnertoexammap where kcid=@kid and userid in (select userid from mslcatalog.mlxuser where emailaddress=@em)
select * from mslcatalog.learnermoduleprogress where moduleid=@kid and iskc=1 and userid in (select userid from mslcatalog.mlxuser where emailaddress=@em)

declare @kid int = 566
declare @em varchar(max)='msri.mec@outlook.com'
select * from mslcatalog.learnertoexammap where kcid=@kid and userid in (select userid from mslcatalog.mlxuser where emailaddress=@em)
select * from mslcatalog.learnermoduleprogress where moduleid=@kid and iskc=1 and userid in (select userid from mslcatalog.mlxuser where emailaddress=@em)

declare @kid int = 566
select count(*) as cnt from mslcatalog.learnertoexammap where kcid=@kid 
select count(*) as KCcomplete from mslcatalog.learnermoduleprogress where moduleid=@kid and iskc=1
select count(*) as Qcomplete from mslcatalog.learnerkcanswers where moduleid=@kid
select sum(score)/count(score) from mslcatalog.learnermoduleprogress where moduleid=@kid and iskc=1


-- DAA, KC=542-565
declare @kid1 int = 542, @kid2 int = 565
update MSLCatalog.KC set startdatetime='2015-03-01 08:29:00.0000000' where kcid>=@kid1 and kcid<=@kid2
update MSLCatalog.KC set enddatetime='2015-03-01 12:00:00.0000000' where kcid>=@kid1 and kcid<=@kid2
select * from mslcatalog.kc where title = 'MEC DAA Exam (Fall 2014)'
select * from mslcatalog.learnertoexammap where userid=9935
insert into mslcatalog.learnertoexammap values (28902,5214,560,1) --nakull
insert into mslcatalog.learnertoexammap values (9935,5214,560,1) --aman
insert into mslcatalog.learnertoexammap values (132,5214,560,1) --ed
insert into mslcatalog.learnertoexammap values (2910,5214,560,1) --bill

select * from mslcatalog.learnertoexammap
select * from mslcatalog.mlxuser where firstname='bill'
select * from mslcatalog.question where questionid>=784 and questionid<=799

-- Track
declare @kid1 int = 542, @kid2 int = 565
--select * from MSLCatalog.KC where kcid>=@kid1 and kcid<=@kid2
select count(*) as cnt from mslcatalog.learnertoexammap where kcid>=@kid1 and kcid<=@kid2
select count(*) as KCcomplete from mslcatalog.learnermoduleprogress where moduleid>=@kid1 and moduleid<=@kid2 and iskc=1
select count(*) as Qcomplete from mslcatalog.learnerkcanswers where moduleid>=@kid1 and moduleid<=@kid2
select * from mslcatalog.learnermoduleprogress where moduleid>=@kid1 and moduleid<=@kid2 and iskc=1 order by score
--select * from mslcatalog.learnertoexammap where kcid>=@kid1 and kcid<=@kid2 order by userid
select sum(score)/count(score) from mslcatalog.learnermoduleprogress where moduleid>=@kid1 and moduleid<=@kid2 and iskc=1


declare @kid1 int = 542, @kid2 int = 565
declare @em varchar(max)='shubham.cse52@gmail.com'
select * from mslcatalog.learnertoexammap where kcid>=@kid1 and kcid<=@kid2 and userid in (select userid from mslcatalog.mlxuser where emailaddress=@em)
select * from mslcatalog.learnermoduleprogress where moduleid>=@kid1 and moduleid<=@kid2 and iskc=1 and userid in (select userid from mslcatalog.mlxuser where emailaddress=@em)
select * from mslcatalog.learnerkcanswers where moduleid>=@kid1 and moduleid<=@kid2 and userid in (select userid from mslcatalog.mlxuser where emailaddress=@em)

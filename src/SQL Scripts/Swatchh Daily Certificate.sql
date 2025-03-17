/*
-- Get ALL QUIZ
select concat('(courseid=',courseid,' and moduleid= ',itemid,') or ') from mslcatalog.courseitems where itemid in 
(select kcid from mslcatalog.kc where title='Quiz for Certification')
select custom3 as designation,count(*) as regcount from mslcatalog.mlxuser group by custom3 order by regcount desc
select custom2 as city,count(*) as regcount from mslcatalog.mlxuser group by custom2 order by regcount desc
select count(*) from mslcatalog.mlxuser
select count(*) from mslcatalog.courseusers

select firstname + ' ' + lastname as name, custom2 as city, custom1 as state,
custom3 as designation, productname as course_name, completionstatus,
       case completionstatus
              WHEN 'completed' THEN 'eligible'
              ELSE 'not eligible'
       END AS certificate
FROM mslcatalog.learnercourseactivity,mslcatalog.mlxuser, mslcatalog.product
where mslcatalog.mlxuser.userid = mslcatalog.learnercourseactivity.userid 
and mslcatalog.product.productid = mslcatalog.learnercourseactivity.courseid
and iscomplete = 1;


select firstname + ' ' + lastname as name, custom2 as city, custom1 as state,
custom3 as designation, productname as course_name, completionstatus,
       case completionstatus
              WHEN 'completed' THEN 'eligible'
              ELSE 'not eligible'
       END AS certificate
FROM mslcatalog.learnercourseactivity,mslcatalog.mlxuser, mslcatalog.product
where mslcatalog.mlxuser.userid = mslcatalog.learnercourseactivity.userid 
and mslcatalog.product.productid = mslcatalog.learnercourseactivity.courseid
and iscomplete = 1 and completionstatus='completed';

*/

declare @lastd varchar(max)='2016-02-29 00:00.000'
select mlxuser.userid, mlxuser.emailaddress as email, concat(firstname,' ',lastname) as Name, Custom3 as Designation, Custom2 as City, prod.aboutthiscourse as Course, convert(nvarchar(MAX), prg.addeddate, 106) as Date --from mslcatalog.mlxuser as mlxuser 
--select mslcatalog.mlxuser.userid, courseid, firstname + ' ' + lastname as name, productname, convert(nvarchar(MAX), mslcatalog.learnercourseactivity.changedatetime, 106) as Date, certificateurl 
from mslcatalog.mlxuser as mlxuser, mslcatalog.product as prod, mslcatalog.learnercourseactivity as act, mslcatalog.learnermoduleprogress as prg
where mlxuser.userid = act.userid
and prod.productid = act.courseid
and mlxuser.userid = prg.userid
and prg.courseid = act.courseid
and act.completionstatus = 'completed' and prg.iscomplete = 1 and prg.addeddate>@lastd order by Date;


declare @lastd varchar(max)='2016-02-07 00:00.000'
select mlxuser.userid, mlxuser.emailaddress as email, concat(firstname,' ',lastname) as Name, Custom3 as Designation, Custom2 as City, product.aboutthiscourse as Course, convert(nvarchar(MAX), addeddate, 106) as Date from mslcatalog.mlxuser as mlxuser 
inner join 
(select userid,courseid,addeddate from mslcatalog.learnermoduleprogress where iskc=1 and score=100  and 
(
(courseid=8 and moduleid= 40) or 
(courseid=3 and moduleid= 51) or 
(courseid=7 and moduleid= 56) or 
(courseid=14 and moduleid= 62) or 
(courseid=17 and moduleid= 65) or 
(courseid=18 and moduleid= 67) or 
(courseid=17 and moduleid= 68) or 
(courseid=19 and moduleid= 69) or 
(courseid=20 and moduleid= 71) or 
(courseid=22 and moduleid= 73) or 
(courseid=24 and moduleid= 75) or 
(courseid=23 and moduleid= 76) or 
(courseid=25 and moduleid= 78) or 
(courseid=26 and moduleid= 81) 
)) as progress 
on progress.userid=mlxuser.userid
inner join
(select productid,aboutthiscourse from mslcatalog.product)product 
on progress.courseid=product.productid 
where addeddate>@lastd and Custom3!='Others' and Custom2!='Others' order by Date

declare @lastd varchar(max)='2016-01-31 00:00.000'
select mlxuser.userid, mlxuser.emailaddress as email, concat(firstname,' ',lastname) as Name, Custom3 as Designation, Custom2 as City, product.aboutthiscourse as Course, convert(nvarchar(MAX), addeddate, 106) as Date from mslcatalog.mlxuser as mlxuser 
inner join 
(select userid,courseid,addeddate from mslcatalog.learnermoduleprogress where iskc=1 and score=100 
and moduleid in (select kcid from mslcatalog.kc where kcid in (select itemid from mslcatalog.courseitems where iskc=1) and title like '%Quiz for C%')
) as progress 
on progress.userid=mlxuser.userid
inner join
(select productid,aboutthiscourse from mslcatalog.product)product 
on progress.courseid=product.productid 
where addeddate>@lastd and Custom3!='Others' and Custom2!='Others' order by Date


select mlxuser.userid, mlxuser.emailaddress as email, concat(firstname,' ',lastname) as Name, Custom3 as Designation, Custom2 as City, product.aboutthiscourse as Course, convert(nvarchar(MAX), addeddate, 106) as Date from mslcatalog.mlxuser as mlxuser 
inner join 
(select userid,courseid,addeddate from mslcatalog.learnermoduleprogress where iskc=1 and score=100  and 
moduleid in (select kcid from mslcatalog.kc where kcid in (select itemid from mslcatalog.courseitems where iskc=1) and title like '%Quiz for C%')
) as progress 
on progress.userid=mlxuser.userid
inner join
(select productid,aboutthiscourse from mslcatalog.product)product 
on progress.courseid=product.productid 
where 
Custom3!='Others' and Custom2!='Others' and 
(
mlxuser.emailaddress='akashwaghmare7788@gmail.com' or
mlxuser.emailaddress='amolpatilone@gmail.com' or
mlxuser.emailaddress='arunwaghmode65@gmail.com' or
mlxuser.emailaddress='ashokbkadam50@gmail.com' or
mlxuser.emailaddress='ashoktikate1994@gmail.com' or
mlxuser.emailaddress='asifdip@gmail.com' or
mlxuser.emailaddress='b.patil@pcmcindia.gov.in' or
mlxuser.emailaddress='chandramola.kishor@gmail.com' or
mlxuser.emailaddress='chethan.kpr009@gmail.com' or
mlxuser.emailaddress='girish_rpt@yahoo.com' or
mlxuser.emailaddress='hdshirke2015@gmail.com' or
mlxuser.emailaddress='hgmanju58@gmail.com' or
mlxuser.emailaddress='ingalemeenab@gmail.com' or
mlxuser.emailaddress='itstaff_ulb_honnali@yahoo.in' or
mlxuser.emailaddress='jayprasadhegade@yahoo.in' or
mlxuser.emailaddress='joshipradeep796@gmail.com' or
mlxuser.emailaddress='k.bhoye86@gmail.com' or
mlxuser.emailaddress='keshav.1.ar@gmail.com' or
mlxuser.emailaddress='keshav.1.ar@hotmail.com' or
mlxuser.emailaddress='mahanteshnaganur@gmail.com' or
mlxuser.emailaddress='mangeshpalaye@gmail.com' or
mlxuser.emailaddress='meet.rupawate16@gmail.com' or
mlxuser.emailaddress='mgsm.gujarat@gmail.com' or
mlxuser.emailaddress='nethrahiriyur@gmail.com' or
mlxuser.emailaddress='nijapkarag@gmail.com' or
mlxuser.emailaddress='niranjini.5784@gmail.com' or
mlxuser.emailaddress='nnisarahammed@gmail.com' or
mlxuser.emailaddress='np_bhachau@yahoo.co.in' or
mlxuser.emailaddress='pankaj.tandel99@gmail.com' or
mlxuser.emailaddress='pdkolar@gmail.com' or
mlxuser.emailaddress='pratikgandhi0512@gmail.com' or
mlxuser.emailaddress='pritesh.rumao@gmail.com' or
mlxuser.emailaddress='radha07avachite@gmail.com' or
mlxuser.emailaddress='shruthim445@gmail.com' or
mlxuser.emailaddress='sidd5505@yahoo.com' or
mlxuser.emailaddress='smmallappanamath@gmail.com' or
mlxuser.emailaddress='subhakiran.singh@gmail.com' or
mlxuser.emailaddress='sunmarmarsun@yahoo.com' or
mlxuser.emailaddress='syedagaz@gmail.com' or
mlxuser.emailaddress='syedagaz@yahoo.in' or
mlxuser.emailaddress='umeshsmitu2013@gmail.com' or
mlxuser.emailaddress='kvthirumal.si@gmail.com' or 
mlxuser.emailaddress='Sakhvala@gmail.com' or 
mlxuser.emailaddress='saheleenamomin@gmail.com'
) 
order by userid

- new courses!
select mlxuser.userid, mlxuser.emailaddress as email, concat(firstname,' ',lastname) as Name, Custom3 as Designation, Custom2 as City, product.aboutthiscourse as Course, convert(nvarchar(MAX), addeddate, 106) as Date from mslcatalog.mlxuser as mlxuser 
inner join 
(select userid,courseid,addeddate from mslcatalog.learnermoduleprogress where iskc=1 and score=100  and 
(
(courseid=22 and moduleid= 73) or 
(courseid=24 and moduleid= 75) or 
(courseid=23 and moduleid= 76) or 
(courseid=25 and moduleid= 78) or 
(courseid=26 and moduleid= 81) 
)) as progress 
on progress.userid=mlxuser.userid
inner join
(select productid,aboutthiscourse from mslcatalog.product)product 
on progress.courseid=product.productid 
where Custom3!='Others' and Custom2!='Others' order by addeddate

select mlxuser.userid, mlxuser.emailaddress as email, concat(firstname,' ',lastname) as Name, Custom3 as Designation, Custom2 as City, product.aboutthiscourse as Course, convert(nvarchar(MAX), addeddate, 106) as Date from mslcatalog.mlxuser as mlxuser 
inner join 
(select userid,courseid,addeddate from mslcatalog.learnermoduleprogress where iskc=1 and score=100  and 
(
(courseid=8 and moduleid= 40) or 
(courseid=3 and moduleid= 51) or 
(courseid=7 and moduleid= 56) or 
(courseid=14 and moduleid= 62) or 
(courseid=17 and moduleid= 65) or 
(courseid=18 and moduleid= 67) or 
(courseid=17 and moduleid= 68) or 
(courseid=19 and moduleid= 69) or 
(courseid=20 and moduleid= 71) or 
(courseid=22 and moduleid= 73) or 
(courseid=24 and moduleid= 75) or 
(courseid=23 and moduleid= 76) or 
(courseid=25 and moduleid= 78) or 
(courseid=26 and moduleid= 81) 
)) as progress 
on progress.userid=mlxuser.userid
inner join
(select productid,aboutthiscourse from mslcatalog.product)product 
on progress.courseid=product.productid 
where Custom3='Others' or Custom2='Others' order by addeddate

select distinct(mlxuser.emailaddress) as email from mslcatalog.mlxuser as mlxuser 
inner join 
(select userid,courseid,addeddate from mslcatalog.learnermoduleprogress where iskc=1 and score=100  and 
(
(courseid=8 and moduleid= 40) or 
(courseid=3 and moduleid= 51) or 
(courseid=7 and moduleid= 56) or 
(courseid=14 and moduleid= 62) or 
(courseid=17 and moduleid= 65) or 
(courseid=18 and moduleid= 67) or 
(courseid=17 and moduleid= 68) or 
(courseid=19 and moduleid= 69) or 
(courseid=20 and moduleid= 71) or 
(courseid=22 and moduleid= 73) or 
(courseid=24 and moduleid= 75) or 
(courseid=23 and moduleid= 76) or 
(courseid=25 and moduleid= 78) or 
(courseid=26 and moduleid= 81) 
)) as progress 
on progress.userid=mlxuser.userid
inner join
(select productid,aboutthiscourse from mslcatalog.product)product 
on progress.courseid=product.productid 
where Custom3='Others' or Custom2='Others' order by email

/*
--sadanand20@gmail.com ; Sadanand Kumar, Deoghar Municipal Corporation ; Deoghar, Jharkhand.
--itstaff_ulb_malavalli@yahoo.co.in ; Senior health inspector, TMC ; Malavalli, Mandya 
--poojarianand2010@gmail.com ; Chief Engineer ; Hyderabad
--chavan.santosh86@yahoo.com ; Computer Operator ; Indi, KN
--tpcmulgund@yahoo.in ; Junior Programar  ; Mulgund
--jp.mamatha99@gmail.com ; junior programmar, TMC ; Srinivasapura
select * from mslcatalog.product
update mslcatalog.product set aboutthiscourse='Namma Toilet Life Cycle Cost and Adaptability to Other Cities' where productid=19

declare @em varchar(max)='anbudan.arun0@gmail.com' --'Vishranti.Sakhvala@gmail.com' --'jmcnarendra@gmail.com'
select * from mslcatalog.mlxuser where emailaddress = @em
--Purushottam Biyani (IAS)
--update mslcatalog.mlxuser set lastname='Biyani (IAS)' where emailaddress=@em 
--update mslcatalog.mlxuser set custom2='MC Jaipur' where emailaddress=@em 
--update mslcatalog.mlxuser set custom3='Director cum Joint Secretary' where emailaddress=@em 
select * from mslcatalog.mlxuser where emailaddress=@em
select * from mslcatalog.learnermoduleprogress where iskc=1 and userid in (select userid from mslcatalog.mlxuser where emailaddress=@em) and score=100

select kcid from mslcatalog.kc where kcid in (select itemid from mslcatalog.courseitems where iskc=1) and title like '%Quiz for C%'

*/
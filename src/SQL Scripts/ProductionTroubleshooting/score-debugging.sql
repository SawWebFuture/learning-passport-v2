select * from mslcatalog.mlxuser where emailaddress = 'sgnaren@gmail.com'

select * from MSLCatalog.LearnerCourseActivity where userid = 9451
select * from MSLCatalog.LearnerModuleProgress where userid = 9451
select * from MSLCatalog.LearnerKCAnswers where userid = 9451-- and courseid = 28989

select * from mslcatalog.question where questiontypeid != 1

select * from mslcatalog.kc where kcid in
(
select distinct kcid from mslcatalog.kcquestion where questionid = 608
)

exec [MSLCatalog].spUpdateAggregateScoreForAllCourses 120211


select * from mslcatalog.product where productid = 21029
select * from mslcatalog.product where productid in (select courseid from mslcatalog.learnercourseactivity where userid = 122344)

(
select * from mslcatalog.kcquestion where kcid = 643

select * from mslcatalog.question where questionid = 611

select count(*) from mslcatalog.referralpoints
where userid not in (select userid from mslcatalog.mlxuser)


select count(*) from mslcatalog.referralpoints
where emailaddress not in (select emailaddress from mslcatalog.mlxuser)


  update mslcatalog.referralpoints 
set userid = (select top 1 userid from mslcatalog.mlxuser U where u.emailaddress = emailaddress) 
where userid not in (select userid from mslcatalog.mlxuser)


select * from mslcatalog.mlxuser where emailaddress in
(
select emailAddress from MSLCatalog.mlxuser 
where EmailAddress != ''
group by emailaddress
having count(emailaddress) > 1
--order by count(emailaddress) desc
)
order by emailaddress, userid
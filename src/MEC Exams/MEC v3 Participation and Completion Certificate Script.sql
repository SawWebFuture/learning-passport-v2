-- MEC v3 Participation/completion SQL Script

-- PARTICIPATION 
--declare @scoretargetmin int=250, @scoretargetmax int=375,@score int
-- COMPLETION
declare @scoretargetmin int=375, @scoretargetmax int=500,@score int
declare @courseid int, @coursename varchar(100), @totalcnt int, @id int

declare @userid int, @cid int = 0, @ccnt int = 0
declare @Table1 table (coursename varchar(1000), course int, moduleid int, userid int, countq int, score int)
declare @Table2 table (firstname varchar(1000), lastname varchar(1000), email varchar(1000), coursename varchar(1000), userid int, score int)
insert into @Table1 select  UserId,courseid,moduleid,userid,count(CourseId) as countq,sum(Score) as score from MSLCatalog.LearnerModuleProgress where iskc=1 group by Moduleid,CourseId,UserId order by countq desc
insert into @Table2 select Firstname,Lastname,Emailaddress,0,UserID,0 from MSLCatalog.MLXUser 

set @totalcnt = (select count (*) from @Table1)
set @id = 1
while @id <= @totalcnt
begin
set @userid = (select userid from (select row_number() over (order by Rand() desc) as Rno,* from @Table1) T where T.Rno = @id)
set @coursename = (select top 1 LearningPlanName from MSLCatalog.LearningPlan where LearningPlanID in 
(select LearningPlanID from MSLCatalog.LearningPlanUserMap where UserID = @userid))

update @Table1 set coursename = replace(@coursename, 'Design and Analysis of Algorithms ','') where userid = @userid
update @Table2 set coursename = replace(@coursename, 'Design and Analysis of Algorithms ','') where userid = @userid

-- loop thru all courses per user to check for top 5 quiz with min score of @scoretarget
set @cid=0
set @ccnt = (select count(distinct a.course) from (select course from @Table1 group by userid,course having userid=@userid and count(countq)>=5) as a)
while @cid <= @ccnt
begin
set @courseid=(select course from (select row_number() over (order by Rand() desc) as Rno,course from @Table1 group by userid,course having userid=@userid and count(countq)>=5) T where T.Rno = @cid)
set @score = (select sum(a.score) from (select top 5 score from @Table1 where userid=@userid and course=@courseid order by score desc) as a)
if (@score>=@scoretargetmin and @score<@scoretargetmax)
update @Table2 set coursename=@coursename,score=@score where userid=@userid
--select @coursename,@score,@userid
set @cid+=1
end

set @id = @id + 1;
end
--select userid,course,count(countq) as sum_q,sum(score) as iscore from @Table1 group by userid,course having sum(score)>=@scoretarget and count(countq)>=5 order by iscore desc
select * from @Table2 where score>0

select count(a.userid) from (select userid from @Table1 group by userid,course having sum(score)>=@scoretargetmin and sum(score)<@scoretargetmax and count(countq)>=5) as a
select count(*) from @Table2 where score>0
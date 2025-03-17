	select * from mslcatalog.kc where title like '%certi%'


	select * from mslcatalog.courseitems where itemid = 40 or itemid = 51
	-- 8, 3


	select * from mslcatalog.learnercourseactivity where courseid = 8 or courseid = 3

	select * from mslcatalog.learnermoduleprogress where (courseid = 8 or courseid = 3) and score >= 100

	select * from mslcatalog.learnermoduleprogress where (moduleid = 40 or moduleid = 51) and score >= 100
	order by userid, courseid

	-- 3206

	select * from mslcatalog.learnercourseactivity where completionstatus = 'completed'
	order by userid, courseid


	select * from mslcatalog.learnercourseactivity where userid = 1 --3206

	update mslcatalog.learnercourseactivity 
	set completionstatus = 'completed'
	where userid = 3206 and courseid = 3

	select * from mslcatalog.mlxuser where userid = 3206

	select count(*) from mslcatalog.mlxuser

	select * from mslcatalog.kcquestion where kcid = 40

select * from mslcatalog.mlxuser where emailaddress like 'sgnaren%'

select * from mslcatalog.courseusers where userid = 1


	select * from mslcatalog.auditlog


	select * from mslcatalog.courseitems where itemid = 14


	select * from mslcatalog.kc where kcid = 14

	delete mslcatalog.auditlog where actiontype like 'possible%'


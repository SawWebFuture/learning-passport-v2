select * from mslcatalog.learnermoduleprogress where moduleid>=1038 and moduleid<=1041 and iskc=1 and userid not in (133,134, 139, 2910, 153960, 198616) order by moduleid, score desc

select concat(users.FirstName,' ',users.LastName) as Name,users.EmailAddress,users.College,answers.UserId,answers.ModuleId,Sum(isnull(cast(answers.IsCorrect as float),0)) as score from 
MSLCatalog.LearnerKCAnswers as answers inner join MSLCatalog.MLXUser as users on answers.UserId=users.UserID
where CourseId=5214 and moduleid>=1038 and moduleid<=1041 and answers.userid not in (127, 133,134, 139, 2910, 153960, 198616) group by answers.userid,ModuleId,FirstName,LastName,EmailAddress,College order by ModuleId, score desc

/*

1038-CN, 1039-DAA

--RESULTS
select concat(users.FirstName,' ',users.LastName) as Name,users.EmailAddress,users.College,answers.UserId,answers.ModuleId,Sum(isnull(cast(answers.IsCorrect as float),0)) as score from 
MSLCatalog.LearnerKCAnswers as answers inner join MSLCatalog.MLXUser as users on answers.UserId=users.UserID
where CourseId=5214 and ModuleId=1039 and answers.userid!=132 and answers.userid!=133 and answers.userid!=134 and answers.UserId!=2910 and questionid!=725 and questionid!=726 and questionid!=727 and questionid!=585 and QuestionId!=584 group by answers.userid,ModuleId,FirstName,LastName,EmailAddress,College order by score desc

select answers.QuestionId,answers.IsCorrect,concat(users.FirstName,' ',users.LastName) as Name,users.College,answers.UserId from 
MSLCatalog.LearnerKCAnswers as answers inner join MSLCatalog.MLXUser as users on answers.UserId=users.UserID
where CourseId=5214 and ModuleId=1039 and answers.userid!=132 and answers.userid!=133 and answers.userid!=134 and answers.UserId!=2910 and questionid!=725 and questionid!=726 and questionid!=727 and questionid!=585 and QuestionId!=584 group by answers.ModuleId,answers.UserId,answers.QuestionId,answers.IsCorrect, FirstName,LastName,EmailAddress,College order by answers.QuestionId desc


select top 15 * from MSLCatalog.Question order by QuestionId desc
select * from mslcatalog.mlxuser where emailaddress like 'sgnaren@gmail.com' emailaddress like '%rustagi%' or emailaddress='srinath_bala@hotmail.com' or emailaddress='rprustagi@gmail.com' or userid=2910
select * from mslcatalog.learnertoexammap
delete mslcatalog.learnertoexammap
delete mslcatalog.learnertoexammap where userid=134

update [MSLCatalog].[question] set questiontypeid=2 where questionid>=906
update mslcatalog.question set isshuffleanswers=0 where questionid=906 or questionid=907
select * from mslcatalog.question where questionid in (select questionid from MSLCatalog.KCquestion where kcid=1039)
select * from [MSLCatalog].[CourseItems] where courseid=5214 and iskc=1 and itemid=1038
select * from [MSLCatalog].[KC] where kcid>=1038
select * from [MSLCatalog].[question] where questionid>=906

update [MSLCatalog].[CourseItems] set ispublished=1 where courseid=5214 and itemid=1038
update [MSLCatalog].[KC] set StartDatetime='2016-02-28 4:30:00.0000000' where kcid>=1038
update [MSLCatalog].[KC] set EndDatetime='2016-02-28 6:30:00.0000000' where kcid>=1038

select * from [MSLCatalog].[KC] where kcid>=1038
update [MSLCatalog].[KC] set isexammode=1 where kcid>=1038
insert into mslcatalog.learnertoexammap values (133,5214,1039,1)

select * from mslcatalog.learnercourseactivity where userid=2910 
select * from mslcatalog.learnerkcanswers where userid=2910 and moduleid=1039
select * from mslcatalog.learnermoduleprogress where userid=2910 and moduleid=1039

23-FEB-2016: CN EXAM
select * from [MSLCatalog].[KC] where kcid=1038
update [MSLCatalog].[KC] set StartDatetime='2016-02-27 4:30:00.0000000' where kcid=1038
update [MSLCatalog].[KC] set EndDatetime='2016-02-27 8:00:00.0000000' where kcid=1038

select * from mslcatalog.learnermoduleprogress where moduleid=1038 and iskc=1 and userid not in (134, 2910, 153960, 198616) order by addeddate desc
select * from mslcatalog.learnermoduleprogress where moduleid=1038 and iskc=1 and userid not in (134, 2910, 153960, 198616) order by score desc
declare @em varchar(max) ='sashakumar51@gmail.com' --'parshant0007@hotmail.com'
select * from mslcatalog.learnertoexammap where userid in (select userid from mslcatalog.mlxuser where emailaddress=@em)
select * from mslcatalog.learnermoduleprogress where userid in (select userid from mslcatalog.mlxuser where emailaddress=@em) and moduleid=1038
select * from mslcatalog.learnerkcanswers where userid in (select userid from mslcatalog.mlxuser where emailaddress=@em) and moduleid=1038

insert into mslcatalog.learnertoexammap values (147887,5214,1038,1)
insert into mslcatalog.learnertoexammap values (194664,5214,1038,1)
insert into mslcatalog.learnertoexammap values (139928,5214,1038,1)
insert into mslcatalog.learnertoexammap values (156673,5214,1038,1)
insert into mslcatalog.learnertoexammap values (176225,5214,1038,1)
insert into mslcatalog.learnertoexammap values (181979,5214,1038,1)
insert into mslcatalog.learnertoexammap values (185966,5214,1038,1)
insert into mslcatalog.learnertoexammap values (176868,5214,1038,1)
insert into mslcatalog.learnertoexammap values (193376,5214,1038,1)
insert into mslcatalog.learnertoexammap values (197825,5214,1038,1)
insert into mslcatalog.learnertoexammap values (177407,5214,1038,1)
insert into mslcatalog.learnertoexammap values (162047,5214,1038,1)
insert into mslcatalog.learnertoexammap values (189876,5214,1038,1)
insert into mslcatalog.learnertoexammap values (180358,5214,1038,1)
insert into mslcatalog.learnertoexammap values (25806,5214,1038,1)
insert into mslcatalog.learnertoexammap values (187049,5214,1038,1)
insert into mslcatalog.learnertoexammap values (159239,5214,1038,1)
insert into mslcatalog.learnertoexammap values (159258,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184466,5214,1038,1)
insert into mslcatalog.learnertoexammap values (159227,5214,1038,1)
insert into mslcatalog.learnertoexammap values (189901,5214,1038,1)
insert into mslcatalog.learnertoexammap values (112784,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190380,5214,1038,1)
insert into mslcatalog.learnertoexammap values (52727,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190467,5214,1038,1)
insert into mslcatalog.learnertoexammap values (161496,5214,1038,1)
insert into mslcatalog.learnertoexammap values (125058,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190469,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190544,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190544,5214,1038,1)
insert into mslcatalog.learnertoexammap values (107622,5214,1038,1)
insert into mslcatalog.learnertoexammap values (198127,5214,1038,1)
insert into mslcatalog.learnertoexammap values (38296,5214,1038,1)
insert into mslcatalog.learnertoexammap values (162196,5214,1038,1)
insert into mslcatalog.learnertoexammap values (128853,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190351,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191174,5214,1038,1)
insert into mslcatalog.learnertoexammap values (157378,5214,1038,1)
insert into mslcatalog.learnertoexammap values (185730,5214,1038,1)
insert into mslcatalog.learnertoexammap values (119549,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190644,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190445,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184526,5214,1038,1)
insert into mslcatalog.learnertoexammap values (139531,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190590,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191481,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190488,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184472,5214,1038,1)
insert into mslcatalog.learnertoexammap values (186645,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190455,5214,1038,1)
insert into mslcatalog.learnertoexammap values (186995,5214,1038,1)
insert into mslcatalog.learnertoexammap values (186437,5214,1038,1)
insert into mslcatalog.learnertoexammap values (38719,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190486,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184481,5214,1038,1)
insert into mslcatalog.learnertoexammap values (157122,5214,1038,1)
insert into mslcatalog.learnertoexammap values (170078,5214,1038,1)
insert into mslcatalog.learnertoexammap values (185947,5214,1038,1)
insert into mslcatalog.learnertoexammap values (162151,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191732,5214,1038,1)
insert into mslcatalog.learnertoexammap values (195252,5214,1038,1)
insert into mslcatalog.learnertoexammap values (38441,5214,1038,1)
insert into mslcatalog.learnertoexammap values (50109,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190827,5214,1038,1)
insert into mslcatalog.learnertoexammap values (104984,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191411,5214,1038,1)
insert into mslcatalog.learnertoexammap values (171714,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191728,5214,1038,1)
insert into mslcatalog.learnertoexammap values (171720,5214,1038,1)
insert into mslcatalog.learnertoexammap values (100360,5214,1038,1)
insert into mslcatalog.learnertoexammap values (169488,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190534,5214,1038,1)
insert into mslcatalog.learnertoexammap values (186200,5214,1038,1)
insert into mslcatalog.learnertoexammap values (175130,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190042,5214,1038,1)
insert into mslcatalog.learnertoexammap values (196110,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184458,5214,1038,1)
insert into mslcatalog.learnertoexammap values (62601,5214,1038,1)
insert into mslcatalog.learnertoexammap values (176964,5214,1038,1)
insert into mslcatalog.learnertoexammap values (31713,5214,1038,1)
insert into mslcatalog.learnertoexammap values (175030,5214,1038,1)
insert into mslcatalog.learnertoexammap values (161501,5214,1038,1)
insert into mslcatalog.learnertoexammap values (149220,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190039,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184453,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190514,5214,1038,1)
insert into mslcatalog.learnertoexammap values (170113,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184448,5214,1038,1)
insert into mslcatalog.learnertoexammap values (170121,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190527,5214,1038,1)
insert into mslcatalog.learnertoexammap values (161922,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191251,5214,1038,1)
insert into mslcatalog.learnertoexammap values (155287,5214,1038,1)
insert into mslcatalog.learnertoexammap values (35083,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190474,5214,1038,1)
insert into mslcatalog.learnertoexammap values (60230,5214,1038,1)
insert into mslcatalog.learnertoexammap values (119911,5214,1038,1)
insert into mslcatalog.learnertoexammap values (66370,5214,1038,1)
insert into mslcatalog.learnertoexammap values (18987,5214,1038,1)
insert into mslcatalog.learnertoexammap values (159031,5214,1038,1)
insert into mslcatalog.learnertoexammap values (198084,5214,1038,1)
insert into mslcatalog.learnertoexammap values (41390,5214,1038,1)
insert into mslcatalog.learnertoexammap values (154230,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184476,5214,1038,1)
insert into mslcatalog.learnertoexammap values (185928,5214,1038,1)
insert into mslcatalog.learnertoexammap values (55112,5214,1038,1)
insert into mslcatalog.learnertoexammap values (176922,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184450,5214,1038,1)
insert into mslcatalog.learnertoexammap values (165759,5214,1038,1)
insert into mslcatalog.learnertoexammap values (171699,5214,1038,1)
insert into mslcatalog.learnertoexammap values (84652,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184545,5214,1038,1)
insert into mslcatalog.learnertoexammap values (182250,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190578,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184539,5214,1038,1)
insert into mslcatalog.learnertoexammap values (175964,5214,1038,1)
insert into mslcatalog.learnertoexammap values (187419,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191237,5214,1038,1)
insert into mslcatalog.learnertoexammap values (194880,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190532,5214,1038,1)
insert into mslcatalog.learnertoexammap values (179491,5214,1038,1)
insert into mslcatalog.learnertoexammap values (189756,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184511,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191409,5214,1038,1)
insert into mslcatalog.learnertoexammap values (165782,5214,1038,1)
insert into mslcatalog.learnertoexammap values (26903,5214,1038,1)
insert into mslcatalog.learnertoexammap values (89219,5214,1038,1)
insert into mslcatalog.learnertoexammap values (87796,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190462,5214,1038,1)
insert into mslcatalog.learnertoexammap values (124463,5214,1038,1)
insert into mslcatalog.learnertoexammap values (87668,5214,1038,1)
insert into mslcatalog.learnertoexammap values (197388,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191252,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191254,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184533,5214,1038,1)
insert into mslcatalog.learnertoexammap values (48775,5214,1038,1)
insert into mslcatalog.learnertoexammap values (159735,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184996,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191479,5214,1038,1)
insert into mslcatalog.learnertoexammap values (177290,5214,1038,1)
insert into mslcatalog.learnertoexammap values (57058,5214,1038,1)
insert into mslcatalog.learnertoexammap values (160946,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184523,5214,1038,1)
insert into mslcatalog.learnertoexammap values (142556,5214,1038,1)
insert into mslcatalog.learnertoexammap values (42154,5214,1038,1)
insert into mslcatalog.learnertoexammap values (159255,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190492,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184452,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184445,5214,1038,1)
insert into mslcatalog.learnertoexammap values (185256,5214,1038,1)
insert into mslcatalog.learnertoexammap values (154086,5214,1038,1)
insert into mslcatalog.learnertoexammap values (112138,5214,1038,1)
insert into mslcatalog.learnertoexammap values (152213,5214,1038,1)
insert into mslcatalog.learnertoexammap values (159785,5214,1038,1)
insert into mslcatalog.learnertoexammap values (186062,5214,1038,1)
insert into mslcatalog.learnertoexammap values (198045,5214,1038,1)
insert into mslcatalog.learnertoexammap values (197826,5214,1038,1)
insert into mslcatalog.learnertoexammap values (182601,5214,1038,1)
insert into mslcatalog.learnertoexammap values (198143,5214,1038,1)
insert into mslcatalog.learnertoexammap values (198124,5214,1038,1)
insert into mslcatalog.learnertoexammap values (106739,5214,1038,1)
insert into mslcatalog.learnertoexammap values (198120,5214,1038,1)
insert into mslcatalog.learnertoexammap values (187045,5214,1038,1)
insert into mslcatalog.learnertoexammap values (48966,5214,1038,1)
insert into mslcatalog.learnertoexammap values (157389,5214,1038,1)
insert into mslcatalog.learnertoexammap values (154044,5214,1038,1)
insert into mslcatalog.learnertoexammap values (187009,5214,1038,1)
insert into mslcatalog.learnertoexammap values (87637,5214,1038,1)
insert into mslcatalog.learnertoexammap values (177603,5214,1038,1)
insert into mslcatalog.learnertoexammap values (145693,5214,1038,1)
insert into mslcatalog.learnertoexammap values (189783,5214,1038,1)
insert into mslcatalog.learnertoexammap values (152282,5214,1038,1)
insert into mslcatalog.learnertoexammap values (185230,5214,1038,1)
insert into mslcatalog.learnertoexammap values (159393,5214,1038,1)
insert into mslcatalog.learnertoexammap values (192428,5214,1038,1)
insert into mslcatalog.learnertoexammap values (198137,5214,1038,1)
insert into mslcatalog.learnertoexammap values (153853,5214,1038,1)
insert into mslcatalog.learnertoexammap values (198128,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184473,5214,1038,1)
insert into mslcatalog.learnertoexammap values (50463,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190520,5214,1038,1)
insert into mslcatalog.learnertoexammap values (23031,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184441,5214,1038,1)
insert into mslcatalog.learnertoexammap values (76009,5214,1038,1)
insert into mslcatalog.learnertoexammap values (66372,5214,1038,1)
insert into mslcatalog.learnertoexammap values (83963,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184540,5214,1038,1)
insert into mslcatalog.learnertoexammap values (185160,5214,1038,1)
insert into mslcatalog.learnertoexammap values (119126,5214,1038,1)
insert into mslcatalog.learnertoexammap values (177114,5214,1038,1)
insert into mslcatalog.learnertoexammap values (198126,5214,1038,1)
insert into mslcatalog.learnertoexammap values (55710,5214,1038,1)
insert into mslcatalog.learnertoexammap values (189542,5214,1038,1)
insert into mslcatalog.learnertoexammap values (185729,5214,1038,1)
insert into mslcatalog.learnertoexammap values (186532,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191124,5214,1038,1)
insert into mslcatalog.learnertoexammap values (159329,5214,1038,1)
insert into mslcatalog.learnertoexammap values (179042,5214,1038,1)
insert into mslcatalog.learnertoexammap values (181963,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184442,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191765,5214,1038,1)
insert into mslcatalog.learnertoexammap values (171717,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191515,5214,1038,1)
insert into mslcatalog.learnertoexammap values (105528,5214,1038,1)
insert into mslcatalog.learnertoexammap values (197934,5214,1038,1)
insert into mslcatalog.learnertoexammap values (156327,5214,1038,1)
insert into mslcatalog.learnertoexammap values (25612,5214,1038,1)
insert into mslcatalog.learnertoexammap values (119130,5214,1038,1)
insert into mslcatalog.learnertoexammap values (186427,5214,1038,1)
insert into mslcatalog.learnertoexammap values (167819,5214,1038,1)
insert into mslcatalog.learnertoexammap values (156514,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190050,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184518,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191480,5214,1038,1)
insert into mslcatalog.learnertoexammap values (189831,5214,1038,1)
insert into mslcatalog.learnertoexammap values (157718,5214,1038,1)
insert into mslcatalog.learnertoexammap values (198156,5214,1038,1)
insert into mslcatalog.learnertoexammap values (38245,5214,1038,1)
insert into mslcatalog.learnertoexammap values (154040,5214,1038,1)
insert into mslcatalog.learnertoexammap values (174486,5214,1038,1)
insert into mslcatalog.learnertoexammap values (174486,5214,1038,1)
insert into mslcatalog.learnertoexammap values (50785,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191117,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190538,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190535,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191317,5214,1038,1)
insert into mslcatalog.learnertoexammap values (186348,5214,1038,1)
insert into mslcatalog.learnertoexammap values (170753,5214,1038,1)
insert into mslcatalog.learnertoexammap values (177159,5214,1038,1)
insert into mslcatalog.learnertoexammap values (183862,5214,1038,1)
insert into mslcatalog.learnertoexammap values (91524,5214,1038,1)
insert into mslcatalog.learnertoexammap values (198086,5214,1038,1)
insert into mslcatalog.learnertoexammap values (84510,5214,1038,1)
insert into mslcatalog.learnertoexammap values (188087,5214,1038,1)
insert into mslcatalog.learnertoexammap values (189803,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184454,5214,1038,1)
insert into mslcatalog.learnertoexammap values (172555,5214,1038,1)
insert into mslcatalog.learnertoexammap values (185177,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191410,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184474,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184474,5214,1038,1)
insert into mslcatalog.learnertoexammap values (186975,5214,1038,1)
insert into mslcatalog.learnertoexammap values (180016,5214,1038,1)
insert into mslcatalog.learnertoexammap values (182165,5214,1038,1)
insert into mslcatalog.learnertoexammap values (156831,5214,1038,1)
insert into mslcatalog.learnertoexammap values (87631,5214,1038,1)
insert into mslcatalog.learnertoexammap values (120053,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191274,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190939,5214,1038,1)
insert into mslcatalog.learnertoexammap values (87794,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190331,5214,1038,1)
insert into mslcatalog.learnertoexammap values (114124,5214,1038,1)
insert into mslcatalog.learnertoexammap values (38692,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184519,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190567,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191758,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191246,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184520,5214,1038,1)
insert into mslcatalog.learnertoexammap values (124822,5214,1038,1)
insert into mslcatalog.learnertoexammap values (42155,5214,1038,1)
insert into mslcatalog.learnertoexammap values (162022,5214,1038,1)
insert into mslcatalog.learnertoexammap values (152518,5214,1038,1)
insert into mslcatalog.learnertoexammap values (196598,5214,1038,1)
insert into mslcatalog.learnertoexammap values (127128,5214,1038,1)
insert into mslcatalog.learnertoexammap values (159347,5214,1038,1)
insert into mslcatalog.learnertoexammap values (66371,5214,1038,1)
insert into mslcatalog.learnertoexammap values (169024,5214,1038,1)
insert into mslcatalog.learnertoexammap values (178877,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184532,5214,1038,1)
insert into mslcatalog.learnertoexammap values (120686,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191249,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190522,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184514,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184440,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184417,5214,1038,1)
insert into mslcatalog.learnertoexammap values (106394,5214,1038,1)
insert into mslcatalog.learnertoexammap values (157671,5214,1038,1)
insert into mslcatalog.learnertoexammap values (187431,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190451,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191267,5214,1038,1)
insert into mslcatalog.learnertoexammap values (185967,5214,1038,1)
insert into mslcatalog.learnertoexammap values (176169,5214,1038,1)
insert into mslcatalog.learnertoexammap values (159157,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184516,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184460,5214,1038,1)
insert into mslcatalog.learnertoexammap values (189853,5214,1038,1)
insert into mslcatalog.learnertoexammap values (87973,5214,1038,1)
insert into mslcatalog.learnertoexammap values (176172,5214,1038,1)
insert into mslcatalog.learnertoexammap values (198100,5214,1038,1)
insert into mslcatalog.learnertoexammap values (26108,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191716,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184538,5214,1038,1)
insert into mslcatalog.learnertoexammap values (192251,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191746,5214,1038,1)
insert into mslcatalog.learnertoexammap values (154208,5214,1038,1)
insert into mslcatalog.learnertoexammap values (55304,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191225,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190457,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190484,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184456,5214,1038,1)
insert into mslcatalog.learnertoexammap values (180984,5214,1038,1)
insert into mslcatalog.learnertoexammap values (159902,5214,1038,1)
insert into mslcatalog.learnertoexammap values (185344,5214,1038,1)
insert into mslcatalog.learnertoexammap values (188691,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191380,5214,1038,1)
insert into mslcatalog.learnertoexammap values (180566,5214,1038,1)
insert into mslcatalog.learnertoexammap values (146358,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190454,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184525,5214,1038,1)
insert into mslcatalog.learnertoexammap values (146393,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184459,5214,1038,1)
insert into mslcatalog.learnertoexammap values (18555,5214,1038,1)
insert into mslcatalog.learnertoexammap values (87642,5214,1038,1)
insert into mslcatalog.learnertoexammap values (153852,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184444,5214,1038,1)
insert into mslcatalog.learnertoexammap values (180675,5214,1038,1)
insert into mslcatalog.learnertoexammap values (157650,5214,1038,1)
insert into mslcatalog.learnertoexammap values (184464,5214,1038,1)
insert into mslcatalog.learnertoexammap values (157377,5214,1038,1)
insert into mslcatalog.learnertoexammap values (170287,5214,1038,1)
insert into mslcatalog.learnertoexammap values (191708,5214,1038,1)
insert into mslcatalog.learnertoexammap values (139483,5214,1038,1)
insert into mslcatalog.learnertoexammap values (159531,5214,1038,1)
insert into mslcatalog.learnertoexammap values (152544,5214,1038,1)
insert into mslcatalog.learnertoexammap values (36790,5214,1038,1)
insert into mslcatalog.learnertoexammap values (146230,5214,1038,1)
insert into mslcatalog.learnertoexammap values (198138,5214,1038,1)
insert into mslcatalog.learnertoexammap values (198102,5214,1038,1)
insert into mslcatalog.learnertoexammap values (176845,5214,1038,1)
insert into mslcatalog.learnertoexammap values (197899,5214,1038,1)
insert into mslcatalog.learnertoexammap values (51860,5214,1038,1)
insert into mslcatalog.learnertoexammap values (181928,5214,1038,1)
insert into mslcatalog.learnertoexammap values (111278,5214,1038,1)
insert into mslcatalog.learnertoexammap values (190036,5214,1038,1)
insert into mslcatalog.learnertoexammap values (185330,5214,1038,1)

28-FEB-2016: DAA EXAM
select users.FirstName,users.LastName,users.EmailAddress,users.College,answers.UserId,answers.ModuleId,Sum(isnull(cast(answers.IsCorrect as float),0)) as score from 
MSLCatalog.LearnerKCAnswers as answers inner join MSLCatalog.MLXUser as users on answers.UserId=users.UserID
where CourseId=5214 and ModuleId=1039 and answers.userid!=132 and answers.userid!=133 and answers.UserId!=2910 and questionid!=725 and questionid!=726 and questionid!=727 and questionid!=585 and QuestionId!=584 group by answers.userid,ModuleId,FirstName,LastName,EmailAddress,College order by score desc

select * from [MSLCatalog].[KC] where kcid=1039
update [MSLCatalog].[KC] set StartDatetime='2016-02-28 4:30:00.0000000' where kcid=1039
update [MSLCatalog].[KC] set EndDatetime='2016-02-28 6:30:00.0000000' where kcid=1039

select * from mslcatalog.learnermoduleprogress where moduleid=1039 and iskc=1 and userid not in (134, 2910, 153960, 198616) order by addeddate desc
select * from mslcatalog.learnermoduleprogress where moduleid=1039 and iskc=1 and userid not in (134, 2910, 153960, 198616) order by score desc
declare @em varchar(max) ='akshaypatwari56@gmail.com' --'sashakumar51@gmail.com' --'parshant0007@hotmail.com'
select * from mslcatalog.learnertoexammap where userid in (select userid from mslcatalog.mlxuser where emailaddress=@em)
select * from mslcatalog.learnermoduleprogress where userid in (select userid from mslcatalog.mlxuser where emailaddress=@em) and moduleid=1039
select * from mslcatalog.learnerkcanswers where userid in (select userid from mslcatalog.mlxuser where emailaddress=@em) and moduleid=1039

5-MARCH: DS EXAM
update mslcatalog.question set questioncontent='Data Structures (Fall-2015) Online Exam Instructions -<br /><br />- Duration of exam: Saturday March 5 2016, 10am-Noon (IST).<br />- You may use pen/pencil and paper. You may NOT consult books, notes, online resources, or other people!<br />- There are 11 questions (including 1 for Instructions). ANSWER ALL.<br />- You may answer questions in any order.<br />- No re-submissions on any questions - you can submit only once!<br />- There is no feedback on any question.<br />- Answer all questions and log out when completed.<br />- Any unfinished quiz can be completed and must be submitted before the exam deadline specified above.<br /><br />Good Luck!!<br />' where questionid=922
update mslcatalog.question set questiontypeid=2 where questionid in (926,927,928,929,930,931,932,933) 
select * from mslcatalog.question where questionid in (select questionid from mslcatalog.kcquestion where kcid=1040) and questionid=926
select * from mslcatalog.kcquestion where kcid=1040
select * from mslcatalog.kc where kcid=1040
insert into mslcatalog.learnertoexammap values (134,5214,1040,1)
select * from mslcatalog.learnertoexammap
update [MSLCatalog].[KC] set StartDatetime='2016-03-05 4:30:00.0000000' where kcid=1040
--update [MSLCatalog].[KC] set EndDatetime='2016-03-07 6:00:00.0000000' where kcid=1040

--Monitor
select * from mslcatalog.learnermoduleprogress where moduleid=1040 and iskc=1 and userid not in (133,134, 139, 2910, 153960, 198616) order by addeddate desc
select * from mslcatalog.learnermoduleprogress where moduleid=1040 and iskc=1 and userid not in (133,134, 139, 2910, 153960, 198616) order by score desc
declare @em varchar(max) ='vkbiz@hotmail.com' --'parshant0007@hotmail.com'
select * from mslcatalog.learnertoexammap where userid in (select userid from mslcatalog.mlxuser where emailaddress=@em)
select * from mslcatalog.learnermoduleprogress where userid in (select userid from mslcatalog.mlxuser where emailaddress=@em) and moduleid=1040
select * from mslcatalog.learnerkcanswers where userid in (select userid from mslcatalog.mlxuser where emailaddress=@em) and moduleid=1040
select * from mslcatalog.learnerkcanswers where moduleid=1040


exam map cmd
insert into mslcatalog.learnertoexammap values (179927,5214,1040,1)
insert into mslcatalog.learnertoexammap values (156558,5214,1040,1)
insert into mslcatalog.learnertoexammap values (156576,5214,1040,1)
insert into mslcatalog.learnertoexammap values (166036,5214,1040,1)
insert into mslcatalog.learnertoexammap values (156678,5214,1040,1)
insert into mslcatalog.learnertoexammap values (156703,5214,1040,1)
insert into mslcatalog.learnertoexammap values (156680,5214,1040,1)
insert into mslcatalog.learnertoexammap values (156671,5214,1040,1)
insert into mslcatalog.learnertoexammap values (156673,5214,1040,1)
insert into mslcatalog.learnertoexammap values (181979,5214,1040,1)
insert into mslcatalog.learnertoexammap values (176919,5214,1040,1)
insert into mslcatalog.learnertoexammap values (193376,5214,1040,1)
insert into mslcatalog.learnertoexammap values (197825,5214,1040,1)
insert into mslcatalog.learnertoexammap values (181478,5214,1040,1)
insert into mslcatalog.learnertoexammap values (185353,5214,1040,1)
insert into mslcatalog.learnertoexammap values (182612,5214,1040,1)
insert into mslcatalog.learnertoexammap values (177059,5214,1040,1)
insert into mslcatalog.learnertoexammap values (178856,5214,1040,1)
insert into mslcatalog.learnertoexammap values (180911,5214,1040,1)
insert into mslcatalog.learnertoexammap values (92316,5214,1040,1)
insert into mslcatalog.learnertoexammap values (159331,5214,1040,1)
insert into mslcatalog.learnertoexammap values (159397,5214,1040,1)
insert into mslcatalog.learnertoexammap values (189876,5214,1040,1)
insert into mslcatalog.learnertoexammap values (187049,5214,1040,1)
insert into mslcatalog.learnertoexammap values (112784,5214,1040,1)
insert into mslcatalog.learnertoexammap values (190467,5214,1040,1)
insert into mslcatalog.learnertoexammap values (156945,5214,1040,1)
insert into mslcatalog.learnertoexammap values (162431,5214,1040,1)
insert into mslcatalog.learnertoexammap values (161496,5214,1040,1)
insert into mslcatalog.learnertoexammap values (107622,5214,1040,1)
insert into mslcatalog.learnertoexammap values (192007,5214,1040,1)
insert into mslcatalog.learnertoexammap values (162196,5214,1040,1)
insert into mslcatalog.learnertoexammap values (149867,5214,1040,1)
insert into mslcatalog.learnertoexammap values (128853,5214,1040,1)
insert into mslcatalog.learnertoexammap values (177570,5214,1040,1)
insert into mslcatalog.learnertoexammap values (119549,5214,1040,1)
insert into mslcatalog.learnertoexammap values (157661,5214,1040,1)
insert into mslcatalog.learnertoexammap values (139531,5214,1040,1)
insert into mslcatalog.learnertoexammap values (197304,5214,1040,1)
insert into mslcatalog.learnertoexammap values (186995,5214,1040,1)
insert into mslcatalog.learnertoexammap values (156976,5214,1040,1)
insert into mslcatalog.learnertoexammap values (190486,5214,1040,1)
insert into mslcatalog.learnertoexammap values (87766,5214,1040,1)
insert into mslcatalog.learnertoexammap values (156969,5214,1040,1)
insert into mslcatalog.learnertoexammap values (156994,5214,1040,1)
insert into mslcatalog.learnertoexammap values (50109,5214,1040,1)
insert into mslcatalog.learnertoexammap values (179841,5214,1040,1)
insert into mslcatalog.learnertoexammap values (197291,5214,1040,1)
insert into mslcatalog.learnertoexammap values (185708,5214,1040,1)
insert into mslcatalog.learnertoexammap values (186200,5214,1040,1)
insert into mslcatalog.learnertoexammap values (156416,5214,1040,1)
insert into mslcatalog.learnertoexammap values (156373,5214,1040,1)
insert into mslcatalog.learnertoexammap values (168958,5214,1040,1)
insert into mslcatalog.learnertoexammap values (164660,5214,1040,1)
insert into mslcatalog.learnertoexammap values (176964,5214,1040,1)
insert into mslcatalog.learnertoexammap values (176198,5214,1040,1)
insert into mslcatalog.learnertoexammap values (157842,5214,1040,1)
insert into mslcatalog.learnertoexammap values (155287,5214,1040,1)
insert into mslcatalog.learnertoexammap values (156368,5214,1040,1)
insert into mslcatalog.learnertoexammap values (197916,5214,1040,1)
insert into mslcatalog.learnertoexammap values (119892,5214,1040,1)
insert into mslcatalog.learnertoexammap values (122841,5214,1040,1)
insert into mslcatalog.learnertoexammap values (18987,5214,1040,1)
insert into mslcatalog.learnertoexammap values (159031,5214,1040,1)
insert into mslcatalog.learnertoexammap values (198084,5214,1040,1)
insert into mslcatalog.learnertoexammap values (194905,5214,1040,1)
insert into mslcatalog.learnertoexammap values (150190,5214,1040,1)
insert into mslcatalog.learnertoexammap values (165759,5214,1040,1)
insert into mslcatalog.learnertoexammap values (179084,5214,1040,1)
insert into mslcatalog.learnertoexammap values (84652,5214,1040,1)
insert into mslcatalog.learnertoexammap values (191744,5214,1040,1)
insert into mslcatalog.learnertoexammap values (177108,5214,1040,1)
insert into mslcatalog.learnertoexammap values (177569,5214,1040,1)
insert into mslcatalog.learnertoexammap values (164632,5214,1040,1)
insert into mslcatalog.learnertoexammap values (157195,5214,1040,1)
insert into mslcatalog.learnertoexammap values (177145,5214,1040,1)
insert into mslcatalog.learnertoexammap values (194880,5214,1040,1)
insert into mslcatalog.learnertoexammap values (157194,5214,1040,1)
insert into mslcatalog.learnertoexammap values (157482,5214,1040,1)
insert into mslcatalog.learnertoexammap values (187609,5214,1040,1)
insert into mslcatalog.learnertoexammap values (176164,5214,1040,1)
insert into mslcatalog.learnertoexammap values (124463,5214,1040,1)
insert into mslcatalog.learnertoexammap values (195257,5214,1040,1)
insert into mslcatalog.learnertoexammap values (140171,5214,1040,1)
insert into mslcatalog.learnertoexammap values (140118,5214,1040,1)
insert into mslcatalog.learnertoexammap values (159735,5214,1040,1)
insert into mslcatalog.learnertoexammap values (184996,5214,1040,1)
insert into mslcatalog.learnertoexammap values (191479,5214,1040,1)
insert into mslcatalog.learnertoexammap values (177290,5214,1040,1)
insert into mslcatalog.learnertoexammap values (57058,5214,1040,1)
insert into mslcatalog.learnertoexammap values (42154,5214,1040,1)
insert into mslcatalog.learnertoexammap values (152213,5214,1040,1)
insert into mslcatalog.learnertoexammap values (156340,5214,1040,1)
insert into mslcatalog.learnertoexammap values (122368,5214,1040,1)
insert into mslcatalog.learnertoexammap values (198045,5214,1040,1)
insert into mslcatalog.learnertoexammap values (197826,5214,1040,1)
insert into mslcatalog.learnertoexammap values (198143,5214,1040,1)
insert into mslcatalog.learnertoexammap values (198124,5214,1040,1)
insert into mslcatalog.learnertoexammap values (106739,5214,1040,1)
insert into mslcatalog.learnertoexammap values (198120,5214,1040,1)
insert into mslcatalog.learnertoexammap values (140119,5214,1040,1)
insert into mslcatalog.learnertoexammap values (174978,5214,1040,1)
insert into mslcatalog.learnertoexammap values (87637,5214,1040,1)
insert into mslcatalog.learnertoexammap values (169554,5214,1040,1)
insert into mslcatalog.learnertoexammap values (145693,5214,1040,1)
insert into mslcatalog.learnertoexammap values (185230,5214,1040,1)
insert into mslcatalog.learnertoexammap values (159393,5214,1040,1)
insert into mslcatalog.learnertoexammap values (153853,5214,1040,1)
insert into mslcatalog.learnertoexammap values (83963,5214,1040,1)
insert into mslcatalog.learnertoexammap values (119126,5214,1040,1)
insert into mslcatalog.learnertoexammap values (190026,5214,1040,1)
insert into mslcatalog.learnertoexammap values (185729,5214,1040,1)
insert into mslcatalog.learnertoexammap values (159329,5214,1040,1)
insert into mslcatalog.learnertoexammap values (179493,5214,1040,1)
insert into mslcatalog.learnertoexammap values (181963,5214,1040,1)
insert into mslcatalog.learnertoexammap values (170264,5214,1040,1)
insert into mslcatalog.learnertoexammap values (191515,5214,1040,1)
insert into mslcatalog.learnertoexammap values (25612,5214,1040,1)
insert into mslcatalog.learnertoexammap values (179426,5214,1040,1)
insert into mslcatalog.learnertoexammap values (119130,5214,1040,1)
insert into mslcatalog.learnertoexammap values (157198,5214,1040,1)
insert into mslcatalog.learnertoexammap values (169853,5214,1040,1)
insert into mslcatalog.learnertoexammap values (157200,5214,1040,1)
insert into mslcatalog.learnertoexammap values (112475,5214,1040,1)
insert into mslcatalog.learnertoexammap values (156970,5214,1040,1)
insert into mslcatalog.learnertoexammap values (38245,5214,1040,1)
insert into mslcatalog.learnertoexammap values (174486,5214,1040,1)
insert into mslcatalog.learnertoexammap values (157786,5214,1040,1)
insert into mslcatalog.learnertoexammap values (84510,5214,1040,1)
insert into mslcatalog.learnertoexammap values (159216,5214,1040,1)
insert into mslcatalog.learnertoexammap values (140168,5214,1040,1)
insert into mslcatalog.learnertoexammap values (168944,5214,1040,1)
insert into mslcatalog.learnertoexammap values (156332,5214,1040,1)
insert into mslcatalog.learnertoexammap values (180016,5214,1040,1)
insert into mslcatalog.learnertoexammap values (182165,5214,1040,1)
insert into mslcatalog.learnertoexammap values (120053,5214,1040,1)
insert into mslcatalog.learnertoexammap values (172203,5214,1040,1)
insert into mslcatalog.learnertoexammap values (124822,5214,1040,1)
insert into mslcatalog.learnertoexammap values (42155,5214,1040,1)
insert into mslcatalog.learnertoexammap values (129308,5214,1040,1)
insert into mslcatalog.learnertoexammap values (169180,5214,1040,1)
insert into mslcatalog.learnertoexammap values (59281,5214,1040,1)
insert into mslcatalog.learnertoexammap values (152518,5214,1040,1)
insert into mslcatalog.learnertoexammap values (127128,5214,1040,1)
insert into mslcatalog.learnertoexammap values (156364,5214,1040,1)
insert into mslcatalog.learnertoexammap values (158688,5214,1040,1)
insert into mslcatalog.learnertoexammap values (191167,5214,1040,1)
insert into mslcatalog.learnertoexammap values (156900,5214,1040,1)
insert into mslcatalog.learnertoexammap values (178877,5214,1040,1)
insert into mslcatalog.learnertoexammap values (169541,5214,1040,1)
insert into mslcatalog.learnertoexammap values (140115,5214,1040,1)
insert into mslcatalog.learnertoexammap values (197355,5214,1040,1)
insert into mslcatalog.learnertoexammap values (184514,5214,1040,1)
insert into mslcatalog.learnertoexammap values (140126,5214,1040,1)
insert into mslcatalog.learnertoexammap values (157671,5214,1040,1)
insert into mslcatalog.learnertoexammap values (191234,5214,1040,1)
insert into mslcatalog.learnertoexammap values (176169,5214,1040,1)
insert into mslcatalog.learnertoexammap values (176172,5214,1040,1)
insert into mslcatalog.learnertoexammap values (176813,5214,1040,1)
insert into mslcatalog.learnertoexammap values (154208,5214,1040,1)
insert into mslcatalog.learnertoexammap values (169574,5214,1040,1)
insert into mslcatalog.learnertoexammap values (159380,5214,1040,1)
insert into mslcatalog.learnertoexammap values (180566,5214,1040,1)
insert into mslcatalog.learnertoexammap values (188071,5214,1040,1)
insert into mslcatalog.learnertoexammap values (87642,5214,1040,1)
insert into mslcatalog.learnertoexammap values (164179,5214,1040,1)
insert into mslcatalog.learnertoexammap values (140165,5214,1040,1)
insert into mslcatalog.learnertoexammap values (153852,5214,1040,1)
insert into mslcatalog.learnertoexammap values (180675,5214,1040,1)
insert into mslcatalog.learnertoexammap values (157650,5214,1040,1)
insert into mslcatalog.learnertoexammap values (176874,5214,1040,1)
insert into mslcatalog.learnertoexammap values (139483,5214,1040,1)
insert into mslcatalog.learnertoexammap values (140156,5214,1040,1)
insert into mslcatalog.learnertoexammap values (159531,5214,1040,1)
insert into mslcatalog.learnertoexammap values (36790,5214,1040,1)
insert into mslcatalog.learnertoexammap values (146230,5214,1040,1)
insert into mslcatalog.learnertoexammap values (197961,5214,1040,1)
insert into mslcatalog.learnertoexammap values (198102,5214,1040,1)
insert into mslcatalog.learnertoexammap values (157193,5214,1040,1)
insert into mslcatalog.learnertoexammap values (197899,5214,1040,1)
insert into mslcatalog.learnertoexammap values (140162,5214,1040,1)
insert into mslcatalog.learnertoexammap values (181928,5214,1040,1)
insert into mslcatalog.learnertoexammap values (185330,5214,1040,1)
insert into mslcatalog.learnertoexammap values (195113,5214,1040,1)

6 MARCH: TOC EXAM
update mslcatalog.question set questioncontent='Theory of Computation (Fall-2015) Online Exam Instructions -<br /><br />- Duration of exam: Sunday March 6th 2016, 10am-Noon (IST).<br />- You may use pen/pencil and paper. You may NOT consult books, notes, online resources, or other people!<br />- There are 11 questions (including 1 for Instructions). ANSWER ALL.<br />- You may answer questions in any order.<br />- No re-submissions on any questions - you can submit only once!<br />- There is no feedback on any question.<br />- Answer all questions and log out when completed.<br />- Any unfinished quiz can be completed and must be submitted before the exam deadline specified above.<br /><br />Good Luck!!<br />' where questionid=923
update mslcatalog.question set questiontypeid=2 where questionid in (923,935,935,939,942,943) 
select * from mslcatalog.question where questionid in (select questionid from mslcatalog.kcquestion where kcid=1041) and questionid=926
select * from mslcatalog.kcquestion where kcid=1041
select * from mslcatalog.kc where kcid=1041
insert into mslcatalog.learnertoexammap values (134,5214,1041,1)
select * from mslcatalog.learnertoexammap
update [MSLCatalog].[KC] set StartDatetime='2016-03-06 4:30:00.0000000' where kcid=1041
update [MSLCatalog].[KC] set EndDatetime='2016-03-06 6:30:00.0000000' where kcid=1041

--Monitor
select * from mslcatalog.learnermoduleprogress where moduleid=1041 and iskc=1 and userid not in (133,134, 139, 2910, 153960, 198616) order by addeddate desc
select * from mslcatalog.learnermoduleprogress where moduleid=1041 and iskc=1 and userid not in (133,134, 139, 2910, 153960, 198616) order by score desc
declare @em varchar(max) ='vkbiz@hotmail.com' --'parshant0007@hotmail.com'
select * from mslcatalog.learnertoexammap where userid in (select userid from mslcatalog.mlxuser where emailaddress=@em)
select * from mslcatalog.learnermoduleprogress where userid in (select userid from mslcatalog.mlxuser where emailaddress=@em) and moduleid=1041
select * from mslcatalog.learnerkcanswers where userid in (select userid from mslcatalog.mlxuser where emailaddress=@em) and moduleid=1041
select * from mslcatalog.learnerkcanswers where moduleid=1041


exam map cmd
insert into mslcatalog.learnertoexammap values (108811,5214,1041,1)
insert into mslcatalog.learnertoexammap values (195128,5214,1041,1)
insert into mslcatalog.learnertoexammap values (50109,5214,1041,1)
insert into mslcatalog.learnertoexammap values (198098,5214,1041,1)
insert into mslcatalog.learnertoexammap values (87948,5214,1041,1)
insert into mslcatalog.learnertoexammap values (18987,5214,1041,1)
insert into mslcatalog.learnertoexammap values (165759,5214,1041,1)
insert into mslcatalog.learnertoexammap values (108816,5214,1041,1)
insert into mslcatalog.learnertoexammap values (194880,5214,1041,1)
insert into mslcatalog.learnertoexammap values (198097,5214,1041,1)
insert into mslcatalog.learnertoexammap values (87952,5214,1041,1)
insert into mslcatalog.learnertoexammap values (42154,5214,1041,1)
insert into mslcatalog.learnertoexammap values (49133,5214,1041,1)
insert into mslcatalog.learnertoexammap values (152213,5214,1041,1)
insert into mslcatalog.learnertoexammap values (198124,5214,1041,1)
insert into mslcatalog.learnertoexammap values (198120,5214,1041,1)
insert into mslcatalog.learnertoexammap values (191515,5214,1041,1)
insert into mslcatalog.learnertoexammap values (25612,5214,1041,1)
insert into mslcatalog.learnertoexammap values (194948,5214,1041,1)
insert into mslcatalog.learnertoexammap values (159216,5214,1041,1)
insert into mslcatalog.learnertoexammap values (187420,5214,1041,1)
insert into mslcatalog.learnertoexammap values (152518,5214,1041,1)
insert into mslcatalog.learnertoexammap values (184514,5214,1041,1)
insert into mslcatalog.learnertoexammap values (180566,5214,1041,1)
insert into mslcatalog.learnertoexammap values (198099,5214,1041,1)
insert into mslcatalog.learnertoexammap values (36790,5214,1041,1)
insert into mslcatalog.learnertoexammap values (187011,5214,1041,1)
insert into mslcatalog.learnertoexammap values (198102,5214,1041,1)

*/

declare @userid int, @itemid int, @totalcnt int, @id int, @date varchar(max)
declare @URLprefix varchar(max) = 'https://mlxstorage.blob.core.windows.net/images/'
set @userid = 133; set @date='2016-02-02 00:14:34.617'
declare @item1 varchar(max), @item2 varchar(max)
declare @ANS varchar(max), @QUES varchar(max), @URL varchar(max), @ANS0 varchar(max), @ANS1 varchar(max), @ANS2 varchar(max), @ANS3 varchar(max), @ANS4 varchar(max), @ANS5 varchar(max), @KEYS varchar(max), @CKEY varchar(max);
declare @CreateDatetime varchar(1000)='2016-02-13 14:15:14.1730000'
declare @StartDatetime varchar(1000)='2016-02-01 8:29:00.0000000'
declare @EndDatetime varchar(1000)='2015-04-01 11:29:00.0000000'
declare @Kid int=1038, @Qid int, @Cid;
set @Cid = 5214


set @QUES='Computer Networks (Fall-2015) Online Exam Instructions -<br /><br />- Duration of exam: Saturday February 27th 2015, 10am-Noon (IST).<br />- You may use pen/pencil and paper. You may NOT consult books, notes, online resources, or other people!<br />- There are 16 questions (including 1 for Instructions). ANSWER ALL.<br />- You may answer questions in any order.<br />- No re-submissions on any questions - you can submit only once!<br />- There is no feedback on any question.<br />- Answer all questions and log out when completed.<br />- Any unfinished quiz can be completed and must be submitted before the exam deadline specified above.<br /><br />Good Luck!!'
set @CKEY='{"correctAnswers":[0]}'
set @ANS='{"answerOptions":["I understand the online exam instructions and agree to comply with the rules and results"]}'
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) 
VALUES (133,2,1,0,0,@date,@QUES,@CKEY,@ANS,'',0,NULL,1)

set @QUES='Given an IP address and subnet mask as 18.19.20.0/23, we would like to create sub-networks with following requirements: a) 1 network with 126 hosts, b) 1 network with 65 hosts, c) 1 network with 62 hosts, d) 1 network with 33 hosts. Which of the following is correct subdivision.'
set @ANS0='18.19.20.0/25, 18.19.20.128/25, 18.19.21.0/25, 18.19.21.64/26'
set @ANS1='18.19.20.0/25, 18.19.20.128/25, 18.19.21.0/26, 18.19.21.64/26'
set @ANS2='18.19.20.0/25, 18.19.20.128/25, 18.19.21.0/26, 18.19.21.64/25'
set @ANS3='18.19.20.0/25, 18.19.20.128/26, 18.19.20.192/26, 18.19.21.0/26'
set @KEYS=1
set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'"',']}')
if (@ANS2!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'"',']}')
if (@ANS3!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'",','"',@ANS3,'"',']}')
set @CKEY = CONCAT('{"correctAnswers":[',@KEYS,']}')
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) 
VALUES (133,2,1,0,0,@date,@QUES,@CKEY,@ANS,'',0,NULL,1)

set @QUES='A UDP packet with Src IP=192.168.1.3 Src Port=32768, Dst IP=45.114.78.10, Dst Port=32768, and data value of string “X” has a checksum value of 0xb858. If the sender pre-pends “UQUQUQ” to this received data and sends it (i.e. “UQUQUQX” back to receiver, what would be the checksum value? (Note: ASCII Code of ‘U’ is 0x55, and ‘Q’ is 0x51)'
set @ANS0='0xb858'
set @ANS1='0xb852'
set @ANS3='0x58b8'
set @KEYS=0
set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'"',']}')
if (@ANS2!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'"',']}')
if (@ANS3!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'",','"',@ANS3,'"',']}')
set @CKEY = CONCAT('{"correctAnswers":[',@KEYS,']}')
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) 
VALUES (133,2,1,0,0,@date,@QUES,@CKEY,@ANS,'',0,NULL,1)

set @QUES='The output of traceroute from gaia.cs.umass.edu to www.eurecom.fr displays the following output.	

1 cs-gw (128.119.240.254)  1 ms  1 ms  2 ms
2  * * *
3 cht-vbns.gw.umass.edu (128.119.3.130)  6 ms 5 ms 5 ms
4 n1-at1-0-0-19.wor.vbns.net (204.147.132.129)  16 ms 11 ms 13 ms 
5 jn1-so7-0-0-0.wae.vbns.net (204.147.136.136)  21 ms 18 ms 18 ms 
6 abilene-vbns.abilene.ucaid.edu (198.32.11.9)  22 ms  18 ms  22 ms
7 nycm-wash.abilene.ucaid.edu (198.32.8.46)  22 ms  22 ms  22 ms
8 62.40.103.253 (62.40.103.253)  104 ms 109 ms 106 ms
9 de2-1.de1.de.geant.net (62.40.96.129)  109 ms 102 ms 104 ms
10 de.fr1.fr.geant.net (62.40.96.50)  113 ms 121 ms 114 ms
11 renater-gw.fr1.fr.geant.net (62.40.103.54)  112 ms  114 ms 112 ms
12 nio-n2.cssi.renater.fr (193.51.206.13)  111 ms  114 ms  116 ms
13 nice.cssi.renater.fr (195.220.98.102)  123 ms  125 ms  124 ms

Which of the following are correct statements.	Identify all the correct statements?
'
set @ANS0='Above output is incorrect since delay of hop 11 is less than hop 10'
set @ANS1='Above output is incorrect some hop 8 does not contain the domain name'
set @ANS2='Above output is correct as at times router at higher hop count of 11 can demonstrate lower delay value than router at lower hop count of 10.'
set @ANS3='Above output is incorrect since it does not show IP address as hop 2'
set @KEYS=2
set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'"',']}')
if (@ANS2!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'"',']}')
if (@ANS3!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'",','"',@ANS3,'"',']}')
set @CKEY = CONCAT('{"correctAnswers":[',@KEYS,']}')
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) 
VALUES (133,2,1,0,0,@date,@QUES,@CKEY,@ANS,'',0,NULL,1)

set @QUES='When using Address Resolution protocol, which of the followings are true. Identify all the correct statements?'
set @ANS0='Both ARP request and ARP Reply are broadcast messages'
set @ANS1='Both ARP request and ARP Reply are unicast messages'
set @ANS2='ARP Request is broadcast and ARP Reply in unicast message'
set @ANS3='ARP Request is unicast and ARP reply is broadcast message'
set @KEYS=2
set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'"',']}')
if (@ANS2!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'"',']}')
if (@ANS3!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'",','"',@ANS3,'"',']}')
set @CKEY = CONCAT('{"correctAnswers":[',@KEYS,']}')
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) 
VALUES (133,2,1,0,0,@date,@QUES,@CKEY,@ANS,'',0,NULL,1)

set @QUES='Sender A sends two messages (using sendto()) to recipient B, each of size 10 characters, as follows. First message is “AAAAABBBBB”, and second message is “CCCCCDDDDD”. The receiver B makes two receive calls (using recvfrom()) providing a buffer size of 5 characters for each receive call. Which of the following are correct? Identify all the correct statements.'
set @ANS0='First recvfrom() will get the data “AAAAA” and 2nd recvfrom() will get “BBBBB”.'
set @ANS1='First recvfrom() will get the data “AAAAA” and 2nd recvfrom() will get “DDDDD”.'
set @ANS2='First recvfrom() will get the data “BBBBB” and 2nd recvfrom() will get “CCCCC”.'
set @ANS3='First recvfrom() will get the data “AAAAA” and 2nd recvfrom() will get “CCCCC”.'
set @KEYS=3
set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'"',']}')
if (@ANS2!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'"',']}')
if (@ANS3!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'",','"',@ANS3,'"',']}')
set @CKEY = CONCAT('{"correctAnswers":[',@KEYS,']}')
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) 
VALUES (133,2,1,0,0,@date,@QUES,@CKEY,@ANS,'',0,NULL,1)

set @QUES='Wireless LAN does not implement CSMA/CD but instead it employs CSMA/CA. Identify all the correct answers.'
set @ANS0='ALOHA protocols allows only station to communication at one time'
set @ANS1='Collision detection is very inefficient and hence not used.'
set @ANS2='Collision can’t be detected due to Hidden Terminal problem'
set @ANS3='Though there is no attenuation, yet overlapping signals may make it difficult for receiver to receive the transmitted signal'
set @ANS4='Attenuation causes strength of received signal to be typically very small compared to transmitter.'
set @KEYS='2,4'
set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'"',']}')
if (@ANS2!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'"',']}')
if (@ANS3!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'",','"',@ANS3,'"',']}')
if (@ANS4!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'",','"',@ANS3,'",','"',@ANS4,'"',']}')
set @CKEY = CONCAT('{"correctAnswers":[',@KEYS,']}')
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) 
VALUES (133,2,1,0,0,@date,@QUES,@CKEY,@ANS,'',0,NULL,1)

set @QUES='Host A is configured with IP address 10.1.1.1 and host B with IP address 10.1.1.2 and are connected by a switch. Assume that these hosts have infinite memory and infinite computing power as well connecting network has infinite bandwidths i.e. there are no resource constraints on any of the hosts. What can be stated about number of TCP connections between host A and B. Identify all the correct statements.'
set @ANS0='There can be max of 65535 TCP concurrent connections'
set @ANS1='There is no limit on number of TCP concurrent connections'
set @ANS2='There can be max of  4294836225 (=65535*65535) TCP concurrent connections'
set @ANS3='There can be max of  4294836225 (=65535*65535) TCP concurrent connections but each connection must belong to a different process i.e. both hosts must have as many as processes.'
set @ANS4='There can be max of  4294836225 (=65535*65535) TCP concurrent connections, but each host can’t have more than 65535 processes.'
set @ANS5='There can be max of  4294836225 (=65535*65535) TCP concurrent connections even with just one process on A and one process on host B'
set @KEYS='2,5'
set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'"',']}')
if (@ANS2!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'"',']}')
if (@ANS3!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'",','"',@ANS3,'"',']}')
if (@ANS4!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'",','"',@ANS3,'",','"',@ANS4,'"',']}')
if (@ANS5!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'",','"',@ANS3,'",','"',@ANS4,'",','"',@ANS5,'",',']}')
set @CKEY = CONCAT('{"correctAnswers":[',@KEYS,']}')
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) 
VALUES (133,2,1,0,0,@date,@QUES,@CKEY,@ANS,'',0,NULL,1)

set @QUES='Some processes on host A wants to communicate with one process Y listening on UDP port 9999 on host B. Identify all the correct statements.'
set @ANS0='When some process A on X sends a UDP message with dst IP of B and port 9998, process Y will receive the packet.'
set @ANS1='There can not exist more than 1 process on A which can communicate concurrently with process Y'
set @ANS2='There can exist more than 1 process on A which can communicate concurrently with process Y'
set @ANS3='When some process X on A sends a UDP message with dst IP of B and port 9998 and host B will respond with TCP Reset message.'
set @ANS4='When some process X on A sends a UDP message with dst IP of B and port 9998 and host B will respond with ICMP error message (host not reachable).'
set @ANS5='Some N processes on A can send UDP message with dst IP of B and port 9999 but process Y can communicate back to only one of these N and not all N processes.'
set @KEYS='2,4'
set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'"',']}')
if (@ANS2!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'"',']}')
if (@ANS3!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'",','"',@ANS3,'"',']}')
set @CKEY = CONCAT('{"correctAnswers":[',@KEYS,']}')
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) 
VALUES (133,2,1,0,0,@date,@QUES,@CKEY,@ANS,'',0,NULL,1)

set @QUES='Suppose a router has N input ports each with identical line speeds, N output ports each with identical line speeds, and the line speed of an output port is at least N times as that of an input port. Further suppose that the switching fabric speed is at least N times as fast as an input line speed. Then, identify the correct answer'
set @ANS0='there is no queuing delay in the router'
set @ANS1='queuing can occur in an output port'
set @ANS2='queuing can occur in the switching fabric'
set @ANS3='queuing can occur in an input port'
set @KEYS=0
set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'"',']}')
if (@ANS2!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'"',']}')
if (@ANS3!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'",','"',@ANS3,'"',']}')
set @CKEY = CONCAT('{"correctAnswers":[',@KEYS,']}')
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) 
VALUES (133,2,1,0,0,@date,@QUES,@CKEY,@ANS,'',0,NULL,1)

set @QUES='Which of the following are true about Link state routing (LSR) and distance vector (DV) routing.'
set @ANS0='In both LSR and DB, each node gets to know about entire network graph '
set @ANS1='Each node gets to know about the entire network graph only in DV'
set @ANS2='Each node gets to know about the entire network graph only in LSR'
set @ANS3='Count to Infinity problem can occur in DV but not in LSR'
set @ANS4='Count to Infinity problem can occur in LSR but not in DV'
set @ANS5='Count to Infinity problem is neither applicable to DV nor to LSR'
set @KEYS='2,3'
set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'"',']}')
if (@ANS2!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'"',']}')
if (@ANS3!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'",','"',@ANS3,'"',']}')
set @CKEY = CONCAT('{"correctAnswers":[',@KEYS,']}')
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) 
VALUES (133,2,1,0,0,@date,@QUES,@CKEY,@ANS,'',0,NULL,1)

set @QUES='A webserver is configured Basic authentication to uses “Authorisation: Basic” HTTP header to authenticate the users. Thus when a user accesses the URL of this website, it prompts with username/password for user to enter. Which of the following is true.'
set @ANS0='Both username and password encrypted with some predefined key when sent in HTTP header'
set @ANS1='Username is encrypted using Base64 and password is hashed using MD5'
set @ANS2='Username is sent in clear text (without any encryption) and password is encoded using Base64'
set @ANS3='Both username and password encoded using Base64 in HTTP header'
set @KEYS=3
set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'"',']}')
if (@ANS2!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'"',']}')
if (@ANS3!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'",','"',@ANS3,'"',']}')
set @CKEY = CONCAT('{"correctAnswers":[',@KEYS,']}')
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) 
VALUES (133,2,1,0,0,@date,@QUES,@CKEY,@ANS,'',0,NULL,1)

set @QUES='Suppose a single 100Mbps Ethernet cable of length 200 kilo meters is laid from Jaipur to Delhi and two hosts are connected at the two ends of this cable. For a host to successfully determine if its transmission has resulted in collision, what should be the minimum Ethernet frame size. (Note: 1Byte=8bits, and speed of communication in Ethernet copper medium= 2x10^8m/sec).'
set @ANS0='25000 bytes'
set @ANS1='12500 bytes'
set @ANS2='2500 bytes.'
set @ANS3='None of the above'
set @KEYS=0
set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'"',']}')
if (@ANS2!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'"',']}')
if (@ANS3!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'",','"',@ANS3,'"',']}')
set @CKEY = CONCAT('{"correctAnswers":[',@KEYS,']}')
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) 
VALUES (133,2,1,0,0,@date,@QUES,@CKEY,@ANS,'',0,NULL,1)

set @QUES='Suppose that you would like to urgently deliver 4 TB (1 TB = 1000 GBytes) of data from Bangalore to Mumbai. You have choice of either using a) 200Mbps link, or b) using overnight courier delivery (takes 12hrs) service. Assume that both the choices deliver data reliably without any corruption. Which one will you prefer and why? 
(Note: 1 Byte = 8 bits)
'
set @ANS0='Courier since 4TB is huge data and it can’t be transmitted on the link.'
set @ANS1='Courier since it will take only 12 hrs vs 2days (approx.) on the link'
set @ANS2='200Mbps link since it is very fast and will transfer data quicker than courier.'
set @ANS3='Either one of them since they will take same amount of time.'
set @KEYS=1
set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'"',']}')
if (@ANS2!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'"',']}')
if (@ANS3!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'",','"',@ANS3,'"',']}')
set @CKEY = CONCAT('{"correctAnswers":[',@KEYS,']}')
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) 
VALUES (133,2,1,0,0,@date,@QUES,@CKEY,@ANS,'',0,NULL,1)

set @QUES='Suppose an application generates chunks of 60 bytes of data every second, and each chunk gets encapsulated in a TCP segment and then an IP datagram. What percentage of each datagram will contain application data'
set @ANS0='20%'
set @ANS1='40%'
set @ANS2='60%'
set @ANS3='80%'
set @KEYS=3
set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'"',']}')
if (@ANS2!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'"',']}')
if (@ANS3!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'",','"',@ANS3,'"',']}')
set @CKEY = CONCAT('{"correctAnswers":[',@KEYS,']}')
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) 
VALUES (133,2,1,0,0,@date,@QUES,@CKEY,@ANS,'',0,NULL,1)

set @QUES='Consider host A and host B are connected via (3N-1) switches in a linear fashion as given below:
A<-->S1<-->S2<-->…………………………<-->S<sub>3N-1</sub><-->B.

The first N links have transmission rate of R1 bps, next N links transmission rate of R2 (with R2 < R1) and remaining N links have transmission rate of R1 bps. Each of the first N links adds propagation delay of D1 seconds, and each of next N links adds the propagation delay of D2 seconds remaining N links adds the propagation delay of D1 seconds. Host A sends one packet of length L bits. Compute the formula for computing end to end delay for this packet (please ignore processing delay. Will this packet encounter queuing delay? Identify the correct answer.

'
set @ANS0='Delay= N * (L/R1 + D1) + 2N * (L/R2 + D2) ;	Queueing : Yes'
set @ANS1='Delay= 2N * (L/R1 + D1) + N * (L/R2 + D2) ;	Queueing : No'
set @ANS2='Delay= N * (L/R1 + 2D1) + N * (L/R2 + 2D2) ;	Queueing : No'
set @ANS3='Delay= 2N * (L/R1 + D1) + N * (L/R2 + D2) ;	Queueing : Yes'
set @KEYS=1
set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'"',']}')
if (@ANS2!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'"',']}')
if (@ANS3!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'",','"',@ANS3,'"',']}')
set @CKEY = CONCAT('{"correctAnswers":[',@KEYS,']}')
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) 
VALUES (133,2,1,0,0,@date,@QUES,@CKEY,@ANS,'',0,NULL,1)



-- Create KC
INSERT INTO [MSLCatalog].[KC] ([AuthorId],[TotalScore],[TotalQuestions],[CreateDatetime],[StartDatetime],[EndDatetime],[Title],[Description])
VALUES (133,100,16,@CreateDatetime,@StartDatetime,@EndDatetime,@Kid,'')

set @Qid=904
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,0)
set @Qid=889
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,0)
set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,0)
set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,0)
set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,0)
set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,0)
set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,0)
set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,0)
set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,0)
set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,0)
set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,0)
set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,0)
set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,0)
set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,0)
set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,0)
set @Qid+=1
INSERT INTO [MSLCatalog].[KCQuestion] ([KCId],[QuestionId],[DisplayOrder]) VALUES (@Kid,@Qid,0)


INSERT INTO [MSLCatalog].[CourseItems] ([CourseId],[ItemId],[DisplayOrder],[IsKC],[IsPublished]) VALUES (@Cid,@Kid,0,1,1)

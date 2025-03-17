declare @em varchar(max) = 'sangitasarmah77@gmail.com'

select * from mslcatalog.mlxuser where emailaddress=@em

select * from mslcatalog.product where productid in (select productid from mslcatalog.learningplanproducts where learningplanid in 
(select learningplanid from MSLCatalog.LearningPlanUserMap where userid in (select userid from mslcatalog.mlxuser where emailaddress=@em)))

select * from mslcatalog.LearnerModuleProgress where userid in 
(select userid from mslcatalog.mlxuser where emailaddress=@em) and iskc=1

select * from mslcatalog.LearnerCourseActivity where userid in 
(select userid from mslcatalog.mlxuser where emailaddress=@em) 
declare @collegeid int, @userid int, @emailid varchar(max), @collegename varchar(max), @offer int
set @emailid = 'nirajcse08@gmail.com'  --'srinivasan@paavai.edu.in' --'vijayaragavanshanmugampt@paavai.edu.in' --'kuppurasunagarajpce@paavai.edu.in'
select * from MSLCatalog.MLXUser where EmailAddress=@emailid
set @collegename= 'Paavai Institutions (MIC)' --'Government College of Technology- Coimbatore (Anna)'
set @offer = (select offerid from MSLCatalog.Offer where OfferName=@collegename)
set @userid = (select top 1 userid from MSLCatalog.MLXUser where EmailAddress=@emailid)
set @collegeid = (select top 1 ProductID from MSLCatalog.OfferProduct where OfferID in (select OfferID from MSLCatalog.Offer where OfferName=@collegename))
select * from MSLCatalog.LearningPlanUserMap where userid=@userid
select @userid as USERID, @offer as OFFER, @collegeid as COLL

select * from mslcatalog.product where productid in (select productid from mslcatalog.learningplanproducts where learningplanid in 
(select learningplanid from MSLCatalog.LearningPlanUserMap where userid=@userid))
select * from mslcatalog.offer where offerid in
(select offerid from mslcatalog.offerproduct where productid in (select productid from mslcatalog.learningplanproducts where learningplanid in 
(select learningplanid from MSLCatalog.LearningPlanUserMap where userid=@userid)))

select * from [MSLCatalog].[CourseInstructors] where instructorid in (select userid from MSLCatalog.MLXUser where EmailAddress=@emailid)
--insert into [MSLCatalog].[CourseInstructors] values (@collegeid, @userid)
--insert into MSLCatalog.LearningPlanUserMap values (@lid, '2014-10-04 11:11:58.100', '2014-10-04 11:11:58.100', 'dbo', 'dbo', @userid,1,0)

-- Get count of students under admin
select count(*) from MSLCatalog.LearningPlanUserMap where LearningPlanID in (select learningplanid from MSLCatalog.LearningplanProducts where ProductID in
(select CourseId from MSLCatalog.CourseInstructors where InstructorId in (select userid from MSLCatalog.MLXUser where EmailAddress=@emailid) and Productid in
(select productid from mslcatalog.product where isactive=1) ))

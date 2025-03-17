-- MEC Demo Offer(55), MEC DEMO Course(2979) and Blank PP(3273)
update mslcatalog.Product set IsActive=0 where ProductID=2979
delete mslcatalog.OfferProduct where ProductID=2979
update mslcatalog.Product set IsActive=0 where ProductID=3273
delete mslcatalog.OfferProduct where ProductID=3273
delete MSLCatalog.LearningPlanOffer where OfferID=55
delete MSLCatalog.Subscription where OfferID=55
delete mslcatalog.offer where offerid=55


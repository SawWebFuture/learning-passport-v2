declare @offerid int
set @offerid = 4

insert into mslcatalog.offerproduct (offerid, productid, CreateDateTime, ChangeDateTime, CreatedBY, UpdatedBy) values(@offerid, 3, getdate(), getdate(), 'dbo','dbo')
insert into mslcatalog.offerproduct (offerid, productid, CreateDateTime, ChangeDateTime, CreatedBY, UpdatedBy) values(@offerid, 4, getdate(), getdate(), 'dbo','dbo')
insert into mslcatalog.offerproduct (offerid, productid, CreateDateTime, ChangeDateTime, CreatedBY, UpdatedBy) values(@offerid, 5, getdate(), getdate(), 'dbo','dbo')

set @offerid = 5

insert into mslcatalog.offerproduct (offerid, productid, CreateDateTime, ChangeDateTime, CreatedBY, UpdatedBy) values(@offerid, 3, getdate(), getdate(), 'dbo','dbo')
insert into mslcatalog.offerproduct (offerid, productid, CreateDateTime, ChangeDateTime, CreatedBY, UpdatedBy) values(@offerid, 4, getdate(), getdate(), 'dbo','dbo')
insert into mslcatalog.offerproduct (offerid, productid, CreateDateTime, ChangeDateTime, CreatedBY, UpdatedBy) values(@offerid, 5, getdate(), getdate(), 'dbo','dbo')

set @offerid = 6

insert into mslcatalog.offerproduct (offerid, productid, CreateDateTime, ChangeDateTime, CreatedBY, UpdatedBy) values(@offerid, 3, getdate(), getdate(), 'dbo','dbo')
insert into mslcatalog.offerproduct (offerid, productid, CreateDateTime, ChangeDateTime, CreatedBY, UpdatedBy) values(@offerid, 4, getdate(), getdate(), 'dbo','dbo')
insert into mslcatalog.offerproduct (offerid, productid, CreateDateTime, ChangeDateTime, CreatedBY, UpdatedBy) values(@offerid, 5, getdate(), getdate(), 'dbo','dbo')

set @offerid = 7

insert into mslcatalog.offerproduct (offerid, productid, CreateDateTime, ChangeDateTime, CreatedBY, UpdatedBy) values(@offerid, 3, getdate(), getdate(), 'dbo','dbo')
insert into mslcatalog.offerproduct (offerid, productid, CreateDateTime, ChangeDateTime, CreatedBY, UpdatedBy) values(@offerid, 4, getdate(), getdate(), 'dbo','dbo')
insert into mslcatalog.offerproduct (offerid, productid, CreateDateTime, ChangeDateTime, CreatedBY, UpdatedBy) values(@offerid, 5, getdate(), getdate(), 'dbo','dbo')

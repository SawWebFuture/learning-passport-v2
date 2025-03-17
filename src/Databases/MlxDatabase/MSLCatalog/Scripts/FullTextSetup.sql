create fulltext catalog mecft as default
--drop fulltext index on mslcatalog.lesson
go
create fulltext index on mslcatalog.lesson(Tags, title, [description])
	key index [XPKLesson]
	on mecft
go

go
--drop fulltext index on mslcatalog.offer
go
create fulltext index on mslcatalog.offer(offername, offerdesc)
	key index [XPKOffer]
	on mecft

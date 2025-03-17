select top 100 'INS values(1,'''', ''' + title + ''' , ''' + replace(Url,'&','&amp;') + ''')--'
 from mslcatalog.lesson
where lessonid in (
select itemid from mslcatalog.courseitems
where courseid = 39519
) and url != ''

select top 100 
*  from mslcatalog.lesson
where url like '%&%'



select * from mslcatalog.organization

select * from mslcatalog.courseitems
where courseid = 31161

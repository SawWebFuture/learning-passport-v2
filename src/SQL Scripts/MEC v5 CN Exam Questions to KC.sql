declare @Cid int = 5214, @Qid_Ins int = 869, @Qid_Text int = 727, @KCCount int = 8;
declare @userid int, @itemid int, @totalcnt int, @id int, @Qcnt int, @R int = 1, @Kid int, @Qid int;
DECLARE @Upper INT, @Lower INT

declare @q1 int,@q2 int,@q3 int,@q4 int,@q5 int,@q6 int,@q7 int,@q8 int,@q9 int, @q10 int,@q11 int,@q12 int,@q13 int, @q14 int, @q15 int;
declare @@KC_List table ( item varchar(max),qI int,q1 int,q2 int,q3 int,q4 int,q5 int,q6 int,q7 int,q8 int,q9 int, q10 int,q11 int,q12 int,q13 int, q14 int,qT int)
declare @@Q_Temp table (q int);
declare @@Q_List1 table (q int)
Insert Into @@Q_List1 Values (851),(852),(856),(857),(858),(859),(860),(861),(862),(863),(864),(865),(866),(867),(868)

set @totalcnt = @KCCount
set @id = 1
while @id <= @totalcnt
begin

insert into @@Q_Temp SELECT top 15 q FROM @@Q_List1 ORDER BY NEWID()
set @q1 = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 1); 
set @q2 = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 2); 
set @q3 = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 3); 
set @q4 = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 4); 
set @q5 = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 5); 
set @q6 = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 6); 
set @q7 = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 7); 
set @q8 = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 8); 
set @q9 = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 9); 
set @q10 = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno =10); 
set @q11 = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 11); 
set @q12 = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 12); 
set @q13 = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 13); 
set @q14 = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 14); 
set @q15 = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 15); 
delete from @@Q_Temp

-- create KCs
--select @q1,@q2,@q3,@q4,@q5,@q6,@q7,@q8,@q9,@q10,@q11,@q12,@q13,@q14,@q15,@Qid_Text;
Insert Into @@KC_List Values (CONCAT('MEC CN Exam (Spring 2015)',''),@Qid_Ins,@q1,@q2,@q3,@q4,@q5,@q6,@q7,@q8,@q9,@q10,@q11,@q12,@q13,@q14,@q15);

set @id+=1
end

select * from @@KC_List
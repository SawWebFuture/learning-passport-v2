declare @Cid int = 5214, @Qid_Ins int = 725, @Qid_Text int = 727, @KCCount int = 8, @Q int = 728; --584,585 honor and warning code Qs with 726 Ins Q
declare @userid int, @itemid int, @totalcnt int, @id int, @Qcnt int, @R int = 1, @Kid int, @Qid int;
DECLARE @Upper INT, @Lower INT

declare @q1 int,@q2 int,@q3 int,@q4 int,@q5 int,@q6 int,@q7 int,@q8 int,@q9 int, @q10 int,@q11 int,@q12 int,@q13 int, @q14 int;
declare @@KC_List table ( item varchar(max),qI int,q1 int,q2 int,q3 int,q4 int,q5 int,q6 int,q7 int,q8 int,q9 int, q10 int,q11 int,q12 int,q13 int, q14 int,qT int)
declare @@Q_Temp table (q int);
declare @@Q_List1 table (q int)
Insert Into @@Q_List1 Values (@Q+00),(@Q+04),(@Q+08),(@Q+12),(@Q+16);
declare @@Q_List2 table (q int)
Insert Into @@Q_List2 Values (@Q+20),(@Q+24),(@Q+28),(@Q+32);
declare @@Q_List3 table (q int)
Insert Into @@Q_List3 Values (@Q+36),(@Q+40);
declare @@Q_List4 table (q int)
Insert Into @@Q_List4 Values (@Q+44),(@Q+48),(@Q+52);

set @totalcnt = @KCCount
set @id = 1
while @id <= @totalcnt
begin

insert into @@Q_Temp SELECT top 5 q FROM @@Q_List1 ORDER BY NEWID()
set @Qcnt = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 1); 
SET @Lower = @Qcnt; SET @Upper = @Qcnt+4; if (@Qcnt = @Q+08) SET @Upper = @Qcnt+1;
set @q1 = ROUND(((@Upper - @Lower -1) * RAND() + @Lower), 0)
set @Qcnt = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 2); 
SET @Lower = @Qcnt; SET @Upper = @Qcnt+4; if (@Qcnt = @Q+08) SET @Upper = @Qcnt+1;
set @q2 = ROUND(((@Upper - @Lower -1) * RAND() + @Lower), 0)
set @Qcnt = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 3); 
SET @Lower = @Qcnt; SET @Upper = @Qcnt+4; if (@Qcnt = @Q+08) SET @Upper = @Qcnt+1;
set @q3 = ROUND(((@Upper - @Lower -1) * RAND() + @Lower), 0)
set @Qcnt = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 4); 
SET @Lower = @Qcnt; SET @Upper = @Qcnt+4; if (@Qcnt = @Q+08) SET @Upper = @Qcnt+1;
set @q4 = ROUND(((@Upper - @Lower -1) * RAND() + @Lower), 0)
set @Qcnt = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 5); 
SET @Lower = @Qcnt; SET @Upper = @Qcnt+4; if (@Qcnt = @Q+08) SET @Upper = @Qcnt+1;
set @q5 = ROUND(((@Upper - @Lower -1) * RAND() + @Lower), 0)
delete from @@Q_Temp

insert into @@Q_Temp SELECT top 4 q FROM @@Q_List2 ORDER BY NEWID()
set @Qcnt = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 1); 
SET @Lower = @Qcnt; SET @Upper = @Qcnt+4; if (@Qcnt in ((@Q+24),(@Q+28),(@Q+32))) SET @Upper = @Qcnt+1; set @q6 = ROUND(((@Upper - @Lower -1) * RAND() + @Lower), 0)
set @Qcnt = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 2); 
SET @Lower = @Qcnt; SET @Upper = @Qcnt+4; if (@Qcnt in ((@Q+24),(@Q+28),(@Q+32))) SET @Upper = @Qcnt+1; set @q7 = ROUND(((@Upper - @Lower -1) * RAND() + @Lower), 0)
set @Qcnt = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 3); 
SET @Lower = @Qcnt; SET @Upper = @Qcnt+4; if (@Qcnt in ((@Q+24),(@Q+28),(@Q+32))) SET @Upper = @Qcnt+1; set @q8 = ROUND(((@Upper - @Lower -1) * RAND() + @Lower), 0)
set @Qcnt = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 4); 
SET @Lower = @Qcnt; SET @Upper = @Qcnt+4; if (@Qcnt in ((@Q+24),(@Q+28),(@Q+32))) SET @Upper = @Qcnt+1; set @q9 = ROUND(((@Upper - @Lower -1) * RAND() + @Lower), 0)
delete from @@Q_Temp

insert into @@Q_Temp SELECT top 2 q FROM @@Q_List3 order by q
set @Qcnt = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 1); set @q10 = @Qcnt
set @Qcnt = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 2); set @q11 = @Qcnt
delete from @@Q_Temp

insert into @@Q_Temp SELECT top 3 q FROM @@Q_List4 ORDER BY NEWID()
set @Qcnt = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 1); 
SET @Lower = @Qcnt; SET @Upper = @Qcnt+4; set @q12 = ROUND(((@Upper - @Lower -1) * RAND() + @Lower), 0)
set @Qcnt = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 2); 
SET @Lower = @Qcnt; SET @Upper = @Qcnt+4; set @q13 = ROUND(((@Upper - @Lower -1) * RAND() + @Lower), 0)
set @Qcnt = (select q from (select row_number() over (order by Rand() desc) as Rno,* from @@Q_Temp)  T where T.Rno = 3); 
SET @Lower = @Qcnt; SET @Upper = @Qcnt+4; set @q14 = ROUND(((@Upper - @Lower -1) * RAND() + @Lower), 0)
delete from @@Q_Temp

-- create KCs
Insert Into @@KC_List Values (CONCAT('MEC DAA Exam (Fall 2014)',''),@Qid_Ins,@q1,@q2,@q3,@q4,@q5,@q6,@q7,@q8,@q9,@q10,@q11,@q12,@q13,@q14,@Qid_Text);
--Insert Into @@KC_List Values (CONCAT('MEC DAA (Fall 2014) Exam#',@id),@q1,@q2,@q3,@q4,@q5,@q6,@q7,@q8,@q9,@q10,@q11,@q12,@q13,@q14);

set @id+=1
end

select * from @@KC_List

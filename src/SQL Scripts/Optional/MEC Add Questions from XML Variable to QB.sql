declare @userid int, @itemid int, @totalcnt int, @id int, @Qid_start int=0, @qid int, @tagid int=81 --('computernetworks') --55 ('daa')
declare @URLprefix varchar(max) = 'http://mlxstorage.blob.core.windows.net/images/'
set @userid = 133
declare @item1 varchar(max), @item2 varchar(max)
declare @ANS varchar(max), @QUES varchar(max), @URL varchar(max), @ANS0 varchar(max), @ANS1 varchar(max), @ANS2 varchar(max), @ANS3 varchar(max), @ANS4 varchar(max), @ANS5 varchar(max), @KEYS varchar(max), @CKEY varchar(max);

-- CN Q1
/*
declare @XmlQuestion xml =
'
<questionbank>
<questionset>
<questiontext>These days, what is the first thing you do when you wake up in the morning?</questiontext>
<answerkeys>0</answerkeys>
<answertext>Check email</answertext>
<answertext>Check Facebook</answertext>
<answertext>Brush teeth</answertext>
<answertext>Play online games</answertext>
</questionset>
<questionset>
<questiontext>Guess the approximate number of emails that are sent per day (recorded during 2010).</questiontext>
<answerkeys>3</answerkeys>
<answertext>10 Million</answertext>
<answertext>1 Billion</answertext>
<answertext>100 Billion</answertext>
<answertext>300 Billion</answertext>
</questionset>
<questionset>
<questiontext>What are the transfer and receiving throughputs where 1Mbyte of a data file is transferred from node A to B?
Assume time taken to transfer the file completely from node A to node B is 2sec, and time taken for 1st bit to last bit to be received at node B is 1sec.</questiontext>
<answerkeys>2</answerkeys>
<answertext>4Mbps,1Mbps</answertext>
<answertext>2Mbps,4Mbps</answertext>
<answertext>4Mbps,8Mpbs</answertext>
<answertext>8Mbps,4Mbps</answertext>
</questionset>  
<questionset>
<questiontext>Which among the following was used for communication during prehistoric times?</questiontext>
<answerkeys>3</answerkeys>
<answertext>Email</answertext>
<answertext>Magic</answertext>
<answertext>Telegraph</answertext>
<answertext>Smoke signals</answertext>
</questionset>
<questionset>
<questiontext>Which among the following was used for communication during BC?</questiontext>
<answerkeys>2</answerkeys>
<answertext>Telephones</answertext>
<answertext>Telegraph</answertext>
<answertext>Pigeons</answertext>
<answertext>Mind Power</answertext>
</questionset>  
<questionset>
<questiontext>Which among the following is a layer in the Internet Protocol Stack?</questiontext>
<answerkeys>3</answerkeys>
<answertext>Meso</answertext>
<answertext>Strato</answertext>
<answertext>Tropo</answertext>
<answertext>Physical</answertext>
</questionset>
<questionset>
<questiontext>If you were asked to write an extremely complex program, how would you tackle it?</questiontext>
<answerkeys>1</answerkeys>
<answertext>One main loop</answertext>
<answertext>Object-oriented programming</answertext>
</questionset>  
</questionbank>
'
*/

-- TOC Quiz1
declare @XmlQuestion xml = 
'
<questionbank>

<questionset>
<questiontext>The below function "alt_sum" was written to return the sum of ALTERNATE elements of a linked list, starting with the FIRST element.

typedef struct node {
  int          data;
  struct node *next;
} node_t;

int alt_sum(node_t *head) {
  int sum = 0;
  while(head != NULL) {
    sum += head->data;
    head = head->next;
    head = head->next;
  }
  return sum;
}

The above function:</questiontext>
<answerkeys>2</answerkeys>
<answertext>always computes the correct answer</answertext>
<answertext>sometimes computes the wrong answer</answertext>
<answertext>sometimes crashes due to a run-time error</answertext>
<answertext>never computes the correct answer</answertext>
</questionset>

<questionset>
<questiontext>The following function attempts to find the index of the LAST occurrence of v in the array a[0], a[1], ..., a[n-1], or -1 if no such index exists. 

However, the code MAY be incorrect.

int indexLast(int *a, int n, int v) {
  int i;
  for(i = n-1; i >= 0; i--) {
    if(a[i] == v) { return i; }
    else { return -1; }
  }
  return -1;
}

What change (if any) is necessary to fix the code?</questiontext>
<answerkeys>2</answerkeys>
<answertext>Change "for (i = n-1; i >= 0; i--)" to "for(i = 0; i &lt; n; i++)"</answertext>
<answertext>Change "else { return -1; }" to "else { i--; }"</answertext>
<answertext>Delete "else { return -1; }"</answertext>
<answertext>No changes are necessary (the code is correct)</answertext>
</questionset>

<questionset>
<questiontext>The following function was given in the lecture to insert a value x into an array of size N.

/* array, size and N declared globally */
int insert(int x) {
  if(size == N) {
    return 0;   /* data structure full! */
  }
  array[size++] = x;
  return size;
}

Your friend wrote the following modified new_insert function, but it MAY be incorrect.

/* array, size and N declared globally */
int new_insert(int x) {
  int i;
  if(size == N) {
    return 0;   /* data structure full! */
  }
  for(i = 0; i &lt; size; i++) {
    array[i+1] = array[i];
  }
  array[0] = x;
  return ++size;
}

What change (if any) should be made to fix the code?</questiontext>
<answerkeys>1</answerkeys>
<answertext>Change "if(size == N)" to "if(size == N-1)"</answertext>
<answertext>Change "for(i = 0; i &lt; size; i++)" to "for(i = size-1; i >= 0; i--)"</answertext>
<answertext>Change "array[i+1] = array[i];" to "array[i] = array[i+1];"</answertext>
<answertext>No change should be made (the code is correct)</answertext>
</questionset>

<questionset>
<questiontext>In lecture, we saw a delete function that deletes all occurrences of x in array[0], array[1], ..., array[size-1], and returns the number of deletions. 

Your friend has tried to implement a fast_delete function, but it is INCORRECT.

/* array and size declared globally */
int delete(int x) {
  int del = 0, i;
  for(i = 0; i &lt; size; i++) {
    if(array[i] == x) {
      size--;
      del++;
    }
    else {
      array[i-del] = array[i];
    }
  }
  return del;
}

On which of the following inputs will the above code produce the WRONG answer?</questiontext>
<answerkeys>0</answerkeys>
<answertext>array = [1, 2, 3, 4], size = 4, x = 1</answertext>
<answertext>array = [1, 2, 3, 4], size = 4, x = 4</answertext>
<answertext>array = [1, 2, 3, 4], size = 4, x = 5</answertext>/
<answertext>array = [], size = 0, x = 1</answertext>
</questionset>

<questionset>
<questiontext>If the array [3, -1, 2] represents the polynomial p(x) = 2x^2 - x + 3, which of the following arrays will represent x.p(x)?</questiontext>
<answerkeys>3</answerkeys>
<answertext>[4, 0, 3, 1]</answertext>
<answertext>[1, 4, 0, 3]</answertext>
<answertext>[3, -1, 2, 0]</answertext>
<answertext>[0, 3, -1, 2]</answertext>
</questionset>

<questionset>
<questiontext>What is the asymptotic running time of the following function to evaluate a polynomial of degree n (represented as an array of integer coefficients) at a 

given point x?

int eval(int *coeff, int n, int x) {
  /* coeff is an array of size n+1 */
  int answer = 0;
  int power = 1;
  int i;
  for(i = 0; i &lt;= n; i++, power = power * x) {
    answer += coeff[i] * power;
  }
  return answer;
}</questiontext>

<answerkeys>2</answerkeys>
<answertext>O(1)</answertext>
<answertext>O(log n) but not O(1)</answertext>
<answertext>O(n) but not O(log n)</answertext>
<answertext>O(n^2) but not O(n)</answertext>
</questionset>

<questionset>
<questiontext>What is the asymptotic running time of the following function to compute the sum of certain elements of a 2-D array with n rows and n columns?

/* n and a[n][n] are declared globally */
int sum(int x) {
  int i = 0, j = 0, answer = 0;
  while(i &lt; n &amp;&amp; j &lt; n) {
    if(a[i][j] == x) { i++; }
    else {
      answer += a[i][j];
      j++;
    }
  }
  return answer;
}</questiontext>
<answerkeys>2</answerkeys>
<answertext>O(1)</answertext>
<answertext>O(log n) but not O(1)</answertext>
<answertext>O(n) but not O(log n)</answertext>
<answertext>O(n^2) but not O(n)</answertext>
</questionset>
</questionbank>
'

declare @XmlImportTest table 
   (questiontext VARCHAR(max),
   questionimageurl VARCHAR(max),
   answertext0 VARCHAR(max),
   answertext1 VARCHAR(max),
   answertext2 VARCHAR(max),
   answertext3 VARCHAR(max),
   answertext4 VARCHAR(max),
   answertext5 VARCHAR(max),
   answerkeys VARCHAR(max));

insert into @XmlImportTest --(questiontext,questionimageurl,answertext0,answertext1,answertext2,answertext3,answertext4,answertext5,answerkeys) 
select
   c3.value('questiontext[1]','VARCHAR(max)'),
   c3.value('questionimageurl[1]','VARCHAR(max)'),
   c3.value('answertext[1]','VARCHAR(max)'),
   c3.value('answertext[2]','VARCHAR(max)'),
   c3.value('answertext[3]','VARCHAR(max)'),
   c3.value('answertext[4]','VARCHAR(max)'),
   c3.value('answertext[5]','VARCHAR(max)'),
   c3.value('answertext[6]','VARCHAR(max)'),
   c3.value('answerkeys[1]','VARCHAR(max)') 
from @XmlQuestion.nodes('/questionbank/questionset') AS T1(c3)
select * from @XmlImportTest


set @totalcnt = (select count (*) from @XmlImportTest)
set @id = 1
while @id <= @totalcnt
begin
set @ANS4 = ''
set @QUES = (select questiontext from (select row_number() over (order by Rand() desc) as Rno,* from @XmlImportTest) T where T.Rno = @id)
set @URL = (select questionimageurl from (select row_number() over (order by Rand() desc) as Rno,* from @XmlImportTest) T where T.Rno = @id)

if (@URL!='')
set @QUES = CONCAT(@QUES,'</br></br><img src="',@URLprefix,@URL,'" alt="Smiley face"> </br></br>')

set @ANS0 = (select answertext0 from (select row_number() over (order by Rand() desc) as Rno,* from @XmlImportTest) T where T.Rno = @id)
set @ANS1 = (select answertext1 from (select row_number() over (order by Rand() desc) as Rno,* from @XmlImportTest) T where T.Rno = @id)
set @ANS2 = (select answertext2 from (select row_number() over (order by Rand() desc) as Rno,* from @XmlImportTest) T where T.Rno = @id)
set @ANS3 = (select answertext3 from (select row_number() over (order by Rand() desc) as Rno,* from @XmlImportTest) T where T.Rno = @id)
set @ANS4 = (select answertext4 from (select row_number() over (order by Rand() desc) as Rno,* from @XmlImportTest) T where T.Rno = @id)
set @ANS5 = (select answertext5 from (select row_number() over (order by Rand() desc) as Rno,* from @XmlImportTest) T where T.Rno = @id)
set @KEYS = (select answerkeys from (select row_number() over (order by Rand() desc) as Rno,* from @XmlImportTest) T where T.Rno = @id)

-- Remove any double quotes!
if (@QUES like '%"%') set @QUES = replace(@QUES, '"','`') 
if (@ANS0 like '%"%') set @ANS0 = replace(@ANS0, '"','`') 
if (@ANS1 like '%"%') set @ANS1 = replace(@ANS1, '"','`') 
if (@ANS2 like '%"%') set @ANS2 = replace(@ANS2, '"','`') 
if (@ANS3 like '%"%') set @ANS3 = replace(@ANS3, '"','`') 
if (@ANS4 like '%"%') set @ANS4 = replace(@ANS4, '"','`') 
if (@ANS5 like '%"%') set @ANS5 = replace(@ANS5, '"','`') 

-- 1 Q set
set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'"',']}')
if (@ANS2!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'"',']}')
if (@ANS3!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'",','"',@ANS3,'"',']}')
if (@ANS4!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'",','"',@ANS3,'",','"',@ANS4,'"',']}')
if (@ANS5!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS0,'",','"',@ANS1,'",','"',@ANS2,'",','"',@ANS3,'",','"',@ANS4,'",','"',@ANS5,'",',']}')
set @CKEY = CONCAT('{"correctAnswers":[',@KEYS,']}')
--select @QUES,@ANS,@CKEY --@URL,@ANS0,@ANS1,@ANS2,@ANS3

-- insert question and set question tag
--SET IDENTITY_INSERT [MSLCatalog].[Question] ON
if (@ANS0='') --TextBox Type Question
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) VALUES (133,2,1,0,0,'2014-08-30 00:14:34.617',@QUES,@CKEY,@ANS,'',0,NULL,1)
else
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) VALUES (133,1,1,0,0,'2014-08-30 00:14:34.617',@QUES,@CKEY,@ANS,'',0,NULL,1)
set @qid = SCOPE_IDENTITY(); insert into MSLCatalog.QuestionTags values (@qid,@tagid)
if (@Qid_start=0) set @Qid_start=@qid
--SET IDENTITY_INSERT [MSLCatalog].[Question] OFF

-- Enable only for re-ordering answer options
/*
-- 2 Q set
set @ANS = CONCAT('{"answerOptions":[','"',@ANS2,'",','"',@ANS3,'",','"',@ANS1,'",','"',@ANS0,'"',']}')
if (@ANS4!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS2,'",','"',@ANS3,'",','"',@ANS1,'",','"',@ANS0,'",','"',@ANS4,'"',']}')
if (@ANS5!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS2,'",','"',@ANS3,'",','"',@ANS1,'",','"',@ANS0,'",','"',@ANS4,'",','"',@ANS5,'",',']}')
if (@KEYS='0') set @CKEY='3'; if (@KEYS='1') set @CKEY='2'; if (@KEYS='2') set @CKEY='0'; if (@KEYS='3') set @CKEY='1'; if (@KEYS='4') set @CKEY='4';
set @CKEY = CONCAT('{"correctAnswers":[',@CKEY,']}')
--select @QUES,@ANS,@CKEY --@URL,@ANS0,@ANS1,@ANS2,@ANS3

if (@ANS0='') --TextBox Type Question
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) VALUES (133,2,1,0,0,'2014-08-04 00:14:34.617',@QUES,@CKEY,@ANS,'',0,NULL,1)
else
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) VALUES (133,1,1,0,0,'2014-08-04 00:14:34.617',@QUES,@CKEY,@ANS,'',0,NULL,1)

-- 3 Q set
set @ANS = CONCAT('{"answerOptions":[','"',@ANS2,'",','"',@ANS0,'",','"',@ANS3,'",','"',@ANS1,'"',']}')
if (@ANS4!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS2,'",','"',@ANS0,'",','"',@ANS3,'",','"',@ANS1,'",','"',@ANS4,'"',']}')
if (@ANS5!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS2,'",','"',@ANS0,'",','"',@ANS3,'",','"',@ANS1,'",','"',@ANS4,'",','"',@ANS5,'",',']}')
if (@KEYS='0') set @CKEY='1'; if (@KEYS='1') set @CKEY='3'; if (@KEYS='2') set @CKEY='0'; if (@KEYS='3') set @CKEY='2'; if (@KEYS='4') set @CKEY='4';
set @CKEY = CONCAT('{"correctAnswers":[',@CKEY,']}')
--select @QUES,@ANS,@CKEY --@URL,@ANS0,@ANS1,@ANS2,@ANS3

if (@ANS0='') --TextBox Type Question
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) VALUES (133,2,1,0,0,'2014-08-04 00:14:34.617',@QUES,@CKEY,@ANS,'',0,NULL,1)
else
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) VALUES (133,1,1,0,0,'2014-08-04 00:14:34.617',@QUES,@CKEY,@ANS,'',0,NULL,1)

-- 4 Q set

set @ANS = CONCAT('{"answerOptions":[','"',@ANS1,'",','"',@ANS0,'",','"',@ANS3,'",','"',@ANS2,'"',']}')
if (@ANS4!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS1,'",','"',@ANS0,'",','"',@ANS3,'",','"',@ANS2,'",','"',@ANS4,'"',']}')
if (@ANS5!='') set @ANS = CONCAT('{"answerOptions":[','"',@ANS1,'",','"',@ANS0,'",','"',@ANS3,'",','"',@ANS2,'",','"',@ANS4,'",','"',@ANS5,'",',']}')
if (@KEYS='0') set @CKEY='1'; if (@KEYS='1') set @CKEY='0'; if (@KEYS='2') set @CKEY='3'; if (@KEYS='3') set @CKEY='2'; if (@KEYS='4') set @CKEY='4';
set @CKEY = CONCAT('{"correctAnswers":[',@CKEY,']}')
--select @QUES,@ANS,@CKEY --@URL,@ANS0,@ANS1,@ANS2,@ANS3

if (@ANS0='') --TextBox Type Question
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) VALUES (133,2,1,0,0,'2014-08-04 00:14:34.617',@QUES,@CKEY,@ANS,'',0,NULL,1)
else
INSERT INTO [MSLCatalog].[Question] ([AuthorId],[QuestionTypeId],[IsActive],[IsPrivate],[CategoryId],[CreateDatetime],[QuestionContent],[Answer],[AnswerOptions],[AnswerComments],[ErrorReported],[ErrorReportExplanation],[UsageCount]) VALUES (133,1,1,0,0,'2014-08-04 00:14:34.617',@QUES,@CKEY,@ANS,'',0,NULL,1)
*/

set @id = @id + 1;
end

-- Only for CN Questions as correct answer key is off
/*
update MSLCatalog.Question set answer = replace(cast(Answer as nvarchar(max)), '[2]','[1]') where QuestionId>586 and answer like '%[2]%'
update MSLCatalog.Question set answer = replace(cast(Answer as nvarchar(max)), '[3]','[1]') where QuestionId>586 and answer like '%[3]%'
update MSLCatalog.Question set answer = replace(cast(Answer as nvarchar(max)), '[4]','[1]') where QuestionId>586 and answer like '%[4]%'
update MSLCatalog.Question set answer = replace(cast(Answer as nvarchar(max)), '[8]','[1]') where QuestionId>586 and answer like '%[8]%'
select * from MSLCatalog.Question where QuestionId>586 --and answer like '%[8]%'
*/

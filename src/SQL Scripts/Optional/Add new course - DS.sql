-- 26 Aug 2014: Update existing Units order to 10/20
/*
update MSLCatalog.CourseItems set DisplayOrder=10 where ItemId in
(select LessonId from MSLCatalog.Lesson where Title= 'UNIT I: Array  Refresher' or title='UNIT I: Array Simple Applications' or title='UNIT I: Array Insert Modify Delete')
update MSLCatalog.CourseItems set DisplayOrder=20 where ItemId in
(select LessonId from MSLCatalog.Lesson where Title= 'UNIT II: Array  Refresher' or title='UNIT II: Array Simple Applications' or title='UNIT II: Array Insert Modify Delete')
*/

declare @courseid int, @Exist_OrgId int, @Exist_BaseCollegeId int
declare @itemid int, @totalcnt int, @id int, @row int, @item1 varchar(max), @item2 varchar(max)
declare @@Course_List table (LessonId int, Title varchar(max), Url varchar(max), P1 varchar(max), P2 varchar(max), P3 varchar(max), P4 varchar(max), P5 varchar(max), DisplayOrder int)
DECLARE @OrgId INT, @CNBaseCourseId INT, @CNOfferName VARCHAR(1024), @CNBaseOfferName VARCHAR(1024), @CNOfferID INT
declare @P1 VARCHAR(1024), @P2 VARCHAR(1024), @P3 VARCHAR(1024), @P4 VARCHAR(1024), @P5 VARCHAR(1024), @DOrder int
declare @@UnivList table (univorgid int, offerid int); 
declare @rootcourseid int, @userid int=133, @courseid_new int, @New_rootcourseid int, @New_totalcnt int, @New_id int, @New_univ int, @New_college int, @New_course int
declare @CourseName varchar(2000)='Data Structures (Fall 2014)'
declare @CourseIcon varchar(max) = 'https://mlxstorage.blob.core.windows.net/images/DS_Icon.jpg'

-- Univs DS mapping 
-- mumbai,anna,rgpv,uptu
/*
Insert into @@UnivList values (24332,1112)  -- (24338,8178),(24329,327),(24333,1855),(24332,1112) 
insert into @@Course_List values --(LessonId,Title,Url,P1,P2,P3,P4,P5,DisplayOrder) 
--(0,'UNIT I: Introduction','https://mlxstorage.blob.core.windows.net/mec-v2/DS-L00-Introduction.mp4','','','','','',0),
--(0,'UNIT I: Abstract Data Types','https://mlxstorage.blob.core.windows.net/mec-v2/DS-L04-AbstractDataTypes.mp4','','','','','',0),
--(0,'UNIT I: Performance Analysis (Part I)','https://mlxstorage.blob.core.windows.net/mec-v2/DS-L05-PerformanceAnalysis-I.mp4','','','','','',0),
--(0,'UNIT I: Performance Analysis (Part II)','https://mlxstorage.blob.core.windows.net/mec-v2/DS-L06-PerformanceAnalysis-II.mp4','','','','','',0),
--(0,'UNIT I: Array  Refresher','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L1%20Array%20%20Refresher.mp4','','','','','',0),
--(0,'UNIT I: Array Simple Applications','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L2%20-%20Array%20Simple%20Applications.mp4','','','','','',0),
--(0,'UNIT I: Array Insert Modify Delete','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L3%20Array%20Insert%20Modify%20Delete.mp4','','','','','',0),
--(0,'UNIT I: Representing polynomials as Arrays, Introduction to 2D Arrays','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L10_Representing%20polynomials%20as%20arrays,%20introduction%20to%202D%20arrays.mp4','','','','','',11),
--(0,'UNIT I: Dynamically sized Arrays','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L11_Dynamically%20sized%20arrays.mp4','','','','','',11),
--(0,'UNIT II: Linked List','https://mlxstorage.blob.core.windows.net/mec-v2/DS-L09-LinkedLists.mp4','','','','','',20)
--(0,'UNIT I: Linked List - Implementation Complexities','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L12_LinkedLists%20Runtime%20Complexities.mp4','','','','','',21)
--(0,'UNIT II: Stacks (Array Implementation)','https://mlxstorage.blob.core.windows.net/mec-v2/DS-L13-Stacks%20(Array%20Implementation).mp4','','','','','',10)
--(0,'UNIT II: Stacks using Linked List','http://mlxstorage.blob.core.windows.net/mec-v2/DS-L14-LinkedList-Stacks.mp4','','','','','',20),
--(0,'UNIT II: Queues using Arrays','http://mlxstorage.blob.core.windows.net/mec-v2/DS-L15%20Queues%20using%20Arrays.mp4','','','','','',20)
--(0,'UNIT III: Queues using Linked List','http://mlxstorage.blob.core.windows.net/mec-v2/DS-L16-LinkedList-Queues.mp4','','','','','',31)
--(0,'UNIT III: Trees 1','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L17%20Trees%201.mp4','','','','','',35)
--(0,'UNIT III: Trees 2','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L18%20Trees%202.mp4','','','','','',35)
--(0,'UNIT III: Trees 3','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L19%20Trees%203.mp4','','','','','',35)
--(0,'UNIT III: Trees 4','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L20%20Trees%204.mp4','','','','','',35)
--(0,'UNIT III: Trees 5','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L21%20Trees%205.mp4','','','','','',35)
--(0,'UNIT III: Trees 1','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L17%20Trees%201.mp4','','','','','',31),
--(0,'UNIT III: Trees 2','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L18%20Trees%202.mp4','','','','','',31),
--(0,'UNIT III: Trees 3','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L19%20Trees%203.mp4','','','','','',31),
--(0,'UNIT III: Trees 4','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L20%20Trees%204.mp4','','','','','',31),
--(0,'UNIT III: Trees 5','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L21%20Trees%205.mp4','','','','','',31)
--(0,'UNIT II: Balanced Search Trees','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L22%20Balanced%20Search%20Trees.mp4','','','','','',24),
--(0,'UNIT II: Introduction to AVL trees','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L23%20Introduction%20to%20AVL%20Trees.mp4','','','','','',24)
--(0,'UNIT III: Deletion in AVL Trees','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L24%20Deletion%20in%20AVL%20Trees.mp4','','','','','',31)
--(0,'UNIT VII: Hash Tables 1','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L25%20Hash%20Tables%201.mp4','','','','','',76),
--(0,'UNIT VII: Hash Tables 2','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L26%20Hash%20Tables%202.mp4','','','','','',76),
--(0,'UNIT VII: Hash Tables 3','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L27%20Hash%20Tables%203.mp4','','','','','',76),
--(0,'UNIT VII: Hash Tables 4','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L28%20Hash%20Tables%204.mp4','','','','','',76)
--(0,'UNIT V: Graphs Introduction','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L29%20Graphs%20Introduction.mp4','','','','','',52),
--(0,'UNIT V: Graphs Implementation','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L30%20Graphs%20Implementation.mp4','','','','','',52),
--(0,'UNIT V: Breadth First Search on Graphs','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L31%20Breadth%20First%20Search%20on%20Graphs.mp4','','','','','',52),
--(0,'UNIT V: Breadth First Search Graphs Applications','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L32%20Breadth%20First%20Search%20Graphs%20Applications.mp4','','','','','',52)
*/
/*
Mumbai - 
(0,'UNIT III: Stacks using Linked List','http://mlxstorage.blob.core.windows.net/mec-v2/DS-L14-LinkedList-Stacks.mp4','','','','','',31),
(0,'UNIT IV: Queues using Arrays','http://mlxstorage.blob.core.windows.net/mec-v2/DS-L15%20Queues%20using%20Arrays.mp4','','','','','',42)
(0,'UNIT V: Trees 1','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L17%20Trees%201.mp4','','','','','',51),
(0,'UNIT V: Trees 2','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L18%20Trees%202.mp4','','','','','',51),
(0,'UNIT V: Trees 3','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L19%20Trees%203.mp4','','','','','',51),
(0,'UNIT V: Trees 4','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L20%20Trees%204.mp4','','','','','',51),
(0,'UNIT V: Trees 5','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L21%20Trees%205.mp4','','','','','',51)
(0,'UNIT V: Balanced Search Trees','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L22%20Balanced%20Search%20Trees.mp4','','','','','',54),
(0,'UNIT V: Introduction to AVL trees','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L23%20Introduction%20to%20AVL%20Trees.mp4','','','','','',54)
(0,'UNIT V: Deletion in AVL Trees','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L24%20Deletion%20in%20AVL%20Trees.mp4','','','','','',54)
(0,'UNIT VII: Hash Tables 1','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L25%20Hash%20Tables%201.mp4','','','','','',76),
(0,'UNIT VII: Hash Tables 2','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L26%20Hash%20Tables%202.mp4','','','','','',76),
(0,'UNIT VII: Hash Tables 3','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L27%20Hash%20Tables%203.mp4','','','','','',76),
(0,'UNIT VII: Hash Tables 4','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L28%20Hash%20Tables%204.mp4','','','','','',76)
(0,'UNIT VI: Graphs Introduction','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L29%20Graphs%20Introduction.mp4','','','','','',61),
(0,'UNIT VI: Graphs Implementation','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L30%20Graphs%20Implementation.mp4','','','','','',61),
(0,'UNIT VI: Breadth First Search on Graphs','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L31%20Breadth%20First%20Search%20on%20Graphs.mp4','','','','','',61),
(0,'UNIT VI: Breadth First Search Graphs Applications','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L32%20Breadth%20First%20Search%20Graphs%20Applications.mp4','','','','','',61)

Anna -
(0,'UNIT I: Stacks using Linked List','http://mlxstorage.blob.core.windows.net/mec-v2/DS-L14-LinkedList-Stacks.mp4','','','','','',12),
(0,'UNIT I: Queues using Arrays','http://mlxstorage.blob.core.windows.net/mec-v2/DS-L15%20Queues%20using%20Arrays.mp4','','','','','',12)
(0,'UNIT II: Trees 1','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L17%20Trees%201.mp4','','','','','',21),
(0,'UNIT II: Trees 2','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L18%20Trees%202.mp4','','','','','',21),
(0,'UNIT II: Trees 3','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L19%20Trees%203.mp4','','','','','',21),
(0,'UNIT II: Trees 4','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L20%20Trees%204.mp4','','','','','',21),
(0,'UNIT II: Trees 5','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L21%20Trees%205.mp4','','','','','',21)
(0,'UNIT II: Balanced Search Trees','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L22%20Balanced%20Search%20Trees.mp4','','','','','',24),
(0,'UNIT II: Introduction to AVL trees','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L23%20Introduction%20to%20AVL%20Trees.mp4','','','','','',24)
(0,'UNIT II: Deletion in AVL Trees','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L24%20Deletion%20in%20AVL%20Trees.mp4','','','','','',24)
(0,'UNIT V: Hash Tables 1','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L25%20Hash%20Tables%201.mp4','','','','','',54),
(0,'UNIT V: Hash Tables 2','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L26%20Hash%20Tables%202.mp4','','','','','',54),
(0,'UNIT V: Hash Tables 3','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L27%20Hash%20Tables%203.mp4','','','','','',54),
(0,'UNIT V: Hash Tables 4','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L28%20Hash%20Tables%204.mp4','','','','','',54)
(0,'UNIT II: Graphs Introduction','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L29%20Graphs%20Introduction.mp4','','','','','',25),
(0,'UNIT II: Graphs Implementation','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L30%20Graphs%20Implementation.mp4','','','','','',25),
(0,'UNIT II: Breadth First Search on Graphs','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L31%20Breadth%20First%20Search%20on%20Graphs.mp4','','','','','',25),
(0,'UNIT II: Breadth First Search Graphs Applications','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L32%20Breadth%20First%20Search%20Graphs%20Applications.mp4','','','','','',25)

Rgpv:
(0,'UNIT II: Stacks using Linked List','http://mlxstorage.blob.core.windows.net/mec-v2/DS-L14-LinkedList-Stacks.mp4','','','','','',20),
(0,'UNIT II: Queues using Arrays','http://mlxstorage.blob.core.windows.net/mec-v2/DS-L15%20Queues%20using%20Arrays.mp4','','','','','',20)
(0,'UNIT III: Trees 1','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L17%20Trees%201.mp4','','','','','',31),
(0,'UNIT III: Trees 2','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L18%20Trees%202.mp4','','','','','',31),
(0,'UNIT III: Trees 3','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L19%20Trees%203.mp4','','','','','',31),
(0,'UNIT III: Trees 4','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L20%20Trees%204.mp4','','','','','',31),
(0,'UNIT III: Trees 5','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L21%20Trees%205.mp4','','','','','',31)
(0,'UNIT III: Balanced Search Trees','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L22%20Balanced%20Search%20Trees.mp4','','','','','',31),
(0,'UNIT III: Introduction to AVL trees','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L23%20Introduction%20to%20AVL%20Trees.mp4','','','','','',31)
(0,'UNIT III: Deletion in AVL Trees','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L24%20Deletion%20in%20AVL%20Trees.mp4','','','','','',31)
(0,'UNIT IV: Hash Tables 1','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L25%20Hash%20Tables%201.mp4','','','','','',45),
(0,'UNIT IV: Hash Tables 2','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L26%20Hash%20Tables%202.mp4','','','','','',45),
(0,'UNIT IV: Hash Tables 3','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L27%20Hash%20Tables%203.mp4','','','','','',45),
(0,'UNIT IV: Hash Tables 4','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L28%20Hash%20Tables%204.mp4','','','','','',45)
(0,'UNIT V: Graphs Introduction','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L29%20Graphs%20Introduction.mp4','','','','','',52),
(0,'UNIT V: Graphs Implementation','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L30%20Graphs%20Implementation.mp4','','','','','',52),
(0,'UNIT V: Breadth First Search on Graphs','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L31%20Breadth%20First%20Search%20on%20Graphs.mp4','','','','','',52),
(0,'UNIT V: Breadth First Search Graphs Applications','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L32%20Breadth%20First%20Search%20Graphs%20Applications.mp4','','','','','',52)

Uptu:
(0,'UNIT II: Stacks using Linked List','http://mlxstorage.blob.core.windows.net/mec-v2/DS-L14-LinkedList-Stacks.mp4','','','','','',20),
(0,'UNIT II: Queues using Arrays','http://mlxstorage.blob.core.windows.net/mec-v2/DS-L15%20Queues%20using%20Arrays.mp4','','','','','',20)
(0,'UNIT III: Trees 1','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L17%20Trees%201.mp4','','','','','',31),
(0,'UNIT III: Trees 2','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L18%20Trees%202.mp4','','','','','',31),
(0,'UNIT III: Trees 3','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L19%20Trees%203.mp4','','','','','',31),
(0,'UNIT III: Trees 4','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L20%20Trees%204.mp4','','','','','',31),
(0,'UNIT III: Trees 5','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L21%20Trees%205.mp4','','','','','',31)
(0,'UNIT III: Balanced Search Trees','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L22%20Balanced%20Search%20Trees.mp4','','','','','',31),
(0,'UNIT III: Introduction to AVL trees','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L23%20Introduction%20to%20AVL%20Trees.mp4','','','','','',31)
(0,'UNIT III: Deletion in AVL Trees','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L24%20Deletion%20in%20AVL%20Trees.mp4','','','','','',31)
(0,'UNIT III: Hash Tables 1','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L25%20Hash%20Tables%201.mp4','','','','','',35),
(0,'UNIT III: Hash Tables 2','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L26%20Hash%20Tables%202.mp4','','','','','',35),
(0,'UNIT III: Hash Tables 3','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L27%20Hash%20Tables%203.mp4','','','','','',35),
(0,'UNIT III: Hash Tables 4','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L28%20Hash%20Tables%204.mp4','','','','','',35)
(0,'UNIT V: Graphs Introduction','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L29%20Graphs%20Introduction.mp4','','','','','',52),
(0,'UNIT V: Graphs Implementation','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L30%20Graphs%20Implementation.mp4','','','','','',52),
(0,'UNIT V: Breadth First Search on Graphs','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L31%20Breadth%20First%20Search%20on%20Graphs.mp4','','','','','',52),
(0,'UNIT V: Breadth First Search Graphs Applications','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L32%20Breadth%20First%20Search%20Graphs%20Applications.mp4','','','','','',52)

*/

-- gtu,mic,edv,mhrd,baba,mec,msp
/*
Insert into @@UnivList values (24063,52),(24336,2377),(24335,2172),(24328,222),(24337,2433),(24327,8323),(24339,8324)
insert into @@Course_List values --(LessonId,Title,Url,P1,P2,P3,P4,P5,DisplayOrder) 
--(0,'UNIT I: Introduction','https://mlxstorage.blob.core.windows.net/mec-v2/DS-L00-Introduction.mp4','','','','','',0),
--(0,'UNIT I: Abstract Data Types','https://mlxstorage.blob.core.windows.net/mec-v2/DS-L04-AbstractDataTypes.mp4','','','','','',0),
--(0,'UNIT I: Performance Analysis (Part I)','https://mlxstorage.blob.core.windows.net/mec-v2/DS-L05-PerformanceAnalysis-I.mp4','','','','','',0),
--(0,'UNIT I: Performance Analysis (Part II)','https://mlxstorage.blob.core.windows.net/mec-v2/DS-L06-PerformanceAnalysis-II.mp4','','','','','',0),
--(0,'UNIT II: Array  Refresher','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L1%20Array%20%20Refresher.mp4','','','','','',0),
--(0,'UNIT II: Array Simple Applications','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L2%20-%20Array%20Simple%20Applications.mp4','','','','','',0),
--(0,'UNIT II: Array Insert Modify Delete','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L3%20Array%20Insert%20Modify%20Delete.mp4','','','','','',0),
--(0,'UNIT II: Representing polynomials as Arrays, Introduction to 2D Arrays','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L10_Representing%20polynomials%20as%20arrays,%20introduction%20to%202D%20arrays.mp4','','','','','',0),
--(0,'UNIT II: Dynamically sized Arrays','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L11_Dynamically%20sized%20arrays.mp4','','','','','',0),
--(0,'UNIT IV: Linked List','https://mlxstorage.blob.core.windows.net/mec-v2/DS-L09-LinkedLists.mp4','','','','','',41),
--(0,'UNIT IV: Linked List - Implementation Complexities','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L12_LinkedLists%20Runtime%20Complexities.mp4','','','','','',41),
--(0,'UNIT III: Stacks (Array Implementation)','https://mlxstorage.blob.core.windows.net/mec-v2/DS-L13-Stacks%20(Array%20Implementation).mp4','','','','','',30)
--(0,'UNIT II: Queues using Arrays','https://mlxstorage.blob.core.windows.net/mec-v2/DS-L15%20Queues%20using%20Arrays.mp4','','','','','',26),
--(0,'UNIT II: Stacks using Linked List','https://mlxstorage.blob.core.windows.net/mec-v2/DS-L14-LinkedList-Stacks.mp4','','','','','',31),
--(0,'UNIT II: Queues using Linked List','https://mlxstorage.blob.core.windows.net/mec-v2/DS-L16-LinkedList-Queues.mp4','','','','','',31)
--(0,'UNIT III: Trees 1','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L17%20Trees%201.mp4','','','','','',31),
--(0,'UNIT III: Trees 2','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L18%20Trees%202.mp4','','','','','',31),
--(0,'UNIT III: Trees 3','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L19%20Trees%203.mp4','','','','','',31),
--(0,'UNIT III: Trees 4','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L20%20Trees%204.mp4','','','','','',31),
--(0,'UNIT III: Trees 5','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L21%20Trees%205.mp4','','','','','',31)
--(0,'UNIT III: Balanced Search Trees','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L22%20Balanced%20Search%20Trees.mp4','','','','','',31),
--(0,'UNIT III: Introduction to AVL trees','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L23%20Introduction%20to%20AVL%20Trees.mp4','','','','','',31)
--(0,'UNIT III: Deletion in AVL Trees','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L24%20Deletion%20in%20AVL%20Trees.mp4','','','','','',31)
--(0,'UNIT IV: Hash Tables 1','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L25%20Hash%20Tables%201.mp4','','','','','',41),
--(0,'UNIT IV: Hash Tables 2','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L26%20Hash%20Tables%202.mp4','','','','','',41),
--(0,'UNIT IV: Hash Tables 3','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L27%20Hash%20Tables%203.mp4','','','','','',41),
--(0,'UNIT IV: Hash Tables 4','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L28%20Hash%20Tables%204.mp4','','','','','',41)
--(0,'UNIT III: Graphs Introduction','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L29%20Graphs%20Introduction.mp4','','','','','',35),
--(0,'UNIT III: Graphs Implementation','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L30%20Graphs%20Implementation.mp4','','','','','',35),
--(0,'UNIT III: Breadth First Search on Graphs','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L31%20Breadth%20First%20Search%20on%20Graphs.mp4','','','','','',35),
--(0,'UNIT III: Breadth First Search Graphs Applications','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L32%20Breadth%20First%20Search%20Graphs%20Applications.mp4','','','','','',35)
*/
-- vtu,pune follows vtu syllabus but numbered differently.

Insert into @@UnivList values (24067,54) --(24331,757),(24067,54)
insert into @@Course_List values --(LessonId,Title,Url,P1,P2,P3,P4,P5,DisplayOrder) 
--(0,'UNIT I: Introduction','https://mlxstorage.blob.core.windows.net/mec-v2/DS-L00-Introduction.mp4','','','','','',0),
--(0,'UNIT I: Abstract Data Types','https://mlxstorage.blob.core.windows.net/mec-v2/DS-L04-AbstractDataTypes.mp4','','','','','',0),
--(0,'UNIT I: Performance Analysis (Part I)','https://mlxstorage.blob.core.windows.net/mec-v2/DS-L05-PerformanceAnalysis-I.mp4','','','','','',0),
--(0,'UNIT I: Performance Analysis (Part II)','https://mlxstorage.blob.core.windows.net/mec-v2/DS-L06-PerformanceAnalysis-II.mp4','','','','','',0),
--(0,'UNIT II: Stacks (Array Implementation)','https://mlxstorage.blob.core.windows.net/mec-v2/DS-L13-Stacks%20(Array%20Implementation).mp4','','','','','',24)
--(0,'UNIT III: Queues using Arrays','http://mlxstorage.blob.core.windows.net/mec-v2/DS-L15%20Queues%20using%20Arrays.mp4','','','','','',31),
--(0,'UNIT II: Stacks using Linked List','http://mlxstorage.blob.core.windows.net/mec-v2/DS-L14-LinkedList-Stacks.mp4','','','','','',25),
--(0,'UNIT II: Queues using Linked List','https://mlxstorage.blob.core.windows.net/mec-v2/DS-L16-LinkedList-Queues.mp4','','','','','',25)
--(0,'UNIT V: Trees 1','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L17%20Trees%201.mp4','','','','','',50),
--(0,'UNIT V: Trees 2','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L18%20Trees%202.mp4','','','','','',50),
--(0,'UNIT V: Trees 3','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L19%20Trees%203.mp4','','','','','',50),
--(0,'UNIT V: Trees 4','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L20%20Trees%204.mp4','','','','','',50),
--(0,'UNIT V: Trees 5','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L21%20Trees%205.mp4','','','','','',50)
--(0,'UNIT II: Balanced Search Trees','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L22%20Balanced%20Search%20Trees.mp4','','','','','',25),
--(0,'UNIT II: Introduction to AVL trees','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L23%20Introduction%20to%20AVL%20Trees.mp4','','','','','',25)
--(0,'UNIT II: Deletion in AVL Trees','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L24%20Deletion%20in%20AVL%20Trees.mp4','','','','','',28)
--(0,'UNIT V: Deletion in AVL Trees','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L24%20Deletion%20in%20AVL%20Trees.mp4','','','','','',52)
--(0,'UNIT II: Hash Tables 1','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L25%20Hash%20Tables%201.mp4','','','','','',29),
--(0,'UNIT II: Hash Tables 2','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L26%20Hash%20Tables%202.mp4','','','','','',29),
--(0,'UNIT II: Hash Tables 3','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L27%20Hash%20Tables%203.mp4','','','','','',29),
--(0,'UNIT II: Hash Tables 4','http://mlxstorage.blob.core.windows.net/mec-v2/DS_L28%20Hash%20Tables%204.mp4','','','','','',29)
(0,'UNIT III: Graphs Introduction','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L29%20Graphs%20Introduction.mp4','','','','','',35),
(0,'UNIT III: Graphs Implementation','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L30%20Graphs%20Implementation.mp4','','','','','',35),
(0,'UNIT III: Breadth First Search on Graphs','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L31%20Breadth%20First%20Search%20on%20Graphs.mp4','','','','','',35),
(0,'UNIT III: Breadth First Search Graphs Applications','https://mlxstorage.blob.core.windows.net/mec-v2/DS_L32%20Breadth%20First%20Search%20Graphs%20Applications.mp4','','','','','',35)

set @rootcourseid=(select RootCourseID from MSLCatalog.RootCourse where Name=@CourseName)
select @rootcourseid

set @New_totalcnt = (select count(*) from  @@UnivList)
set @New_id = 1

--- Loop thru base courses, Read course, Populate new course, Delete old course
while @New_id <= @New_totalcnt
begin
set @Exist_OrgId= (select univorgid from (select row_number() over (order by Rand() desc) as Rno,* from @@UnivList) T where T.Rno = @New_id)
set @Exist_BaseCollegeId= (select offerid from (select row_number() over (order by Rand() desc) as Rno,* from @@UnivList) T where T.Rno = @New_id)

--insert into @@New_Course_List values (@courseid,@Exist_BaseCollegeId,@Exist_OrgId)

-- Use Existing course OR
set @courseid_new = 
(select ProductID from MSLCatalog.Product where ProductID in 
(select ProductID from MSLCatalog.OfferProduct where OfferID in (select OfferID from MSLCatalog.Offer where OfferID=@Exist_BaseCollegeId)) 
and productname like '%Data Structures%')

-- create master course first
/*
exec mslcatalog.spCreateMasterCourse @CourseName, @Exist_OrgId, @Exist_BaseCollegeId, NULL, @courseid_new out
select @courseid_new
print @courseid_new
insert into MSLCatalog.RootCourseProduct values (@rootcourseid,@courseid_new,SYSDATETIME())
update MSLCatalog.Product set courseimage=@CourseIcon where ProductID in (select CourseID from MSLCatalog.Course where MasterCourseID=@courseid_new or courseid=@courseid_new)

DECLARE @OfferName VARCHAR(1024)
Declare @subs CURSOR
SET @subs = CURSOR FOR SELECT OrganizationID, offerId From MSLCatalog.Subscription
Open @subs
Fetch NEXT FROM @subs INTO @OrgId, @OfferName
WHILE @@FETCH_STATUS = 0
BEGIN
set @CNOfferID = (select OfferID from MSLCatalog.Offer where OfferID=@OfferName)
set @CNOfferName = (select OfferName from MSLCatalog.Offer where OfferID=@OfferName)
if (@OrgId = @Exist_OrgId and @CNOfferID != @Exist_BaseCollegeId)
begin
--select @CourseName,@Exist_OrgId,null,@CNOfferName,@courseid_new
exec mslcatalog.spCreateAuxiliaryCourse  @CourseName,@Exist_OrgId,null,@CNOfferName,@courseid_new
end
Fetch NEXT FROM @subs INTO @OrgId, @OfferName
END
ClOSE @subs
DEALLOCATE @subs
*/

update MSLCatalog.Product set courseimage=@CourseIcon where ProductID in (select CourseID from MSLCatalog.Course where MasterCourseID=@courseid_new or courseid=@courseid_new)
-- Read current course items 
select * from @@Course_List

-- Populate new course contents
set @totalcnt = (select count (*) from @@Course_List)
set @id = 1
while @id <= @totalcnt
begin
set @item1 = (select Title from (select row_number() over (order by Rand() desc) as Rno,* from @@Course_List) T where T.Rno = @id)
set @item2 = (select url from (select row_number() over (order by Rand() desc) as Rno,* from @@Course_List) T where T.Rno = @id)
set @P1 = (select P1 from (select row_number() over (order by Rand() desc) as Rno,* from @@Course_List) T where T.Rno = @id)
set @P2 = (select P2  from (select row_number() over (order by Rand() desc) as Rno,* from @@Course_List) T where T.Rno = @id)
set @P3 = (select P3  from (select row_number() over (order by Rand() desc) as Rno,* from @@Course_List) T where T.Rno = @id)
set @P4 = (select P4  from (select row_number() over (order by Rand() desc) as Rno,* from @@Course_List) T where T.Rno = @id)
set @P5 = (select P5  from (select row_number() over (order by Rand() desc) as Rno,* from @@Course_List) T where T.Rno = @id)
set @DOrder = (select DisplayOrder from (select row_number() over (order by Rand() desc) as Rno,* from @@Course_List) T where T.Rno = @id)

--select @item1 as item, @item2 as url
INSERT INTO [MSLCatalog].[Lesson] ([AuthorId],[Title],[Description],[Url],[AuxPptUrl],[AuxVideoUrl],[AuxWordUrl],[AuxZipUrl],[AuxPdfUrl]) VALUES (@userid,@item1,'',@item2,@P1,@P2,@P3,@P4,@P5)
set @itemid = SCOPE_IDENTITY()
INSERT INTO [MSLCatalog].[CourseItems] ([CourseId],[ItemId],[DisplayOrder],[IsKC],[IsPublished]) VALUES (@courseid_new,@itemid,@DOrder,0,1)

set @id = @id + 1;
end

set @New_id+=1
end

-- https fix
update mslcatalog.Lesson set url = replace(url, 'http://','https://') where url like '%http://%'

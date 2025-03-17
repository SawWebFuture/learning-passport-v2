declare @courseid int
set @courseid = 4


insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson #5: Operators and Expressions' , 'https://onedrive.live.com/embed?cid=C713172B0AA04045&amp;resid=C713172B0AA04045%21340&amp;authkey=AFRHTaYG3x_nhsA&amp;em=2')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 
 
insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Unit I: Goals' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-INTRO-goals.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Unit I: History' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-INTRO-history.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Unit I: Intern-layer communication' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-INTRO-Inter-layer-communication.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Unit I: Motivation' , 'https://mlxstorage.blob.core.windows.net/mec-v2/CN-INTRO-Motivation.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 1: Introduction (Part 1)' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M01%20Introduction.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 2: Introduction (Part 2)' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M02 Introduction.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 3: Analysis of Algorithms - Efficiency Part 1' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M03 Analysis_of_Algorithms_Measuring_efficiency_Part_1.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 4: Analysis of Algorithms - Efficiency Part 2' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M04%20Analysis_of_Algorithms_Measuring_efficiency_Part_2.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 5: Analysis of Algorithms - Orders of growth' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M05%20Analysis_of_Algorithms_Orders_of_growth_worst_best_avg-case_complexity.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 6: Measuring complexity - O,Omega,Theta' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M06%20Measuring_complexity_Big-Oh_Omega_and_Theta.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 7: Comparing Functions; Basic Efficiency' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M07%20Comparing_Functions_Using_Limits_Basic_Efficiency_Classes.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 8: Analysis of Non-recursive Algorithms' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M08%20Analysis_of_Non-recursive_Algorithms.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 9: Analysis of Recursive Algorithms' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M09%20Analysis_of_Recursive_Algorithms.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 10: Brute Force Sequential Search' , 'https://mlxstorage.blob.core.windows.net/mec-v2/0000337.js')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 11: Brute Force Selection Sort' , 'https://mlxstorage.blob.core.windows.net/mec-v2/0000335.js')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 12: Brute Force Bubble Sort' , 'https://mlxstorage.blob.core.windows.net/mec-v2/0000336.js')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 13: Brute Force String Matching' , 'https://mlxstorage.blob.core.windows.net/mec-v2/0000338.js')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 14: Divide and Conquer Defective Coin' , 'https://mlxstorage.blob.core.windows.net/mec-v2/Divide%20and%20Conquer%20Defective%20Coin.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 15: Divide and Conquer Generic Method' , 'https://mlxstorage.blob.core.windows.net/mec-v2/Divide%20and%20Conquer%20Generic%20Method.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 16: Divide and Conquer - Defective Chess Board' , 'https://mlxstorage.blob.core.windows.net/mec-v2/Divide%20and%20Conquer%20-%20Defective%20Chess%20Board.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 17: Divide and Conquer - Binary Search' , 'https://mlxstorage.blob.core.windows.net/mec-v2/Divide%20and%20Conquer%20-%20Binary%20Search.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 18: Divide and Conquer - Merge Sort 1' , 'https://mlxstorage.blob.core.windows.net/mec-v2/Divide%20and%20Conquer%20-%20Merge%20Sort%201.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 19: Divide and Conquer - Merge Sort 2' , 'https://mlxstorage.blob.core.windows.net/mec-v2/Divide%20and%20Conquer%20-%20Merge%20Sort%202.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 20: Divide and Conquer - QuickSort I - Overview' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M20%20Divide%20and%20Conquer%20-%20QuickSort%20I%20-%20Overview.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 21: Divide and Conquer - QuickSort II - Algorithm' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M21%20Divide%20and%20Conquer%20-%20QuickSort%20II%20-%20Algorithm.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 22: Divide and Conquer- QuickSort III Analysis' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M22%20Divide%20and%20Conquer-%20QuickSort%20III%20Analysis.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 23: Greedy Algorithms – General Method Part 1' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M24%20Greedy%20Algorithms%20-%20General%20Method%20Part%201.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 24: Greedy Algorithms – General Method Part 2' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M25%20Greedy%20Algorithms%20-%20General%20Method%20Part%202.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 25: Greedy Algorithms  - Knapsack Part 1' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M26%20Greedy%20Algorithms%20%20-%20Knapsack%20Part%201.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 26: Greedy Algorithms  - Knapsack Part 2' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M27%20Greedy%20Algorithms%20%20-%20Knapsack%20Part%202.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 27: Greedy Algorithms Job Sequencing Part1 Algorithms' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M28%20Greedy_Algorithms_Job_Sequencing_Part1_Algorithms.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 28: Greedy Algorithms Job Sequencing Part2 Correctness Optimality' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M29%20Greedy_Algorithms_Job_Sequencing_Part2_Correctness_Optimality.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 29: Greedy Algorithms Job Sequencing Part3 Optimizations' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M30%20Greedy_Algorithms_Job_Sequencing_Part3_Optimizations.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 30: Min cost spanning trees Introduction' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M31%20Min_cost_spanning_trees_Introduction.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 31: Min Cost Spanning Trees Prims Algorithm' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M32%20Min_Cost_Spanning_Trees_Prims_Algorithm.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 32: Min Cost Spanning Trees Prims Algm Proof of Correctness' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M33%20Min_Cost_Spanning_Trees_Prims_Algm_Proof_of_Correctness.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 33: Min Cost Spanning Trees Kruskals Algorithm' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M34%20Min_Cost_Spanning_Trees_Kruskals_Algorithm.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 34: Single Source Shortest Paths Dijkstras Algorithm' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M35%20Single_Source_Shortest_Paths_Dijkstras_Algorithm.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 35: Intro to Dynamic Programming Part1' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M36%20Intro_to_Dynamic_Programming_Part1.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 36: Intro to Dynamic Programming Part2' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M37%20Intro_to_Dynamic_Programming_Part2.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 37: Warshalls Algorithm for Transitive Closure' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M38%20Warshalls_Algorithm_for_Transitive_Closure.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 38: Floyds Algorithm for Allpairs Shortest Paths' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M39%20Floyds_Algorithm_for_Allpairs_Shortest_Paths.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 39: Introduction to Decrease and Conquer' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M40%20Introduction_to_Decrease_and_Conquer.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 40: Insertion Sort' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M41%20Insertion_Sort.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 41: Depth First Search' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M42%20Depth_First_Search.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 42: Breadth First Search' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M43%20Breadth_First_Search.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 43: String Matching with RabinKarpAlgorithm' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M54%20String_Matching_Implemented_with_RabinKarpAlgorithm.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 44: Topological Sort Part1' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M44%20Topological_Sort_Part1.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 45: Topological Sort Part2' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M45%20Topological_Sort_Part2.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 46: Bellman Ford Algm single source shortest paths general weights' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M46%20Bellman_Ford_Algm_single_source.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 47: Introduction to lower bounds' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M47%20Introduction_to_lower_bounds.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 48: Lower Bounds using Decision Trees' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M48%20Lower_Bounds_using_Decision_Trees.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 49: Challenges of Numerical Algorithms Part1' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M49%20Challenges_of_Numerical_Algorithms_Part1.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 50: Challenges of Numerical Algorithms Part2' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M50%20Challenges_of_Numerical_Algorithms_Part2.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 51: Challenges of Numerical Algorithms Part3' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M51%20Challenges_of_Numerical_Algorithms_Part3.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 

insert into mslcatalog.lesson (Authorid, description, title, url) values(1,'', 'Lesson 52: P NP and NP completeness Introduction' , 'https://mlxstorage.blob.core.windows.net/mec-v2/M52%20P_NP_and_NP_completeness_Introduction.mp4')
 insert into mslcatalog.courseitems (courseid, itemid, displayorder, iskc, ispublished) values (@courseid, @@identity, @@identity, 0, 1) 


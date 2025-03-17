/*
This function is to get the list dates between given start date and end date including both of them.
*/
CREATE FUNCTION [MSLCatalog].[GetAllDatesBetweenTwoDates]
(
	@startDate DATE,
	@endDate DATE
)
RETURNS @returntable TABLE
(
	DateValue DATE
)
AS
BEGIN
	DECLARE @dateRange INT = DATEDIFF(DAY, @startDate, @endDate) + 1
	IF @dateRange IS NOT NULL
	BEGIN
		DECLARE @TableFor10 TABLE (n INT)

		INSERT INTO @TableFor10 -- 10
		SELECT 1 UNION ALL SELECT 1 UNION ALL SELECT 1 UNION ALL 
		SELECT 1 UNION ALL SELECT 1 UNION ALL SELECT 1 UNION ALL 
		SELECT 1 UNION ALL SELECT 1 UNION ALL SELECT 1 UNION ALL SELECT 1

		IF (@dateRange <= 10)
		BEGIN
			INSERT INTO @returntable
			SELECT  TOP (@dateRange)
			Date = DATEADD(DAY, ROW_NUMBER() OVER(ORDER BY n) - 1, @startDate)
			FROM @TableFor10 ORDER BY n
		END
		ELSE IF (@dateRange <= 100)
		BEGIN
			;WITH e2(n) AS (SELECT 1 FROM @TableFor10 CROSS JOIN @TableFor10 AS b) -- 10*10
			INSERT INTO @returntable
			SELECT  TOP (@dateRange)
			Date = DATEADD(DAY, ROW_NUMBER() OVER(ORDER BY n) - 1, @startDate)
			FROM e2 ORDER BY n
		END
		ELSE IF (@dateRange < 1000)
		BEGIN
			;WITH e2(n) AS (SELECT 1 FROM @TableFor10 CROSS JOIN @TableFor10 AS b), -- 10*10
			e3(n) AS (SELECT 1 FROM @TableFor10 CROSS JOIN e2) -- 10*100
			INSERT INTO @returntable
			SELECT  TOP (@dateRange)
			Date = DATEADD(DAY, ROW_NUMBER() OVER(ORDER BY n) - 1, @startDate)
			FROM e3 ORDER BY n
		END
		ELSE IF (@dateRange < 10000)
		BEGIN
			;WITH e2(n) AS (SELECT 1 FROM @TableFor10 CROSS JOIN @TableFor10 AS b), -- 10*10
			e3(n) AS (SELECT 1 FROM e2 CROSS JOIN e2 AS b) -- 100*100
			INSERT INTO @returntable
			SELECT  TOP (@dateRange)
			Date = DATEADD(DAY, ROW_NUMBER() OVER(ORDER BY n) - 1, @startDate)
			FROM e3 ORDER BY n
		END
	END
	RETURN
END

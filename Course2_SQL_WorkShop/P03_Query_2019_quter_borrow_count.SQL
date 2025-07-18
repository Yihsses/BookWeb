USE GSSWEB;

DECLARE @Year INT = 2019;
DECLARE @QuarterCount INT = 1;

-- 建立暫存結果表
IF OBJECT_ID('tempdb..#QuarterStats') IS NOT NULL
	DROP TABLE #QuarterStats;

CREATE TABLE #QuarterStats (
	Quarter VARCHAR(20)
   ,Cnt INT
);

WHILE @QuarterCount <= 4
BEGIN
DECLARE @StartMonth INT = (@QuarterCount - 1) * 3 + 1;
DECLARE @EndMonth INT = @QuarterCount * 3;
DECLARE @QuarterLabel VARCHAR(20) =
CAST(@Year AS VARCHAR) + '/' + RIGHT('0' + CAST(@StartMonth AS VARCHAR), 2)
+ '~' +
CAST(@Year AS VARCHAR) + '/' + RIGHT('0' + CAST(@EndMonth AS VARCHAR), 2);


INSERT INTO #QuarterStats
	SELECT
		@QuarterLabel
	   ,COUNT(*)
	FROM BOOK_LEND_RECORD AS BLR
	WHERE YEAR(LEND_DATE) = @Year
	AND MONTH(LEND_DATE) BETWEEN @StartMonth AND @EndMonth;

SET @QuarterCount = @QuarterCount + 1;
END

SELECT*
FROM #QuarterStats
ORDER BY Quarter;


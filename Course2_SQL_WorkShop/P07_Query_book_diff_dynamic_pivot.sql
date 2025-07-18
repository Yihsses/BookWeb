USE GSSWEB;
GO

DECLARE @columns NVARCHAR(MAX);
DECLARE @pivotColumns NVARCHAR(MAX);
DECLARE @query NVARCHAR(MAX);

--下面兩個SELECT可以更改成一個就好
SELECT
	@pivotColumns = STRING_AGG(QUOTENAME(LendYear), ',')
   ,@columns = STRING_AGG(
	QUOTENAME(LendYear) + ' AS ' + QUOTENAME('CNT' + CAST(LendYear AS VARCHAR)),
	','
	) WITHIN GROUP (ORDER BY LendYear)
FROM (SELECT DISTINCT
		YEAR(BLR.LEND_DATE) AS LendYear
	FROM BOOK_LEND_RECORD AS BLR
	WHERE YEAR(BLR.LEND_DATE) BETWEEN 1900 AND 3000) AS Years;


SET @query = N'
SELECT 
    ClassId,
    ClassName,
    ' + @columns + '
FROM
(
    SELECT
        BD.BOOK_CLASS_ID AS ClassId,
        BC.BOOK_CLASS_NAME AS ClassName,
        YEAR(BLR.LEND_DATE) AS LendYear
    FROM BOOK_LEND_RECORD AS BLR
    INNER JOIN BOOK_DATA AS BD ON BLR.BOOK_ID = BD.BOOK_ID
    INNER JOIN BOOK_CLASS AS BC ON BD.BOOK_CLASS_ID = BC.BOOK_CLASS_ID
    WHERE YEAR(BLR.LEND_DATE) BETWEEN 1900 AND 40000
) AS SourceData
PIVOT
(
    COUNT(LendYear)
    FOR LendYear IN (' + @pivotColumns + ')
) AS PivotResult
ORDER BY ClassId;';
--print @query 

EXEC sp_executesql @query;
--EXEC (@query)

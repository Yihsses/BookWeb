USE GSSWEB;

--DROP PROCEDURE IF EXISTS Query_Book_Record; 可能會發生權限遺失
GO -- 批次指令結束符號

ALTER PROCEDURE Query_Book_Record
--存放input變數
@BookClass NVARCHAR(MAX) ,
@SearchStartDate DATE,
@SearchEndDate DATE
--
AS
BEGIN 
	SET NOCOUNT ON;
	SELECT
		BC.BOOK_CLASS_ID AS BookClassId
	   ,BC.BOOK_CLASS_NAME AS BookClassName
	   ,BD.BOOK_ID AS BookId
	   ,BD.BOOK_NAME AS BookName
	   ,dbo.fnGetRocDate(BOOK_BOUGHT_DATE) AS BookBoughtDate
	FROM BOOK_CLASS AS BC
	INNER JOIN BOOK_DATA AS BD
		ON BC.BOOK_CLASS_ID = BD.BOOK_CLASS_ID
	WHERE BC.BOOK_CLASS_ID IN (
		SELECT LTRIM(RTRIM(value)) FROM STRING_SPLIT(@BookClass, ',') --字串分割並刪除左右空白 版本太久可能沒辦法用 要自己寫
	)
	AND BD.BOOK_BOUGHT_DATE BETWEEN @SearchStartDate AND @SearchEndDate 
	ORDER BY BC.BOOK_CLASS_ID, BC.BOOK_CLASS_NAME DESC
END;
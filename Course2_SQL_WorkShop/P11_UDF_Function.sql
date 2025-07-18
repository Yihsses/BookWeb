USE GSSWEB;
GO
CREATE FUNCTION fnGetRocDate (@date DATE)
RETURNS CHAR(9)
AS
BEGIN
	DECLARE @YYYY AS INT
		   ,@mm AS VARCHAR(2)
		   ,@dd AS VARCHAR(2)
		   ,@CYY AS VARCHAR(3)
	SELECT
		@YYYY = YEAR(@date)
	SELECT
		@CYY = RIGHT('0' + CONVERT(VARCHAR(3), @YYYY - 1911), 3)
	SELECT
		@mm = RIGHT('0' + CONVERT(VARCHAR(2), MONTH(@date)), 2)
	SELECT
		@dd = RIGHT('0' + CONVERT(VARCHAR(2), DAY(@date)), 2)

	RETURN @CYY + '/' + @mm + '/' + @dd --民國年可能會出現負數 要處理
END;


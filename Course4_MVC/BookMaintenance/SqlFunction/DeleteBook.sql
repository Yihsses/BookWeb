ALTER PROCEDURE  dbo.sp_DeleteBookData
    @BookId NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- 先刪除書籍
        DELETE FROM BOOK_DATA
        WHERE BOOK_ID = @BookId;

        --再刪除借閱紀錄  
        --DELETE FROM BOOK_LEND_RECORD
        --WHERE BOOK_ID = @BookId;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
    END CATCH
END

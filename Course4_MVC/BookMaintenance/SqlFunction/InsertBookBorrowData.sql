ALTER PROCEDURE dbo.InsertLendRecord
    @BookId NVARCHAR(50),
    @KeeperId NVARCHAR(50),
    @LendDate DATETIME
AS
BEGIN
    SET NOCOUNT ON; --關閉回傳影響到的資料列之筆數
    BEGIN TRY
        BEGIN TRANSACTION;
        INSERT INTO BOOK_LEND_RECORD
        (
            BOOK_ID, KEEPER_ID, LEND_DATE,
            CRE_DATE, CRE_USR, MOD_DATE, MOD_USR
        )
        VALUES
        (
            @BookId, @KeeperId, @LendDate,
            GETDATE(), 'SA', GETDATE(), 'SA'
        );
        COMMIT TRANSACTION;
    END TRY

    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
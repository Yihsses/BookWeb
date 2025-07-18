USE GSSWEB;
GO
--¦WºÙ¤@­P
alter PROCEDURE dbo.sp_InsertBookData
    @BookName NVARCHAR(200),
    @BookAuthor NVARCHAR(30),
    @BookPublisher NVARCHAR(50),
    @BookNote NVARCHAR(1200),
    @BookBoughtDate DATETIME,
    @BookClassId NVARCHAR(50)
	AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO BOOK_DATA (
            [BOOK_NAME],
            [BOOK_AUTHOR],
            [BOOK_PUBLISHER],
            [BOOK_NOTE],
            [BOOK_BOUGHT_DATE],
            [BOOK_CLASS_ID],
            [BOOK_STATUS],
            [BOOK_KEEPER],
            [CREATE_DATE],
            [MODIFY_DATE]
			)
        VALUES (
            @BookName,
            @BookAuthor,
            @BookPublisher,
            @BookNote,
            @BookBoughtDate,
            @BookClassId,
            'A',
            '',
            GETDATE(),
            GETDATE()
        );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW; 
    END CATCH
END
GO
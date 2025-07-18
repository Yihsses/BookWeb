USE GSSWEB;

EXEC dbo.sp_InsertBookData
     N'測試書籍',
    @BookAuthor = N'林小明',
    @BookPublisher = N'明日出版社',
    @BookNote = N'這是一本關於 SQL 的入門書籍',
    @BookBoughtDate = '2024-07-01',
    @BookClassId = 'A001'
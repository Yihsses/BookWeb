USE GSSWEB;
EXEC Query_Book_Record
    @BookClass = 'EIS,MG',
    @SearchStartDate = '1990-01-01',
    @SearchEndDate = '2005-12-31';
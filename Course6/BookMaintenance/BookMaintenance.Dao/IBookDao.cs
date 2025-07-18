using BookMaintenance.Models;
using System.Data;

namespace BookMaintenance.Dao
{
    public interface IBookDao
    {
        bool UpdataBookData(UpdataBookDataArg updataBookDataArg);
        bool DeleteBookData(string BookId);
        DataTable GetBookBorrowStatus();
        DataTable GetBookClassData();
        List<Book> GetLendRecord(string BookId);
        void InsertBookData(BookInsertArg bookInsertArg);
        bool IsBookExists(string BookId);
        List<Book> QueryBookDetail(BookSearchArg booksearcharg);
        UpdataBookDataArg QueryBookDetail(string BookId);
        string GetOriginalBookStatus(string BookId);
    }
}
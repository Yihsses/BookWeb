using BookMaintenance.Models;

namespace BookMaintenance.Dao
{
    public interface IDropDownDao
    {
        List<Book> GetBookBorrowStatusData();
        List<Book> GetBookClassData();
        List<Book> GetBorrowerData();
    }
}
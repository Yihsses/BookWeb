
using System.Collections.Generic;
using System.Data;
using System.Net;
using BookMaintenance.Models; 
namespace BookMaintenance.Service
{
    public class BookService
    {
        public DataTable GetBookClassData()
        {
            try
            {
                BookMaintenance.Dao.IBookDao bookDao = new BookMaintenance.Dao.BookDao();
                return bookDao.GetBookClassData();
            }
            catch(Exception)
            {
                throw; 
            }

        }

        public DataTable GetBookBorrowStatus()
        {
            try
            {
                BookMaintenance.Dao.IBookDao bookDao = new BookMaintenance.Dao.BookDao();
                return bookDao.GetBookBorrowStatus();
            }
            catch (Exception)
            {
                throw;
            }

        }
        public List<Book> QueryBookDetail(BookSearchArg booksearcharg)
        {
            try
            {
                BookMaintenance.Dao.IBookDao bookDao = new BookMaintenance.Dao.BookDao();
                return bookDao.QueryBookDetail(booksearcharg);
            }
            catch(Exception)
            {
                throw;
            }
        }
        public UpdataBookDataArg QueryBookDetail(string BookId)
        {
            try
            {
                BookMaintenance.Dao.IBookDao bookDao = new BookMaintenance.Dao.BookDao();
                return bookDao.QueryBookDetail(BookId);
            }
            catch (Exception)
            {
                throw; 
            }
        }


        public void InsertBookData(BookInsertArg bookInsertArg)
        {
            try
            {
                BookMaintenance.Dao.IBookDao bookDao = new BookMaintenance.Dao.BookDao();
                bookDao.InsertBookData(bookInsertArg);
            }
            catch(Exception)
            {
                throw; 
            }
        }
        public bool UpdataBookData(UpdataBookDataArg updataBookDataArg)
        {
            try
            {
                BookMaintenance.Dao.IBookDao bookDao = new BookMaintenance.Dao.BookDao();
                updataBookDataArg.OriginalBookStatus = bookDao.GetOriginalBookStatus(updataBookDataArg.BookId);
                return bookDao.UpdataBookData(updataBookDataArg);
            }
            catch(Exception)
            {
                throw; 
            }
        }
        public bool DeleteBookData(string BookId)
        {
            try
            {
                BookMaintenance.Dao.IBookDao bookDao = new BookMaintenance.Dao.BookDao();
                return bookDao.DeleteBookData(BookId);
            }
            catch
            {
                throw; 
            }
        }
        public List<Book> GetLendRecord(string BookId)
        {
            try
            {
                BookMaintenance.Dao.IBookDao bookDao = new BookMaintenance.Dao.BookDao();
                return bookDao.GetLendRecord(BookId); 
            }
            catch
            {
                throw; 
            }

        }
    }
}

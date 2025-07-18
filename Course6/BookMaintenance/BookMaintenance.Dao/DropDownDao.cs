using BookMaintenance.Common;
using BookMaintenance.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BookMaintenance.Dao
{
    public class DropDownDao : IDropDownDao
    {
        private ISqlHelper SqlHelper = new SqlHelper();
        public List<Book> GetBookClassData()
        {
            try
            {
                DataTable dt = new DataTable();
                            BookMaintenance.Dao.IBookDao bookDao = new BookMaintenance.Dao.BookDao();
                            List<Book> books = new List<Book>();
                            dt = bookDao.GetBookClassData();

                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                books.Add(new Book
                                {
                                    BookClassName = dt.Rows[i]["BOOK_CLASS_NAME"].ToString(),
                                    BookClassValue = dt.Rows[i]["BOOK_CLASS_ID"].ToString()
                                });
                            }
                            return books;
            }
            catch (Exception)
            {
                throw; 
            }
            
        }
        public List<Book> GetBorrowerData()
        {
            try
            {
                DataTable dt = new DataTable();
                            BookMaintenance.Dao.IMemberDao memberdao = new BookMaintenance.Dao.MemberDao();
                            dt = memberdao.GetMemberData();
                            List<Book> books = new List<Book>();
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                string Text = string.Format("{0}-{1}-{2}"
                                                , dt.Rows[i]["USER_ID"].ToString(), dt.Rows[i]["USER_ENAME"].ToString()
                                                , dt.Rows[i]["USER_CNAME"].ToString());
                                books.Add(new Book
                                {
                                    KeeperName = Text,
                                    KeeperID = dt.Rows[i]["USER_ID"].ToString()
                                });
                            }
                            return books;
            }
            catch (Exception)
            {
                throw; 
            }
            
        }
        public List<Book> GetBookBorrowStatusData()
        {
            try
            {
                 DataTable dt = new DataTable();
                            List<Book> books = new List<Book>();
                            BookMaintenance.Dao.IBookDao bookDao = new BookMaintenance.Dao.BookDao();
                            dt = bookDao.GetBookBorrowStatus();

                            string data = "";
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                books.Add(new Book
                                {
                                    BorrowCodeName = dt.Rows[i]["CODE_NAME"].ToString(),
                                    BorrowCodeId = dt.Rows[i]["CODE_ID"].ToString()
                                });
                            }
                            return books;
            }
            catch (Exception)
            {
                throw; 
            }
           
        }
    }
}

using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BookMaintenance.Models
{
    public class DropDownService
    {
        public  List<Book>  GetBookClassData()
        {
            DataTable dt = new DataTable();
            BookService bookService = new BookService();
            List<Book> books = new List<Book>() ;
            dt = bookService.GetBookClassData();

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                books.Add(new Book
                {
                    BookClassName = dt.Rows[i]["BOOK_CLASS_NAME"].ToString() ,
                    BookClassValue = dt.Rows[i]["BOOK_CLASS_ID"].ToString()
                });  
            }
            return books;
        }
        public List<Book> GetBorrowerData()
        {
            DataTable dt = new DataTable();
            MemberService memberService = new MemberService();
            dt = memberService.GetMemberData();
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
        public List<Book> GetBookBorrowStatusData()
        {
            DataTable dt = new DataTable();
            MemberService memberService = new MemberService();
            dt = memberService.GetMemberData();
            List<Book> books = new List<Book>();
            BookService bookService = new BookService (); 
            dt = bookService.GetBookBorrowStatus();

            string data = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                books.Add(new Book
                {
                    BorrowCodeName = dt.Rows[i]["CODE_NAME"].ToString() ,
                    BorrowCodeId = dt.Rows[i]["CODE_ID"].ToString()
                });
            }
            return books;
        }
    }
}

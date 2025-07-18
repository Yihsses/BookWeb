using BookMaintenance.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace BookMaintenance.Dao
{
    public class MockDropDownDao : IDropDownDao
    {
        private string rootCodeDataFilePath = @"..\Data\";
        public List<Book> GetBookBorrowStatusData()
        {
            try
            {
                string bookClassFilePath = rootCodeDataFilePath + "BOOK_CODE.txt";

                            var lines = File.ReadAllLines(bookClassFilePath);
                            List<Book> books = new List<Book>();
                            string splitChar = "\t";

                            foreach (var item in lines)
                            {
                                if(item.Split(splitChar.ToCharArray())[0] == "BOOK_STATUS")
                                {
                                    books.Add(new Book
                                    {
                                        BorrowCodeName = item.Split(splitChar.ToCharArray())[3],
                                        BorrowCodeId = item.Split(splitChar.ToCharArray())[1]
                                    });
                                }
                            }
                            return books;
            }
            catch(Exception)
            {
                throw;
            }
            
        }
        public List<Book> GetBookClassData()
        {
            try
            {
            string bookClassFilePath = rootCodeDataFilePath + "BOOK_CLASS.txt";

                        var lines = File.ReadAllLines(bookClassFilePath);
                        List<Book> books = new List<Book>();
                        string splitChar = "\t";

                        foreach (var item in lines)
                        {

                                books.Add(new Book
                                {
                                    BookClassName = item.Split(splitChar.ToCharArray())[1],
                                    BookClassValue = item.Split(splitChar.ToCharArray())[0]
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
                string bookClassFilePath = rootCodeDataFilePath + "MEMBER_M.txt";

                            var lines = File.ReadAllLines(bookClassFilePath);
                            List<Book> books = new List<Book>();
                            string splitChar = "\t";

                            foreach (var item in lines)
                            {

                                    string Text = string.Format("{0}-{1}-{2}"
                                                , item.Split(splitChar.ToCharArray())[0], item.Split(splitChar.ToCharArray())[1]
                                                , item.Split(splitChar.ToCharArray())[2]);
                                    books.Add(new Book
                                    {
                                        KeeperName = Text,
                                        KeeperID = item.Split(splitChar.ToCharArray())[0]
                                    });
                
                            }
                            return books;
            }
            catch(Exception)
            {
                throw;
            }
            
        }
    }
}

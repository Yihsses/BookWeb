using BookMaintenance.Models;

namespace BookMaintenance.Test
{
    [TestClass]
    public sealed class Test1
    {

        [TestMethod]
        public void TestCURD()
        {
            BookMaintenance.Dao.IBookDao bookDao = new BookMaintenance.Dao.BookDao();
            BookMaintenance.Models.BookInsertArg bookInsertArg = new Models.BookInsertArg();
            BookMaintenance.Models.BookSearchArg bookSearchArg = new Models.BookSearchArg();

            bookInsertArg.Publisher = "Test231";
            bookInsertArg.BuyDate = "2025/07/01";
            bookInsertArg.BookName = "TESTETEST321123";
            bookInsertArg.BookClassName = "MK";
            bookInsertArg.BookAuthor = "林益賢";
            bookInsertArg.BookNote = "fasjfkls;aixzmviaf";

            bookDao.InsertBookData(bookInsertArg);

            bookSearchArg.BookName = "TESTETEST321123";

            List<Models.Book> books = new List<Models.Book>();
            books = bookDao.QueryBookDetail(bookSearchArg);
            Assert.AreEqual(books[0].BookName, "TESTETEST321123");
            string BookId = books[0].BookId;

            Models.UpdataBookDataArg updataBookDataArg = new Models.UpdataBookDataArg();
            updataBookDataArg.BookId = BookId;
            updataBookDataArg.BookName = "海綿寶寶";
            updataBookDataArg.BookAuthor = "賢益林";
            updataBookDataArg.Publisher = "opopopop";
            updataBookDataArg.BookClassName = "MK";
            updataBookDataArg.BuyDate = "2024/07/01";
            updataBookDataArg.BorrowStatus = "C"; //未被借出A
            updataBookDataArg.Borrower = "0001"; 

            bookSearchArg.BookName = "海綿寶寶";
            bookDao.UpdataBookData(updataBookDataArg);
            Assert.AreEqual(bookDao.QueryBookDetail(bookSearchArg)[0].BookId, "1");
            Assert.AreEqual(bookDao.QueryBookDetail(bookSearchArg)[0].BookName, "海綿寶寶");
            Assert.AreEqual(bookDao.QueryBookDetail(bookSearchArg)[0].BorrowStatus, "B");

            Assert.AreEqual(bookDao.DeleteBookData(books[0].BookId),false); //已借出不可刪除回傳false

            List<Book> lendrecords = new List<Book>();
            lendrecords = bookDao.GetLendRecord(BookId);
            Assert.AreEqual(lendrecords[0].KeeperID, "0001");

            updataBookDataArg.BorrowStatus = "A";
            updataBookDataArg.Borrower = "";
            bookDao.UpdataBookData(updataBookDataArg);

            Assert.AreEqual(bookDao.DeleteBookData(BookId), true);  //狀態為可借出可刪除回傳true


            Assert.AreEqual(bookDao.QueryBookDetail(books[0].BookId).BookId, null);
            Assert.AreEqual(bookDao.QueryBookDetail(books[0].BookId).BookName, null);
            Assert.AreEqual(bookDao.QueryBookDetail(books[0].BookId).BookAuthor, null);

            bookInsertArg.Publisher = "Test231";
            bookInsertArg.BuyDate = "2025/07/01";
            bookInsertArg.BookName = "TESTETEST321123";
            bookInsertArg.BookClassName = "MK";
            bookInsertArg.BookAuthor = "林益賢";
            bookInsertArg.BookNote = "fasjfkls;aixzmviaf";

            bookDao.InsertBookData(bookInsertArg);

            updataBookDataArg.BookId = BookId;
            updataBookDataArg.BookName = "海綿寶寶";
            updataBookDataArg.BookAuthor = "賢益林";
            updataBookDataArg.Publisher = "opopopop";
            updataBookDataArg.BookClassName = "MK";
            updataBookDataArg.BuyDate = "2024/07/01";
            updataBookDataArg.BorrowStatus = "U";//不可借出
            Assert.AreEqual(bookDao.DeleteBookData(books[0].BookId), true); 

        }
    }
}


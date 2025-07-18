using BookMaintenance.Models;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Reflection;
using System.Security.AccessControl;

namespace BookMaintenance.Controllers
{
    public class BookController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            DropDownService dropDownService = new DropDownService();
            ViewBag.BookClassItem = dropDownService.GetBookClassData();
            ViewBag.BorrowerItem = dropDownService.GetBorrowerData();
            ViewBag.BookBorrowStatusItem = dropDownService.GetBookBorrowStatusData();

            return View();
        }

        [HttpPost]
        public IActionResult Index(BookSearchArg booksearcharg)
        {
            DropDownService dropDownService = new DropDownService();

            ViewBag.BookClassItem = dropDownService.GetBookClassData();
            ViewBag.BorrowerItem = dropDownService.GetBorrowerData();
            ViewBag.BookBorrowStatusItem = dropDownService.GetBookBorrowStatusData();


                //-----------------查詢書本---------------------
                BookService bookservice = new BookService(); 
                var BookDetail = bookservice.QueryBookDetail(booksearcharg);
                ViewBag.SearchResult = BookDetail;

                return View();
                //----------------------------------------------------
            

            // Do search or other logic here

           // return View();
        }
        [HttpGet]
        public IActionResult InsertBook()
        {
            DropDownService dropDownService = new DropDownService();
            ViewBag.BookClassItem = dropDownService.GetBookClassData();

            return View();
        }
        [HttpPost]
        public IActionResult InsertBook(BookInsertArg bookInsertArg)
        {

            DropDownService dropDownService = new DropDownService();
            ViewBag.BookClassItem = dropDownService.GetBookClassData();

            if (ModelState.IsValid)   // 回傳原本的 View 和錯誤訊息
            {
                BookService bookService = new BookService();
                bookService.InsertBookData(bookInsertArg);
                ViewBag.SuccessMessage = "新增成功！";
            }
            else {
                return View(bookInsertArg);

            }
            return View();
        }

        [HttpGet]
        public IActionResult AlterBook(string BookId,bool ReadOnly)
        {

            AlterBookDataArg book = new AlterBookDataArg();
            DropDownService dropDownService = new DropDownService();
            BookService bookService = new BookService();

            book = bookService.QueryBookDetail(BookId);

            TempData["OriginalBookStatus"] = book.BorrowStatus; 
            ViewBag.BookClassItem = dropDownService.GetBookClassData();
            ViewBag.BorrowerItem = dropDownService.GetBorrowerData();
            ViewBag.BookBorrowStatusItem = dropDownService.GetBookBorrowStatusData();
            ViewBag.ReadOnly = ReadOnly; // 改成用type好一點

            book.BookNote = book.BookNote.Replace("<BR>", "\r\n"); 
            return View(book);
        }

        [HttpPost]
        public IActionResult AlterBook(AlterBookDataArg alterBookDataArg)
        {
      
            AlterBookDataArg book = new AlterBookDataArg();
            DropDownService dropDownService = new DropDownService();
            BookService bookService = new BookService();
            string OriginalBookStatus = TempData["OriginalBookStatus"].ToString(); 

            ViewBag.BookClassItem = dropDownService.GetBookClassData();
            ViewBag.BorrowerItem = dropDownService.GetBorrowerData();
            ViewBag.BookBorrowStatusItem = dropDownService.GetBookBorrowStatusData();
            ViewBag.ReadOnly = false; 

            if (ModelState.IsValid)
            {
                bookService.AlterBookData(alterBookDataArg, OriginalBookStatus);
                book = bookService.QueryBookDetail(alterBookDataArg.BookId);
                ViewBag.SuccessMessage = "修改成功";
                ViewBag.ReadOnly = false;
                return View(book);
            }
            else
            {
                TempData["OriginalBookStatus"] = TempData["OriginalBookStatus"]; 
                //var properties = alterBookDataArg.GetType().GetProperties();
                //foreach (var prop in properties)
                //{
                //    // 檢查是否為 string 並且可寫入
                //        prop.SetValue(alterBookDataArg, prop.GetValue(alterBookDataArg) ?? "");
                //}
                return View(alterBookDataArg);
            }
        }
        [HttpDelete]
        public IActionResult DeleteBook(string BookId)
        {
            BookService bookService = new BookService();
            if (bookService.DeleteBookData(BookId))
            {
                return StatusCode(200, "刪除成功");
            }
            else
            {
                return StatusCode(500, "刪除失敗 這本書被借走");
            }
        }

        [HttpGet]
        public IActionResult LendRecord(string BookId)
        {
            BookService bookService = new BookService();
            var LendRecord = bookService.GetLendRecord(BookId);
            ViewBag.SearchResult = LendRecord; 
            return View();
        }
        //public IActionResult BookDetail(string BookId)
        //{
        //    return View();

        //}
    }
}

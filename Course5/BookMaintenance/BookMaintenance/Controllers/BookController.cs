using BookMaintenance.Models;
using Microsoft.AspNetCore.Mvc;


namespace BookMaintenance.Controllers
{
    public class BookController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="booksearcharg"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult Index(BookSearchArg booksearcharg)
        {

            return View();
            //---------------------------------------------------
        }
        [HttpGet]
        public IActionResult InsertBook()
        {
            return View();
        }
        [HttpPost]
        public IActionResult InsertBook(BookInsertArg bookInsertArg)
        {
            return View();
        }

        [HttpGet]
        public IActionResult AlterBook(string BookId, string Type)
        {
            return View();
        }

        [HttpPost]
        public IActionResult AlterBook(AlterBookDataArg alterBookDataArg)
        {

            return View(alterBookDataArg);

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
                return StatusCode(404, "刪除失敗 這本書被借走"); //改用JSON回傳前端
            }
        }

        [HttpGet]
        public IActionResult LendRecord(string BookId)
        {
            return View();
        }

        [HttpGet]
        public IActionResult UpdataBookWindow()
        {
           return PartialView("~/Views/Book/AlterBook.cshtml"); ; 
        }

    }
}

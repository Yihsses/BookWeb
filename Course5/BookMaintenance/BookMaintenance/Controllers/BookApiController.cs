using BookMaintenance.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol;
using System.Text.Json;

namespace BookMaintenance.Controllers
{
    [Route("api/[controller]")] //book
    [ApiController]
    public class BookApiController : ControllerBase
    {
        [HttpPost]
        [Route("GetBookData")] //data
        public IActionResult GetBookData([FromBody] BookSearchArg request) //data
        {
            BookService bookservice = new BookService();
            var BookDetail = bookservice.QueryBookDetail(request);
            return Ok(BookDetail);
        }

        [HttpGet]
        [Route("GetBookData")]
        public IActionResult GetBookData(string BookId)
        {
            BookService bookService = new BookService();

            var BookDeatil = bookService.QueryBookDetail(BookId);

            if (BookDeatil.BookId == null)
            {
                return StatusCode(404, "查詢失敗沒有這本書");
            }

            return Ok(BookDeatil);
        }

        [HttpGet]
        [Route("GetMemberData")]
        public IActionResult GetMeberData() //todo 
        {
            DropDownService dropDownService = new DropDownService();
            var MemberDetail = dropDownService.GetBorrowerData();
            return Ok(MemberDetail);
        }
        [HttpGet]
        [Route("GetBorrowClassData")]
        public IActionResult GetBorrowClassData()
        {
            DropDownService dropDownService = new DropDownService();
            var BorrowClassStatus = dropDownService.GetBookBorrowStatusData();
            return Ok(BorrowClassStatus);
        }

        [HttpGet]
        [Route("GetBookClassData")]
        public IActionResult GetBookClassData()
        {
            DropDownService dropDownService = new DropDownService();
            var BorrowClassStatus = dropDownService.GetBookClassData();
            return Ok(BorrowClassStatus);
        }

        [HttpPost]
        [Route("InsertBook")]
        public IActionResult InsertBook([FromBody] BookInsertArg bookInsertArg)
        {
            BookService bookService = new BookService();
            try
            {
                bookService.InsertBookData(bookInsertArg);
                return Ok("新增成功");
            }
            catch
            {
                return StatusCode(500, "新增失敗");
            }
        }

        [HttpPost]
        [Route("UpdataBook")]
        public IActionResult UpdataBook([FromBody] AlterBookDataArg alterBookDataArg)
        {
            BookService bookService = new BookService();

            if (bookService.AlterBookData(alterBookDataArg))
            {
                return Ok("成功");
            }
            else
            {
                return StatusCode(500, "修改失敗書本已被刪除");
            }
        }

        [HttpGet]
        [Route("GetBookLendRecords")]
        public IActionResult GetBookLendRecords(string BookId)
        {
            BookService bookService = new BookService();
            var BookLendRecord = bookService.GetLendRecord(BookId);
            return Ok(BookLendRecord);
        }
        //to do
        [HttpGet]
        [Route("GetAllBookData")]
        public IActionResult GetAllBookData()
        {
            BookService bookService = new BookService();
            var Book = bookService.QueryBookDetail(new BookSearchArg());
            return Ok(Book);
        }

    }
}

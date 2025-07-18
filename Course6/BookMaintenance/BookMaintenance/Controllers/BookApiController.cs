using BookMaintenance.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol;
using System.Text.Json;

namespace BookMaintenance.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookApiController : ControllerBase
    {
        [HttpPost]
        [Route("GetBookData")]

        public IActionResult GetBookData([FromBody] BookSearchArg request)
        {
            try
            {
                BookMaintenance.Service.BookService bookservice = new Service.BookService();
                var BookDetail = bookservice.QueryBookDetail(request);
                if(BookDetail.Count > 0)
                {
                    return Ok(BookDetail);
                }
                else
                {
                    return StatusCode(404, "查詢失敗找不到任何東西");
                }
            }
            catch(Exception)
            {
                throw ;
            }
        }

        [HttpGet]
        [Route("GetBookData")]
        public IActionResult GetBookData(string BookId)
        {
            try
            {
                BookMaintenance.Service.BookService bookservice = new Service.BookService();
                var BookDeatil = bookservice.QueryBookDetail(BookId);
                if (BookDeatil.BookId == null)
                {
                    return StatusCode(404, "查詢失敗沒有這本書");
                }
                else
                {
                    return Ok(BookDeatil);
                }
            }
            catch
            {
                throw;
            }



        }
        [HttpGet]
        [Route("GetMemberData")]

        public IActionResult GetMeberDate()
        {
            try
            {
                BookMaintenance.Service.DropDownService dropDownService = new Service.DropDownService();
                var MemberDetail = dropDownService.GetBorrowerData();
                if(MemberDetail.Count > 0)
                {
                    return Ok(MemberDetail);
                }
                else
                {
                    return StatusCode(404, "查詢失敗找不到任何東西");
                }
            }
            catch (Exception)
            {
                throw;
            }

        }
        [HttpGet]
        [Route("GetBorrowClassData")]
        public IActionResult GetBorrowClassDate()
        {
            try
            {
                BookMaintenance.Service.DropDownService dropDownService = new Service.DropDownService();
                var BorrowClassStatus = dropDownService.GetBookBorrowStatusData();
                if(BorrowClassStatus.Count > 0)
                {
                    return Ok(BorrowClassStatus);
                }
                else
                {
                    return StatusCode(404, "查詢失敗找不到任何東西");
                }
            }
            catch (Exception)
            {
                throw;
            }

        }
        [HttpGet]
        [Route("GetBookClassData")]
        public IActionResult GetBookClassData()
        {
            try
            {
                BookMaintenance.Service.DropDownService dropDownService = new Service.DropDownService();
                var BorrowClassStatus = dropDownService.GetBookClassData();
                if(BorrowClassStatus.Count > 0)
                {
                    return Ok(BorrowClassStatus);
                }
                else
                {
                    return StatusCode(404, "查詢失敗找不到任何東西");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpPost]
        [Route("InsertBook")]
        public IActionResult InsertBook([FromBody] BookInsertArg bookInsertArg)
        {
            try
            {
                BookMaintenance.Service.BookService bookservice = new Service.BookService();
                bookservice.InsertBookData(bookInsertArg);
                return Ok("新增成功");
            }
            catch(Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("UpdataBook")]
        public IActionResult UpdataBook([FromBody] UpdataBookDataArg updataBookDataArg)
        {
            try
            {
                BookMaintenance.Service.BookService bookservice = new Service.BookService();
                if (bookservice.UpdataBookData(updataBookDataArg))
                {
                    return Ok("成功");
                }
                else
                {
                    return StatusCode(404, "修改失敗這本書可能被刪除");
                }
            }
            catch (Exception)
            {
                throw;
            }
            
        }

        [HttpGet]
        [Route("GetBookLendRecords")]
        public IActionResult GetBookLendRecords(string BookId)
        {
            try
            {
                BookMaintenance.Service.BookService bookservice = new Service.BookService();
                var BookLendRecord = bookservice.GetLendRecord(BookId);
                if(BookLendRecord.Count > 0)
                {
                    return Ok(BookLendRecord);
                }
                else
                {
                    return StatusCode(404, "查詢失敗找不到任何東西");
                }
            }
            catch (Exception) {
                throw; 
            }

        }
        //to do
        [HttpGet]
        [Route("GetAllBookData")]
        public IActionResult GetAllBookData()
        {
            try
            {
                BookMaintenance.Service.BookService bookservice = new Service.BookService();
                var Book = bookservice.QueryBookDetail(new BookSearchArg());
                if(Book.Count > 0)
                {
                    return Ok(Book);
                }
                else
                {
                    return StatusCode(404, "查詢失敗找不到任何東西");
                }
            }
            catch (Exception)
            {
                throw; 
            }
        }

    }
}

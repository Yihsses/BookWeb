using BookMaintenance.Models;
using BookMaintenance.Service;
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
            try
            {

                return View();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPost]
        public IActionResult Index(BookSearchArg booksearcharg)
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                throw;
            }

            //---------------------------------------------------
        }
        [HttpGet]
        public IActionResult InsertBook()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                throw;
            }

        }
        [HttpPost]
        public IActionResult InsertBook(BookInsertArg bookInsertArg)
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                throw;

            }

        }

        [HttpGet]
        public IActionResult UpdataBook(string BookId, string Type)
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                throw;

            }

        }

        [HttpPost]
        public IActionResult UpdataBook(UpdataBookDataArg updataBookDataArg)
        {
            try
            {
                return View(updataBookDataArg);
            }
            catch (Exception ex)
            {
                throw;

            }


        }
        [HttpDelete]
        public IActionResult DeleteBook(string BookId)
        {
            try
            {
                BookMaintenance.Service.BookService bookService = new BookService();
                if (bookService.DeleteBookData(BookId))
                {
                    return StatusCode(200, "刪除成功");
                }
                else
                {
                    return StatusCode(500, "刪除失敗 這本書被借走");
                }
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        [HttpGet]
        public IActionResult LendRecord(string BookId)
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                throw;
            }

        }
    }
}

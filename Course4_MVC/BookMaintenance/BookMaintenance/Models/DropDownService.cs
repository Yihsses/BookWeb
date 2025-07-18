using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;

namespace BookMaintenance.Models
{
    public class DropDownService
    {
        //把它組成tool class 方便日後使用
        //參數存進sql做查詢 
        public  List<SelectListItem>  GetBookClassData()
        {
            DataTable dt = new DataTable();
            //SqlHelper MySqldataBase = new SqlHelper();
            List<SelectListItem> SelectListTemp = new List<SelectListItem>();
            BookService bookService = new BookService();

            dt = bookService.GetBookClassData();
            foreach (DataRow row in dt.Rows)
            {
                SelectListTemp.Add(new SelectListItem
                {
                    Text = row["BOOK_CLASS_NAME"].ToString(),
                    Value = row["BOOK_CLASS_ID"].ToString()
                });
            }

            return SelectListTemp;
        }
        public  List<SelectListItem> GetBorrowerData()
        {
            DataTable dt = new DataTable();
            SqlHelper MySqldataBase = new SqlHelper();
            List<SelectListItem> SelectListTemp = new List<SelectListItem>();
            MemberService memberService = new MemberService();

            dt = memberService.GetMemberData();
            foreach (DataRow row in dt.Rows)
            {
                SelectListTemp.Add(new SelectListItem
                {
                    Text = string.Format("{0}-{1}-{2}",row["USER_ID"].ToString() , row["USER_ENAME"].ToString(), row["USER_CNAME"].ToString()),
                    Value = row["USER_ID"].ToString()
                });
            }
            return SelectListTemp;
        }
        public List<SelectListItem> GetBookBorrowStatusData()
        {
            DataTable dt = new DataTable();
            SqlHelper MySqldataBase = new SqlHelper();
            List<SelectListItem> SelectListTemp = new List<SelectListItem>();
            BookService bookService = new BookService();

            dt = bookService.GetBookBorrowStatus();
            foreach (DataRow row in dt.Rows)
            {
                SelectListTemp.Add(new SelectListItem
                {
                    Text = row["CODE_NAME"].ToString(),
                    Value = row["CODE_ID"].ToString()
                });
            }
            return SelectListTemp;
        }
    }
}

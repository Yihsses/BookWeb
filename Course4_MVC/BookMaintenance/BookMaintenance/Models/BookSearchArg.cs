using Microsoft.AspNetCore.Mvc.Rendering;
using NuGet.Protocol;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


namespace BookMaintenance.Models
{
    public class BookSearchArg
    {
        [DisplayName("書名")]

        public string? BookName { get; set; }

        [DisplayName("圖書類別")]
        public string? BookClassName { get; set; }

        [DisplayName("借閱人")]
        public string? Borrower { get; set; }

        [DisplayName("借閱狀態")]
        //[Required(ErrorMessage ="此欄位不可空白")]
        public string? BorrowStatus  { get; set; }


        [DisplayName("購買日期起訖")]

        //[Required(ErrorMessage = "開始日期必填")]
        public string? BuyStartDate { get; set; } 


        //[DisplayName("購買日期起訖")]
        //[Required(ErrorMessage = "結束日期必填")]
        public string? BuyEndDate { get; set; } 
    }
}

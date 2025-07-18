using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookMaintenance.Models
{
    public class UpdataBookDataArg : BaseBookArg
    {
        [DisplayName("借閱人")]
        public string? Borrower { get; set; }

        [DisplayName("借閱狀態")]
        [Required(ErrorMessage = "此欄位必填")]
        public string? BorrowStatus { get; set; }
        public string? OriginalBookStatus { get; set; }
    }
}

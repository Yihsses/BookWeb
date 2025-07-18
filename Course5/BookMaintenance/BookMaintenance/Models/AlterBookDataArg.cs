using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BookMaintenance.Models
{
    public class AlterBookDataArg : BaseBookArg
    {
        [DisplayName("借閱人")]
        public string? Borrower { get; set; }

        [DisplayName("借閱狀態")]
        [Required(ErrorMessage = "此欄位必填")]
        public string? BorrowStatus { get; set; }
        public string? OriginalBookStatus { get; set; }
    }
}

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BookMaintenance.Models
{
    public class BookLendRecordArg
    {
        [DisplayName("借閱日期")]
        [Required(ErrorMessage = "此欄位必填")]
        public string BookLendDate { get; set; }

        [DisplayName("借閱人員編號")]
        [Required(ErrorMessage = "此欄位必填")]
        public string BookLenderNumber { get; set; }

        [DisplayName("英文姓名")]
        [Required(ErrorMessage = "此欄位必填")]
        public string EName { get; set; }

        [DisplayName("中文姓名")]
        [Required(ErrorMessage = "此欄位必填")]
        public string CName { get; set; }
    }
}

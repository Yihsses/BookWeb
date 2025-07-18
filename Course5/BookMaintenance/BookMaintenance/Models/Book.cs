using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace BookMaintenance.Models
{
    public class Book
    {
        public string BookId { get; set; }
        public string BookClassName { get; set; }
        public string BookClassValue { get; set; }
        public string BookName { get; set; }
        public string BuyDate { get; set; }
        public string BorrowStatus { get; set; }
        public string BorrowerId { get; set; }
        public string Borrower { get; set; }
        public string Publisher { get; set; }
        public string BookAuthor { get; set; }
        public string BookNote { get; set; }
        public string KeeperID { get; set; }
        public string KeeperName { get; set; }
        public string LendDate { get; set; }
        public string BorrowerEName { get; set; }
        public string BorrowerCName { get; set; }
        public string BorrowCodeName { get; set; }
        public string BorrowCodeId { get; set; }
    }
}

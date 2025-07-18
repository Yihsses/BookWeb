using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookMaintenance.Common
{
    public class MockDataBase
    {
        public DataTable BOOKDATA { get; set; } = new DataTable("BOOK_DATA");
        public DataTable BOOK_LEND_RECORD { get; set; } = new DataTable("BOOK_LEND_RECORD");
        public DataTable BOOK_CLASS { get; set; } = new DataTable("BOOK_CLASS");
        public MockDataBase()
        {
            BOOKDATA.Columns.Add("BOOK_ID", typeof(int));
            BOOKDATA.Columns.Add("BOOK_NAME", typeof(string));
            BOOKDATA.Columns.Add("BOOK_CLASS_ID", typeof(string));
            BOOKDATA.Columns.Add("BOOK_AUTHOR", typeof(string));
            BOOKDATA.Columns.Add("BOOK_BOUGHT_DATE", typeof(DateTime));
            BOOKDATA.Columns.Add("BOOK_PUBLISHER", typeof(string));
            BOOKDATA.Columns.Add("BOOK_NOTE", typeof(string));
            BOOKDATA.Columns.Add("BOOK_STATUS", typeof(string));
            BOOKDATA.Columns.Add("BOOK_KEEPER", typeof(string));
            BOOKDATA.Columns.Add("BOOK_AMOUNT", typeof(int));
            BOOKDATA.Columns.Add("CREATE_DATE", typeof(DateTime));
            BOOKDATA.Columns.Add("CREATE_USER", typeof(string));
            BOOKDATA.Columns.Add("MODIFY_DATE", typeof(DateTime));
            BOOKDATA.Columns.Add("MODIFY_USER", typeof(string));

            BOOK_LEND_RECORD.Columns.Add("IDENTITY_FILED", typeof(int));
            BOOK_LEND_RECORD.Columns.Add("BOOK_ID", typeof(int));
            BOOK_LEND_RECORD.Columns.Add("KEEPER_ID", typeof(string));
            BOOK_LEND_RECORD.Columns.Add("LEND_DATE", typeof(DateTime));
            BOOK_LEND_RECORD.Columns.Add("CRE_DATE", typeof(DateTime));
            BOOK_LEND_RECORD.Columns.Add("CRE_USR", typeof(string));
            BOOK_LEND_RECORD.Columns.Add("MOD_DATE", typeof(DateTime));
            BOOK_LEND_RECORD.Columns.Add("MOD_USR", typeof(string));
            BOOK_LEND_RECORD.Columns.Add("USER_ENAME", typeof(string));
            BOOK_LEND_RECORD.Columns.Add("USER_CNAME", typeof(string));

        }
    }
}

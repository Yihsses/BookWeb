using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualStudio.Web.CodeGeneration.Utils;
using System.Collections.Generic;
using System.Data;
using System.Net;

namespace BookMaintenance.Models
{
    public class BookService
    {

        public DataTable GetBookClassData()
        {
            var parameters = new Dictionary<string, string>();

            string QueryBookClassSql = "";
            QueryBookClassSql = "SELECT DISTINCT * FROM BOOK_CLASS";
            return SqlHelper.Execution(QueryBookClassSql);

        }
        public DataTable GetBookBorrowStatus()
        {
            //var testData = "{\"result_code\":200, \"person\":{\"name\":\"John\", \"lastName\": \"Doe\"}}";
            string QueryBookClassSql = "SELECT * FROM BOOK_CODE WHERE[CODE_TYPE_DESC] = '書籍狀態'";
            return SqlHelper.Execution(QueryBookClassSql);

        }
        public AlterBookDataArg QueryBookDetail(string BookId)
        {
            string QueryBookClassSql = @"SELECT DISTINCT *  
                                          FROM BOOK_DATA AS BD 
                                          LEFT JOIN  BOOK_LEND_RECORD AS BLR 
                                          ON BLR.KEEPER_ID = BD.BOOK_KEEPER    
                                          LEFT JOIN MEMBER_M AS MM 
                                          ON MM.[USER_ID] = BLR.[KEEPER_ID]  
                                          INNER JOIN BOOK_CLASS AS BC  
                                          ON BC.[BOOK_CLASS_ID] = BD.[BOOK_CLASS_ID] 
                                          WHERE BD.BOOK_ID  = @BookId ";
            var parameters = new Dictionary<string, string>() { { "BookId", BookId } };


            DataTable Dt = SqlHelper.Execution(QueryBookClassSql, parameters);// can use  firstordefault
            AlterBookDataArg Book = new AlterBookDataArg();
            if (Dt.Rows.Count <= 0) return new AlterBookDataArg() ; 
            Book.BookId = BookId;
            Book.BookName = Dt.Rows[0]["BOOK_NAME"].ToString();
            Book.BookAuthor = Dt.Rows[0]["BOOK_AUTHOR"].ToString();
            Book.Publisher = Dt.Rows[0]["BOOK_PUBLISHER"].ToString();
            Book.BookNote = Dt.Rows[0]["BOOK_NOTE"].ToString();
            Book.BuyDate = Convert.ToDateTime(Dt.Rows[0]["BOOK_BOUGHT_DATE"]).ToString("yyyy-MM-dd");
            Book.BookClassName = Dt.Rows[0]["BOOK_CLASS_ID"].ToString();
            Book.BorrowStatus = Dt.Rows[0]["BOOK_STATUS"].ToString();
            Book.Borrower = Dt.Rows[0]["KEEPER_ID"].ToString();

            return Book;
        }


        public List<Book> QueryBookDetail(BookSearchArg booksearcharg)
        {
            string QueryBookClassSql = @"SELECT *
                                        FROM dbo.fn_BookDetail(@BorrowerId, @BookName,
                                        @BookClass, @BookStatus, @BuyStartDate, @BuyEndDate)
                                        ORDER BY [購書日期] DESC";
            //判斷組字串 判斷日期
            //
            string BuyStartDate = booksearcharg.BuyStartDate.IsNullOrEmpty() ? "1800/1/1" : booksearcharg.BuyStartDate;
            string BuyEndDate = booksearcharg.BuyStartDate.IsNullOrEmpty() ? "4000/1/1" : booksearcharg.BuyEndDate;

            var parameters = new Dictionary<string, string> {
                           { "BorrowerId", booksearcharg.Borrower ?? "" } //如果是null就強制轉成""
                          ,{ "BookName",booksearcharg.BookName ?? ""}
                          ,{ "BookClass" , booksearcharg.BookClassName ?? ""}
                          ,{"BookStatus",booksearcharg.BorrowStatus ?? ""}
                          ,{ "BuyStartDate",BuyStartDate?? "" }
                          ,{ "BuyEndDate" , BuyEndDate?? ""}
                             };

            DataTable dt = SqlHelper.Execution(QueryBookClassSql, parameters);
            List<Book> Result = new List<Book>();

            foreach (DataRow row in dt.Rows)
            {
                Result.Add(new Book
                {
                    //欄位改用英文
                    BookClassName = row["書籍類別"].ToString(),
                    BookId = row["書籍ID"].ToString(),
                    BookName = row["書名"].ToString(),
                    BuyDate = row["購書日期"].ToString(),
                    BorrowStatus = row["狀態"].ToString(),
                    Borrower = row["借閱人"].ToString(),
                });
            }
            return Result;
        }
        public void InsertBookData(BookInsertArg bookInsertArg)
        {
            var parameters = new Dictionary<string, string>()
                                {
                                    {"BookName",bookInsertArg.BookName }
                                    ,{"BookAuthor",bookInsertArg.BookAuthor }
                                    ,{ "BookPublisher",bookInsertArg.Publisher}
                                    ,{ "BookNote",bookInsertArg.BookNote}
                                    ,{ "BookBoughtDate",bookInsertArg.BuyDate}
                                    ,{ "bookClassId" , bookInsertArg.BookClassName}
                                };
            string InsertBookDataSql = @"INSERT INTO BOOK_DATA (
                                                    [BOOK_NAME],[BOOK_AUTHOR],
                                                    [BOOK_PUBLISHER],[BOOK_NOTE],
                                                    [BOOK_BOUGHT_DATE],[BOOK_CLASS_ID],
                                                    [BOOK_STATUS],[BOOK_KEEPER],
                                                    [CREATE_DATE],[MODIFY_DATE],
                                                    [CREATE_USER],[MODIFY_USER]
			                                        )
                                                VALUES (
                                                    @BookName,@BookAuthor,
                                                    @BookPublisher,@BookNote,
                                                    @BookBoughtDate, @BookClassId,
                                                    'A','',
                                                    GETDATE(),GETDATE(),
                                                    'yixian','yixian'
                                                );";
            SqlHelper.Execution(InsertBookDataSql, parameters, true);
        }
        public bool IsBookExists(string BookId)
        {
            string sql = "SELECT * FROM BOOK_DATA WHERE [BOOK_ID] = @BookId ";
            var parameters = new Dictionary<string, string>() { { "BookId", BookId } }; 
            DataTable dt = SqlHelper.Execution(sql, parameters); 
            if(dt.Rows.Count > 0)
            {
                return true;
            }
            else
            {
                return false; 
            }
        }
        public bool AlterBookData(AlterBookDataArg alterBookDataArg)
        {
            if (!IsBookExists(alterBookDataArg.BookId))
            {
                return false; 
            }
            var parameters = new Dictionary<string, string>()
                                {
                                     {"BookName",alterBookDataArg.BookName ?? "" }
                                    ,{"BookAuthor",alterBookDataArg.BookAuthor ?? "" }
                                    ,{ "BookPublisher",alterBookDataArg.Publisher ?? ""}
                                    ,{ "BookNote",alterBookDataArg.BookNote ?? ""}
                                    ,{ "BookBoughtDate",alterBookDataArg.BuyDate ?? ""}
                                    ,{ "BookClassId" , alterBookDataArg.BookClassName ?? ""}
                                    ,{ "BookKeeper" ,alterBookDataArg.Borrower ?? ""}
                                    ,{ "BookId" , alterBookDataArg.BookId ?? ""}
                                    ,{ "BookStatus" , alterBookDataArg.BorrowStatus}
                                };
            string AlterBookData = @"UPDATE BOOK_DATA
                                            SET 
                                                [BOOK_AUTHOR]      = @BookAuthor,
                                                [BOOK_CLASS_ID]    = @BookClassId,
                                                [BOOK_NAME]        = @BookName,
                                                [BOOK_NOTE]        = @BookNote,
                                                [BOOK_KEEPER]      = @BookKeeper,
                                                [BOOK_BOUGHT_DATE] = @BookBoughtDate,
                                                [BOOK_PUBLISHER]   = @BookPublisher,
                                                [BOOK_STATUS]      = @BookStatus,
                                                [MODIFY_USER] = 'SA' , 
                                                [MODIFY_DATE] = GETDATE()
                                            WHERE 
                                                [BOOK_ID] = @BookId;";
            alterBookDataArg.Borrower = alterBookDataArg.Borrower ?? "";
            if (alterBookDataArg.Borrower != "" && alterBookDataArg.OriginalBookStatus != "B" && alterBookDataArg.OriginalBookStatus != "C") //書沒被借走 後來修改成被借走 插入LendBookRecord
            {
                string InsertLendBookRecord = @"    INSERT INTO BOOK_LEND_RECORD
                                                    (
                                                        BOOK_ID, KEEPER_ID, LEND_DATE,
                                                        CRE_DATE, CRE_USR, MOD_DATE, MOD_USR
                                                    )
                                                    VALUES
                                                    (
                                                        @BookId, @KeeperId, @LendDate,
                                                        GETDATE(), 'SA', GETDATE(), 'SA'
                                                    );";
                var InsertLendBookparameters = new Dictionary<string, string>()
                {
                    { "BookId" , alterBookDataArg.BookId},
                    { "KeeperId" , alterBookDataArg.Borrower},
                    { "LendDate",DateTime.Now.ToString("yyyy/MM/dd")}
                };
                SqlHelper.Execution(InsertLendBookRecord, InsertLendBookparameters, true);
            }
            //註解 描述清楚一點 或是設定變數容易讓別人明白
            else if ((alterBookDataArg.OriginalBookStatus == "B" || alterBookDataArg.OriginalBookStatus == "C") && alterBookDataArg.BorrowStatus != "A") //書被借走更改借書的資料 
            {
                string AlterLendBookRecordSql = @"UPDATE BOOK_LEND_RECORD
                                                    SET KEEPER_ID = @KeeperId
                                                    FROM BOOK_LEND_RECORD AS BLR
                                                    WHERE BLR.BOOK_ID = @BookId
                                                    AND BLR.IDENTITY_FILED = (SELECT TOP 1
		                                                    [IDENTITY_FILED]
	                                                    FROM BOOK_LEND_RECORD BLR
	                                                    WHERE BLR.BOOK_ID = @BookId
	                                                    ORDER BY BLR.LEND_DATE DESC)";
                var AlterLendBookRecordParameters = new Dictionary<string, string>()
                                                   { { "BookId", alterBookDataArg.BookId ?? "" },
                                                   { "KeeperId" , alterBookDataArg.Borrower} };
                SqlHelper.Execution(AlterLendBookRecordSql, AlterLendBookRecordParameters, true);

            }
            SqlHelper.Execution(AlterBookData, parameters, true);
            return true;

        }
        public bool DeleteBookData(string BookId)
        {

            string sql = @"   DELETE FROM BOOK_DATA
                              WHERE BOOK_ID = @BookId;
                                --DELETE FROM BOOK_LEND_RECORD
                                --WHERE BOOK_ID = @BookId;";
            string querykeeper = "SELECT ISNULL(BOOK_KEEPER,'') FROM BOOK_DATA WHERE [BOOK_ID] = @BookId";
            var bookparameters = new Dictionary<string, string>() { { "BookId", BookId } };

            DataTable dt = SqlHelper.Execution(querykeeper, bookparameters);
            if (dt.Rows[0][0] == "")
            {
                SqlHelper.Execution(sql, bookparameters);
                return true;
            }
            return false;
        }

        public List<Book> GetLendRecord(string BookId)
        {                  //刪掉BD
            string sql = @"SELECT DISTINCT BLR.LEND_DATE, BLR.KEEPER_ID, 
                                           MM.USER_ENAME, MM.USER_CNAME 
                           FROM BOOK_DATA BD 
                           INNER JOIN BOOK_LEND_RECORD BLR 
                           ON BLR.BOOK_ID  = BD.BOOK_ID 
                           INNER JOIN MEMBER_M MM 
                           ON BLR.KEEPER_ID = MM.[USER_ID] 
                           WHERE BD.BOOK_ID = @BookId";
            var parameters = new Dictionary<string, string>() { { "BookId", BookId } };
            DataTable dt = SqlHelper.Execution(sql, parameters);
            List<Book> Result = new List<Book>();

            foreach (DataRow row in dt.Rows)
            {
                Result.Add(new Book
                {
                    LendDate = Convert.ToDateTime(row["LEND_DATE"]).ToString("yyyy/MM/dd"),
                    KeeperID = row["KEEPER_ID"].ToString(),
                    BorrowerEName = row["USER_ENAME"].ToString(),
                    BorrowerCName = row["USER_CNAME"].ToString(),

                });
            }
            return Result;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookMaintenance.Common;
using BookMaintenance.Models;
using Microsoft.IdentityModel.Tokens;

namespace BookMaintenance.Dao
{

    public class BookDao : IBookDao
    {
        private ISqlHelper SqlHelper =  new SqlHelperFactory().GetHelper();
        public DataTable GetBookClassData()
        {
            try
            {
                var parameters = new Dictionary<string, string>();
                string QueryBookClassSql = "";
                QueryBookClassSql = "SELECT DISTINCT * FROM BOOK_CLASS";
                return SqlHelper.Execution(QueryBookClassSql);
            }
            catch(Exception)
            {
                throw; 
            }
        }
        public DataTable GetBookBorrowStatus()
        {
            try
            {
                string QueryBookClassSql = "SELECT * FROM BOOK_CODE WHERE[CODE_TYPE_DESC] = '書籍狀態'";
                return SqlHelper.Execution(QueryBookClassSql);
            }
            catch(Exception)
            {
                throw; 
            }


        }
        public UpdataBookDataArg QueryBookDetail(string BookId)
        {
            try
            {
                string QueryBookClassSql = @"SELECT DISTINCT *  FROM BOOK_DATA AS BD 
                                                          LEFT JOIN  BOOK_LEND_RECORD AS BLR 
                                                          ON BLR.KEEPER_ID = BD.BOOK_KEEPER    
                                                          LEFT JOIN MEMBER_M AS MM 
                                                          ON MM.[USER_ID] = BLR.[KEEPER_ID]  
                                                          INNER JOIN BOOK_CLASS AS BC  
                                                          ON BC.[BOOK_CLASS_ID] = BD.[BOOK_CLASS_ID] 
                                                          WHERE BD.BOOK_ID  = @BookId ";
                            var parameters = new Dictionary<string, string>() { { "BookId", BookId } };


                            DataTable Dt = SqlHelper.Execution(QueryBookClassSql, parameters);// can use  firstordefault
                            UpdataBookDataArg Book = new UpdataBookDataArg();
                            if (Dt.Rows.Count <= 0) return new UpdataBookDataArg();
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
            catch (Exception)
            {
                throw; 
            }
            
        }

        public List<Book> QueryBookDetail(BookSearchArg booksearcharg)
        {
            try
            {
                string QueryBookClassSql = @"SELECT
	                                        BD.BOOK_ID 
                                            ,BC.BOOK_CLASS_NAME 
	                                        ,BD.BOOK_NAME 
                                           ,FORMAT(BD.BOOK_BOUGHT_DATE, 'yyyy/M/d') AS  BOOK_BOUGHT_DATE
                                           , ISNULL(BD.BOOK_STATUS, '')  + '-' + BCOD.CODE_NAME  AS BOOK_STATUS
                                           , ISNULL(MM.USER_ID,'')  +' ' + ISNULL(MM.USER_ENAME, '')  AS BOWWOWER
                                            FROM BOOK_DATA  AS BD
                                            LEFT JOIN MEMBER_M MM
                                            ON MM.[USER_ID] = BD.BOOK_KEEPER
                                            INNER JOIN BOOK_CLASS BC
                                            ON BC.BOOK_CLASS_ID = BD.BOOK_CLASS_ID
                                            INNER JOIN BOOK_CODE AS BCOD
                                            ON BCOD.CODE_TYPE_DESC = '書籍狀態' AND BCOD.CODE_ID = BD.BOOK_STATUS
                                            WHERE (ISNULL(MM.USER_ID,'') = @USER_ID OR @USER_ID  = '') 
	                                              AND (BD.BOOK_STATUS = @BOWWOWER_STATUS  OR @BOWWOWER_STATUS = '')
	                                              AND BD.BOOK_BOUGHT_DATE BETWEEN @STARTYEAR AND @ENDYEAR
	                                              AND BD.BOOK_NAME LIKE '%' + @BOOK_NAME + '%'
	                                              AND (BC.BOOK_CLASS_ID = @BOOKCLASS OR @BOOKCLASS = '');";
                            //判斷組字串 判斷日期
                            //
                            string BuyStartDate = booksearcharg.BuyStartDate.IsNullOrEmpty() ? "1800/1/1" : booksearcharg.BuyStartDate;
                            string BuyEndDate = booksearcharg.BuyEndDate.IsNullOrEmpty() ? "4000/1/1" : booksearcharg.BuyEndDate;

                            var parameters = new Dictionary<string, string> {
                                           { "USER_ID", booksearcharg.Borrower ?? "" } //如果是null就強制轉成""
                                          ,{ "BOOK_NAME",booksearcharg.BookName ?? ""}
                                          ,{ "BOOKCLASS" , booksearcharg.BookClassName ?? ""}
                                          ,{"BOWWOWER_STATUS",booksearcharg.BorrowStatus ?? ""}
                                          ,{ "STARTYEAR",BuyStartDate?? "" }
                                          ,{ "ENDYEAR" , BuyEndDate?? ""}
                                             };

                            DataTable dt = SqlHelper.Execution(QueryBookClassSql, parameters);
                            List<Book> Result = new List<Book>();

                            foreach (DataRow row in dt.Rows)
                            {
                                Result.Add(new Book
                                {
                                    //欄位改用英文
                                    BookClassName = row["BOOK_CLASS_NAME"].ToString(),
                                    BookId = row["BOOK_ID"].ToString(),
                                    BookName = row["BOOK_NAME"].ToString(),
                                    BuyDate = row["BOOK_BOUGHT_DATE"].ToString(),
                                    BorrowStatus = row["BOOK_STATUS"].ToString(),
                                    Borrower = row["BOWWOWER"].ToString(),
                                });
                            }
                            return Result;
            }
            catch(Exception)
            {
                throw;
            }
            
        }
        public void InsertBookData(BookInsertArg bookInsertArg)
        {
            try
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
            catch (Exception)
            {
                throw; 
            }
            
        }
        public bool IsBookExists(string BookId)
        {
            try
            {
             string sql = @"SELECT * FROM BOOK_DATA WHERE [BOOK_ID] = @BookId";
                        var parameters = new Dictionary<string, string>() { { "BookId", BookId } };
                        DataTable dt = SqlHelper.Execution(sql, parameters);
                        if (dt.Rows.Count > 0)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
            }
            catch (Exception)
            {
                throw;
            }
           
        }
        public string GetOriginalBookStatus(string BookId)
        {
            var parameters = new Dictionary<string, string>()
            {
                { "BookId",BookId}
            };
            string sql = "SELECT BOOK_STATUS FROM BOOK_DATA WHERE BOOK_ID = @BookId ;";
            DataTable dt = new DataTable();
            dt = SqlHelper.Execution(sql, parameters);

            return dt.Rows[0][0].ToString(); 
        }
        public bool UpdataBookData(UpdataBookDataArg updataBookDataArg)
        {
            try
            {
                if (!IsBookExists(updataBookDataArg.BookId))
                {
                    return false;
                }
                var parameters = new Dictionary<string, string>()
                                    {
                                         {"BookName",updataBookDataArg.BookName ?? "" }
                                        ,{"BookAuthor",updataBookDataArg.BookAuthor ?? "" }
                                        ,{ "BookPublisher",updataBookDataArg.Publisher ?? ""}
                                        ,{ "BookNote",updataBookDataArg.BookNote ?? ""}
                                        ,{ "BookBoughtDate",updataBookDataArg.BuyDate ?? ""}
                                        ,{ "BookClassId" , updataBookDataArg.BookClassName ?? ""}
                                        ,{ "BookKeeper" ,updataBookDataArg.Borrower ?? ""}
                                        ,{ "BookId" , updataBookDataArg.BookId ?? ""}
                                        ,{ "BookStatus" , updataBookDataArg.BorrowStatus}
                                    };
                string UpdataBookData = @"UPDATE BOOK_DATA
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
                updataBookDataArg.Borrower = updataBookDataArg.Borrower ?? "";
                //B已借出 C已借出未領
                if (updataBookDataArg.Borrower != "" && updataBookDataArg.OriginalBookStatus != "B" && updataBookDataArg.OriginalBookStatus != "C") //書沒被借走 後來修改成被借走 插入LendBookRecord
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
                        { "BookId" , updataBookDataArg.BookId},
                        { "KeeperId" , updataBookDataArg.Borrower},
                        { "LendDate",DateTime.Now.ToString("yyyy/MM/dd")}
                    };
                    SqlHelper.Execution(InsertLendBookRecord, InsertLendBookparameters, true);
                }
                //B已借出 C已借出未領 A未被借出
                else if ((updataBookDataArg.OriginalBookStatus == "B" || updataBookDataArg.OriginalBookStatus == "C") && updataBookDataArg.BorrowStatus != "A") //書被借走更改借書的資料 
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
                                                       { { "BookId", updataBookDataArg.BookId ?? "" },
                                                       { "KeeperId" , updataBookDataArg.Borrower} };
                    SqlHelper.Execution(AlterLendBookRecordSql, AlterLendBookRecordParameters, true);

                }
                SqlHelper.Execution(UpdataBookData, parameters, true);
                return true;
            }
            catch (Exception)
            {
                throw;
            }


        }
        public bool DeleteBookData(string BookId)
        {
            try
            {
            string sql = @" DELETE FROM BOOK_DATA
                            WHERE BOOK_ID = @BookId;";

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
            catch (Exception) { 
                throw;
            }
            
        }
        public List<Book> GetLendRecord(string BookId)
        {                  //刪掉BD
            try
            {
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
            catch (Exception)
            {
                throw; 
            }
            
        }
    }
}

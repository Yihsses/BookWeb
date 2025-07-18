using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace BookMaintenance.Common
{
    public class MockSqlHelper:ISqlHelper
    {
         MockDataBase mockDataBase = new MockDataBase();
        //public MockSqlHelper()
        //{

        //}
        public  DataTable Execution(string sql)
        {
            if (sql.IndexOf("DELETE", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                DeleteBook(sql);
            }
                return new DataTable();
        }
        public  DataTable Execution(string sql, Dictionary<string, string> parameters, bool justExecutSql = false)
        {
            //InsertBookData
            if (sql.IndexOf("INSERT INTO BOOK_DATA", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return InsertBookData(sql, parameters, justExecutSql);
            }
            //QueryBookDetail
            else if (sql.IndexOf("ISNULL(BD.BOOK_STATUS, '')  + '-' + BCOD.CODE_NAME  AS BOOK_STATUS", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return QueryBookDetail(sql, parameters, justExecutSql); 
            }
            //UPDATa BOOK_DATA
            else if (sql.IndexOf("UPDATE BOOK_DATA", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return UpdataBook(sql, parameters, justExecutSql);
            }
            //IsBookExists
            else if (sql.IndexOf("SELECT * FROM BOOK_DATA WHERE [BOOK_ID] = @BookId", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return IsBookExists(sql, parameters, justExecutSql);
            }
            //querykeeper
            else if (sql.IndexOf("SELECT ISNULL(BOOK_KEEPER,'') FROM BOOK_DATA WHERE [BOOK_ID] = @BookId", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return QueryKeeper(sql, parameters, justExecutSql);
            }
            //GetOriginalBookStatus
            else if (sql.IndexOf("SELECT BOOK_STATUS FROM BOOK_DATA WHERE BOOK_ID = @BookId", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return GetOriginalBookStatus(sql, parameters, justExecutSql); 
            }
            //Insert BOOK_LEND_RECORD
            else if (sql.IndexOf("INSERT INTO BOOK_LEND_RECORD", StringComparison.OrdinalIgnoreCase) >= 0) 
            {
                return InsertBookLendRecord(sql, parameters, justExecutSql);
            }       
            //query lendrecord
            else if(sql.IndexOf("SELECT DISTINCT BLR.LEND_DATE, BLR.KEEPER_ID", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return QueryLendRecord(sql, parameters, justExecutSql);
            }
                return new DataTable(sql); 
        }
        private DataTable DeleteBook(string sql)
        {
            DataTable dt = new DataTable();
            dt = mockDataBase.BOOKDATA;
            DataRow[] rowsToDelete = dt.Select("BOOK_ID = 1");

            foreach (DataRow row in rowsToDelete)
            {
                dt.Rows.Remove(row);
            }
            dt.AcceptChanges();
            return dt;
        }
        private DataTable InsertBookData(string sql, Dictionary<string, string> parameters, bool justExecutSql = false)
        {
            DataTable dt = new DataTable();
            dt = mockDataBase.BOOKDATA;
            DataRow newRow = dt.NewRow();
            newRow["BOOK_ID"] = mockDataBase.BOOKDATA.Rows.Count + 1;
            newRow["BOOK_NAME"] = parameters["BookName"];
            newRow["BOOK_CLASS_ID"] = parameters["bookClassId"];
            newRow["BOOK_AUTHOR"] = parameters["BookAuthor"];
            newRow["BOOK_BOUGHT_DATE"] = parameters["BookBoughtDate"];
            newRow["BOOK_NOTE"] = parameters["BookNote"];
            newRow["BOOK_STATUS"] = "A";
            newRow["BOOK_KEEPER"] = "";
            newRow["BOOK_PUBLISHER"] = parameters["BookPublisher"];
            dt.Rows.Add(newRow);
            dt.AcceptChanges();
            return new DataTable(sql);

        }
        private DataTable QueryBookDetail(string sql, Dictionary<string, string> parameters, bool justExecutSql = false)
        {
            DataTable dt = new DataTable();
            dt = mockDataBase.BOOKDATA;
            DataRow[] rowtable = dt.Select($"BOOK_NAME = '{parameters["BOOK_NAME"]}'");
            DataTable newDt = dt.Clone();  // 複製原本 DataTable 結構（欄位定義）
            newDt.Columns.Add("BOOK_CLASS_NAME", typeof(string));  // 新增欄位
            newDt.Columns.Add("BOWWOWER", typeof(string));  // 新增欄位

            foreach (DataRow row in rowtable)
            {
                newDt.Rows.Add(row.ItemArray);
            }

            return newDt;
        }
        private DataTable UpdataBook(string sql, Dictionary<string, string> parameters, bool justExecutSql = false)
        {
            DataTable dt = new DataTable();
            dt = mockDataBase.BOOKDATA;
            DataRow[] rowtable = dt.Select("BOOK_ID = " + parameters["BookId"]);
            DataRow row = rowtable[0];
            row["BOOK_AUTHOR"] = parameters["BookAuthor"];
            row["BOOK_CLASS_ID"] = parameters["BookClassId"];
            row["BOOK_NAME"] = parameters["BookName"];
            row["BOOK_NOTE"] = parameters["BookNote"];
            row["BOOK_KEEPER"] = parameters["BookKeeper"];
            row["BOOK_PUBLISHER"] = parameters["BookPublisher"];
            row["BOOK_STATUS"] = parameters["BookStatus"];

            DataTable newDt = dt.Clone();  // 複製原本 DataTable 結構（欄位定義）
            newDt.Rows.Add(row.ItemArray);
            return newDt;
        }
        private DataTable IsBookExists(string sql, Dictionary<string, string> parameters, bool justExecutSql = false)
        {
            DataTable dt = new DataTable();
            dt = mockDataBase.BOOKDATA;
            DataRow[] rowtable = dt.Select("BOOK_ID = " + parameters["BookId"]);
            DataTable newDt = dt.Clone();
            newDt.Rows.Add(rowtable[0].ItemArray);
            return newDt;
        }
        private DataTable QueryKeeper(string sql, Dictionary<string, string> parameters, bool justExecutSql = false)
        {
            DataTable dt = mockDataBase.BOOKDATA;
            DataRow[] rowtable = dt.Select("BOOK_ID = " + parameters["BookId"]);

            // 建立一個只包含 BOOK_KEEPER 欄位的新 DataTable
            DataTable resultDt = new DataTable();
            resultDt.Columns.Add("BOOK_KEEPER", typeof(string));

            if (rowtable.Length > 0)
            {
                string keeper = rowtable[0]["BOOK_KEEPER"] != DBNull.Value ? rowtable[0]["BOOK_KEEPER"].ToString() : "";
                resultDt.Rows.Add(keeper);
            }

            return resultDt;
        }
        private DataTable GetOriginalBookStatus(string sql, Dictionary<string, string> parameters, bool justExecutSql = false)
        {
            DataTable dt = new DataTable();
            dt = mockDataBase.BOOKDATA;
            DataRow[] rowtable = dt.Select("BOOK_ID = " + parameters["BookId"]);
            DataTable newDt = dt.Clone();
            newDt.Rows.Add(rowtable[0].ItemArray);
            return newDt;
        }
        private DataTable InsertBookLendRecord(string sql, Dictionary<string, string> parameters, bool justExecutSql = false)
        {
            DataTable dt = new DataTable();
            dt = mockDataBase.BOOK_LEND_RECORD;
            DataRow row = dt.NewRow();

            row["BOOK_ID"] = parameters["BookId"];
            row["KEEPER_ID"] = parameters["KeeperId"];
            row["LEND_DATE"] = parameters["LendDate"];
            dt.Rows.Add(row);
            return new DataTable();
        }
        private DataTable QueryLendRecord(string sql, Dictionary<string, string> parameters, bool justExecutSql = false)
        {
            DataTable dt = new DataTable();
            dt = mockDataBase.BOOK_LEND_RECORD;
            return dt;
        }
    }
  
}

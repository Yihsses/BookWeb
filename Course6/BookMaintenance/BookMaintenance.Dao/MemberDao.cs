using BookMaintenance.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookMaintenance.Dao
{
    public class MemberDao : IMemberDao
    {
        private ISqlHelper SqlHelper = new SqlHelper();

        public DataTable GetMemberData()
        {
            try
            {
                string QueryMemberSql = "SELECT DISTINCT * FROM MEMBER_M";
                return SqlHelper.Execution(QueryMemberSql);
            }
            catch (Exception)
            {
                throw; 
            }

        }
    }
}

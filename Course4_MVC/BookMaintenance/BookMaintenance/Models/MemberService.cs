using System.Data;

namespace BookMaintenance.Models
{
    public class MemberService
    {
        public  DataTable GetMemberData()
        {
            string QueryMemberSql = "SELECT DISTINCT * FROM MEMBER_M";
            return SqlHelper.Execution(QueryMemberSql);
        }
    }
}

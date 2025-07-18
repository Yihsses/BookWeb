using System.Data;
using static System.Net.Mime.MediaTypeNames;

namespace BookMaintenance.Models
{
    public class MemberService
    {

        public DataTable GetMemberData()
        {
            string QueryMemberSql = "SELECT DISTINCT * FROM MEMBER_M";
            return SqlHelper.Execution(QueryMemberSql);
        }
    }
}

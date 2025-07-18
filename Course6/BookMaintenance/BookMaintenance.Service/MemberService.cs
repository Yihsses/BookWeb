using System.Data;
using static System.Net.Mime.MediaTypeNames;
using BookMaintenance.Common; 
namespace BookMaintenance.Models
{
    public class MemberService
    {
        ISqlHelper SqlHelper = new SqlHelper();

        public DataTable GetMemberData()
        {
            try
            {
                string QueryMemberSql = "SELECT DISTINCT * FROM MEMBER_M";
                return SqlHelper.Execution(QueryMemberSql);
            }
            catch(Exception)
            {
                throw; 
            }

        }
    }
}

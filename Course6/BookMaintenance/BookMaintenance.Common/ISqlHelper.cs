using System.Data;

namespace BookMaintenance.Common
{
    public interface ISqlHelper
    {
         abstract DataTable Execution(string sql);
         abstract DataTable Execution(string sql, Dictionary<string, string> parameters, bool justExecutSql = false);
    }
}
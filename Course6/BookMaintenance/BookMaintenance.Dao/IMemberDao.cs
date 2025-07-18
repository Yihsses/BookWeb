using System.Data;

namespace BookMaintenance.Dao
{
    public interface IMemberDao
    {
        DataTable GetMemberData();
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookMaintenance.Common
{
    public class SqlHelperFactory
    {
        public ISqlHelper GetHelper()
        {
            try
            {
                string implement = BookMaintenance.Common.ConfigTool.GetAppSetting("SqlHelperImplement");
                ISqlHelper result;
                switch (implement)
                {
                    case "MockSqlHelper":
                        result = new MockSqlHelper();
                        break;
                    default:
                        result = new SqlHelper();
                        break;
                }
                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}

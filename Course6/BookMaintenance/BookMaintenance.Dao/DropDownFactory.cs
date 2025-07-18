using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookMaintenance.Dao
{
    public class DropDownFactory
    {
        public IDropDownDao GetDropDownDao()
        {
            try
            {
                string implement = BookMaintenance.Common.ConfigTool.GetAppSetting("DropDownImplement");
                IDropDownDao result;
                switch (implement)
                {
                    case "MockDropDownItem":
                        result = new MockDropDownDao();
                        break;
                    default:
                        result = new DropDownDao();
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

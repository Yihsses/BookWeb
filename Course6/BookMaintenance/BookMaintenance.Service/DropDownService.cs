using System.Data;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;
using BookMaintenance.Models;

namespace BookMaintenance.Service
{
    public class DropDownService
    {
        public  List<Book>  GetBookClassData()
        {
            try
            {
                BookMaintenance.Dao.DropDownFactory dropDownFactory = new BookMaintenance.Dao.DropDownFactory();    
                BookMaintenance.Dao.IDropDownDao dropDownDao = dropDownFactory.GetDropDownDao();

                return dropDownDao.GetBookClassData();
            }
            catch (Exception)
            {
                throw; 
            }
        }
        public List<Book> GetBorrowerData()
        {
            try
            {
                BookMaintenance.Dao.DropDownFactory dropDownFactory = new BookMaintenance.Dao.DropDownFactory();
                BookMaintenance.Dao.IDropDownDao dropDownDao = dropDownFactory.GetDropDownDao();

                return dropDownDao.GetBorrowerData();
            }
            catch (Exception) 
            {
                throw;
            }
        }
        public List<Book> GetBookBorrowStatusData()
        {
            try
            {
                BookMaintenance.Dao.DropDownFactory dropDownFactory = new BookMaintenance.Dao.DropDownFactory();
                BookMaintenance.Dao.IDropDownDao dropDownDao = dropDownFactory.GetDropDownDao();

                return dropDownDao.GetBookBorrowStatusData();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}

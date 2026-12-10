using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StandardMetals.DAL;
using StandardMetals.MODEL;

namespace StandardMetals.BAL
{
   public class ItemMasterMVCBAL
    {
        ItemmasterMVCDAL dal = new ItemmasterMVCDAL();
        public DataTable ItemList()
        {
            return dal.ItemList();
        }
        public DataTable GetAllCategory()
        {
            return dal.GetAllCategory();
        }
        public DataTable GetAllSubCategory()
        {
            return dal.GetAllSubCategory();
        }
        public DataTable GetAllUnit()
        {
            return dal.GetAllUnit();
        }
        public DataTable GetAllManufacturer()
        {
            return dal.GetAllManufacturer();
        }
        public DataTable GetAllColour()
        {
            return dal.GetAllColour();
        }
        public int SaveItemAllData(ItemMasterMVCModal modal)
        {
            return dal.SaveItemAllData(modal);
        }
        public DataTable SeachItemAllData(String id)
        {
            return dal.SeachItemAllData(id);
        }
        public int UpdateItemAllData(ItemMasterMVCModal modal,String ItemCode)
        {
            return dal.UpdateItemAllData(modal,ItemCode);
        }
    }
}

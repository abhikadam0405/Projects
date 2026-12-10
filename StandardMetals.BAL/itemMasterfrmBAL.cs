using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StandardMetals.CommonLibrary;
using StandardMetals.DAL;
using StandardMetals.MODEL;

namespace StandardMetals.BAL
{
    public class itemMasterfrmBAL
    {
        itemMasterfrmDAl dal = new itemMasterfrmDAl();

        public List<ItemMaster_MODEL_27March> GetAllManufacturer()
        {
            LogInfo.LogDetailToFile("--GetAllItem BAl Called");

            return dal.GetAllManufacturer();
        }

        public List<CategoryModel> GetCategory()
        {
            return dal.GetCategory();
        }


        public List<CategoryModel> GetColour()
        {
            return dal.GetColour();
        }
        public List<CategoryModel> GetUOM()
        {
            return dal.GetUOM();
        }

        public List<CategoryModel> GetAllSubCategoryMaster(int CategoryId)
        {
            return dal.GetAllSubCategoryMaster(CategoryId);
        }


        //public int SaveItemMaster(ItemMaster_MODEL_27March model)
        //{
        //    LogInfo.LogDetailToFile("--SaveItemNaster BAL Called");

        //    itemMasterfrmDAl dal = new itemMasterfrmDAl();

        //    return dal.SaveItemMaster(model);
        //}

        public int SaveItemMasterWithSuppliers(ItemMaster_MODEL_27March model,List<ItemSupplierRow> suppliers)
        {
            LogInfo.LogDetailToFile("--SaveItemNaster BAL Called");
            return dal.SaveItemMasterWithSuppliers(model, suppliers);
        }



        public List<ItemMaster_MODEL_27March> GetAllItemMaster()
        {
            LogInfo.LogDetailToFile("--GetallItemmaster BAL Called");

            itemMasterfrmDAl dal = new itemMasterfrmDAl();

            return dal.GetAllItemMaster();
        }

        //get by id
        public ItemMaster_MODEL_27March UpdateItemMaster(int id)
        {
            LogInfo.LogDetailToFile("--UpdateItemMaster get by id BAl  Called--");

            return dal.UpdateItemMaster(id);
        }

        public int UpdateItemMaster(ItemMaster_MODEL_27March itemMaster, int id)
        {
            LogInfo.LogDetailToFile("--UpdateItemMaster BAL Called--");

            return dal.UpdateItemMaster(itemMaster, id);
        }

        public List<SupplierCodeNameModel> GetSuppCodeName()
        {
            return dal.GetSuppCodeName();
        }

        //public bool ItemNameExists(string itemName)
        //{
        //    return dal.ItemNameExists(itemName);
        //}


    }
}

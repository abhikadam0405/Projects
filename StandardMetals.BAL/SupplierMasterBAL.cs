
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StandardMetals.MODEL;
using StandardMetals.DAL;

namespace StandardMetals.BAL
{
    public class SupplierMasterBAL
    {
        SupplierMasterDAL dal = new SupplierMasterDAL();


        // GET ALL SUPPLIER

        public List<SupplierMasterModel> GetAllSupplier()
        {
            return dal.GetAllSupplier();
        }


        // GET SUPPLIER BY ID FOR EDIT

        public SupplierMasterModel GetSupplierById(int id)
        {
            return dal.GetSupplierById(id);
        }


        // INSERT SUPPLIER

        public int InsertSupplierWithItems(SupplierMasterModel model,List<SupplierItemRowModel> items)
        {
            SupplierMasterDAL dal = new SupplierMasterDAL();
            return dal.InsertSupplierWithItems(model, items);
        }


        // UPDATE SUPPLIER

        public int UpdateSupplier(SupplierMasterModel model)
        {
            return dal.UpdateSupplier(model);
        }


        // GET ALL COUNTRIES

        public List<SupplierMasterModel> GetCountries()
        {
            return dal.GetCountries();
        }


        // GET STATES BY COUNTRY ID

        public List<SupplierMasterModel> GetStates(int CountryId)
        {
            return dal.GetStates(CountryId);
        }


        // GET CITIES BY STATE ID

        public List<SupplierMasterModel> GetCities(int StateId)
        {
            return dal.GetCities(StateId);
        }

    }
}

using System;
using System.Collections.Generic;
using StandardMetals.DAL;
using StandardMetals.MODEL;

namespace StandardMetals.BAL
{
    public class CustomerMasterBAL
    {
        CustomerMasterDAL dl = new CustomerMasterDAL();

        public List<CustomerMasterModel> GetallCustomer() { return dl.GetAllCustomer(); }

        public List<CustomerMasterModel> GetCountries() { return dl.GetCountries(); }

        public List<CustomerMasterModel> GetState(int CountryId) { return dl.GetState(CountryId); }

        public List<CustomerMasterModel> GetCity(int StateId) { return dl.GetCity(StateId); }

        public CustomerMasterModel GetCustomerById(int id) { return dl.GetCustomerById(id); }

        public int InsertCustomerWithItems(CustomerMasterModel model, List<CustomerItemRowModel> items) { return dl.InsertCustomerWithItems(model, items); }

        public int UpdateCustomer(CustomerMasterModel model) { return dl.UpdateCustomer(model); }
    }
}
using System.Collections.Generic;
using System.Data;
using StandardMetals.DAL;
using StandardMetals.MODEL;

namespace StandardMetals.BAL
{
    public class indentBAL
    {
        indentDAL dal = new indentDAL();

        public DataTable GetIndentNoAutoGen()
        {
            return dal.GetIndentNoAutoGen();
        }

        public DataTable GetIndentType()
        {
            return dal.GetIndentType();
        }

        public DataTable GetItemType()
        {
            return dal.GetItemType();
        }

        public DataTable GetItemnameType()
        {
            return dal.GetItemnameType();
        }

        // GET ALL ITEM DROPDOWN DATA
        public DataTable GetIndentItemDropdown()
        {
            return dal.GetIndentItemDropdown();
        }

        // GET SELECTED ITEM DETAILS
        public DataTable GetItemDetails(string itemCode)
        {
            return dal.GetItemDetails(itemCode);
        }

        public DataTable GetDepartment()
        {
            return dal.GetDepartment();
        }

        public DataTable GetUnit()
        {
            return dal.GetUnit();
        }
        public List<IndentListModel> GetAllIndentMaster(string searchText)
        {
            return dal.GetAllIndentMaster(searchText);
        }

        public int SaveIndentMaster(IndentMasterModel model,List<IndentItemRowModel> items)
        {
            return dal.SaveIndentMaster(model, items);
        }
       
        public List<IndentListModel> GetIndentDetailsById(int indentId)
        {
            return dal.GetIndentDetailsById(indentId);
        }

        public IndentItemRowModel GetIndentDetailById(int indentDetailId)
        {
            return dal.GetIndentDetailById(indentDetailId);
        }

        public int UpdateIndentDetail(IndentItemRowModel model)
        {
            return dal.UpdateIndentDetail(model);
        }
        public int UpdateIndentMaster(IndentMasterModel model,List<IndentItemRowModel> items)
        {
            return dal.UpdateIndentMaster(model, items);
        }

    }
}
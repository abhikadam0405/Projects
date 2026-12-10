
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using StandardMetals.MODEL;
using StandardMetals.CommonLibrary;

namespace StandardMetals.DAL
{
    public class indentDAL
    {
        SqlConnection con = new SqlConnection(ConncetionClass.conn);
        ConncetionClass cn = new ConncetionClass();
      

        public DataTable GetIndentNoAutoGen()
        {
            LogInfo.LogDetailToFile("Geting an Auto Gen code");
            return cn.GetData("AutoindentCode");
        }

        // 2. INDENT TYPE
        public DataTable GetIndentType()
        {
            return cn.GetData("indentTypegetall");
        }

        // 3. ITEM TYPE
        public DataTable GetItemType()
        {
            return cn.GetData("itemTypegetall");
        }

        // 4. ITEM NAME
        public DataTable GetItemnameType()
        {
            return cn.GetData("itemTypeNamegetall");
        }

        // 5. DEPARTMENT
        public DataTable GetDepartment()
        {
            return cn.GetData("DepartmentGetall");
        }

        // 6. UNIT
        public DataTable GetUnit()
        {
            return cn.GetData("UnitGetall");
        }

        // 7. GET ALL ITEM CODE AND ITEM NAME
        public DataTable GetIndentItemDropdown()
        {
            return cn.GetData("usp_GetIndentItemDropdown");
        }

        // 8. GET ITEM DETAILS BY ITEM CODE
        public DataTable GetItemDetails(string itemCode)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetIndentItemDropdown", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ItemCode", SqlDbType.VarChar, 50).Value = itemCode;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                cmd.Dispose();
                da.Dispose();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return dt;
        }

        // 9. GET ALL INDENT MASTER
        public List<IndentListModel> GetAllIndentMaster(string searchText)
        {
            List<IndentListModel> list = new List<IndentListModel>();
            DataTable dt = new DataTable();

            try
            {
                SqlCommand cmd = new SqlCommand("GetAllIndentMaster_June2026AM", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                foreach (DataRow dr in dt.Rows)
                {
                    IndentListModel obj = new IndentListModel();

                    obj.IndentId = Convert.ToInt32(dr["IndentId"]);
                    obj.IndentNoAutoGen = Convert.ToString(dr["IndentNoAutoGen"]);
                    obj.IndentTypeId = dr["IndentTypeId"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["IndentTypeId"]);
                    obj.IndentDate = dr["IndentDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["IndentDate"]);
                    obj.IndentTime = Convert.ToString(dr["IndentTime"]);
                    obj.IndentType = Convert.ToString(dr["IndentType"]);
                    obj.Remark = Convert.ToString(dr["Remark"]);
                    obj.CreatedBy = Convert.ToString(dr["CreatedBy"]);
                    obj.StoredApproved = dr["StoredApproved"] == DBNull.Value ? (bool?)null : Convert.ToBoolean(dr["StoredApproved"]);

                    obj.IndentDetailId = dr["IndentDetailId"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["IndentDetailId"]);
                    obj.ItemCode = Convert.ToString(dr["ItemCode"]);
                    obj.ItemName = Convert.ToString(dr["ItemName"]);
                    obj.Specification = Convert.ToString(dr["Specification"]);
                    obj.DrawingNo = Convert.ToString(dr["DrawingNo"]);
                    obj.DepartmentId = dr["DepartmentId"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["DepartmentId"]);
                    obj.DepartmentName = Convert.ToString(dr["DepartmentName"]);
                    obj.UnitId = dr["UnitId"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["UnitId"]);
                    obj.UnitName = Convert.ToString(dr["UnitName"]);
                    obj.Purpose = Convert.ToString(dr["Purpose"]);
                    obj.CurrentStock = dr["CurrentStock"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(dr["CurrentStock"]);

                    string dateValue = Convert.ToString(dr["RequiredDate"]);
                    DateTime requiredDate;

                    if (DateTime.TryParseExact(dateValue, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out requiredDate))
                    {
                        obj.RequiredDate = requiredDate;
                    }
                    else
                    {
                        obj.RequiredDate = null;
                    }

                    obj.ToOrderQuantity = dr["ToOrderQuantity"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(dr["ToOrderQuantity"]);
                    obj.ToOrderUnit = Convert.ToString(dr["ToOrderUnit"]);
                    obj.TotalItems = dr["TotalItems"] == DBNull.Value ? 0 : Convert.ToInt32(dr["TotalItems"]);

                    list.Add(obj);
                }

                cmd.Dispose();
                da.Dispose();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.Trim();

                list = list.Where(x =>
                    (x.IndentNoAutoGen ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.ItemName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.ItemCode ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.DepartmentName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
                ).ToList();
            }

            list = list
                .GroupBy(x => x.IndentId)
                .Select(g =>
                {
                    IndentListModel obj = g.First();
                    obj.TotalItems = g.Count();
                    return obj;
                })
                .ToList();

            return list;
        }

        
        private DataTable ConvertItemsToDataTable(List<IndentItemRowModel> items)
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("ItemCode", typeof(string));
            dt.Columns.Add("Description", typeof(string));
            dt.Columns.Add("Specification", typeof(string));
            dt.Columns.Add("DrawingNo", typeof(string));
            dt.Columns.Add("DepartmentId", typeof(int));
            dt.Columns.Add("Purpose", typeof(string));
            dt.Columns.Add("CurrentStock", typeof(decimal));
            dt.Columns.Add("RequiredDate", typeof(DateTime));
            dt.Columns.Add("ToOrderQuantity", typeof(decimal));
            dt.Columns.Add("ToOrderUnit", typeof(int));

            foreach (IndentItemRowModel item in items)
            {
                dt.Rows.Add(
                    (object)item.ItemCode ?? DBNull.Value,
                    (object)item.Description ?? DBNull.Value,
                    (object)item.Specification ?? DBNull.Value,
                    (object)item.DrawingNo ?? DBNull.Value,
                    (object)item.DepartmentId ?? DBNull.Value,
                    (object)item.Purpose ?? DBNull.Value,
                    (object)item.CurrentStock ?? DBNull.Value,
                    item.RequiredDate == null ? (object)DBNull.Value : Convert.ToDateTime(item.RequiredDate),
                    (object)item.ToOrderQuantity ?? DBNull.Value,
                    (object)item.ToOrderUnit ?? DBNull.Value
                );
            }

            return dt;
        }


        public int SaveIndentMaster(IndentMasterModel model, List<IndentItemRowModel> items)
        {
            int indentId = 0;

            try
            {
                if (items == null || items.Count == 0)
                {
                    throw new Exception("Please add at least one item.");
                }

                DataTable dt = ConvertItemsToDataTable(items);

                con.Open();

                SqlCommand cmd = new SqlCommand("dbo.Sp_SaveIndentMaster_WithDetails", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@IndentNoAutoGen", SqlDbType.VarChar, 50).Value = model.IndentNoAutoGen;
                cmd.Parameters.Add("@IndentTypeId", SqlDbType.Int).Value = (object)model.IndentTypeId ?? DBNull.Value;
                cmd.Parameters.Add("@IndentDate", SqlDbType.DateTime).Value = (object)model.IndentDate ?? DBNull.Value;
                cmd.Parameters.Add("@IndentTime", SqlDbType.VarChar, 20).Value = (object)model.IndentTime ?? DBNull.Value;
                cmd.Parameters.Add("@Remark", SqlDbType.VarChar, 500).Value = (object)model.Remark ?? DBNull.Value;

                SqlParameter itemsParameter = cmd.Parameters.AddWithValue("@Items", dt);
                itemsParameter.SqlDbType = SqlDbType.Structured;
                itemsParameter.TypeName = "dbo.IndentItemTableTypeA";

                SqlParameter outputId = cmd.Parameters.Add("@IndentId", SqlDbType.Int);
                outputId.Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();

                indentId = Convert.ToInt32(outputId.Value);

                cmd.Dispose();

                return indentId;
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }


        //public int SaveIndentMaster(IndentMasterModel model, List<IndentItemRowModel> items)
        //{
        //    int indentId = 0;
        //    SqlTransaction tran = null;

        //    try
        //    {
        //        con.Open();
        //        tran = con.BeginTransaction();

        //        // INSERT INDENT MASTER
        //        SqlCommand cmd = new SqlCommand("Sp_IndentMaster_Insert_New", con, tran);
        //        cmd.CommandType = CommandType.StoredProcedure;

        //        cmd.Parameters.Add("@IndentNoAutoGen", SqlDbType.VarChar, 15).Value = model.IndentNoAutoGen;
        //        cmd.Parameters.Add("@IndentTypeId", SqlDbType.Int).Value = (object)model.IndentTypeId ?? DBNull.Value;
        //        cmd.Parameters.Add("@IndentDate", SqlDbType.DateTime).Value = (object)model.IndentDate ?? DBNull.Value;
        //        cmd.Parameters.Add("@IndentTime", SqlDbType.VarChar, 15).Value = (object)model.IndentTime ?? DBNull.Value;
        //        cmd.Parameters.Add("@Note", SqlDbType.VarChar, 150).Value = (object)model.Note ?? DBNull.Value;
        //        cmd.Parameters.Add("@Remark", SqlDbType.VarChar, 150).Value = (object)model.Remark ?? DBNull.Value;
        //        cmd.Parameters.Add("@CreatedBy", SqlDbType.VarChar, 20).Value = (object)model.CreatedBy ?? DBNull.Value;
        //        cmd.Parameters.Add("@purchaseOrService", SqlDbType.VarChar, 50).Value = (object)model.purchaseOrService ?? DBNull.Value;
        //        cmd.Parameters.Add("@ItemType", SqlDbType.VarChar, 100).Value = (object)model.ItemType ?? DBNull.Value;
        //        cmd.Parameters.Add("@UserName", SqlDbType.VarChar, 50).Value = (object)model.UserName ?? DBNull.Value;
        //        cmd.Parameters.Add("@IPAddress", SqlDbType.VarChar, 50).Value = (object)model.IPAddress ?? DBNull.Value;
        //        cmd.Parameters.Add("@CmpId", SqlDbType.Int).Value = (object)model.CmpId ?? DBNull.Value;
        //        cmd.Parameters.Add("@FinancialYearId", SqlDbType.Int).Value = (object)model.FinancialYearId ?? DBNull.Value;

        //        SqlParameter outputId = cmd.Parameters.Add("@IndentId", SqlDbType.Int);
        //        outputId.Direction = ParameterDirection.Output;

        //        cmd.ExecuteNonQuery();
        //        indentId = Convert.ToInt32(outputId.Value);
        //        cmd.Dispose();

        //        if (indentId <= 0)
        //        {
        //            throw new Exception("Indent ID was not generated.");
        //        }


        //        // INSERT INDENT DETAILS
        //        foreach (IndentItemRowModel item in items)
        //        {
        //            SqlCommand cmd1 = new SqlCommand("Sp_IndentDetail_Insert_New", con, tran);
        //            cmd1.CommandType = CommandType.StoredProcedure;

        //            cmd1.Parameters.Add("@IndentId", SqlDbType.Int).Value = indentId;
        //            cmd1.Parameters.Add("@ItemCode", SqlDbType.VarChar, 50).Value = item.ItemCode;
        //            cmd1.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = (object)item.Description ?? DBNull.Value;
        //            cmd1.Parameters.Add("@Specification", SqlDbType.VarChar, 50).Value = (object)item.Specification ?? DBNull.Value;
        //            cmd1.Parameters.Add("@DrawingNo", SqlDbType.VarChar, 50).Value = (object)item.DrawingNo ?? DBNull.Value;
        //            cmd1.Parameters.Add("@DepartmentId", SqlDbType.Int).Value = (object)item.DepartmentId ?? DBNull.Value;
        //            cmd1.Parameters.Add("@Purpose", SqlDbType.VarChar, 50).Value = (object)item.Purpose ?? DBNull.Value;
        //            cmd1.Parameters.Add("@CurrentStock", SqlDbType.Decimal).Value = (object)item.CurrentStock ?? DBNull.Value;
        //            cmd1.Parameters.Add("@RequiredDate", SqlDbType.VarChar, 50).Value = (object)item.RequiredDate ?? DBNull.Value;
        //            cmd1.Parameters.Add("@ToOrderQuantity", SqlDbType.Decimal).Value = (object)item.ToOrderQuantity ?? DBNull.Value;
        //            cmd1.Parameters.Add("@ToOrderUnit", SqlDbType.VarChar, 15).Value = (object)item.ToOrderUnit ?? DBNull.Value;

        //            cmd1.ExecuteNonQuery();
        //            cmd1.Dispose();
        //        }

        //        tran.Commit();
        //        return indentId;
        //    }
        //    catch (Exception ex)
        //    {
        //        if (tran != null)
        //        {
        //            tran.Rollback();
        //        }

        //        throw ex;
        //    }
        //    finally
        //    {
        //        if (con.State == ConnectionState.Open)
        //        {
        //            con.Close();
        //        }

        //        if (tran != null)
        //        {
        //            tran.Dispose();
        //        }
        //    }
        //}

        public List<IndentListModel> GetIndentDetailsById(int indentId)
        {
            List<IndentListModel> list = new List<IndentListModel>();
            DataTable dt = new DataTable();

            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetIndentDetailsById", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@IndentId", SqlDbType.Int).Value = indentId;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                foreach (DataRow dr in dt.Rows)
                {
                    IndentListModel obj = new IndentListModel();
                    obj.IndentId = Convert.ToInt32(dr["IndentId"]);
                    obj.IndentNoAutoGen = Convert.ToString(dr["IndentNoAutoGen"]);
                    obj.IndentDetailId = Convert.ToInt32(dr["IndentDetailId"]);
                    obj.ItemCode = Convert.ToString(dr["ItemCode"]);
                    obj.ItemName = Convert.ToString(dr["ItemName"]);
                    obj.Description = Convert.ToString(dr["Description"]);
                    obj.Specification = Convert.ToString(dr["Specification"]);
                    obj.DrawingNo = Convert.ToString(dr["DrawingNo"]);
                    obj.DepartmentId = dr["DepartmentId"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["DepartmentId"]);
                    obj.DepartmentName = Convert.ToString(dr["DepartmentName"]);
                    obj.CurrentStock = dr["CurrentStock"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(dr["CurrentStock"]);

                    string dateValue = Convert.ToString(dr["RequiredDate"]);
                    DateTime requiredDate;
                    if (DateTime.TryParseExact(dateValue, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out requiredDate))
                        obj.RequiredDate = requiredDate;
                    else
                        obj.RequiredDate = null;

                    obj.ToOrderQuantity = dr["ToOrderQuantity"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(dr["ToOrderQuantity"]);
                    obj.ToOrderUnit = Convert.ToString(dr["ToOrderUnit"]);
                    obj.UnitName = Convert.ToString(dr["UnitName"]);
                    obj.Purpose = Convert.ToString(dr["Purpose"]);
                    list.Add(obj);
                }

                da.Dispose();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return list;
        }

        public IndentItemRowModel GetIndentDetailById(int indentDetailId)
        {
            IndentItemRowModel model = null;
            DataTable dt = new DataTable();

            try
            {
                SqlCommand cmd = new SqlCommand("usp_GetIndentDetailById", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@IndentDetailId", SqlDbType.Int).Value = indentDetailId;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    model = new IndentItemRowModel();
                    model.IndentDetailId = Convert.ToInt32(dr["IndentDetailId"]);
                    model.IndentId = Convert.ToInt32(dr["IndentId"]);
                    model.ItemCode = Convert.ToString(dr["ItemCode"]);
                    model.ItemName = Convert.ToString(dr["ItemName"]);
                    model.Description = Convert.ToString(dr["Description"]);
                    model.Specification = Convert.ToString(dr["Specification"]);
                    model.DrawingNo = Convert.ToString(dr["DrawingNo"]);
                    model.DepartmentId = dr["DepartmentId"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["DepartmentId"]);
                    model.DepartmentName = Convert.ToString(dr["DepartmentName"]);
                    model.Purpose = Convert.ToString(dr["Purpose"]);
                    model.CurrentStock = dr["CurrentStock"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(dr["CurrentStock"]);
                    model.RequiredDate = Convert.ToString(dr["RequiredDate"]);
                    model.ToOrderQuantity = dr["ToOrderQuantity"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(dr["ToOrderQuantity"]);
                    model.ToOrderUnit = Convert.ToString(dr["ToOrderUnit"]);
                }

                da.Dispose();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return model;
        }

        public int UpdateIndentDetail(IndentItemRowModel model)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("usp_UpdateIndentDetail", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@IndentDetailId", SqlDbType.Int).Value = model.IndentDetailId;
                cmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = (object)model.Description ?? DBNull.Value;
                cmd.Parameters.Add("@Specification", SqlDbType.VarChar, 50).Value = (object)model.Specification ?? DBNull.Value;
                cmd.Parameters.Add("@DrawingNo", SqlDbType.VarChar, 50).Value = (object)model.DrawingNo ?? DBNull.Value;
                cmd.Parameters.Add("@DepartmentId", SqlDbType.Int).Value = (object)model.DepartmentId ?? DBNull.Value;
                cmd.Parameters.Add("@Purpose", SqlDbType.VarChar, 50).Value = (object)model.Purpose ?? DBNull.Value;
                cmd.Parameters.Add("@CurrentStock", SqlDbType.Decimal).Value = (object)model.CurrentStock ?? DBNull.Value;
                cmd.Parameters.Add("@RequiredDate", SqlDbType.VarChar, 50).Value = (object)model.RequiredDate ?? DBNull.Value;
                cmd.Parameters.Add("@ToOrderQuantity", SqlDbType.Decimal).Value = (object)model.ToOrderQuantity ?? DBNull.Value;
                cmd.Parameters.Add("@ToOrderUnit", SqlDbType.VarChar, 15).Value = (object)model.ToOrderUnit ?? DBNull.Value;

                if (con.State != ConnectionState.Open)
                    con.Open();

                int result = cmd.ExecuteNonQuery();
                cmd.Dispose();
                con.Close();
                return result;
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
                throw ex;
            }
        }


        public int UpdateIndentMaster(IndentMasterModel model, List<IndentItemRowModel> items)
        {
            using (SqlConnection connection = new SqlConnection(ConncetionClass.conn))
            {
                connection.Open();

                using (SqlTransaction tran = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. UPDATE MASTER
                        using (SqlCommand cmd = new SqlCommand("usp_UpdateIndentMaster", connection, tran))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@IndentId", SqlDbType.Int).Value = model.IndentId;
                            cmd.Parameters.Add("@IndentTypeId", SqlDbType.Int).Value = (object)model.IndentTypeId ?? DBNull.Value;
                            cmd.Parameters.Add("@Remark", SqlDbType.VarChar, 150).Value = (object)model.Remark ?? DBNull.Value;
                            cmd.Parameters.Add("@CreatedBy", SqlDbType.VarChar, 20).Value = (object)model.CreatedBy ?? DBNull.Value;

                            if (cmd.ExecuteNonQuery() == 0)
                                throw new Exception("Indent master record was not found.");
                        }

                        // 2. GET EXISTING DETAIL IDs
                        List<int> existingIds = new List<int>();
                        using (SqlCommand cmd = new SqlCommand("usp_GetIndentDetailIdsByIndentId", connection, tran))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@IndentId", SqlDbType.Int).Value = model.IndentId;

                            using (SqlDataReader dr = cmd.ExecuteReader())
                            {
                                while (dr.Read())
                                    existingIds.Add(Convert.ToInt32(dr["IndentDetailId"]));
                            }
                        }

                        // 3. CHECK SUBMITTED EXISTING IDs
                        List<int> submittedIds = items.Where(x => x.IndentDetailId > 0).Select(x => x.IndentDetailId).ToList();

                        if (submittedIds.Distinct().Count() != submittedIds.Count)
                            throw new Exception("Duplicate detail row IDs were submitted.");

                        foreach (int submittedId in submittedIds)
                        {
                            if (!existingIds.Contains(submittedId))
                                throw new Exception("An item does not belong to this Indent.");
                        }

                        // 4. UPDATE EXISTING ROWS / INSERT NEW ROWS
                        foreach (IndentItemRowModel item in items)
                        {
                            if (item.IndentDetailId > 0)
                            {
                                using (SqlCommand cmd = new SqlCommand("usp_UpdateIndentDetailForMasterEdit", connection, tran))
                                {
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@IndentId", SqlDbType.Int).Value = model.IndentId;
                                    cmd.Parameters.Add("@IndentDetailId", SqlDbType.Int).Value = item.IndentDetailId;
                                    cmd.Parameters.Add("@ItemCode", SqlDbType.VarChar, 50).Value = item.ItemCode;
                                    cmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = (object)item.Description ?? DBNull.Value;
                                    cmd.Parameters.Add("@Specification", SqlDbType.VarChar, 50).Value = (object)item.Specification ?? DBNull.Value;
                                    cmd.Parameters.Add("@DrawingNo", SqlDbType.VarChar, 50).Value = (object)item.DrawingNo ?? DBNull.Value;
                                    cmd.Parameters.Add("@DepartmentId", SqlDbType.Int).Value = (object)item.DepartmentId ?? DBNull.Value;
                                    cmd.Parameters.Add("@Purpose", SqlDbType.VarChar, 50).Value = (object)item.Purpose ?? DBNull.Value;

                                    SqlParameter stock = cmd.Parameters.Add("@CurrentStock", SqlDbType.Decimal);
                                    stock.Precision = 18;
                                    stock.Scale = 2;
                                    stock.Value = (object)item.CurrentStock ?? DBNull.Value;

                                    cmd.Parameters.Add("@RequiredDate", SqlDbType.VarChar, 50).Value = (object)item.RequiredDate ?? DBNull.Value;

                                    SqlParameter quantity = cmd.Parameters.Add("@ToOrderQuantity", SqlDbType.Decimal);
                                    quantity.Precision = 18;
                                    quantity.Scale = 2;
                                    quantity.Value = (object)item.ToOrderQuantity ?? DBNull.Value;

                                    cmd.Parameters.Add("@ToOrderUnit", SqlDbType.VarChar, 15).Value = (object)item.ToOrderUnit ?? DBNull.Value;

                                    if (cmd.ExecuteNonQuery() == 0)
                                        throw new Exception("Indent detail row was not updated.");
                                }
                            }
                            else
                            {
                                using (SqlCommand cmd = new SqlCommand("Sp_IndentDetail_Insert_New", connection, tran))
                                {
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@IndentId", SqlDbType.Int).Value = model.IndentId;
                                    cmd.Parameters.Add("@ItemCode", SqlDbType.VarChar, 50).Value = item.ItemCode;
                                    cmd.Parameters.Add("@Description", SqlDbType.VarChar, 50).Value = (object)item.Description ?? DBNull.Value;
                                    cmd.Parameters.Add("@Specification", SqlDbType.VarChar, 50).Value = (object)item.Specification ?? DBNull.Value;
                                    cmd.Parameters.Add("@DrawingNo", SqlDbType.VarChar, 50).Value = (object)item.DrawingNo ?? DBNull.Value;
                                    cmd.Parameters.Add("@DepartmentId", SqlDbType.Int).Value = (object)item.DepartmentId ?? DBNull.Value;
                                    cmd.Parameters.Add("@Purpose", SqlDbType.VarChar, 50).Value = (object)item.Purpose ?? DBNull.Value;

                                    SqlParameter stock = cmd.Parameters.Add("@CurrentStock", SqlDbType.Decimal);
                                    stock.Precision = 18;
                                    stock.Scale = 2;
                                    stock.Value = (object)item.CurrentStock ?? DBNull.Value;

                                    cmd.Parameters.Add("@RequiredDate", SqlDbType.VarChar, 50).Value = (object)item.RequiredDate ?? DBNull.Value;

                                    SqlParameter quantity = cmd.Parameters.Add("@ToOrderQuantity", SqlDbType.Decimal);
                                    quantity.Precision = 18;
                                    quantity.Scale = 2;
                                    quantity.Value = (object)item.ToOrderQuantity ?? DBNull.Value;

                                    cmd.Parameters.Add("@ToOrderUnit", SqlDbType.VarChar, 15).Value = (object)item.ToOrderUnit ?? DBNull.Value;
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }

                        // 5. DELETE ROWS REMOVED FROM THE GRID
                        foreach (int existingId in existingIds)
                        {
                            if (!submittedIds.Contains(existingId))
                            {
                                using (SqlCommand cmd = new SqlCommand("usp_DeleteIndentDetail", connection, tran))
                                {
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Parameters.Add("@IndentDetailId", SqlDbType.Int).Value = existingId;
                                    cmd.Parameters.Add("@IndentId", SqlDbType.Int).Value = model.IndentId;
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }

                        // 6. COMMIT ALL CHANGES
                        tran.Commit();
                        return 1;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

    }
}

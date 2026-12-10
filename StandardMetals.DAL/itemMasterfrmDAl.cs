using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;
using StandardMetals.MODEL;
using StandardMetals.CommonLibrary;


namespace StandardMetals.DAL
{
    public class itemMasterfrmDAl
    {
        // public string str = @"Data Source=208.91.198.174;Initial Catalog=aaliml4n_MVC_ERP;Integrated Security=False;uid=erpmvcuser;password=Mvcerp@123";


        public List<ItemMaster_MODEL_27March> GetAllManufacturer()
        {
            LogInfo.LogDetailToFile("--GetAllItem DAL Fetching Data");

            SqlConnection cn = new SqlConnection(ConncetionClass.conn);
            SqlCommand cmd = new SqlCommand("Get_Manufacturer_June26", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt3 = new DataTable();
            //dt3 = bal.GetAllManufacturer();
            da.Fill(dt3);
            List<ItemMaster_MODEL_27March> lst3 = new List<ItemMaster_MODEL_27March>();
            LogInfo.LogDetailToFile("--GetAllItem DAL Found Data");

            foreach (DataRow item in dt3.Rows)
            {
                lst3.Add(new ItemMaster_MODEL_27March()
                {
                    ManufacturerId = Convert.ToInt32(item["ManufacturerId"]),
                    ManufacturerName = Convert.ToString(item["ManufacturerName"])

                });
            }
            LogInfo.LogDetailToFile("--GetAllItem DAL Fetched Data");

            return lst3;

        }
        
        public List<CategoryModel> GetCategory()
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);
            SqlCommand cmd = new SqlCommand("dbo.Get_Category_June26", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt2 = new DataTable();
            //dt3 = bal.GetAllManufacturer();
            da.Fill(dt2);
            List<CategoryModel> lst2 = new List<CategoryModel>();
            foreach (DataRow item in dt2.Rows)
            {
                lst2.Add(new CategoryModel()
                {
                    CategoryId = Convert.ToInt32(item["Categoryid"]),
                    CategoryName = Convert.ToString(item["CategoryName"])

                });
            }
            return lst2;
        }
        public List<CategoryModel> GetColour()
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);
            SqlCommand cmd = new SqlCommand("dbo.Get_Colour_June26", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt4 = new DataTable();
            //dt3 = bal.GetAllManufacturer();
            da.Fill(dt4);
            List<CategoryModel> lst4 = new List<CategoryModel>();
            foreach (DataRow item in dt4.Rows)
            {
                lst4.Add(new CategoryModel()
                {
                    ColourId = Convert.ToInt32(item["Colourid"]),
                    ColourName = Convert.ToString(item["ColourName"])

                });
            }
            return lst4;
        }
        public List<CategoryModel> GetUOM()
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);
            SqlCommand cmd = new SqlCommand("dbo.Get_Unit_June26", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt4 = new DataTable();
            //dt3 = bal.GetAllManufacturer();
            da.Fill(dt4);
            List<CategoryModel> lst4 = new List<CategoryModel>();
            foreach (DataRow item in dt4.Rows)
            {
                lst4.Add(new CategoryModel()
                {
                    UOMId = Convert.ToInt32(item["UnitId"]),
                    UOMName = Convert.ToString(item["UnitName"])

                });
            }
            return lst4;
        }

        public List<CategoryModel> GetAllSubCategoryMaster(int CategoryId)
        {
            SqlConnection conn = new SqlConnection(ConncetionClass.conn);

            SqlCommand comm = new SqlCommand("dbo.Get_Sub_Category_June26", conn);

            comm.CommandType = CommandType.StoredProcedure;

            comm.Parameters.AddWithValue("@CategoryId", CategoryId);

            SqlDataAdapter data = new SqlDataAdapter(comm);

            DataTable table = new DataTable();

            data.Fill(table);

            List<CategoryModel> lst3 =new List<CategoryModel>();

            foreach (DataRow item in table.Rows)
            {
                lst3.Add(new CategoryModel()
                {
                    SubCategoryId = Convert.ToInt32(item["SubCategoryId"]),
                    SubCategoryName = item["SubCategoryName"].ToString()
                });
            }

            return lst3;
        }


        //Save Item old 
        //public int SaveItemMaster(ItemMaster_MODEL_27March model)
        //{
        //    SqlConnection cn = new SqlConnection(ConncetionClass.conn);

        //    SqlCommand cmd = new SqlCommand("dbo.SaveItemMasterJune26N", cn);

        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.Parameters.AddWithValue("@ItemName", model.ItemName);
        //    cmd.Parameters.AddWithValue("@ManufacturerId", model.ManufacturerId);
        //    cmd.Parameters.AddWithValue("@Material", model.Material);
        //    cmd.Parameters.AddWithValue("@ItemCategeryId", model.ItemCategeryId);
        //    cmd.Parameters.AddWithValue("@ItemSubCatogoryId", model.ItemSubCatogoryId);
        //    cmd.Parameters.AddWithValue("@ColourId", model.ColourId);
        //    cmd.Parameters.AddWithValue("@SellingPrice", model.SellingPrice);
        //    cmd.Parameters.AddWithValue("@UOMId", model.UOMId);
        //    cmd.Parameters.AddWithValue("@HSNCODE", model.HSNCODE); // model.HSNCODE
        //    cmd.Parameters.AddWithValue("@GSTRate", model.GSTRate);
        //    cmd.Parameters.AddWithValue("@PurchaseCost", model.PurchaseCost);

        //    try
        //    {
        //        cn.Open();
        //        return cmd.ExecuteNonQuery();
        //    }
        //    finally
        //    {
        //        cn.Close();
        //    }
        //}



        public int SaveItemMasterWithSuppliers(ItemMaster_MODEL_27March model, List<ItemSupplierRow> suppliers)
        {
            int itemMasterId = 0;

            SqlConnection conn = new SqlConnection(ConncetionClass.conn);

            conn.Open();

            SqlTransaction transaction = conn.BeginTransaction();

            try
            {
                // 1. Insert Item Master

                SqlCommand comm = new SqlCommand("dbo.SaveItemMasterJune26ANB", conn, transaction);

                comm.CommandType = CommandType.StoredProcedure;

                comm.Parameters.AddWithValue("@ItemName", model.ItemName);
                comm.Parameters.AddWithValue("@ManufacturerId", model.ManufacturerId);
                comm.Parameters.AddWithValue("@Material", model.Material);
                comm.Parameters.AddWithValue("@ItemCategeryId", model.ItemCategeryId);
                comm.Parameters.AddWithValue("@ItemSubCatogoryId", model.ItemSubCatogoryId);
                comm.Parameters.AddWithValue("@ColourId", model.ColourId);
                comm.Parameters.AddWithValue("@SellingPrice", model.SellingPrice);
                comm.Parameters.AddWithValue("@UOMId", model.UOMId);
                comm.Parameters.AddWithValue("@HSNCODE", (object)model.HSNCODE ?? DBNull.Value);
                comm.Parameters.AddWithValue("@GSTRate", model.GSTRate);
                comm.Parameters.AddWithValue("@PurchaseCost", model.PurchaseCost);

                SqlParameter outputId = comm.Parameters.Add("@NewItemMasterId", SqlDbType.Int);

                outputId.Direction = ParameterDirection.Output;

                comm.ExecuteNonQuery();

                itemMasterId = Convert.ToInt32(outputId.Value);

                if (itemMasterId <= 0)
                {
                    throw new Exception("Item Master ID was not returned.");
                }

                // 2. Insert Suppliers

                if (suppliers != null)
                {
                    foreach (ItemSupplierRow supplier in suppliers)
                    {
                        if (supplier == null || string.IsNullOrWhiteSpace(supplier.SuppCode))
                        {
                            continue;
                        }

                        SqlCommand cmd = new SqlCommand("Sp_ItemSuprel", conn,transaction);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@ItemMasterId", SqlDbType.Int).Value = itemMasterId;

                        cmd.Parameters.Add("@SuppCode", SqlDbType.VarChar, 20).Value = supplier.SuppCode.Trim();

                        cmd.ExecuteNonQuery();
                    }
                }

                // 3. Commit Transaction

                transaction.Commit();

                return itemMasterId;
            }
            catch (Exception)
            {
                transaction.Rollback();
                throw;
            }
            finally
            {
                conn.Close();
            }
        }


        public List<ItemMaster_MODEL_27March> GetAllItemMaster()
        {
            LogInfo.LogDetailToFile("--GetAllItem DAL Fetching Data");

            List<ItemMaster_MODEL_27March> lst = new List<ItemMaster_MODEL_27March>();

            SqlConnection con = new SqlConnection(ConncetionClass.conn);
            SqlCommand cmd = new SqlCommand("dbo.Get_AllItemMaster_june2026", con);

            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();

            da.Fill(dt);
            LogInfo.LogDetailToFile("--GetAllItem Fill Fetched Data");

            foreach (DataRow dr in dt.Rows)
            {
                ItemMaster_MODEL_27March obj = new ItemMaster_MODEL_27March();

                obj.ItemCode = Convert.ToString(dr["ItemCode"]);
                obj.ItemName = Convert.ToString(dr["ItemName"]);
                obj.ManufacturerName = Convert.ToString(dr["ManufacturerName"]);
                obj.Material = Convert.ToString(dr["Material"]);
                obj.ItemCategeryName = Convert.ToString(dr["CategoryName"]);
                obj.ItemSubCategeryName = Convert.ToString(dr["SubCategoryName"]);
                obj.ColourName = Convert.ToString(dr["ColourName"]);
                obj.UOMName = Convert.ToString(dr["UnitName"]);
                obj.HSNCODE = Convert.ToString(dr["HSNCODE"]);
                obj.GSTRate = dr["GSTRate"] == DBNull.Value? 0 : Convert.ToDecimal(dr["GSTRate"]);
                obj.PurchaseCost =dr["PurchaseCost"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["PurchaseCost"]);
                obj.SellingPrice =dr["SellingPrice"] == DBNull.Value? 0 : Convert.ToDecimal(dr["SellingPrice"]);
                obj.Id = Convert.ToInt32(dr["ID"]);
                lst.Add(obj);
            }
            LogInfo.LogDetailToFile("--GetAllItem DAL Fetched  Data returning");

            return lst;
        }

        //GET BY ID ITEM MASTER
        public ItemMaster_MODEL_27March UpdateItemMaster(int id)
        {
            LogInfo.LogDetailToFile("--UpdateItemMaster DAL Entered--");

            SqlConnection conn = new SqlConnection(ConncetionClass.conn);
            SqlCommand comm = new SqlCommand("Get_ItemMaster_ByID_June26", conn);
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue("@ID", id);
            SqlDataAdapter dataAdapter = new SqlDataAdapter(comm);

            DataTable table = new DataTable();

            dataAdapter.Fill(table);

            DataRow item = table.Rows[0];
            LogInfo.LogDetailToFile("--UpdateItemMaster DAL DataTAble Filled--");

            ItemMaster_MODEL_27March itemMaster = new ItemMaster_MODEL_27March()
            {
                Id = Convert.ToInt32(item["ID"]),
                ItemCode = item["ItemCode"].ToString(),
                ItemName = item["ItemName"].ToString(),
                ManufacturerId = Convert.ToInt32(item["ManufacturerId"]),
                ItemCategeryId = Convert.ToInt32(item["CategoryId"]),
                ItemSubCatogoryId = Convert.ToInt32(item["SubCategoryId"]),
                ColourId = Convert.ToInt32(item["ColourId"]),
                UOMId = Convert.ToInt32(item["UnitId"]),
                HSNCODE = item["HSNCODE"].ToString(),
                GSTRate = Convert.ToDecimal(item["GSTRate"]),
                PurchaseCost = Convert.ToDecimal(item["PurchaseCost"]),
                SellingPrice = Convert.ToDecimal(item["SellingPrice"]),
                Material = item["Material"].ToString()
            };

            LogInfo.LogDetailToFile("--UpdateItemMaster Get by id DAL Exited--");

            return itemMaster;

        }

        //UPDATE THE ITEM MASTER
        public int UpdateItemMaster(ItemMaster_MODEL_27March itemMaster, int id)
        {
            LogInfo.LogDetailToFile("--UpdateItemMaster DAL Entered");
            SqlConnection conn = new SqlConnection(ConncetionClass.conn);
            {
                SqlCommand comm = new SqlCommand("update_ItemMaster_Rohan_June26", conn);
                    comm.CommandType = CommandType.StoredProcedure;
                    comm.Parameters.AddWithValue("@ID", id);
                    comm.Parameters.AddWithValue("@ItemCode", itemMaster.ItemCode);
                    comm.Parameters.AddWithValue("@ItemName", itemMaster.ItemName);
                    comm.Parameters.AddWithValue("@ManufacturerId", itemMaster.ManufacturerId);
                    comm.Parameters.AddWithValue("@Material", itemMaster.Material);
                    comm.Parameters.AddWithValue("@ItemCategeryId", itemMaster.ItemCategeryId);
                    comm.Parameters.AddWithValue("@ItemSubCatogoryId", itemMaster.ItemSubCatogoryId);
                    comm.Parameters.AddWithValue("@ColourId", itemMaster.ColourId);
                    comm.Parameters.AddWithValue("@SellingPrice", itemMaster.SellingPrice);
                    comm.Parameters.AddWithValue("@UOMId", itemMaster.UOMId);
                    comm.Parameters.AddWithValue("@HSNCODE",(object)itemMaster.HSNCODE ?? DBNull.Value);
                    comm.Parameters.AddWithValue("@GSTRate", itemMaster.GSTRate);
                    comm.Parameters.AddWithValue("@PurchaseCost", itemMaster.PurchaseCost);

                    LogInfo.LogDetailToFile("--UpdateItemMaster DAL Exited");

                conn.Open();
                    return comm.ExecuteNonQuery();
                }
            }

        public List<SupplierCodeNameModel> GetSuppCodeName()
        {
            List<SupplierCodeNameModel> list =
                new List<SupplierCodeNameModel>();

            using (SqlConnection con =
                new SqlConnection(ConncetionClass.conn))
            {
                using (SqlCommand cmd =
                    new SqlCommand("dbo.SP_GetSuppCodeName_June26", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        foreach (DataRow dr in dt.Rows)
                        {
                            list.Add(new SupplierCodeNameModel
                            {
                                SuppCode = Convert.ToString(dr["SuppCode"]),
                                SuppName = Convert.ToString(dr["SuppName"])
                            });
                        }
                    }
                }
            }

            return list;
        }


        // check name duplication
        //public bool ItemNameExists(string itemName)
        //{
        //    SqlConnection con = new SqlConnection(ConncetionClass.conn);
        //    SqlCommand cmd = new SqlCommand("Sp_DuplicateItemname", con);
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.Parameters.Add("@ItemName", SqlDbType.VarChar, 200).Value = itemName.Trim();
        //    con.Open();
        //    int count = Convert.ToInt32(cmd.ExecuteScalar());

        //    return count > 0;
        //}
    }
}
    


    

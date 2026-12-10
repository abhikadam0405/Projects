using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StandardMetals.MODEL;

namespace StandardMetals.DAL
{
   public class ItemmasterMVCDAL :ConncetionClass
    {
        public DataTable ItemList()
        {
            this.Initialize();
            int nRecAffected = 0;
            DataTable dt = new DataTable();
            using (cnUniversal)
            {
                cmdUniversal.CommandText = "GetAllItem";

                this.daUniversal.SelectCommand = cmdUniversal;
                this.cnUniversal.Open();
                nRecAffected = this.daUniversal.Fill(dt);
                this.Close();
                return dt;
            }
        }

        public DataTable GetAllCategory()
        {
            this.Initialize();
            int nRecAffected = 0;
            DataTable dt = new DataTable();
            using (cnUniversal)
            {
                cmdUniversal.CommandText = "GetAllCategory";

                this.daUniversal.SelectCommand = cmdUniversal;
                this.cnUniversal.Open();
                nRecAffected = this.daUniversal.Fill(dt);
                this.Close();
                return dt;
            }
        }
        public DataTable GetAllSubCategory()
        {
            this.Initialize();
            int nRecAffected = 0;
            DataTable dt = new DataTable();
            using (cnUniversal)
            {
                cmdUniversal.CommandText = "GetAllSubCategory";

                this.daUniversal.SelectCommand = cmdUniversal;
                this.cnUniversal.Open();
                nRecAffected = this.daUniversal.Fill(dt);
                this.Close();
                return dt;
            }
        }
        public DataTable GetAllUnit()
        {
            this.Initialize();
            int nRecAffected = 0;
            DataTable dt = new DataTable();
            using (cnUniversal)
            {
                cmdUniversal.CommandText = "GetAllUnit";

                this.daUniversal.SelectCommand = cmdUniversal;
                this.cnUniversal.Open();
                nRecAffected = this.daUniversal.Fill(dt);
                this.Close();
                return dt;
            }
        }
        public DataTable GetAllManufacturer()
        {
            this.Initialize();
            int nRecAffected = 0;
            DataTable dt = new DataTable();
            using (cnUniversal)
            {
                cmdUniversal.CommandText = "GetAllManufacturer";

                this.daUniversal.SelectCommand = cmdUniversal;
                this.cnUniversal.Open();
                nRecAffected = this.daUniversal.Fill(dt);
                this.Close();
                return dt;
            }
        }
        public DataTable GetAllColour()
        {
            this.Initialize();
            int nRecAffected = 0;
            DataTable dt = new DataTable();
            using (cnUniversal)
            {
                cmdUniversal.CommandText = "GetAllColour";

                this.daUniversal.SelectCommand = cmdUniversal;
                this.cnUniversal.Open();
                nRecAffected = this.daUniversal.Fill(dt);
                this.Close();
                return dt;
            }
        }

        public int SaveItemAllData(ItemMasterMVCModal modal)
        {
            int nRecAffected = 0;
            try
            {
                this.Initialize();

                using (cmdUniversal)
                {
                    cnUniversal.Open();
                    cmdUniversal = new SqlCommand("SPCreateItem1", cnUniversal);
                    cmdUniversal.CommandType = CommandType.StoredProcedure;
                    // SqlCommandBuilder.DeriveParameters(cmdUniversal);
                    SqlDataAdapter da = new SqlDataAdapter(cmdUniversal);
                 
                    cmdUniversal.Parameters.AddWithValue("@ItemCode", modal.ItemCode);
                    cmdUniversal.Parameters.AddWithValue("@ItemName", modal.ItemFullName);
                    cmdUniversal.Parameters.AddWithValue("@Material", modal.Material);
                    cmdUniversal.Parameters.AddWithValue("@ManufacturerId", modal.ManufacturerId);
                    cmdUniversal.Parameters.AddWithValue("@CategoryId", modal.ItemCategoryId);
                    cmdUniversal.Parameters.AddWithValue("@SubCategoryId", modal.ItemSubCategoryId);
                    cmdUniversal.Parameters.AddWithValue("@ColourId", modal.ColourId);
                    cmdUniversal.Parameters.AddWithValue("@UnitId", modal.UnitId);
                    cmdUniversal.Parameters.AddWithValue("@HSNCode", modal.HSNCODE);
                    cmdUniversal.Parameters.AddWithValue("@GSTRate", modal.GSTRate);
                    cmdUniversal.Parameters.AddWithValue("@PurchaseCost", modal.PurchaseCost);
                    cmdUniversal.Parameters.AddWithValue("@SellingPrice", modal.SellingPrice);
                    
 
                    nRecAffected = cmdUniversal.ExecuteNonQuery();
                    
                    this.Close();
                   

                }
            }
            catch (Exception ex)
            {
                string ss=ex.StackTrace;
            }
            return nRecAffected;
        }


        public DataTable SeachItemAllData(String id)
        {
            {
                this.Initialize();
                int nRecAffected = 0;
                DataTable dt = new DataTable();
                using (cnUniversal)
                {
                    cmdUniversal.CommandText = "SearchItemMaster";
                    cmdUniversal.Parameters.Add("@ItemCode", SqlDbType.VarChar).Value = id;
                    this.daUniversal.SelectCommand = cmdUniversal;
                    this.cnUniversal.Open();
                    nRecAffected = this.daUniversal.Fill(dt);
                    this.Close();
                    return dt;
                }
            }
        }

        public int UpdateItemAllData(ItemMasterMVCModal modal ,string ItemCode)
        {
            int nRecAffected = 0;
            try
            {
                this.Initialize();

                using (cmdUniversal)
                {
                    cnUniversal.Open();
                    cmdUniversal = new SqlCommand("EditItemMasterData", cnUniversal);
                    cmdUniversal.CommandType = CommandType.StoredProcedure;
                    // SqlCommandBuilder.DeriveParameters(cmdUniversal);
                    SqlDataAdapter da = new SqlDataAdapter(cmdUniversal);
                    cmdUniversal.Parameters.AddWithValue("@ItemCode",ItemCode);
                    cmdUniversal.Parameters.AddWithValue("@ItemName", modal.ItemFullName);
                    cmdUniversal.Parameters.AddWithValue("@Material", modal.Material);
                    cmdUniversal.Parameters.AddWithValue("@ManufacturerId", modal.ManufacturerId);
                    cmdUniversal.Parameters.AddWithValue("@CategoryId", modal.ItemCategoryId);
                    cmdUniversal.Parameters.AddWithValue("@SubCategoryId", modal.ItemSubCategoryId);
                    cmdUniversal.Parameters.AddWithValue("@ColourId", modal.ColourId);
                    cmdUniversal.Parameters.AddWithValue("@UnitId", modal.UnitId);
                    cmdUniversal.Parameters.AddWithValue("@HSNCode", modal.HSNCODE);
                    cmdUniversal.Parameters.AddWithValue("@GSTRate", modal.GSTRate);
                    cmdUniversal.Parameters.AddWithValue("@PurchaseCost", modal.PurchaseCost);
                    cmdUniversal.Parameters.AddWithValue("@SellingPrice", modal.SellingPrice);
                    nRecAffected = cmdUniversal.ExecuteNonQuery();
                    this.Close();

                }
            }
            catch (Exception ex)
            {

            }
            return nRecAffected;
        }
    }
}

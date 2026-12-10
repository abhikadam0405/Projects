using System;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StandardMetals.MODEL;
using System.Data;
using System.Data.SqlClient;
using StandardMetals.CommonLibrary;

namespace StandardMetals.DAL
{
    public class SupplierMasterDAL
    {

        // GET ALL SUPPLIER

        public List<SupplierMasterModel> GetAllSupplier()
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);

            SqlCommand cmd = new SqlCommand("dbo.Get_AllSupplierMaster_June26", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            da.Fill(dt);

            List<SupplierMasterModel> lst = new List<SupplierMasterModel>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new SupplierMasterModel
                    {
                        Id = Convert.ToInt32(dr["Id"]),

                        SuppCode = dr["SuppCode"].ToString(),
                        SuppName = dr["SuppName"].ToString(),
                        ContactPerson = dr["ContactPerson"].ToString(),
                        BranchName = dr["Branch"].ToString(),

                        Address1 = dr["Address1"].ToString(),
                        Address2 = dr["Address2"].ToString(),

                        CityName = dr["CityName"].ToString(),
                        StateName = dr["StateName"].ToString(),
                        PinCode = dr["PinCode"].ToString(),
                        CountryName = dr["CountryName"].ToString(),

                        EmailID = dr["EmailID"].ToString(),
                        Telephone = dr["Telephone"].ToString(),
                        Mobile = dr["Mobile"].ToString(),
                        Fax = dr["Fax"].ToString(),
                        Website = dr["Website"].ToString(),
                        GSTIN = dr["GSTIN"].ToString(),
                        Remarks = dr["Remarks"].ToString(),

                        CountryId = dr["CountryId"] == DBNull.Value
                            ? 0 : Convert.ToInt32(dr["CountryId"]),

                        StateId = dr["StateId"] == DBNull.Value
                            ? 0 : Convert.ToInt32(dr["StateId"]),

                        CityId = dr["CityId"] == DBNull.Value
                            ? 0 : Convert.ToInt32(dr["CityId"]),

                        BranchId = dr["BranchId"] == DBNull.Value
                            ? 0 : Convert.ToInt32(dr["BranchId"])
                    });
                }
            }

            return lst;
        }


        // GET SUPPLIER BY ID FOR EDIT

        public SupplierMasterModel GetSupplierById(int id)
        {
            SupplierMasterModel model = null;

            using (SqlConnection cn = new SqlConnection(ConncetionClass.conn))
            {
                SqlCommand cmd = new SqlCommand("Get_SupplierMaster_ById", cn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", id);

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];

                    model = new SupplierMasterModel
                    {
                        Id = Convert.ToInt32(dr["Id"]),

                        SuppCode = dr["SuppCode"].ToString(),
                        SuppName = dr["SuppName"].ToString(),
                        ContactPerson = dr["ContactPerson"].ToString(),
                        BranchName = dr["Branch"].ToString(),

                        Address1 = dr["Address1"].ToString(),
                        Address2 = dr["Address2"].ToString(),

                        CityName = dr["City"].ToString(),
                        StateName = dr["State"].ToString(),
                        PinCode = dr["PinCode"].ToString(),
                        CountryName = dr["Country"].ToString(),

                        EmailID = dr["EmailID"].ToString(),
                        Telephone = dr["Telephone"].ToString(),
                        Mobile = dr["Mobile"].ToString(),
                        Fax = dr["Fax"].ToString(),
                        Website = dr["Website"].ToString(),
                        GSTIN = dr["GSTIN"].ToString(),
                        Remarks = dr["Remarks"].ToString(),

                        CountryId = dr["CountryId"] == DBNull.Value
                            ? 0 : Convert.ToInt32(dr["CountryId"]),

                        StateId = dr["StateId"] == DBNull.Value
                            ? 0 : Convert.ToInt32(dr["StateId"]),

                        CityId = dr["CityId"] == DBNull.Value
                            ? 0 : Convert.ToInt32(dr["CityId"]),

                        BranchId = dr["BranchId"] == DBNull.Value
                            ? 0 : Convert.ToInt32(dr["BranchId"])
                    };
                }
            }

            return model;
        }


        // INSERT SUPPLIER


        public int InsertSupplierWithItems(SupplierMasterModel model, List<SupplierItemRowModel> items)
        {
            int supplierId = 0;

            using (SqlConnection cn = new SqlConnection(ConncetionClass.conn))
            {
                cn.Open();

                using (SqlTransaction tran = cn.BeginTransaction())
                {
                    try
                    {
                        // 1. INSERT SUPPLIER

                        SqlCommand cmd = new SqlCommand("dbo.Insert_SupplierMaster_June26AM", cn, tran);
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@SuppName", model.SuppName);
                        cmd.Parameters.AddWithValue("@RawMaterial", true);
                        cmd.Parameters.AddWithValue("@ContactPerson", model.ContactPerson);
                        cmd.Parameters.AddWithValue("@BranchId", 1);
                        cmd.Parameters.AddWithValue("@Address1", (object)model.Address1 ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Address2", (object)model.Address2 ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@CityId", model.CityId);
                        cmd.Parameters.AddWithValue("@StateId", model.StateId);
                        cmd.Parameters.AddWithValue("@PinCode", string.IsNullOrWhiteSpace(model.PinCode) ? (object)DBNull.Value : Convert.ToDecimal(model.PinCode));
                        cmd.Parameters.AddWithValue("@CountryId", model.CountryId);
                        cmd.Parameters.AddWithValue("@EmailID", (object)model.EmailID ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Telephone", string.IsNullOrWhiteSpace(model.Telephone) ? (object)DBNull.Value : Convert.ToDecimal(model.Telephone));
                        cmd.Parameters.AddWithValue("@Mobile", string.IsNullOrWhiteSpace(model.Mobile) ? (object)DBNull.Value : Convert.ToDecimal(model.Mobile));
                        cmd.Parameters.AddWithValue("@Fax", (object)model.Fax ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Website", (object)model.Website ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@GSTIN", (object)model.GSTIN ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Remarks", (object)model.Remarks ?? DBNull.Value);

                        // OUTPUT SUPPLIER ID

                        SqlParameter outputId = cmd.Parameters.Add("@NewSupplierId", SqlDbType.Int);
                        outputId.Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        supplierId = Convert.ToInt32(outputId.Value);

                        if (supplierId <= 0)
                        {
                            throw new Exception("Supplier ID was not generated.");
                        }

                        // 2. INSERT SUPPLIER VS ITEM

                        if (items != null)
                        {
                            foreach (SupplierItemRowModel item in items)
                            {
                                if (item != null && item.ItemId > 0)
                                {
                                    SqlCommand mapCmd = new SqlCommand("sp_insertsupvsitemAM", cn, tran);
                                    mapCmd.CommandType = CommandType.StoredProcedure;
                                    mapCmd.Parameters.AddWithValue("@SupplierId", supplierId);
                                    mapCmd.Parameters.AddWithValue("@ItemId", item.ItemId);
                                    mapCmd.ExecuteNonQuery();
                                }
                            }
                        }

                        // 3. COMMIT TRANSACTION

                        tran.Commit();

                        return supplierId;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }        // UPDATE SUPPLIER

        public int UpdateSupplier(SupplierMasterModel model)
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);

            SqlCommand cmd = new SqlCommand("Update_SupplierMaster", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", model.Id);

            cmd.Parameters.AddWithValue("@SuppCode", model.SuppCode);
            cmd.Parameters.AddWithValue("@SuppName", model.SuppName);
            cmd.Parameters.AddWithValue("@ContactPerson", model.ContactPerson);
            cmd.Parameters.AddWithValue("@Branch", model.BranchName);

            cmd.Parameters.AddWithValue("@Address1", model.Address1);
            cmd.Parameters.AddWithValue("@Address2", model.Address2);

            cmd.Parameters.AddWithValue("@City", model.CityName);
            cmd.Parameters.AddWithValue("@State", model.StateName);

            cmd.Parameters.AddWithValue("@PinCode",
                string.IsNullOrWhiteSpace(model.PinCode)
                ? (object)DBNull.Value : Convert.ToDecimal(model.PinCode));

            cmd.Parameters.AddWithValue("@Country", model.CountryName);

            cmd.Parameters.AddWithValue("@EmailID", model.EmailID);

            cmd.Parameters.AddWithValue("@Telephone",
                string.IsNullOrWhiteSpace(model.Telephone)
                ? (object)DBNull.Value : Convert.ToDecimal(model.Telephone));

            cmd.Parameters.AddWithValue("@Mobile",
                string.IsNullOrWhiteSpace(model.Mobile)
                ? (object)DBNull.Value : Convert.ToDecimal(model.Mobile));

            cmd.Parameters.AddWithValue("@Fax", model.Fax);
            cmd.Parameters.AddWithValue("@Website", model.Website);
            cmd.Parameters.AddWithValue("@GSTIN", model.GSTIN);
            cmd.Parameters.AddWithValue("@Remarks", model.Remarks);

            cn.Open();

            int result = cmd.ExecuteNonQuery();

            cn.Close();

            return result;
        }


        // GET ALL COUNTRIES

        public List<SupplierMasterModel> GetCountries()
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);

            SqlCommand cmd = new SqlCommand("dbo.Get_AllCountry_June26", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            da.Fill(dt);

            List<SupplierMasterModel> lstCountries = new List<SupplierMasterModel>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lstCountries.Add(new SupplierMasterModel
                    {
                        CountryId = Convert.ToInt32(dr["CountryId"]),
                        CountryName = dr["CountryName"].ToString()
                    });
                }
            }

            return lstCountries;
        }


        // GET STATES BY COUNTRY ID

        public List<SupplierMasterModel> GetStates(int CountryId)
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);

            SqlCommand cmd = new SqlCommand("dbo.Get_StateByCountryId_June26", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@CountryId", CountryId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            da.Fill(dt);

            List<SupplierMasterModel> lstStates = new List<SupplierMasterModel>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lstStates.Add(new SupplierMasterModel
                    {
                        StateId = Convert.ToInt32(dr["StateId"]),
                        StateName = dr["StateName"].ToString(),
                    });
                }
            }

            return lstStates;
        }


        // GET CITIES BY STATE ID

        public List<SupplierMasterModel> GetCities(int StateId)
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);

            SqlCommand cmd = new SqlCommand("dbo.Get_CityByStateId_June26", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@StateId", StateId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            da.Fill(dt);

            List<SupplierMasterModel> lstCities = new List<SupplierMasterModel>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lstCities.Add(new SupplierMasterModel
                    {
                        CityId = Convert.ToInt32(dr["CityId"]),
                        CityName = dr["CityName"].ToString(),
                    });
                }
            }

            return lstCities;
        }

    }
}


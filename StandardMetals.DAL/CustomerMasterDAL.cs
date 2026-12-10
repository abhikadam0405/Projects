using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StandardMetals.MODEL;
using System.Data;
using System.Data.SqlClient;

namespace StandardMetals.DAL
{
    public class CustomerMasterDAL
    {

        public List<CustomerMasterModel> GetAllCustomer()
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);

            SqlCommand cmd = new SqlCommand("Get_AllCustomerMaster_June26", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            da.Fill(dt);

            List<CustomerMasterModel> lst = new List<CustomerMasterModel>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CustomerMasterModel
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        CustCode = dr["CustCode"].ToString(),
                        CustName = dr["CustName"].ToString(),
                        ContactPerson = dr["ContactPerson"].ToString(),
                        Branch = dr["Branch"].ToString(),
                        Address1 = dr["Address1"].ToString(),
                        Address2 = dr["Address2"].ToString(),
                        City = dr["City"].ToString(),
                        State = dr["State"].ToString(),
                        PinCode = dr["PinCode"].ToString(),
                        Country = dr["Country"].ToString(),
                        EmailID = dr["EmailId"].ToString(),
                        Telephone = dr["Telephone"].ToString(),
                        Mobile = dr["Mobile"].ToString(),
                        Fax = dr["Fax"].ToString(),
                        Website = dr["Website"].ToString(),
                        GSTIN = dr["GSTIN"].ToString(),
                        Remarks = dr["Remarks"].ToString()
                    });
                }
            }

            return lst;
        }

        public List<CustomerMasterModel> GetCountries()
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);
            SqlCommand cmd = new SqlCommand("dbo.GetCountryMaster_June26", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            List<CustomerMasterModel> lst = new List<CustomerMasterModel>();
            foreach (DataRow dr in dt.Rows)
            {
                lst.Add(new CustomerMasterModel { CountryId = Convert.ToInt32(dr["CountryId"]), Country = dr["CountryName"].ToString() });
            }
            return lst;
        }

        public List<CustomerMasterModel> GetState(int CountryId)
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);
            SqlCommand cmd = new SqlCommand("dbo.GetStateMaster_June26", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CountryId", CountryId);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            List<CustomerMasterModel> lst = new List<CustomerMasterModel>();
            foreach (DataRow dr in dt.Rows)
            {
                lst.Add(new CustomerMasterModel { StateId = Convert.ToInt32(dr["StateId"]), State = dr["StateName"].ToString() });
            }
            return lst;
        }

        public List<CustomerMasterModel> GetCity(int StateId)
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);
            SqlCommand cmd = new SqlCommand("dbo.Get_CityByStateId_June26", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@StateId", StateId);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            List<CustomerMasterModel> lst = new List<CustomerMasterModel>();
            foreach (DataRow dr in dt.Rows)
            {
                lst.Add(new CustomerMasterModel { CityId = Convert.ToInt32(dr["CityId"]), City = dr["CityName"].ToString() });
            }
            return lst;
        }

        public CustomerMasterModel GetCustomerById(int id)
        {
            CustomerMasterModel model = null;

            using (SqlConnection cn = new SqlConnection(ConncetionClass.conn))
            {
                SqlCommand cmd = new SqlCommand("Get_CustomerMaster_ById_June26", cn);
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Id", id);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    {
                        DataTable dt = new DataTable();

                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            DataRow dr = dt.Rows[0];

                            model = new CustomerMasterModel
                            {
                                Id = Convert.ToInt32(dr["Id"]),

                                CustCode = dr["CustCode"].ToString(),
                                CustName = dr["CustName"].ToString(),
                                ContactPerson = dr["ContactPerson"].ToString(),
                                Branch = dr["Branch"].ToString(),

                                Address1 = dr["Address1"].ToString(),
                                Address2 = dr["Address2"].ToString(),

                                // City
                                CityId = dr["CityId"] == DBNull.Value
                                    ? 0
                                    : Convert.ToInt32(dr["CityId"]),

                               // City = dr["CityName"].ToString(),

                                // State
                                StateId = dr["StateId"] == DBNull.Value
                                    ? 0
                                    : Convert.ToInt32(dr["StateId"]),

                               // State = dr["State"].ToString(),

                                PinCode = dr["PinCode"].ToString(),

                                // Country
                                CountryId = dr["CountryId"] == DBNull.Value
                                    ? 0
                                    : Convert.ToInt32(dr["CountryId"]),

                                //Country = dr["Country"].ToString(),

                                EmailID = dr["EmailId"].ToString(),
                                Telephone = dr["Telephone"].ToString(),
                                Mobile = dr["Mobile"].ToString(),
                                Fax = dr["Fax"].ToString(),
                                Website = dr["Website"].ToString(),
                                GSTIN = dr["GSTIN"].ToString(),
                                Remarks = dr["Remarks"].ToString()
                            };
                        }
                    }
                }
            }

            return model;
        }

        public int InsertCustomerWithItems(CustomerMasterModel model, List<CustomerItemRowModel> items)
        {
            if (model == null) throw new ArgumentNullException("model");

            using (SqlConnection cn = new SqlConnection(ConncetionClass.conn))
            {
                cn.Open();
                using (SqlTransaction tran = cn.BeginTransaction())
                {
                    try
                    {
                        SqlCommand cmd = new SqlCommand("Insert_CustomerMaster_June26AM", cn, tran);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@CustName", model.CustName);
                        cmd.Parameters.AddWithValue("@ContactPerson", model.ContactPerson);
                        cmd.Parameters.AddWithValue("@Branch", string.IsNullOrWhiteSpace(model.Branch) ? "Katraj" : model.Branch);
                        cmd.Parameters.AddWithValue("@Address1", model.Address1);
                        cmd.Parameters.AddWithValue("@Address2", (object)model.Address2 ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@CityId", model.CityId);
                        cmd.Parameters.AddWithValue("@StateId", model.StateId);
                        cmd.Parameters.AddWithValue("@PinCode", model.PinCode);
                        cmd.Parameters.AddWithValue("@CountryId", model.CountryId);
                        cmd.Parameters.AddWithValue("@EmailID", model.EmailID);
                        cmd.Parameters.AddWithValue("@Telephone", string.IsNullOrWhiteSpace(model.Telephone) ? (object)DBNull.Value : model.Telephone);
                        cmd.Parameters.AddWithValue("@Mobile", model.Mobile);
                        cmd.Parameters.AddWithValue("@Fax", (object)model.Fax ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Website", (object)model.Website ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@GSTIN", (object)model.GSTIN ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Remarks", (object)model.Remarks ?? DBNull.Value);

                        SqlParameter outputId = cmd.Parameters.Add("@NewCustomerId", SqlDbType.Int);
                        outputId.Direction = ParameterDirection.Output;

                        cmd.ExecuteNonQuery();

                        int customerId = Convert.ToInt32(outputId.Value);
                        if (customerId <= 0) throw new Exception("Customer ID was not generated.");

                        if (items != null)
                        {
                            foreach (CustomerItemRowModel item in items)
                            {
                                if (item != null && item.ItemId > 0)
                                {
                                    SqlCommand mapCmd = new SqlCommand("Sp_insertcustvsitem", cn, tran);
                                    mapCmd.Parameters.AddWithValue("@CustomerId", customerId);
                                    mapCmd.Parameters.AddWithValue("@ItemId", item.ItemId);
                                    mapCmd.ExecuteNonQuery();
                                }
                            }
                        }

                        tran.Commit();
                        return customerId;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        public int UpdateCustomer(CustomerMasterModel model)
        {
            if (model == null) throw new ArgumentNullException("model");

            using (SqlConnection cn = new SqlConnection(ConncetionClass.conn))
            {
                SqlCommand cmd = new SqlCommand("Update_CustomerMaster_June26", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", model.Id);
                cmd.Parameters.AddWithValue("@ContactPerson", model.ContactPerson);
                cmd.Parameters.AddWithValue("@Branch", string.IsNullOrWhiteSpace(model.Branch) ? "Katraj" : model.Branch);
                cmd.Parameters.AddWithValue("@Address1", model.Address1);
                cmd.Parameters.AddWithValue("@Address2", (object)model.Address2 ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CityId", model.CityId);
                cmd.Parameters.AddWithValue("@StateId", model.StateId);
                cmd.Parameters.AddWithValue("@PinCode", model.PinCode);
                cmd.Parameters.AddWithValue("@CountryId", model.CountryId);
                cmd.Parameters.AddWithValue("@EmailID", model.EmailID);
                cmd.Parameters.AddWithValue("@Telephone", string.IsNullOrWhiteSpace(model.Telephone) ? (object)DBNull.Value : model.Telephone);
                cmd.Parameters.AddWithValue("@Mobile", model.Mobile);
                cmd.Parameters.AddWithValue("@Fax", (object)model.Fax ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Website", (object)model.Website ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@GSTIN", (object)model.GSTIN ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Remarks", (object)model.Remarks ?? DBNull.Value);

                cn.Open();
                int result = cmd.ExecuteNonQuery();
                return result;
            }
        }

    }
}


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
    public class EmployeeMasterDAL
    {
        // GET ALL EMPLOYEES

        public List<EmployeeMasterModel> GetAllEmployee()
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);

            SqlCommand cmd = new SqlCommand("dbo.Get_AllEmployeeMaster_June26", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            da.Fill(dt);

            List<EmployeeMasterModel> lst = new List<EmployeeMasterModel>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeMasterModel
                    {
                        ESrNo = Convert.ToInt32(dr["ESrNo"]),

                        EmpCode = dr["EmpCode"].ToString(),
                        Title = dr["Title"].ToString(),
                        FirstName = dr["FirstName"].ToString(),
                        MiddleName = dr["MiddleName"].ToString(),
                        LastName = dr["LastName"].ToString(),

                        ContactNo = dr["ContactNo"].ToString(),
                        MobileNo = dr["MobileNo"].ToString(),
                        EmailId = dr["EmailId"].ToString(),

                        DOB = dr["DOB"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["DOB"]),

                        GID = dr["GID"] == DBNull.Value ? 0 : Convert.ToInt32(dr["GID"]),
                        GenderName = dr["Gender"].ToString(),

                        BloodGroupID = dr["BloodGroupID"] == DBNull.Value ? 0 : Convert.ToInt32(dr["BloodGroupID"]),
                        BloodGroupName = dr["BloodGroup"].ToString(),

                        MSID = dr["MSID"] == DBNull.Value ? 0 : Convert.ToInt32(dr["MSID"]),
                        MaritalStatusName = dr["MaritalStatus"].ToString(),

                        CTC = dr["CTC"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["CTC"]),
                        GrossAmount = dr["GrossAmount"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["GrossAmount"]),

                        TempAddress = dr["TempAddress"].ToString(),
                        DocumentName = dr["DocumentName"].ToString(),
                        TrainingDetails = dr["TrainingDetails"].ToString(),
                        PanNo = dr["PanNo"].ToString(),
                        ESICACCNO = dr["ESICACCNO"].ToString(),
                        AutoMail = dr["AutoMail"].ToString(),

                        LeaveId = dr["LeaveId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["LeaveId"]),
                        LeaveName = dr["LeaveName"].ToString(),

                        AttendanceID = dr["AttendanceID"] == DBNull.Value ? 0 : Convert.ToInt32(dr["AttendanceID"]),
                        EmpPhoto = dr["EmpPhoto"].ToString(),

                        DateofJoin = dr["DateofJoin"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["DateofJoin"]),

                        QualificationId = dr["QualificationId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["QualificationId"]),
                        QualificationName = dr["QualificationName"].ToString(),

                        DesignationId = dr["DesignationId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["DesignationId"]),
                        DesignationName = dr["DesignationName"].ToString(),

                        DepartmentId = dr["did"] == DBNull.Value ? 0 : Convert.ToInt32(dr["did"]),
                        DepartmentName = dr["DepartmentName"].ToString(),

                        CategoryId = dr["CategoryId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["CategoryId"]),
                        CategoryName = dr["CategoryName"].ToString(),

                        WeekOffId = dr["WID"] == DBNull.Value ? 0 : Convert.ToInt32(dr["WID"]),
                        WeekOffName = dr["WeekOff"].ToString(),

                        ContractorId = dr["ContractorId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["ContractorId"]),
                        ContractorName = dr["ContractorName"].ToString(),

                        StaffId = dr["StaffId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["StaffId"]),
                        TypeOfStaffName = dr["TypeOfStaff"].ToString(),

                        PayTypeId = dr["PayTypeId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["PayTypeId"]),
                        PayTypeName = dr["PayTypeName"].ToString(),

                        UnitId = dr["UnitId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["UnitId"]),
                        UnitName = dr["UnitName"].ToString(),

                        AadharNo = dr["AadharNo"].ToString(),

                        Balance = dr["Balance"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["Balance"]),

                        PermanentAddress = dr["PermanentAddress"].ToString(),
                        Asset = dr["Asset"].ToString(),
                        ApprasalHistory = dr["ApprasalHistory"].ToString(),
                        PFAccNo = dr["PFAccNo"].ToString(),
                        IsLeft = dr["IsLeft"].ToString(),

                        LeftDate = dr["LeftDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["LeftDate"]),

                        CityId = dr["CityId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["CityId"]),
                        StateId = dr["StateId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["StateId"]),
                        CountryId = dr["CountryId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["CountryId"]),
                        cid = dr["cid"] == DBNull.Value ? 0 : Convert.ToInt32(dr["cid"]),
                        TempESrNo = dr["TempESrNo"] == DBNull.Value ? 0 : Convert.ToInt32(dr["TempESrNo"])
                    });
                }
            }

            return lst;
        }


        // GET EMPLOYEE BY ID FOR EDIT

        public EmployeeMasterModel GetEmployeeById(int id)
        {
            EmployeeMasterModel model = null;

            using (SqlConnection cn = new SqlConnection(ConncetionClass.conn))
            {
                SqlCommand cmd = new SqlCommand("Get_EmployeeMasterById_June26", cn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ESrNo", id);

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];

                    model = new EmployeeMasterModel
                    {
                        ESrNo = Convert.ToInt32(dr["ESrNo"]),

                        EmpCode = dr["EmpCode"].ToString(),
                        Title = dr["Title"].ToString(),
                        FirstName = dr["FirstName"].ToString(),
                        MiddleName = dr["MiddleName"].ToString(),
                        LastName = dr["LastName"].ToString(),

                        ContactNo = dr["ContactNo"].ToString(),
                        MobileNo = dr["MobileNo"].ToString(),
                        EmailId = dr["EmailId"].ToString(),

                        DOB = dr["DOB"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["DOB"]),

                        GID = dr["GID"] == DBNull.Value ? 0 : Convert.ToInt32(dr["GID"]),
                        BloodGroupID = dr["BloodGroupID"] == DBNull.Value ? 0 : Convert.ToInt32(dr["BloodGroupID"]),
                        MSID = dr["MSID"] == DBNull.Value ? 0 : Convert.ToInt32(dr["MSID"]),

                        CTC = dr["CTC"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["CTC"]),
                        GrossAmount = dr["GrossAmount"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["GrossAmount"]),

                        TempAddress = dr["TempAddress"].ToString(),
                        DocumentName = dr["DocumentName"].ToString(),
                        TrainingDetails = dr["TrainingDetails"].ToString(),
                        PanNo = dr["PanNo"].ToString(),
                        ESICACCNO = dr["ESICACCNO"].ToString(),
                        AutoMail = dr["AutoMail"].ToString(),

                        LeaveId = dr["LeaveId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["LeaveId"]),
                        AttendanceID = dr["AttendanceID"] == DBNull.Value ? 0 : Convert.ToInt32(dr["AttendanceID"]),
                        EmpPhoto = dr["EmpPhoto"].ToString(),

                        DateofJoin = dr["DateofJoin"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["DateofJoin"]),

                        QualificationId = dr["QualificationId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["QualificationId"]),
                        DesignationId = dr["DesignationId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["DesignationId"]),
                        DepartmentId = dr["did"] == DBNull.Value ? 0 : Convert.ToInt32(dr["did"]),
                        CategoryId = dr["CategoryId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["CategoryId"]),
                        WeekOffId = dr["WID"] == DBNull.Value ? 0 : Convert.ToInt32(dr["WID"]),
                        ContractorId = dr["ContractorId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["ContractorId"]),
                        StaffId = dr["StaffId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["StaffId"]),
                        PayTypeId = dr["PayTypeId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["PayTypeId"]),
                        UnitId = dr["UnitId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["UnitId"]),

                        AadharNo = dr["AadharNo"].ToString(),

                        Balance = dr["Balance"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["Balance"]),

                        PermanentAddress = dr["PermanentAddress"].ToString(),
                        Asset = dr["Asset"].ToString(),
                        ApprasalHistory = dr["ApprasalHistory"].ToString(),
                        PFAccNo = dr["PFAccNo"].ToString(),
                        IsLeft = dr["IsLeft"].ToString(),

                        LeftDate = dr["LeftDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["LeftDate"]),

                        CityId = dr["CityId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["CityId"]),
                        StateId = dr["StateId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["StateId"]),
                        CountryId = dr["CountryId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["CountryId"]),
                        cid = dr["cid"] == DBNull.Value ? 0 : Convert.ToInt32(dr["cid"]),
                        TempESrNo = dr["TempESrNo"] == DBNull.Value ? 0 : Convert.ToInt32(dr["TempESrNo"])
                    };
                }
            }

            return model;
        }


        // INSERT EMPLOYEE

        public int InsertEmployee(EmployeeMasterModel model)
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);

            SqlCommand cmd = new SqlCommand("Insert_EmployeeMaster_June26", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@EmpCode", (object)model.EmpCode ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Title", (object)model.Title ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FirstName", (object)model.FirstName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@MiddleName", (object)model.MiddleName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@LastName", (object)model.LastName ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@ContactNo", (object)model.ContactNo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@MobileNo", (object)model.MobileNo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@EmailId", (object)model.EmailId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DOB", (object)model.DOB ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@GID", (object)model.GID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@BloodGroupID", (object)model.BloodGroupID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@MSID", (object)model.MSID ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@CTC", (object)model.CTC ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@GrossAmount", (object)model.GrossAmount ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@TempAddress", (object)model.TempAddress ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DocumentName", (object)model.DocumentName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TrainingDetails", (object)model.TrainingDetails ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PanNo", (object)model.PanNo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ESICACCNO", (object)model.ESICACCNO ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@AutoMail", (object)model.AutoMail ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@LeaveId", (object)model.LeaveId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@AttendanceID", (object)model.AttendanceID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@EmpPhoto", (object)model.EmpPhoto ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DateofJoin", (object)model.DateofJoin ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@QualificationId", (object)model.QualificationId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DesignationId", (object)model.DesignationId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@did", (object)model.DepartmentId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@CategoryId", (object)model.CategoryId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@WID", (object)model.WeekOffId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ContractorId", (object)model.ContractorId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@StaffId", (object)model.StaffId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PayTypeId", (object)model.PayTypeId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@UnitId", (object)model.UnitId ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@AadharNo", (object)model.AadharNo ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@Balance", (object)model.Balance ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PermanentAddress", (object)model.PermanentAddress ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Asset", (object)model.Asset ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ApprasalHistory", (object)model.ApprasalHistory ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PFAccNo", (object)model.PFAccNo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IsLeft", (object)model.IsLeft ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@LeftDate", (object)model.LeftDate ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@CityId", (object)model.CityId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@StateId", (object)model.StateId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@CountryId", (object)model.CountryId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@cid", (object)model.cid ?? DBNull.Value);

            cn.Open();

            int result = Convert.ToInt32(cmd.ExecuteScalar());

            cn.Close();

            return result;
        }


        // UPDATE EMPLOYEE

        public int UpdateEmployee(EmployeeMasterModel model)
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);

            SqlCommand cmd = new SqlCommand("Update_EmployeeMaster_June26", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ESrNo", model.ESrNo);

            cmd.Parameters.AddWithValue("@EmpCode", (object)model.EmpCode ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Title", (object)model.Title ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FirstName", (object)model.FirstName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@MiddleName", (object)model.MiddleName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@LastName", (object)model.LastName ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@ContactNo", (object)model.ContactNo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@MobileNo", (object)model.MobileNo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@EmailId", (object)model.EmailId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DOB", (object)model.DOB ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@GID", (object)model.GID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@BloodGroupID", (object)model.BloodGroupID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@MSID", (object)model.MSID ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@CTC", (object)model.CTC ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@GrossAmount", (object)model.GrossAmount ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@TempAddress", (object)model.TempAddress ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DocumentName", (object)model.DocumentName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TrainingDetails", (object)model.TrainingDetails ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PanNo", (object)model.PanNo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ESICACCNO", (object)model.ESICACCNO ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@AutoMail", (object)model.AutoMail ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@LeaveId", (object)model.LeaveId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@AttendanceID", (object)model.AttendanceID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@EmpPhoto", (object)model.EmpPhoto ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DateofJoin", (object)model.DateofJoin ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@QualificationId", (object)model.QualificationId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DesignationId", (object)model.DesignationId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@did", (object)model.DepartmentId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@CategoryId", (object)model.CategoryId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@WID", (object)model.WeekOffId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ContractorId", (object)model.ContractorId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@StaffId", (object)model.StaffId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PayTypeId", (object)model.PayTypeId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@UnitId", (object)model.UnitId ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@AadharNo", (object)model.AadharNo ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@Balance", (object)model.Balance ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PermanentAddress", (object)model.PermanentAddress ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Asset", (object)model.Asset ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ApprasalHistory", (object)model.ApprasalHistory ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@PFAccNo", (object)model.PFAccNo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IsLeft", (object)model.IsLeft ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@LeftDate", (object)model.LeftDate ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@CityId", (object)model.CityId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@StateId", (object)model.StateId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@CountryId", (object)model.CountryId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@cid", (object)model.cid ?? DBNull.Value);

            cn.Open();

            int result = cmd.ExecuteNonQuery();

            cn.Close();

            return result;
        }


        // GET ALL QUALIFICATION

        public List<EmployeeMasterModel> GetAllQualification()
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);

            SqlCommand cmd = new SqlCommand("SP_GetAllQualification", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            da.Fill(dt);

            List<EmployeeMasterModel> lst = new List<EmployeeMasterModel>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeMasterModel
                    {
                        DropdownValue = Convert.ToInt32(dr["QualificationId"]),
                        DropdownText = dr["QualificationName"].ToString()
                    });
                }
            }

            return lst;
        }


        // GET ALL DESIGNATION

        public List<EmployeeMasterModel> GetAllDesignation()
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);

            SqlCommand cmd = new SqlCommand("SP_GetAllDesignation", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            da.Fill(dt);

            List<EmployeeMasterModel> lst = new List<EmployeeMasterModel>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeMasterModel
                    {
                        DropdownValue = Convert.ToInt32(dr["DesignationId"]),
                        DropdownText = dr["DesignationName"].ToString()
                    });
                }
            }

            return lst;
        }


        // GET ALL DEPARTMENT

        public List<EmployeeMasterModel> GetAllDepartment()
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);

            SqlCommand cmd = new SqlCommand("SP_GetAllDepartment", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            da.Fill(dt);

            List<EmployeeMasterModel> lst = new List<EmployeeMasterModel>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeMasterModel
                    {
                        DropdownValue = Convert.ToInt32(dr["did"]),
                        DropdownText = dr["dname"].ToString()
                    });
                }
            }

            return lst;
        }


        // GET ALL CATEGORY

        public List<EmployeeMasterModel> GetAllCategory()
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);

            SqlCommand cmd = new SqlCommand("SP_GetAllCategory", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            da.Fill(dt);

            List<EmployeeMasterModel> lst = new List<EmployeeMasterModel>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeMasterModel
                    {
                        DropdownValue = Convert.ToInt32(dr["CategoryId"]),
                        DropdownText = dr["CategoryName"].ToString()
                    });
                }
            }

            return lst;
        }


        // GET ALL WEEK OFF

        public List<EmployeeMasterModel> GetAllWeekOff()
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);

            SqlCommand cmd = new SqlCommand("SP_GetAllWeekOff", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            da.Fill(dt);

            List<EmployeeMasterModel> lst = new List<EmployeeMasterModel>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeMasterModel
                    {
                        DropdownValue = Convert.ToInt32(dr["WID"]),
                        DropdownText = dr["WeekOff"].ToString()
                    });
                }
            }

            return lst;
        }


        // GET ALL CONTRACTOR

        public List<EmployeeMasterModel> GetAllContractor()
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);

            SqlCommand cmd = new SqlCommand("SP_GetAllContractor", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            da.Fill(dt);

            List<EmployeeMasterModel> lst = new List<EmployeeMasterModel>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeMasterModel
                    {
                        DropdownValue = Convert.ToInt32(dr["ContractorId"]),
                        DropdownText = dr["ContractorName"].ToString()
                    });
                }
            }

            return lst;
        }


        // GET ALL STAFF TYPE

        public List<EmployeeMasterModel> GetAllStaffType()
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);

            SqlCommand cmd = new SqlCommand("SP_GetAllStaffType", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            da.Fill(dt);

            List<EmployeeMasterModel> lst = new List<EmployeeMasterModel>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeMasterModel
                    {
                        DropdownValue = Convert.ToInt32(dr["StaffId"]),
                        DropdownText = dr["TypeOfStaff"].ToString()
                    });
                }
            }

            return lst;
        }


        // GET ALL PAY TYPE

        public List<EmployeeMasterModel> GetAllPayType()
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);

            SqlCommand cmd = new SqlCommand("SP_GetAllPayType", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            da.Fill(dt);

            List<EmployeeMasterModel> lst = new List<EmployeeMasterModel>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeMasterModel
                    {
                        DropdownValue = Convert.ToInt32(dr["PayTypeId"]),
                        DropdownText = dr["PayTypeName"].ToString()
                    });
                }
            }

            return lst;
        }


        // GET ALL UNIT

        public List<EmployeeMasterModel> GetAllUnit()
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);

            SqlCommand cmd = new SqlCommand("SP_GetAllUnit", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            da.Fill(dt);

            List<EmployeeMasterModel> lst = new List<EmployeeMasterModel>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeMasterModel
                    {
                        DropdownValue = Convert.ToInt32(dr["UnitId"]),
                        DropdownText = dr["UnitName"].ToString()
                    });
                }
            }

            return lst;
        }


        // GET ALL GENDER

        public List<EmployeeMasterModel> GetAllGender()
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);

            SqlCommand cmd = new SqlCommand("SP_GetAllGender", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            da.Fill(dt);

            List<EmployeeMasterModel> lst = new List<EmployeeMasterModel>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeMasterModel
                    {
                        DropdownValue = Convert.ToInt32(dr["GID"]),
                        DropdownText = dr["Gender"].ToString()
                    });
                }
            }

            return lst;
        }


        // GET ALL BLOOD GROUP

        public List<EmployeeMasterModel> GetAllBloodGroup()
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);

            SqlCommand cmd = new SqlCommand("SP_GetAllBloodGroup", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            da.Fill(dt);

            List<EmployeeMasterModel> lst = new List<EmployeeMasterModel>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeMasterModel
                    {
                        DropdownValue = Convert.ToInt32(dr["BloodGroupID"]),
                        DropdownText = dr["BloodGroup"].ToString()
                    });
                }
            }

            return lst;
        }


        // GET ALL MARITAL STATUS

        public List<EmployeeMasterModel> GetAllMaritalStatus()
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);

            SqlCommand cmd = new SqlCommand("SP_GetAllMaritalStatus", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            da.Fill(dt);

            List<EmployeeMasterModel> lst = new List<EmployeeMasterModel>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeMasterModel
                    {
                        DropdownValue = Convert.ToInt32(dr["MSID"]),
                        DropdownText = dr["MaritalStatus"].ToString()
                    });
                }
            }

            return lst;
        }


        // GET ALL LEAVE RULE

        public List<EmployeeMasterModel> GetAllLeaveRule()
        {
            SqlConnection cn = new SqlConnection(ConncetionClass.conn);

            SqlCommand cmd = new SqlCommand("SP_GetAllLeaveRule", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            da.Fill(dt);

            List<EmployeeMasterModel> lst = new List<EmployeeMasterModel>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new EmployeeMasterModel
                    {
                        DropdownValue = Convert.ToInt32(dr["LeaveId"]),
                        DropdownText = dr["LeaveName"].ToString()
                    });
                }
            }

            return lst;
        }

    }
}

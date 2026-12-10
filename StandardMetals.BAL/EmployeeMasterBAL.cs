
using System;
using System.Collections.Generic;
using StandardMetals.DAL;
using StandardMetals.MODEL;
using StandardMetals.CommonLibrary;

namespace StandardMetals.BAL
{
    public class EmployeeMasterBAL
    {
        EmployeeMasterDAL dl = new EmployeeMasterDAL();

        public List<EmployeeMasterModel> GetAllEmployee()
        {
            try
            {
                return dl.GetAllEmployee();
            }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("EmployeeMasterBAL - GetAllEmployee", ex);
                throw;
            }
        }

        public EmployeeMasterModel GetEmployeeById(int id)
        {
            try
            {
                return dl.GetEmployeeById(id);
            }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("EmployeeMasterBAL - GetEmployeeById", ex);
                throw;
            }
        }

        public int InsertEmployee(EmployeeMasterModel model)
        {
            try
            {
                return dl.InsertEmployee(model);
            }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("EmployeeMasterBAL - InsertEmployee", ex);
                throw;
            }
        }

        public int UpdateEmployee(EmployeeMasterModel model)
        {
            try
            {
                return dl.UpdateEmployee(model);
            }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("EmployeeMasterBAL - UpdateEmployee", ex);
                throw;
            }
        }

        public List<EmployeeMasterModel> GetAllQualification()
        {
            try { return dl.GetAllQualification(); }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("EmployeeMasterBAL - GetAllQualification", ex);
                throw;
            }
        }

        public List<EmployeeMasterModel> GetAllDesignation()
        {
            try { return dl.GetAllDesignation(); }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("EmployeeMasterBAL - GetAllDesignation", ex);
                throw;
            }
        }

        public List<EmployeeMasterModel> GetAllDepartment()
        {
            try { return dl.GetAllDepartment(); }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("EmployeeMasterBAL - GetAllDepartment", ex);
                throw;
            }
        }

        public List<EmployeeMasterModel> GetAllCategory()
        {
            try { return dl.GetAllCategory(); }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("EmployeeMasterBAL - GetAllCategory", ex);
                throw;
            }
        }

        public List<EmployeeMasterModel> GetAllWeekOff()
        {
            try { return dl.GetAllWeekOff(); }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("EmployeeMasterBAL - GetAllWeekOff", ex);
                throw;
            }
        }

        public List<EmployeeMasterModel> GetAllContractor()
        {
            try { return dl.GetAllContractor(); }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("EmployeeMasterBAL - GetAllContractor", ex);
                throw;
            }
        }

        public List<EmployeeMasterModel> GetAllStaffType()
        {
            try { return dl.GetAllStaffType(); }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("EmployeeMasterBAL - GetAllStaffType", ex);
                throw;
            }
        }

        public List<EmployeeMasterModel> GetAllPayType()
        {
            try { return dl.GetAllPayType(); }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("EmployeeMasterBAL - GetAllPayType", ex);
                throw;
            }
        }

        public List<EmployeeMasterModel> GetAllUnit()
        {
            try { return dl.GetAllUnit(); }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("EmployeeMasterBAL - GetAllUnit", ex);
                throw;
            }
        }

        public List<EmployeeMasterModel> GetAllGender()
        {
            try { return dl.GetAllGender(); }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("EmployeeMasterBAL - GetAllGender", ex);
                throw;
            }
        }

        public List<EmployeeMasterModel> GetAllBloodGroup()
        {
            try { return dl.GetAllBloodGroup(); }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("EmployeeMasterBAL - GetAllBloodGroup", ex);
                throw;
            }
        }

        public List<EmployeeMasterModel> GetAllMaritalStatus()
        {
            try { return dl.GetAllMaritalStatus(); }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("EmployeeMasterBAL - GetAllMaritalStatus", ex);
                throw;
            }
        }

        public List<EmployeeMasterModel> GetAllLeaveRule()
        {
            try { return dl.GetAllLeaveRule(); }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("EmployeeMasterBAL - GetAllLeaveRule", ex);
                throw;
            }
        }
    }
}

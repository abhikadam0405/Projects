using System;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace MODEL
{
    public class CheckDuplicateCustomerNameAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return ValidationResult.Success;
            }

            string CustName = value.ToString().Trim();

            string str = @"Data Source=208.91.198.174;Initial Catalog=aaliml4n_MVC_ERP;Integrated Security=False;uid=erpmvcuser;password=Mvcerp@123";

            SqlConnection cn = new SqlConnection(str);
            SqlCommand cmd = new SqlCommand("Sp_Duplicatecst", cn);
                
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@CustName", CustName);

                    cn.Open();

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count > 0)
                    {
                        return new ValidationResult("Customer Name Already Exists");
                    }
                
             

            return ValidationResult.Success;
        }
    }
}
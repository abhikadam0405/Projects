
using System;
using System.ComponentModel.DataAnnotations;
using System.Data.SqlClient;
using System.Data;

namespace StandardMetals.MODEL.CustomValidation
{
    public class CheckDuplicateItemNameAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value,ValidationContext validationContext)
        {
            string itemName = Convert.ToString(value);

            if (string.IsNullOrWhiteSpace(itemName))
            {
                return ValidationResult.Success;
            }

           string str = @"Data Source=208.91.198.174;Initial Catalog=aaliml4n_MVC_ERP;Integrated Security=False;uid=erpmvcuser;password=Mvcerp@123";
            SqlConnection con = new SqlConnection(str);

            SqlCommand cmd = new SqlCommand("Sp_DuplicateItemname", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.CommandTimeout = 30;

            cmd.Parameters.Add("@ItemName", SqlDbType.VarChar, 200).Value =itemName.Trim();

            con.Open();

            int count = Convert.ToInt32(cmd.ExecuteScalar());

            con.Close();

            if (count > 0)  
            {
                return new ValidationResult("This Item Name already exists. Please enter another name.");
            }

            return ValidationResult.Success;
        }
    }
}
   
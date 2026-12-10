using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace StandardMetals.MODEL
{
    public class CustomValidationClass : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value != null)
            {
                string ValueName = value.ToString();
                string str = @"Data Source = 208.91.198.174; Initial Catalog = aaliml4n_MVC_ERP; Integrated Security = False; uid = erpmvcuser; password = Mvcerp@123";
                SqlConnection con = new SqlConnection(str);
                SqlCommand cmd = new SqlCommand("SpCustomVal", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ValName", ValueName);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                DataTable dt = new DataTable();
                da.Fill(ds);
                dt = ds.Tables[0];
                if (dt.Rows.Count == 0)
                {
                    return ValidationResult.Success;
                }
                else
                {
                    return new ValidationResult("Duplicate Name is not Allowed");

                }
            }
            return new ValidationResult("ItemName is Required");
        }
    }
    public class ItemMasterMVCModal
    {
        //public int ID { get; set; }
        public string ItemCode { get; set; }
        //public string ItemCodeNo { get; set; }
        //public string ItemName { get; set; }

        [CustomValidationClass]
        [Required(ErrorMessage = "Select Manufacturer")]
        public string ItemFullName { get; set; }
        [Required(ErrorMessage = "Select Manufacturer")]
        public int ManufacturerId { get; set; }
        [Required(ErrorMessage = "Enter Material Name")]
        public string Material { get; set; }
        [Required(ErrorMessage = "Select Category")]
        public int ItemCategoryId { get; set; }
        [Required(ErrorMessage = "Select Sub Category")]
        public int ItemSubCategoryId { get; set; }
        [Required(ErrorMessage = "Select Color")]
        public int ColourId { get; set; }

        [Required(ErrorMessage = "Select Unit Of Measurement")]
        public int UnitId { get; set; }
        [Required(ErrorMessage = "Housing Code is Required")]
        public string HSNCODE { get; set; }
        [Required(ErrorMessage = "Gst Rate Is Required")]
        public decimal GSTRate { get; set; }
        [Required(ErrorMessage = "Purchase Cost Is Required")]
        public decimal PurchaseCost { get; set; }
        [Required(ErrorMessage = "Selling Price Is Required")]
        public decimal SellingPrice { get; set; }

        //public int CategoryId { get; set; }
        //public int SubCategoryId { get; set; }

        ////below are unused property
        public string ManufacturerName { get; set; }
        //public string ItemType { get; set; }
        //public string ItemSubType { get; set; }
        public string ColourName { get; set; }
        //public string Color { get; set; }

        public string UnitName { get; set; }

        //public string Username { get; set; }
        //public string LoginBranch { get; set; }
        //public bool RawMaterial { get; set; }
        //public string ItemCategory { get; set; }
        // public string ItemSubCategory { get; set; }
        public string ItemCategoryName { get; set; }
        public string ItemSubCategoryName { get; set; }

        //public string City { get; set; }

    }
}

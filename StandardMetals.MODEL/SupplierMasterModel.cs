using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StandardMetals.MODEL
{
    public class SupplierMasterModel
    {
        public int Id { get; set; }

        public string SuppCode { get; set; }

        [Required(ErrorMessage = "Supplier Name is required")]
        [StringLength(100, ErrorMessage = "Supplier Name cannot exceed 100 characters")]
        public string SuppName { get; set; }

        [Required(ErrorMessage = "Contact Person is required")]
        [StringLength(100)]
        public string ContactPerson { get; set; }

        [Required(ErrorMessage = "Branch Name is required")]
        [StringLength(100)]
        public string BranchName { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(200)]
        public string Address1 { get; set; }

        [StringLength(200)]
        public string Address2 { get; set; }

        [StringLength(50)]
        public string CityName { get; set; }

        [StringLength(50)]
        public string StateName { get; set; }

        [Required(ErrorMessage = "PIN Code is required")]
        [RegularExpression(@"^[1-9][0-9]{5}$",ErrorMessage = "Enter a valid 6-digit PIN Code")]
        public string PinCode { get; set; }

        public string CountryName { get; set; }

        [Required(ErrorMessage = "Email ID is required")]
        [EmailAddress(ErrorMessage = "Enter a valid Email Address")]
        [StringLength(100)]
        public string EmailID { get; set; }

        public string Telephone { get; set; }

        [Required(ErrorMessage = "Mobile Number is required")]
        [RegularExpression(@"^[6-9][0-9]{9}$",ErrorMessage = "Enter a valid 10-digit Mobile Number")]
        public string Mobile { get; set; }

        [StringLength(20)]
        public string Fax { get; set; }

        public string Website { get; set; }

        public string GSTIN { get; set; }

        public string Remarks { get; set; }

        public int BranchId { get; set; }

        [Required(ErrorMessage = "Please select a Country")]
        public int CountryId { get; set; }

        [Required(ErrorMessage = "Please select a State")]
        public int StateId { get; set; }

        [Required(ErrorMessage = "Please select a City")]
        public int CityId { get; set; }

        public string ItemRowsJson { get; set; }

        public List<SupplierItemRowModel> ItemRows { get; set; }

    }
}

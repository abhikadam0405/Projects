
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MODEL;

namespace StandardMetals.MODEL
{
    public class CustomerMasterModel
    {
        public int Id { get; set; }

        public string CustCode { get; set; }

        [Required(ErrorMessage = "Customer Name is required")]
        [CheckDuplicateCustomerName(ErrorMessage = "Name already Exist")]
        public string CustName { get; set; }

        [Required(ErrorMessage = "Contact Person is required")]
        public string ContactPerson { get; set; }

        [Required(ErrorMessage = "Branch is required")]
        public string Branch { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
        public string Address1 { get; set; }

        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
        public string Address2 { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a City")]
        public int CityId { get; set; }

        public string City { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a State")]
        public int StateId { get; set; }

        public string State { get; set; }

        [Required(ErrorMessage = "PIN Code is required")]
        [RegularExpression(@"^[1-9][0-9]{5}$", ErrorMessage = "Enter a valid 6-digit PIN Code")]
        public string PinCode { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a Country")]
        public int CountryId { get; set; }

        public string Country { get; set; }

        [Required(ErrorMessage = "Email ID is required")]
        [EmailAddress(ErrorMessage = "Enter a valid Email Address")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        public string EmailID { get; set; }

        public string Telephone { get; set; }

        [Required(ErrorMessage = "Mobile Number is required")]
        [RegularExpression(@"^[6-9][0-9]{9}$", ErrorMessage = "Enter a valid 10-digit Mobile Number")]
        public string Mobile { get; set; }

        [StringLength(20, ErrorMessage = "Fax cannot exceed 20 characters")]
        public string Fax { get; set; }

        [StringLength(200, ErrorMessage = "Website cannot exceed 200 characters")]
        public string Website { get; set; }

       // [RegularExpression(@"^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][1-9A-Z]Z[0-9A-Z]$", ErrorMessage = "Enter a valid GSTIN")]
        public string GSTIN { get; set; }

        [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters")]
        public string Remarks { get; set; }

        public string Action { get; set; }

        public string Username { get; set; }

        public string LoginBranch { get; set; }
        public string ItemRowsJson { get; set; }
        public List<CustomerItemRowModel> ItemRows { get; set; }
    }
}


using System;
using System.ComponentModel.DataAnnotations;

namespace StandardMetals.MODEL
{
    public class EmployeeMasterModel
    {
        public int ESrNo { get; set; }

        [StringLength(20)]
        public string EmpCode { get; set; }

        [StringLength(20)]
        public string Title { get; set; }

        // First Name
        [Required(ErrorMessage = "First Name is required")]
        [StringLength(20, ErrorMessage = "First Name cannot exceed 20 characters")]
        public string FirstName { get; set; }

        [StringLength(15)]
        public string MiddleName { get; set; }

        // Last Name
        [Required(ErrorMessage = "Last Name is required")]
        [StringLength(15, ErrorMessage = "Last Name cannot exceed 15 characters")]
        public string LastName { get; set; }

        // Contact Number
        [Required(ErrorMessage = "Contact Number is required")]
        [StringLength(10, MinimumLength = 10,
            ErrorMessage = "Contact Number must contain 10 digits")]
        [RegularExpression(@"^[0-9]{10}$",
            ErrorMessage = "Enter a valid 10-digit Contact Number")]
        public string ContactNo { get; set; }

        [StringLength(10)]
        [RegularExpression(@"^[0-9]{0,10}$",
            ErrorMessage = "Mobile number must contain up to 10 digits")]
        public string MobileNo { get; set; }

        // Email
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        [StringLength(150)]
        public string EmailId { get; set; }

        // Date of Birth
        [Required(ErrorMessage = "Date of Birth is required")]
        [DataType(DataType.Date)]
        public DateTime? DOB { get; set; }

        // Gender
        [Required(ErrorMessage = "Please select Gender")]
        public int? GID { get; set; }

        public string GenderName { get; set; }

        public int? BloodGroupID { get; set; }
        public string BloodGroupName { get; set; }

        // Marital Status
        [Required(ErrorMessage = "Please select Marital Status")]
        public int? MSID { get; set; }

        public string MaritalStatusName { get; set; }

        // CTC
        public decimal? CTC { get; set; }

        public decimal? GrossAmount { get; set; }

        public string TempAddress { get; set; }
        public string DocumentName { get; set; }
        public string TrainingDetails { get; set; }

        // PAN Number
       
        public string PanNo { get; set; }

        public string ESICACCNO { get; set; }
        public string AutoMail { get; set; }

        public int? LeaveId { get; set; }
        public string LeaveName { get; set; }

        public int? AttendanceID { get; set; }
        public string EmpPhoto { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateofJoin { get; set; }

        public int? QualificationId { get; set; }
        public string QualificationName { get; set; }

        public int? DesignationId { get; set; }
        public string DesignationName { get; set; }

        public int? DepartmentId { get; set; }
        public string DepartmentName { get; set; }

        public int? CategoryId { get; set; }
        public string CategoryName { get; set; }

        public int? WeekOffId { get; set; }
        public string WeekOffName { get; set; }

        public int? ContractorId { get; set; }
        public string ContractorName { get; set; }

        public int? StaffId { get; set; }
        public string TypeOfStaffName { get; set; }

        public int? PayTypeId { get; set; }
        public string PayTypeName { get; set; }

        public int? UnitId { get; set; }
        public string UnitName { get; set; }

        // Aadhaar Number (Optional)
        public string AadharNo { get; set; }

        public decimal? Balance { get; set; }

        public string PermanentAddress { get; set; }
        public string Asset { get; set; }
        public string ApprasalHistory { get; set; }
        public string PFAccNo { get; set; }
        public string IsLeft { get; set; }

        [DataType(DataType.Date)]
        public DateTime? LeftDate { get; set; }

        // City
        [Required(ErrorMessage = "Please select City")]
        public int? CityId { get; set; }

        // State
        [Required(ErrorMessage = "Please select State")]
        public int? StateId { get; set; }

        // Country
        [Required(ErrorMessage = "Please select Country")]
        public int? CountryId { get; set; }

        public int? cid { get; set; }
        public int? TempESrNo { get; set; }

        // Dropdown list properties
        public string DropdownText { get; set; }
        public int? DropdownValue { get; set; }
    }
}

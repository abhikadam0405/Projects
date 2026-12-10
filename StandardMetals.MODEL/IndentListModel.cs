using System;

namespace StandardMetals.MODEL
{
    public class IndentListModel
    {
        // HEADER DETAILS

        public int IndentId { get; set; }

        public string IndentNoAutoGen { get; set; }

        public int? IndentTypeId { get; set; }

        public string IndentType { get; set; }

        public DateTime? IndentDate { get; set; }

        public string IndentTime { get; set; }

        public string Remark { get; set; }

        public string CreatedBy { get; set; }

        public bool? StoredApproved { get; set; }

        public int TotalItems { get; set; }


        // DETAIL DETAILS

        public int? IndentDetailId { get; set; }

        public string ItemCode { get; set; }

        public string ItemName { get; set; }

        public string Specification { get; set; }

        public string DrawingNo { get; set; }

        public int? DepartmentId { get; set; }

        public string DepartmentName { get; set; }

        public int? UnitId { get; set; }

        public string UnitName { get; set; }

        public string Purpose { get; set; }

        public decimal? CurrentStock { get; set; }

        public DateTime? RequiredDate { get; set; }

        public decimal? ToOrderQuantity { get; set; }

        public string ToOrderUnit { get; set; }
        public string Description { get; set; }
    }
}
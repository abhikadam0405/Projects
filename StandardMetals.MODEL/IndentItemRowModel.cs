namespace StandardMetals.MODEL
{
    public class IndentItemRowModel
    {
        public int IndentDetailId { get; set; }

        public string ItemName { get; set; }

        public string ItemCode { get; set; }

        public string Description { get; set; }

        public string Specification { get; set; }

        public string DrawingNo { get; set; }

        public int? DepartmentId { get; set; }

        public string DepartmentName { get; set; }

        public string Purpose { get; set; }

        public decimal? CurrentStock { get; set; }

        public string RequiredDate { get; set; }

        public decimal? ToOrderQuantity { get; set; }

        public string ToOrderUnit { get; set; }
        public int IndentId { get; set; }
        public string UnitName { get; set; }
    }
}
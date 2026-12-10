using System;
using System.Collections.Generic;

namespace StandardMetals.MODEL
{
    public class IndentMasterModel
    {
        public int IndentId { get; set; }

        public string IndentNoAutoGen { get; set; }
            
        public int? IndentNo { get; set; }

        public int? IndentTypeId { get; set; }

        public DateTime? IndentDate { get; set; }

        public string IndentTime { get; set; }

        public string Note { get; set; }

        public string Remark { get; set; }

        public string CreatedBy { get; set; }

        public string ApprovedBy { get; set; }

        public DateTime? ApprovedDate { get; set; }

        public string ApprovedTime { get; set; }

        public bool? StoredApproved { get; set; }

        public string purchaseOrService { get; set; }

        public string ItemType { get; set; }

        public bool? ShortClose { get; set; }

        public string ShortCloseReson { get; set; }

        public string UserName { get; set; }

        public string IPAddress { get; set; }

        public DateTime? systemEntryDate { get; set; }

        public int? CmpId { get; set; }

        public int? FinancialYearId { get; set; }

        public string IndentRowsJson { get; set; }

        public   List<IndentMasterModel> IndentRowsJsonList { get; set; }


    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StandardMetals.MODEL
{
   public class CategoryModel
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int ColourId { get; set; }
        public string ColourName { get; set; }
        public int UOMId { get; set; }
        public string UOMName { get; set; }

        public int SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }
        public string ItemName { get; set; }
        public string ItemCode { get; set; }
        public string Material { get; set; }

        // Item Details
        public int ManufacturerId { get; set; }

        public int ItemCategeryId { get; set; }
        public int ItemSubCatogoryId { get; set; }

        // GST and Pricing
        public string HSNCODE { get; set; }
        public decimal GSTRate { get; set; }
        public decimal PurchaseCost { get; set; }
        public decimal SellingPrice { get; set; }
    }
}

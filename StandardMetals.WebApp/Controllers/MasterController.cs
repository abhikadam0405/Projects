using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using StandardMetals.BAL;
using StandardMetals.MODEL;
using StandardMetals.CommonLibrary;
using System.Web.Script.Serialization;

namespace StandardMetals.WebApp.Controllers
{

    public class MasterController : Controller
    {
        protected override void OnException(ExceptionContext filterContext)
        {
            LogInfo.LogDetailToFile("Exception Occur", filterContext.Exception);

        }
        // GET: Master
        public ActionResult DemoForm()
        {
            return View();
        }

        [HttpGet]
        public ActionResult itemMasterFrm()
        {
            itemMasterfrmBAL bal = new itemMasterfrmBAL();
            ViewBag.ManufacturerList = bal.GetAllManufacturer();

            ViewBag.BindingCategory = bal.GetCategory();
            ViewBag.BindingColour = bal.GetColour();
            ViewBag.BindUOM = bal.GetUOM();

            return View();

        }

        //-------------------Create Partial------------

        //partial view create item
        [HttpGet]
        public ActionResult CreateItemPartial()
        {
            LogInfo.LogDetailToFile("--Create Popup opened");

            ItemMaster_MODEL_27March model = new ItemMaster_MODEL_27March();

            itemMasterfrmBAL bal = new itemMasterfrmBAL();

            ViewBag.ManufacturerList = bal.GetAllManufacturer();
            ViewBag.BindingCategory = bal.GetCategory();
            ViewBag.BindingColour = bal.GetColour();
            ViewBag.BindUOM = bal.GetUOM();

            // Supplier dropdown data
            ViewBag.SupplierList = bal.GetSuppCodeName();

            return PartialView("_CreateItem", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult itemMasterFrm(ItemMaster_MODEL_27March model)
        {
            LogInfo.LogDetailToFile("--Create item Post Directed");
            itemMasterfrmBAL bal = new itemMasterfrmBAL();
            List<SupplierCodeNameModel> validSuppliers = new List<SupplierCodeNameModel>();

            try
            {
                // 1. Item name validation
                // Enable this block if you want to validate duplicate item names
                // manually through BAL instead of using your custom validation attribute.

                /*
                if (string.IsNullOrWhiteSpace(model.ItemName))
                {
                    ModelState.AddModelError(
                        "ItemName",
                        "Item Name is required."
                    );
                }
                else if (bal.ItemNameExists(model.ItemName.Trim()))
                {
                    ModelState.AddModelError(
                        "ItemName",
                        "This Item Name already exists."
                    );
                }
                */

                // 2. Deserialize supplier grid JSON

                List<ItemSupplierRow> suppliers = new List<ItemSupplierRow>();

                if (!string.IsNullOrWhiteSpace(model.SupplierRowsJson))
                {
                    JavaScriptSerializer serializer = new JavaScriptSerializer();

                    suppliers = serializer.Deserialize<List<ItemSupplierRow>>(
                        model.SupplierRowsJson
                    ) ?? new List<ItemSupplierRow>();
                }

                // 3. Validate supplier codes against database

                validSuppliers = bal.GetSuppCodeName();

                suppliers = suppliers
                    .Where(s => s != null &&
                        !string.IsNullOrWhiteSpace(s.SuppCode))
                    .GroupBy(s => s.SuppCode.Trim(),
                        StringComparer.OrdinalIgnoreCase)
                    .Select(g =>
                    {
                        var actual = validSuppliers.FirstOrDefault(
                            x => string.Equals(
                                x.SuppCode.Trim(),
                                g.Key,
                                StringComparison.OrdinalIgnoreCase
                            )
                        );

                        return actual == null ? null :
                            new ItemSupplierRow
                            {
                                SuppCode = actual.SuppCode,
                                SuppName = actual.SuppName
                            };
                    })
                    .Where(s => s != null)
                    .ToList();

                model.SupplierRows = suppliers;

                // 4. Validate form

                if (!ModelState.IsValid)
                {
                    ViewBag.ManufacturerList = bal.GetAllManufacturer();
                    ViewBag.BindingCategory = bal.GetCategory();
                    ViewBag.BindingColour = bal.GetColour();
                    ViewBag.BindUOM = bal.GetUOM();
                    ViewBag.SupplierList = validSuppliers;
                    return PartialView("_CreateItem", model);
                }

                // 5. Save Item + Supplier relationships

                int result = bal.SaveItemMasterWithSuppliers(model, suppliers);

                if (result > 0)
                {
                    TempData["SuccessMessage"] = "Item and supplier details saved successfully!";

                    return Json(new
                    {
                        success = true,
                        redirectUrl = Url.Action("ItemMasterList1", "Master")
                    });
                }

                ViewBag.ErrorMessage = "Item was not saved.";
            }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("Item Save Error: " + ex.Message);

                ViewBag.ErrorMessage = "Error: " + ex.Message;
            }

            // 6. Reload dropdowns if save fails or exception occurs

            ViewBag.ManufacturerList = bal.GetAllManufacturer();
            ViewBag.BindingCategory = bal.GetCategory();
            ViewBag.BindingColour = bal.GetColour();
            ViewBag.BindUOM = bal.GetUOM();
            ViewBag.SupplierList = validSuppliers.Count > 0
                ? validSuppliers
                : bal.GetSuppCodeName();

            return PartialView("_CreateItem", model);
        }

        //excel file
        public ActionResult ExportItemMasterToExcel()
        {
            itemMasterfrmBAL bal = new itemMasterfrmBAL();

            List<ItemMaster_MODEL_27March> list = bal.GetAllItemMaster();

            StringBuilder sb = new StringBuilder();

            // Column headings
            sb.AppendLine("Item Code,Item Name,Manufacturer,Material,Category,Subcategory,Colour,Unit,HSN Code,GST Rate,Purchase Cost,Selling Price");

            // Add every item from the database
            foreach (var item in list)
            {
                sb.AppendLine(
                    "\"" + (item.ItemCode ?? "").Replace("\"", "\"\"") + "\"," +
                    "\"" + (item.ItemName ?? "").Replace("\"", "\"\"") + "\"," +
                    "\"" + (item.ManufacturerName ?? "").Replace("\"", "\"\"") + "\"," +
                    "\"" + (item.Material ?? "").Replace("\"", "\"\"") + "\"," +
                    "\"" + (item.ItemCategeryName ?? "").Replace("\"", "\"\"") + "\"," +
                    "\"" + (item.ItemSubCategeryName ?? "").Replace("\"", "\"\"") + "\"," +
                    "\"" + (item.ColourName ?? "").Replace("\"", "\"\"") + "\"," +
                    "\"" + (item.UOMName ?? "").Replace("\"", "\"\"") + "\"," +
                    "\"" + (item.HSNCODE ?? "").Replace("\"", "\"\"") + "\"," +
                    item.GSTRate + "," +
                    item.PurchaseCost + "," +
                    item.SellingPrice
                );
            }

            byte[] fileBytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();

            return File(fileBytes, "text/csv", "ErpItemMasterData.csv");
        }

        //List View
        public ActionResult ItemMasterList1(string searchText = null)
        {

            LogInfo.LogDetailToFile("--ItemMaster List Open");

            itemMasterfrmBAL bal = new itemMasterfrmBAL();

            // Get records from the database through BAL and DAL
            List<ItemMaster_MODEL_27March> lst = bal.GetAllItemMaster();

            // Search across all loaded records
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.Trim();

                lst = lst.Where(x =>
                    (x.ItemCode != null &&
                     x.ItemCode.IndexOf(searchText,
                         StringComparison.OrdinalIgnoreCase) >= 0)

                    || (x.ItemName != null &&
                        x.ItemName.IndexOf(searchText,
                            StringComparison.OrdinalIgnoreCase) >= 0)

                    || (x.ManufacturerName != null &&
                        x.ManufacturerName.IndexOf(searchText,
                            StringComparison.OrdinalIgnoreCase) >= 0)

                    || (x.Material != null &&
                        x.Material.IndexOf(searchText,
                            StringComparison.OrdinalIgnoreCase) >= 0)

                    || (x.ItemCategeryName != null &&
                        x.ItemCategeryName.IndexOf(searchText,
                            StringComparison.OrdinalIgnoreCase) >= 0)

                    || (x.ItemSubCategeryName != null &&
                        x.ItemSubCategeryName.IndexOf(searchText,
                            StringComparison.OrdinalIgnoreCase) >= 0)

                    || (x.ColourName != null &&
                        x.ColourName.IndexOf(searchText,
                            StringComparison.OrdinalIgnoreCase) >= 0)

                    || (x.UOMName != null &&
                        x.UOMName.IndexOf(searchText,
                            StringComparison.OrdinalIgnoreCase) >= 0)

                    || (x.HSNCODE != null &&
                        x.HSNCODE.IndexOf(searchText,
                            StringComparison.OrdinalIgnoreCase) >= 0)

                    || x.GSTRate.ToString().Contains(searchText)
                    || x.PurchaseCost.ToString().Contains(searchText)
                    || x.SellingPrice.ToString().Contains(searchText)
                ).ToList();
            }

            ViewBag.SearchText = searchText;

            return View(lst);
        }

        //[HttpGet]
        //public JsonResult CheckItemName(string itemName)
        //{
        //    itemMasterfrmBAL bal = new itemMasterfrmBAL();

        //    bool exists = false;

        //    if (!string.IsNullOrWhiteSpace(itemName))
        //    {
        //        exists = bal.ItemNameExists(itemName.Trim());
        //    }

        //    return Json(new { isAvailable = !exists },JsonRequestBehavior.AllowGet);
        //}

        [HttpPost]
        public ActionResult GetItemSubCategoryAjax(int CategoryId)
        {
            itemMasterfrmBAL bal = new itemMasterfrmBAL();

            List<CategoryModel> SubCategory = bal.GetAllSubCategoryMaster(CategoryId);

            return Json(SubCategory, JsonRequestBehavior.AllowGet);
        }

        // GET: Edit Item in Modal
        [HttpGet]
        public ActionResult EditItemPartial(int id)
        {
            itemMasterfrmBAL bal = new itemMasterfrmBAL();

            ItemMaster_MODEL_27March model = bal.UpdateItemMaster(id);

            if (model == null)
            {
                return HttpNotFound("Item not found.");
            }

            ViewBag.ManufacturerList = bal.GetAllManufacturer();
            ViewBag.BindingCategory = bal.GetCategory();
            ViewBag.BindingColour = bal.GetColour();
            ViewBag.BindUOM = bal.GetUOM();
            ViewBag.BindingSubCategory = bal.GetAllSubCategoryMaster(model.ItemCategeryId);

            return PartialView("_EditItem", model);
        }

        // POST: Update Item
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateItem(ItemMaster_MODEL_27March model)
        {
            itemMasterfrmBAL bal = new itemMasterfrmBAL();

            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Please check the entered values."
                    });
                }

                int result = bal.UpdateItemMaster(model, model.Id);

                if (result > 0)
                {
                    TempData["SuccessMessage"] = "Item updated successfully!";

                    return Json(new
                    {
                        success = true,
                        message = "Item updated successfully!",
                        redirectUrl = Url.Action("ItemMasterList1", "Master")
                    });
                }

                return Json(new
                {
                    success = false,
                    message = "Item was not updated. Please check the database procedure."
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Error while updating item: " + ex.Message
                });
            }
        }

        //Edit End Here

        //------------------------Customer Master ---------------------
        CustomerMasterBAL bl = new CustomerMasterBAL();
        public ActionResult GetAllCustomer(string searchText = "")
        {
            List<CustomerMasterModel> lst = bl.GetallCustomer();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.Trim();

                lst = lst.Where(x =>
                    (x.CustCode ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.CustName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.ContactPerson ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Branch ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Address1 ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Address2 ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.City ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.State ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.PinCode ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Country ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.EmailID ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Mobile ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Telephone ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Fax ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Website ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.GSTIN ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Remarks ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
                ).ToList();
            }

            ViewBag.SearchText = searchText;

            return View(lst);
        }

        [HttpGet]
        public ActionResult InsertCustomer()
        {
            CustomerMasterModel cm = new CustomerMasterModel();
            ViewBag.BindCountry = bl.GetCountries();
            ViewBag.BindState = new List<CustomerMasterModel>();
            ViewBag.BindCity = new List<CustomerMasterModel>();
            itemMasterfrmBAL itemBal = new itemMasterfrmBAL();
            ViewBag.ItemList = itemBal.GetAllItemMaster();
            cm.ItemRowsJson = "[]";
            return PartialView(cm);
        }

        [HttpGet]
        public ActionResult EditCustomerPartial(int id)
        {
            CustomerMasterModel model = bl.GetCustomerById(id);
            if (model == null) return HttpNotFound();
            ViewBag.BindCountry = bl.GetCountries();
            ViewBag.BindState = model.CountryId > 0 ? bl.GetState(model.CountryId) : new List<CustomerMasterModel>();
            ViewBag.BindCity = model.StateId > 0 ? bl.GetCity(model.StateId) : new List<CustomerMasterModel>();
            itemMasterfrmBAL itemBal = new itemMasterfrmBAL();
            ViewBag.ItemList = itemBal.GetAllItemMaster();
            return PartialView(model);
        }

        [HttpGet]
        public JsonResult GetCustomerStates(int CountryId)
        {
            var lst = bl.GetState(CountryId);
            var data = lst.Select(x => new SelectListItem { Value = x.StateId.ToString(), Text = x.State }).ToList();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetCustomerCities(int StateId)
        {
            var lst = bl.GetCity(StateId);
            var data = lst.Select(x => new SelectListItem { Value = x.CityId.ToString(), Text = x.City }).ToList();
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveCustomer(CustomerMasterModel model)
        {
            try
            {
                List<CustomerItemRowModel> items = new List<CustomerItemRowModel>();
                if (!string.IsNullOrWhiteSpace(model.ItemRowsJson))
                {
                    JavaScriptSerializer js = new JavaScriptSerializer();
                    items = js.Deserialize<List<CustomerItemRowModel>>(model.ItemRowsJson) ?? new List<CustomerItemRowModel>();
                }

                itemMasterfrmBAL itemBal = new itemMasterfrmBAL();
                List<ItemMaster_MODEL_27March> itemList = itemBal.GetAllItemMaster();
                List<CustomerItemRowModel> validItems = new List<CustomerItemRowModel>();

                foreach (var item in items)
                {
                    if (item != null && item.ItemId > 0)
                    {
                        var actualItem = itemList.FirstOrDefault(x => x.Id == item.ItemId);
                        if (actualItem != null && !validItems.Any(x => x.ItemId == actualItem.Id))
                        {
                            validItems.Add(new CustomerItemRowModel { ItemId = actualItem.Id, ItemCode = actualItem.ItemCode, ItemName = actualItem.ItemName });
                        }
                    }
                }

                model.ItemRows = validItems;

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                    return Json(new { success = false, message = string.Join("\n", errors) });
                }

                int result = bl.InsertCustomerWithItems(model, validItems);

                if (result > 0)
                {
                    return Json(new { success = true, redirectUrl = Url.Action("GetAllCustomer", "Master") });
                }

                return Json(new { success = false, message = "Customer could not be saved." });
            }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("Customer Save Error: " + ex.ToString());
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateCustomer(CustomerMasterModel model)
        {
            if (ModelState.IsValid)
            {
                int result = bl.UpdateCustomer(model);
                if (result > 0)
                {
                    return Json(new { success = true, redirectUrl = Url.Action("GetAllCustomer", "Master") });
                }
                return Json(new { success = false, message = "Customer record was not updated." });
            }

            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            return Json(new { success = false, message = string.Join("\n", errors) });
        }

        private void LoadCustomerData(CustomerMasterModel model)
        {
            ViewBag.BindCountry = bl.GetCountries();
            ViewBag.BindState = model.CountryId > 0 ? bl.GetState(model.CountryId) : new List<CustomerMasterModel>();
            ViewBag.BindCity = model.StateId > 0 ? bl.GetCity(model.StateId) : new List<CustomerMasterModel>();
            itemMasterfrmBAL itemBal = new itemMasterfrmBAL();
            ViewBag.ItemList = itemBal.GetAllItemMaster();
        }
        //Export to excel

        public ActionResult ExportCustomerToExcel(string searchText = "")
        {
            List<CustomerMasterModel> lst = bl.GetallCustomer();

            // search when exporting
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.Trim();

                lst = lst.Where(x =>
                    (x.CustCode ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.CustName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.ContactPerson ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Branch ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Address1 ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Address2 ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.City ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.State ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.PinCode ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Country ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.EmailID ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Mobile ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Telephone ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Fax ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Website ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.GSTIN ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Remarks ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
                ).ToList();
            }

            StringBuilder sb = new StringBuilder();

            // Excel column headings
            sb.AppendLine("Customer Code,Customer Name,Contact Person,Branch,Address 1,Address 2,City,State,Pin Code,Country,Email,Telephone,Mobile,Fax,Website,GSTIN,Remarks");

            foreach (var item in lst)
            {
                sb.AppendLine(string.Join(",", new string[]
                {
            Csv(item.CustCode),
            Csv(item.CustName),
            Csv(item.ContactPerson),
            Csv(item.Branch),
            Csv(item.Address1),
            Csv(item.Address2),
            Csv(item.City),
            Csv(item.State),
            Csv(item.PinCode),
            Csv(item.Country),
            Csv(item.EmailID),
            Csv(item.Telephone),
            Csv(item.Mobile),
            Csv(item.Fax),
            Csv(item.Website),
            Csv(item.GSTIN),
            Csv(item.Remarks)
                }));
            }

            byte[] fileBytes = Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(sb.ToString()))
                .ToArray();

            return File(fileBytes, "text/csv", "CustomerMasterData.csv");
        }

        private string Csv(string value)
        {
            return "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";
        }

        //-------------------Ends here------------

        // -----Supplier starts here---

        SupplierMasterBAL sbl = new SupplierMasterBAL();

        public ActionResult GetAllSupplier(string searchText = "")
        {
            List<SupplierMasterModel> lst = sbl.GetAllSupplier();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.Trim();

                lst = lst.Where(x =>
                    (x.SuppCode ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.SuppName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.ContactPerson ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.BranchName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Address1 ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Address2 ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.CityName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.StateName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.PinCode ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.CountryName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.EmailID ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Mobile ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Telephone ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Fax ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Website ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.GSTIN ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Remarks ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
                ).ToList();
            }

            ViewBag.SearchText = searchText;

            return View(lst);
        }

        [HttpGet]
        public ActionResult InsertSupplier()
        {
            SupplierMasterModel model = new SupplierMasterModel();

            ViewBag.CountryList = sbl.GetCountries();

            ViewBag.StateList = new List<SupplierMasterModel>();

            ViewBag.CityList = new List<SupplierMasterModel>();

            itemMasterfrmBAL itemBal = new itemMasterfrmBAL();

            ViewBag.ItemList = itemBal.GetAllItemMaster();

            model.ItemRowsJson = "[]";

            return PartialView(model);
        }

        [HttpGet]
        public ActionResult EditSupplierPartial(int id)
        {
            SupplierMasterModel model = sbl.GetSupplierById(id);

            if (model == null)
            {
                return HttpNotFound();
            }

            ViewBag.CountryList = sbl.GetCountries();

            if (model.CountryId > 0)
            {
                ViewBag.StateList = sbl.GetStates(model.CountryId);
            }
            else
            {
                ViewBag.StateList = new List<SupplierMasterModel>();
            }

            if (model.StateId > 0)
            {
                ViewBag.CityList = sbl.GetCities(model.StateId);
            }
            else
            {
                ViewBag.CityList = new List<SupplierMasterModel>();
            }

            return PartialView(model);
        }

        // SAVE POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveSupplier(SupplierMasterModel model)
        {
            try
            {
                // Get selected items
                List<SupplierItemRowModel> items = new List<SupplierItemRowModel>();

                if (!string.IsNullOrEmpty(model.ItemRowsJson))
                {
                    JavaScriptSerializer js = new JavaScriptSerializer();
                    items = js.Deserialize<List<SupplierItemRowModel>>(model.ItemRowsJson);
                }

                // Check selected items from database
                itemMasterfrmBAL itemBal = new itemMasterfrmBAL();

                List<ItemMaster_MODEL_27March> itemList = itemBal.GetAllItemMaster();

                // Validate selected items
                List<SupplierItemRowModel> validItems = new List<SupplierItemRowModel>();

                foreach (var item in items)
                {
                    if (item != null && item.ItemId > 0)
                    {
                        var actualItem = itemList.FirstOrDefault(
                            x => x.Id == item.ItemId
                        );

                        if (actualItem != null)
                        {
                            bool alreadyExists = validItems.Any(
                                x => x.ItemId == actualItem.Id
                            );

                            if (!alreadyExists)
                            {
                                SupplierItemRowModel row = new SupplierItemRowModel();

                                row.ItemId = actualItem.Id;
                                row.ItemCode = actualItem.ItemCode;
                                row.ItemName = actualItem.ItemName;

                                validItems.Add(row);
                            }
                        }
                    }
                }

                model.ItemRows = validItems;

                // Validate supplier
                if (!ModelState.IsValid)
                {
                    LoadSupplierData(model);
                    return PartialView("InsertSupplier", model);
                }

                // Get Country Name
                var country = sbl.GetCountries()
                    .FirstOrDefault(x => x.CountryId == model.CountryId);

                if (country != null)
                    model.CountryName = country.CountryName;

                // Get State Name
                var state = sbl.GetStates(model.CountryId)
                    .FirstOrDefault(x => x.StateId == model.StateId);

                if (state != null)
                    model.StateName = state.StateName;

                // Get City Name
                var city = sbl.GetCities(model.StateId)
                    .FirstOrDefault(x => x.CityId == model.CityId);

                if (city != null)
                    model.CityName = city.CityName;

                model.BranchName = model.BranchName ?? "";

                // Save Supplier and Items
                int result = sbl.InsertSupplierWithItems(model, validItems);

                if (result > 0)
                {
                    TempData["SuccessMessage"] = "Supplier and items saved successfully!";

                    return Json(new
                    {
                        success = true,
                        redirectUrl = Url.Action("GetAllSupplier", "Master")
                    });
                }

                return Json(new
                {
                    success = false,
                    message = "Supplier could not be saved."
                });
            }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile(
                    "Supplier Save Error: " + ex.ToString());

                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
        private void LoadSupplierData(SupplierMasterModel model)
        {
            ViewBag.CountryList = sbl.GetCountries();

            if (model.CountryId > 0)
                ViewBag.StateList = sbl.GetStates(model.CountryId);
            else
                ViewBag.StateList = new List<SupplierMasterModel>();

            if (model.StateId > 0)
                ViewBag.CityList = sbl.GetCities(model.StateId);
            else
                ViewBag.CityList = new List<SupplierMasterModel>();

            itemMasterfrmBAL itemBal = new itemMasterfrmBAL();

            ViewBag.ItemList = itemBal.GetAllItemMaster();
        }

        // EDIT POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateSupplier(SupplierMasterModel model)
        {
            if (ModelState.IsValid)
            {
                var country = sbl.GetCountries()
                    .FirstOrDefault(x => x.CountryId == model.CountryId);

                var state = sbl.GetStates(model.CountryId)
                    .FirstOrDefault(x => x.StateId == model.StateId);

                var city = sbl.GetCities(model.StateId)
                    .FirstOrDefault(x => x.CityId == model.CityId);

                model.CountryName = country != null ? country.CountryName : "";
                model.StateName = state != null ? state.StateName : "";
                model.CityName = city != null ? city.CityName : "";

                model.BranchName = model.BranchName ?? "";

                int result = sbl.UpdateSupplier(model);

                if (result > 0)
                {
                    TempData["SuccessMessage"] = "Supplier updated successfully!";

                    return RedirectToAction("GetAllSupplier", "Master");
                }

                ViewBag.ErrorMessage = "Supplier record was not updated.";
            }

            // Reload dropdowns if validation fails
            ViewBag.CountryList = sbl.GetCountries();

            if (model.CountryId > 0)
            {
                ViewBag.StateList = sbl.GetStates(model.CountryId);
            }
            else
            {
                ViewBag.StateList = new List<SupplierMasterModel>();
            }

            if (model.StateId > 0)
            {
                ViewBag.CityList = sbl.GetCities(model.StateId);
            }
            else
            {
                ViewBag.CityList = new List<SupplierMasterModel>();
            }

            return PartialView("EditSupplierPartial", model);
        }

        // GET STATES BY COUNTRY ID
        public JsonResult GetStates(int CountryId)
        {
            var lst = sbl.GetStates(CountryId);

            var data = lst.Select(x => new SelectListItem
            {
                Value = x.StateId.ToString(),
                Text = x.StateName
            }).ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        // GET CITIES BY STATE ID
        public JsonResult GetCities(int StateId)
        {
            var lst = sbl.GetCities(StateId);

            var data = lst.Select(x => new SelectListItem
            {
                Value = x.CityId.ToString(),
                Text = x.CityName
            }).ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        // EXPORT TO EXCEL
        public ActionResult ExportSupplierToExcel(string searchText = "")
        {
            List<SupplierMasterModel> lst = sbl.GetAllSupplier();

            // SEARCH WHEN EXPORTING
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.Trim();

                lst = lst.Where(x =>
                    (x.SuppCode ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.SuppName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.ContactPerson ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.BranchName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Address1 ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Address2 ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.CityName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.StateName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.PinCode ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.CountryName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.EmailID ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Mobile ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Telephone ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Fax ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Website ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.GSTIN ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Remarks ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
                ).ToList();
            }

            StringBuilder sb = new StringBuilder();

            // EXCEL COLUMN HEADINGS
            sb.AppendLine("Supplier Code,Supplier Name,Contact Person,Branch,Address 1,Address 2,City,State,Pin Code,Country,Email,Telephone,Mobile,Fax,Website,GSTIN,Remarks");

            foreach (var item in lst)
            {
                sb.AppendLine(string.Join(",", new string[]
                {
            Csv(item.SuppCode),
            Csv(item.SuppName),
            Csv(item.ContactPerson),
            Csv(item.BranchName),
            Csv(item.Address1),
            Csv(item.Address2),
            Csv(item.CityName),
            Csv(item.StateName),
            Csv(item.PinCode),
            Csv(item.CountryName),
            Csv(item.EmailID),
            Csv(item.Telephone),
            Csv(item.Mobile),
            Csv(item.Fax),
            Csv(item.Website),
            Csv(item.GSTIN),
            Csv(item.Remarks)
                }));
            }

            byte[] fileBytes = Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(sb.ToString()))
                .ToArray();

            return File(fileBytes, "text/csv", "SupplierMasterData.csv");
        }

        //Supplier End here

        // ---------------- EMPLOYEE MASTER STARTS HERE ----------------

        EmployeeMasterBAL ebl = new EmployeeMasterBAL();

        // 1. EMPLOYEE LIST
        public ActionResult GetAllEmployee(string searchText = "")
        {
            try
            {
                List<EmployeeMasterModel> lst = ebl.GetAllEmployee();

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    searchText = searchText.Trim();

                    lst = lst.Where(x =>
                        (x.EmpCode ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (x.FirstName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (x.MiddleName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (x.LastName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (x.MobileNo ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (x.ContactNo ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (x.EmailId ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (x.DepartmentName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (x.DesignationName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (x.QualificationName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (x.CategoryName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (x.GenderName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (x.BloodGroupName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (x.PanNo ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
                    ).ToList();
                }

                ViewBag.SearchText = searchText;

                return View(lst);
            }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("EmployeeMaster Controller - GetAllEmployee", ex);
                throw;
            }
        }

        // 2. LOAD ALL DROPDOWNS
        private void BindEmployeeDropdowns()
        {
            ViewBag.QualificationList = ebl.GetAllQualification();
            ViewBag.DesignationList = ebl.GetAllDesignation();
            ViewBag.DepartmentList = ebl.GetAllDepartment();
            ViewBag.CategoryList = ebl.GetAllCategory();
            ViewBag.WeekOffList = ebl.GetAllWeekOff();
            ViewBag.ContractorList = ebl.GetAllContractor();
            ViewBag.StaffTypeList = ebl.GetAllStaffType();
            ViewBag.PayTypeList = ebl.GetAllPayType();
            ViewBag.UnitList = ebl.GetAllUnit();
            ViewBag.GenderList = ebl.GetAllGender();
            ViewBag.BloodGroupList = ebl.GetAllBloodGroup();
            ViewBag.MaritalStatusList = ebl.GetAllMaritalStatus();
            ViewBag.LeaveRuleList = ebl.GetAllLeaveRule();
        }

        // 3. ADD EMPLOYEE - OPEN POPUP
        [HttpGet]
        public ActionResult InsertEmployee()
        {
            try
            {
                EmployeeMasterModel model = new EmployeeMasterModel();

                BindEmployeeDropdowns();

                return PartialView(model);
            }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("EmployeeMaster Controller - InsertEmployee", ex);
                throw;
            }
        }

        // 4. EDIT EMPLOYEE - OPEN POPUP
        [HttpGet]
        public ActionResult EditEmployeePartial(int id)
        {
            try
            {
                EmployeeMasterModel model = ebl.GetEmployeeById(id);

                if (model == null)
                {
                    return HttpNotFound("Employee not found.");
                }

                BindEmployeeDropdowns();

                return PartialView(model);
            }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("EmployeeMaster Controller - EditEmployeePartial", ex);
                throw;
            }
        }

        // 5. SAVE EMPLOYEE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveEmployee(EmployeeMasterModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int result = ebl.InsertEmployee(model);

                    if (result > 0)
                    {
                        TempData["SuccessMessage"] = "Employee saved successfully!";

                        return RedirectToAction("GetAllEmployee", "Master");
                    }

                    ViewBag.ErrorMessage = "Employee could not be saved.";
                }

                BindEmployeeDropdowns();

                return PartialView("InsertEmployee", model);
            }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("EmployeeMaster Controller - SaveEmployee", ex);

                ViewBag.ErrorMessage = "Error while saving employee: " + ex.Message;

                BindEmployeeDropdowns();

                return PartialView("InsertEmployee", model);
            }
        }

        // 6. UPDATE EMPLOYEE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateEmployee(EmployeeMasterModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int result = ebl.UpdateEmployee(model);

                    if (result > 0)
                    {
                        TempData["SuccessMessage"] = "Employee updated successfully!";

                        return RedirectToAction("GetAllEmployee", "Master");
                    }

                    ViewBag.ErrorMessage = "Employee record was not updated.";
                }

                BindEmployeeDropdowns();

                return PartialView("EditEmployeePartial", model);
            }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("EmployeeMaster Controller - UpdateEmployee", ex);

                ViewBag.ErrorMessage = "Error while updating employee: " + ex.Message;

                BindEmployeeDropdowns();

                return PartialView("EditEmployeePartial", model);
            }
        }

        // 7. EXPORT EMPLOYEE DATA
        public ActionResult ExportEmployeeToExcel(string searchText = "")
        {
            try
            {
                List<EmployeeMasterModel> lst = ebl.GetAllEmployee();

                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    searchText = searchText.Trim();

                    lst = lst.Where(x =>
                        (x.EmpCode ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (x.FirstName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (x.LastName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (x.MobileNo ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (x.EmailId ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (x.DepartmentName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (x.DesignationName ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
                    ).ToList();
                }

                StringBuilder sb = new StringBuilder();

                sb.AppendLine("Employee Code,Employee Name,Mobile,Contact,Email,Date of Birth,Gender,Blood Group,Marital Status,Department,Designation,Qualification,Category,Date of Joining,CTC,Gross Amount");

                foreach (var item in lst)
                {
                    sb.AppendLine(string.Join(",", new string[]
                    {
                EmployeeCsv(item.EmpCode),
                EmployeeCsv(item.FirstName + " " + item.MiddleName + " " + item.LastName),
                EmployeeCsv(item.MobileNo),
                EmployeeCsv(item.ContactNo),
                EmployeeCsv(item.EmailId),
                EmployeeCsv(item.DOB.HasValue ? item.DOB.Value.ToString("dd-MM-yyyy") : ""),
                EmployeeCsv(item.GenderName),
                EmployeeCsv(item.BloodGroupName),
                EmployeeCsv(item.MaritalStatusName),
                EmployeeCsv(item.DepartmentName),
                EmployeeCsv(item.DesignationName),
                EmployeeCsv(item.QualificationName),
                EmployeeCsv(item.CategoryName),
                EmployeeCsv(item.DateofJoin.HasValue ? item.DateofJoin.Value.ToString("dd-MM-yyyy") : ""),
                EmployeeCsv(item.CTC.HasValue ? item.CTC.Value.ToString() : ""),
                EmployeeCsv(item.GrossAmount.HasValue ? item.GrossAmount.Value.ToString() : "")
                    }));
                }

                byte[] fileBytes = Encoding.UTF8.GetPreamble()
                    .Concat(Encoding.UTF8.GetBytes(sb.ToString()))
                    .ToArray();

                return File(fileBytes, "text/csv", "EmployeeMasterData.csv");
            }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("EmployeeMaster Controller - ExportEmployeeToExcel", ex);
                throw;
            }
        }

        // CSV HELPER
        private string EmployeeCsv(string value)
        {
            return "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";
        }

        // ---------------- EMPLOYEE MASTER ENDS HERE ----------------

        //-----Indent 


        // 1. GET ALL INDENT RECORDS
        public ActionResult IndentMasterList(string searchText = null)
        {
            
            indentBAL bal = new indentBAL();
            List<IndentListModel> lst = bal.GetAllIndentMaster(searchText);
            ViewBag.SearchText = searchText;
            return View(lst);
           
        }

        // 2. EXPORT INDENT RECORDS TO EXCEL (CSV)
        public ActionResult ExportIndentMasterToExcel(string searchText = null)
        {
            indentBAL bal = new indentBAL();
            List<IndentListModel> lst = bal.GetAllIndentMaster(searchText);
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Indent No,Indent Date,Indent Time,Indent Type,Item Code,Item Name,Specification,Drawing No,Department,Purpose,Current Stock,Required Date,Required Quantity,Unit,Remark,Created By,Total Items,Approval Status");

            foreach (var item in lst)
            {
                sb.AppendLine("\"" + (item.IndentNoAutoGen ?? "").Replace("\"", "\"\"") + "\"," +
                    "\"" + (item.IndentDate.HasValue ? item.IndentDate.Value.ToString("dd-MM-yyyy") : "") + "\"," +
                    "\"" + (item.IndentTime ?? "").Replace("\"", "\"\"") + "\"," +
                    "\"" + (item.IndentType ?? "").Replace("\"", "\"\"") + "\"," +
                    "\"" + (item.ItemCode ?? "").Replace("\"", "\"\"") + "\"," +
                    "\"" + (item.ItemName ?? "").Replace("\"", "\"\"") + "\"," +
                    "\"" + (item.Specification ?? "").Replace("\"", "\"\"") + "\"," +
                    "\"" + (item.DrawingNo ?? "").Replace("\"", "\"\"") + "\"," +
                    "\"" + (item.DepartmentName ?? "").Replace("\"", "\"\"") + "\"," +
                    "\"" + (item.Purpose ?? "").Replace("\"", "\"\"") + "\"," +
                    (item.CurrentStock.HasValue ? item.CurrentStock.Value.ToString(System.Globalization.CultureInfo.InvariantCulture) : "") + "," +
                    "\"" + (item.RequiredDate.HasValue ? item.RequiredDate.Value.ToString("dd-MM-yyyy") : "") + "\"," +
                    (item.ToOrderQuantity.HasValue ? item.ToOrderQuantity.Value.ToString(System.Globalization.CultureInfo.InvariantCulture) : "") + "," +
                    "\"" + (item.UnitName ?? "").Replace("\"", "\"\"") + "\"," +
                    "\"" + (item.Remark ?? "").Replace("\"", "\"\"") + "\"," +
                    "\"" + (item.CreatedBy ?? "").Replace("\"", "\"\"") + "\"," +
                    item.TotalItems + "," +
                    "\"" + (item.StoredApproved == true ? "Approved" : "Pending") + "\"");
            }

            byte[] fileBytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
            return File(fileBytes, "text/csv", "IndentMasterData.csv");
        }

        // 3. PRINT INDENT
        public ActionResult PrintIndentMaster(string searchText = null)
        {
            indentBAL bal = new indentBAL();
            List<IndentListModel> lst = bal.GetAllIndentMaster(searchText);
            return View("PrintIndentMaster", lst);
        }

        [HttpGet]
        public ActionResult CreateIndentPartial()
        {
            indentBAL bal = new indentBAL();

            IndentMasterModel model = new IndentMasterModel();

            // INDENT NUMBER
            DataTable dtIndentNo = bal.GetIndentNoAutoGen();

            if (dtIndentNo.Rows.Count > 0 && dtIndentNo.Columns.Contains("IndentNoAutoGen"))
                model.IndentNoAutoGen = Convert.ToString(dtIndentNo.Rows[0]["IndentNoAutoGen"]);

            // DATE AND TIME
            model.IndentDate = DateTime.Today;
            model.IndentTime = DateTime.Now.ToString("HH:mm:ss");

            // INDENT TYPE DROPDOWN
            DataTable dtIndentType = bal.GetIndentType();

            List<SelectListItem> indentTypeList = new List<SelectListItem>();

            foreach (DataRow row in dtIndentType.Rows)
            {
                indentTypeList.Add(new SelectListItem
                {
                    Value = Convert.ToString(row["IndentTypeId"]),
                    Text = Convert.ToString(row["IndentType"])
                });
            }

            ViewBag.IndentTypeList = indentTypeList;

            // ITEM DROPDOWNS
            DataTable itemDT = bal.GetIndentItemDropdown();

            List<SelectListItem> itemCodeList = new List<SelectListItem>();
            List<SelectListItem> itemNameList = new List<SelectListItem>();

            foreach (DataRow row in itemDT.Rows)
            {
                itemCodeList.Add(new SelectListItem
                {
                    Value = Convert.ToString(row["ItemCode"]),
                    Text = Convert.ToString(row["ItemCode"])
                });

                itemNameList.Add(new SelectListItem
                {
                    Value = Convert.ToString(row["ItemCode"]),
                    Text = Convert.ToString(row["ItemName"])
                });
            }

            ViewBag.ItemCodeList = itemCodeList;
            ViewBag.ItemNameList = itemNameList;

            // DEPARTMENT
            DataTable dtDepartment = bal.GetDepartment();

            List<SelectListItem> departmentList = new List<SelectListItem>();

            foreach (DataRow row in dtDepartment.Rows)
            {
                departmentList.Add(new SelectListItem
                {
                    Value = Convert.ToString(row["did"]),
                    Text = Convert.ToString(row["dname"])
                });
            }

            ViewBag.DepartmentList = departmentList;

            // UNIT
            DataTable dtUnit = bal.GetUnit();

            List<SelectListItem> unitList = new List<SelectListItem>();

            foreach (DataRow row in dtUnit.Rows)
            {
                unitList.Add(new SelectListItem
                {
                    Value = Convert.ToString(row["UnitId"]),
                    Text = Convert.ToString(row["UnitName"])
                });
            }

            ViewBag.UnitList = unitList;

            return PartialView("_CreateIndent", model);
        }

        // 5. GET ITEM DETAILS BY ITEM CODE
        [HttpGet]
        public JsonResult GetIndentItemDetails(string itemCode)
        {
            indentBAL bal = new indentBAL();

            DataTable dt = bal.GetItemDetails(itemCode);

            if (dt.Rows.Count == 0)
                return Json(null, JsonRequestBehavior.AllowGet);

            DataRow dr = dt.Rows[0];

            var result = new
            {
                ItemCode = Convert.ToString(dr["ItemCode"]),
                ItemName = Convert.ToString(dr["ItemName"]),
                Description = Convert.ToString(dr["Description"]),
                Specification = Convert.ToString(dr["Specification"]),
                CurrentStock = Convert.ToString(dr["CurrentStock"]),
                DrawingNo = Convert.ToString(dr["DrawingNo"]),
                UnitId = dr["UnitId"] == DBNull.Value ? "" : Convert.ToString(dr["UnitId"]),
                UnitName = dr["UnitName"] == DBNull.Value ? "" : Convert.ToString(dr["UnitName"])
            };

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        // 6. SAVE INDENT MASTER AND DETAILS
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult SaveIndentMaster(IndentMasterModel model)
        //{
        //    indentBAL bal = new indentBAL();

        //    try
        //    {
        //        if (model == null)
        //            return Json(new { success = false, message = "Invalid Indent data." });

        //        if (!model.IndentTypeId.HasValue || model.IndentTypeId <= 0)
        //            return Json(new { success = false, message = "Please select Indent Type." });

        //        if (string.IsNullOrWhiteSpace(model.IndentRowsJson))
        //            return Json(new { success = false, message = "Please add at least one item." });

        //        JavaScriptSerializer serializer = new JavaScriptSerializer();

        //        List<IndentItemRowModel> items =serializer.Deserialize<List<IndentItemRowModel>>(model.IndentRowsJson);

        //        if (items == null || items.Count == 0)
        //            return Json(new { success = false, message = "Please add item details." });

        //        // VALIDATE INDENT TYPE
        //        DataTable dtIndentType = bal.GetIndentType();

        //        bool validIndentType = false;

        //        foreach (DataRow row in dtIndentType.Rows)
        //        {
        //            if (Convert.ToInt32(row["IndentTypeId"]) == model.IndentTypeId.Value)
        //            {
        //                validIndentType = true;
        //                break;
        //            }
        //        }

        //        if (!validIndentType)
        //        {
        //            return Json(new { success = false, message = "Invalid Indent Type selected." });
        //        }

        //        if (!validIndentType)
        //            return Json(new { success = false, message = "Invalid Indent Type selected." });

        //        // VALIDATE ITEMS
        //        foreach (var item in items)
        //        {
        //            if (item == null || string.IsNullOrWhiteSpace(item.ItemCode))
        //                return Json(new { success = false, message = "Invalid Item Code." });

        //            if (!item.DepartmentId.HasValue || item.DepartmentId <= 0)
        //                return Json(new { success = false, message = "Please select Department." });

        //            if (!item.ToOrderQuantity.HasValue || item.ToOrderQuantity <= 0)
        //                return Json(new { success = false, message = "Required Quantity must be greater than zero." });

        //            if (string.IsNullOrWhiteSpace(item.RequiredDate))
        //                return Json(new { success = false, message = "Please select Required Date." });

        //            DateTime parsedDate;

        //            if (!DateTime.TryParseExact(item.RequiredDate, "yyyy-MM-dd",
        //                System.Globalization.CultureInfo.InvariantCulture,
        //                System.Globalization.DateTimeStyles.None, out parsedDate))
        //            {
        //                return Json(new { success = false, message = "Invalid Required Date." });
        //            }
        //        }

        //        // GENERATE INDENT NUMBER
        //        DataTable dtIndentNo = bal.GetIndentNoAutoGen();

        //        if (dtIndentNo.Rows.Count == 0 ||
        //            !dtIndentNo.Columns.Contains("IndentNoAutoGen"))
        //        {
        //            return Json(new { success = false, message = "Indent number could not be generated." });
        //        }

        //        model.IndentNoAutoGen =Convert.ToString(dtIndentNo.Rows[0]["IndentNoAutoGen"]);

        //        // DATE AND TIME
        //        model.IndentDate = DateTime.Now;
        //        model.IndentTime = DateTime.Now.ToString("HH:mm:ss");

        //        // GET INDENT TYPE NAME
        //        DataRow[] selectedType = dtIndentType.Select("IndentTypeId = " + model.IndentTypeId.Value);

        //        string indentTypeName = Convert.ToString(selectedType[0]["IndentType"]);

        //        model.purchaseOrService = indentTypeName;

        //        // GET ITEM TYPE
        //        string itemType = "";

        //        foreach (var item in items)
        //        {
        //            DataTable itemDT = bal.GetItemDetails(item.ItemCode);

        //            if (itemDT.Rows.Count == 0)
        //                return Json(new { success = false, message = "Item not found: " + item.ItemCode });

        //            string currentItemType = Convert.ToString(itemDT.Rows[0]["ItemType"]);

        //            if (string.IsNullOrWhiteSpace(itemType))
        //                itemType = currentItemType;
        //            else if (itemType != currentItemType)
        //                return Json(new { success = false, message = "Please add items with the same Item Type in one Indent." });
        //        }

        //        model.ItemType = itemType;

        //        // USER DETAILS
        //        model.CreatedBy = User.Identity.IsAuthenticated
        //            ? User.Identity.Name
        //            : model.CreatedBy;

        //        model.UserName = model.CreatedBy;
        //        model.IPAddress = Request.UserHostAddress;

        //        // SAVE MASTER AND DETAILS
        //        int result = bal.SaveIndentMaster(model, items);

        //        if (result > 0)
        //        {
        //            TempData["SuccessMessage"] = "Indent saved successfully!";

        //            return Json(new
        //            {
        //                success = true,
        //                message = "Indent saved successfully!",
        //                redirectUrl = Url.Action("IndentMasterList", "Master")
        //            });
        //        }

        //        return Json(new { success = false, message = "Indent was not saved." });
        //    }
        //    catch (Exception ex)
        //    {
        //        LogInfo.LogDetailToFile("Indent Save Error: " + ex.ToString());

        //        return Json(new
        //        {
        //            success = false,
        //            message = "Error while saving Indent: " + ex.Message
        //        });
        //    }
        //}


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveIndentMaster(IndentMasterModel model)
        {
            try
            {
                indentBAL bal = new indentBAL();

                // Convert JSON into List
                JavaScriptSerializer serializer = new JavaScriptSerializer();

                List<IndentItemRowModel> items =serializer.Deserialize<List<IndentItemRowModel>>(model.IndentRowsJson);

                // Generate Indent Number
                DataTable dt = bal.GetIndentNoAutoGen();

                model.IndentNoAutoGen =Convert.ToString(dt.Rows[0]["IndentNoAutoGen"]);

               
                model.IndentDate = DateTime.Now;
                model.IndentTime = DateTime.Now.ToString("HH:mm:ss");

                // Get Indent Type Name
                DataTable dtType = bal.GetIndentType();

                DataRow[] selectedType =dtType.Select("IndentTypeId = " + model.IndentTypeId);

                model.purchaseOrService =Convert.ToString(selectedType[0]["IndentType"]);

                // Get Item Type
                DataTable itemDT = bal.GetItemDetails(items[0].ItemCode);

                model.ItemType =Convert.ToString(itemDT.Rows[0]["ItemType"]);

                // User Details
                model.CreatedBy = User.Identity.Name;
                model.UserName = User.Identity.Name;
                model.IPAddress = Request.UserHostAddress;

                // Save Master and Details
                int result = bal.SaveIndentMaster(model, items);

                if (result > 0)
                {
                    return Json(new
                    {
                        success = true,
                        message = "Indent saved successfully!",
                        redirectUrl = Url.Action("IndentMasterList", "Master")
                    });
                }

                return Json(new{success = false,message = "Indent not saved."});
            }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("Indent Save Error: " + ex.ToString());

                return Json(new{success = false,message = ex.Message});
            }
        }


        // SHOW ALL DETAILS FOR SELECTED INDENT
        [HttpGet]
        public ActionResult IndentDetails(int indentId)
        {
            indentBAL bal = new indentBAL();

            List<IndentListModel> list = bal.GetIndentDetailsById(indentId);

            if (list == null || list.Count == 0)
                return HttpNotFound();

            ViewBag.IndentId = indentId;
            ViewBag.IndentNo = list[0].IndentNoAutoGen;

            return View("IndentDetails", list);
        }

        // LOAD DETAIL EDIT POPUP
        [HttpGet]
        public ActionResult EditIndentDetailPartial(int indentDetailId)
        {
            indentBAL bal = new indentBAL();

            IndentItemRowModel model = bal.GetIndentDetailById(indentDetailId);

            if (model == null)
                return HttpNotFound();

            // DEPARTMENT DROPDOWN
            DataTable dtDepartment = bal.GetDepartment();

            List<SelectListItem> departmentList = new List<SelectListItem>();

            foreach (DataRow row in dtDepartment.Rows)
            {
                departmentList.Add(new SelectListItem
                {
                    Value = Convert.ToString(row["did"]),
                    Text = Convert.ToString(row["dname"]),
                    Selected = model.DepartmentId.HasValue && model.DepartmentId.Value == Convert.ToInt32(row["did"])

                });
            }

            ViewBag.DepartmentList = departmentList;

            // UNIT DROPDOWN
            DataTable dtUnit = bal.GetUnit();

            List<SelectListItem> unitList = new List<SelectListItem>();

            foreach (DataRow row in dtUnit.Rows)
            {
                unitList.Add(new SelectListItem
                {
                    Value = Convert.ToString(row["UnitId"]),
                    Text = Convert.ToString(row["UnitName"]),
                    Selected = model.ToOrderUnit == Convert.ToString(row["UnitId"])
                });
            }

            ViewBag.UnitList = unitList;

            return PartialView("_EditIndentDetail", model);
        }
        // UPDATE ONE DETAIL ROW

        [HttpGet]
        public ActionResult GetIndentDetailsPartial(int indentId)
        {
            indentBAL bal = new indentBAL();

            List<IndentListModel> list =bal.GetIndentDetailsById(indentId);

            if (list == null)
                list = new List<IndentListModel>();

            return PartialView("_IndentDetailsGrid", list);
        }


        //update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateIndentDetail(IndentItemRowModel model)
        {
            try
            {
                if (model.IndentDetailId <= 0)
                    return Json(new { success = false, message = "Invalid Indent Detail." });

                if (!model.DepartmentId.HasValue || model.DepartmentId <= 0)
                    return Json(new { success = false, message = "Please select Department." });

                if (!model.ToOrderQuantity.HasValue || model.ToOrderQuantity <= 0)
                    return Json(new { success = false, message = "Enter a valid Required Quantity." });

                int result = new indentBAL().UpdateIndentDetail(model);

                if (result > 0)
                {
                    return Json(new
                    {
                        success = true,
                        message = "Indent detail updated successfully!",
                        indentId = model.IndentId
                    });
                    //return Json(new
                    //{
                    //    success = true,
                    //    message = "Indent detail updated successfully!",
                    //    redirectUrl = Url.Action("IndentMasterList", "Master", new { indentId = Request.Form["IndentId"] })
                    //});
                }

                return Json(new { success = false, message = "Detail was not updated." });
            }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile("Indent Detail Update Error: " + ex.ToString());

                return Json(new { success = false, message = ex.Message });
            }
        }


        [HttpGet]
        public ActionResult EditIndentMasterPartial(int indentId)
        {
            indentBAL bal = new indentBAL();

            // Get selected master record.
            List<IndentListModel> masterList =
                bal.GetAllIndentMaster(null);

            IndentListModel master = masterList
                .FirstOrDefault(x => x.IndentId == indentId);

            if (master == null)
                return HttpNotFound("Indent not found.");

            // Get all detail rows for this Indent.
            List<IndentListModel> detailList =
                bal.GetIndentDetailsById(indentId);

            if (detailList == null)
                detailList = new List<IndentListModel>();

            // Fill master model.
            IndentMasterModel model = new IndentMasterModel();

            model.IndentId = master.IndentId;
            model.IndentNoAutoGen = master.IndentNoAutoGen;
            model.IndentTypeId = master.IndentTypeId;
            model.IndentDate = master.IndentDate;
            model.IndentTime = master.IndentTime;
            model.Remark = master.Remark;
            model.CreatedBy = master.CreatedBy;

            // Convert detail rows into JSON model.
            List<IndentItemRowModel> items = detailList.Select(x =>new IndentItemRowModel
                {
                    IndentDetailId = x.IndentDetailId ?? 0,
                    IndentId = x.IndentId,
                    UnitName = x.UnitName,
                    ItemName = x.ItemName,
                    ItemCode = x.ItemCode,

                    Description = x.Description,
                    Specification = x.Specification,
                    DrawingNo = x.DrawingNo,

                    DepartmentId = x.DepartmentId,
                    DepartmentName = x.DepartmentName,

                    Purpose = x.Purpose,
                    CurrentStock = x.CurrentStock,

                    RequiredDate = x.RequiredDate.HasValue
                        ? x.RequiredDate.Value.ToString("yyyy-MM-dd")
                        : "",

                    ToOrderQuantity = x.ToOrderQuantity,
                    ToOrderUnit = x.ToOrderUnit
                }).ToList();

            JavaScriptSerializer serializer =
                new JavaScriptSerializer();

            model.IndentRowsJson = serializer.Serialize(items);

            // Load dropdowns using your existing method.
            LoadIndentDropdowns(bal, model);

            return PartialView(model);
        }

        private void LoadIndentDropdowns(indentBAL bal,IndentMasterModel model)
        {
            // INDENT TYPE
            DataTable dtIndentType = bal.GetIndentType();

            List<SelectListItem> indentTypeList =new List<SelectListItem>();

            foreach (DataRow row in dtIndentType.Rows)
            {
                indentTypeList.Add(new SelectListItem
                {
                    Value = Convert.ToString(row["IndentTypeId"]),
                    Text = Convert.ToString(row["IndentType"]),
                    Selected = model.IndentTypeId ==Convert.ToInt32(row["IndentTypeId"])
                });
            }

            ViewBag.IndentTypeList = indentTypeList;

            // ITEM TYPE
            DataTable dtItemType = bal.GetItemType();

            List<SelectListItem> itemTypeList =new List<SelectListItem>();

            foreach (DataRow row in dtItemType.Rows)
            {
                itemTypeList.Add(new SelectListItem
                {
                    Value = Convert.ToString(row["ItemType"]),
                    Text = Convert.ToString(row["ItemType"]),
                    Selected = model.ItemType ==Convert.ToString(row["ItemType"])
                });
            }

            ViewBag.ItemTypeList = itemTypeList;

            // ITEM CODE AND ITEM NAME
            DataTable dtItems = bal.GetIndentItemDropdown();

            List<SelectListItem> itemCodeList =new List<SelectListItem>();

            List<SelectListItem> itemNameList =new List<SelectListItem>();

            foreach (DataRow row in dtItems.Rows)
            {
                itemCodeList.Add(new SelectListItem
                {
                    Value = Convert.ToString(row["ItemCode"]),
                    Text = Convert.ToString(row["ItemCode"])
                });

                itemNameList.Add(new SelectListItem
                {
                    Value = Convert.ToString(row["ItemCode"]),
                    Text = Convert.ToString(row["ItemName"])
                });
            }

            ViewBag.ItemCodeList = itemCodeList;
            ViewBag.ItemNameList = itemNameList;

            // DEPARTMENT
            DataTable dtDepartment = bal.GetDepartment();

            List<SelectListItem> departmentList =new List<SelectListItem>();

            foreach (DataRow row in dtDepartment.Rows)
            {
                departmentList.Add(new SelectListItem
                {
                    Value = Convert.ToString(row["did"]),
                    Text = Convert.ToString(row["dname"])
                });
            }

            ViewBag.DepartmentList = departmentList;

            // UNIT
            DataTable dtUnit = bal.GetUnit();

            List<SelectListItem> unitList =new List<SelectListItem>();

            foreach (DataRow row in dtUnit.Rows)
            {
                unitList.Add(new SelectListItem
                {
                    Value = Convert.ToString(row["UnitId"]),
                    Text = Convert.ToString(row["UnitName"])
                });
            }

            ViewBag.UnitList = unitList;
        }

        //update post form
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateIndentMaster(IndentMasterModel model)
        {
            try
            {
                if (model == null || model.IndentId <= 0)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid Indent."
                    });
                }

                if (!model.IndentTypeId.HasValue ||
                    model.IndentTypeId <= 0)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Please select Indent Type."
                    });
                }

                if (string.IsNullOrWhiteSpace(model.IndentRowsJson))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Please add at least one item."
                    });
                }

                JavaScriptSerializer serializer =new JavaScriptSerializer();

                List<IndentItemRowModel> items =serializer.Deserialize<List<IndentItemRowModel>>(model.IndentRowsJson);

                if (items == null || items.Count == 0)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Please add at least one item."
                    });
                }

                // Validate every submitted detail row.
                foreach (IndentItemRowModel item in items)
                {
                    if (item == null ||
                        string.IsNullOrWhiteSpace(item.ItemCode))
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Invalid item found in the grid."
                        });
                    }

                    if (!item.DepartmentId.HasValue ||
                        item.DepartmentId <= 0)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Please select Department for all items."
                        });
                    }

                    if (!item.ToOrderQuantity.HasValue ||
                        item.ToOrderQuantity <= 0)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Enter valid quantity for all items."
                        });
                    }

                    if (string.IsNullOrWhiteSpace(item.RequiredDate))
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Please select Required Date for all items."
                        });
                    }

                    // Make sure every row belongs to this master.
                    item.IndentId = model.IndentId;
                }

                // Prevent duplicate ItemCode rows.
                bool duplicateItem = items
                    .GroupBy(x => x.ItemCode.Trim(),
                        StringComparer.OrdinalIgnoreCase)
                    .Any(g => g.Count() > 1);

                if (duplicateItem)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Duplicate items are not allowed."
                    });
                }

                // Keep your existing master audit information.
                model.UserName = User.Identity.Name;
                model.IPAddress = Request.UserHostAddress;

                indentBAL bal = new indentBAL();

                int result = bal.UpdateIndentMaster(model, items);

                if (result > 0)
                {
                    TempData["SuccessMessage"] =
                        "Indent updated successfully.";

                    return Json(new
                    {
                        success = true,
                        message = "Indent updated successfully.",
                        redirectUrl = Url.Action(
                            "IndentMasterList", "Master")
                    });
                }

                return Json(new
                {
                    success = false,
                    message = "Indent was not updated."
                });
            }
            catch (Exception ex)
            {
                LogInfo.LogDetailToFile(
                    "Indent Master Update Error: " + ex.ToString());

                return Json(new
                {
                    success = false,
                    message = "Error while updating Indent: " + ex.Message
                });
            }
        }

        //Indent End-------------------------------



        public ActionResult DefaultDashboard()
        {
            return View();
        }

        [HttpGet]
        public ActionResult ItemMaster()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ItemMaster(ItemMaster_MODEL_27March model)
        {

            return View();
        }

        public ActionResult ItemMasterDemo()
        {
            return View();
        }
        [HttpGet]
        public ActionResult ItemMasterScaffolding()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ItemMasterScaffolding(ItemMaster_MODEL_27March model)
        {

            return View();
        }

        public ActionResult BindDropDownThrouHtmlSTronglyConrol()
        {
            return View();
        }
        //Company Information
        public ActionResult CompanyMaster()
        {
            return View();
        }

        // Item Master Crud from Web Api
        public async Task<ActionResult> ItemMasterFromWebApi()
        {
            // variables are used to create URI
            //string FillItemMaster = "http://localhost:62335/ItemMaster/FillItemMaster";
            string BindManufacturer = "http://localhost:62335/ItemMaster/BindManfacturer";
            string BindItemCategory = "http://localhost:62335/ItemMaster/BindCategory";
            string BindColorMaster = "http://localhost:62335/ItemMaster/BindColor";
            string BindUnitMaster = "http://localhost:62335/ItemMaster/BindUom";

            //string FillItemMaster = ConfigurationManager.AppSettings[""].ToString();

            // Code to bind FillItemMaster dropdown
            //List<ItemMasterModel> listFillItemMaster = new List<ItemMasterModel>();
            //using (HttpClient client = new HttpClient())
            //{
            //    client.BaseAddress = new Uri(FillItemMaster);
            //    client.DefaultRequestHeaders.Accept.Clear();
            //    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

            //    HttpResponseMessage response = await client.GetAsync(FillItemMaster);
            //    if (response.IsSuccessStatusCode)
            //    {

            //        var data = await response.Content.ReadAsStringAsync();
            //        //table = Newtonsoft.Json.JsonConvert.DeserializeObject<System.Data.DataTable>(data);
            //        //list = Newtonsoft.Json.JsonConvert.DeserializeObject<ItemMasterModel>(data);
            //        listFillItemMaster = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ItemMasterModel>>(data);

            //    }
            //}

            //var fillItemMasterList = listFillItemMaster.ToList();
            //ViewBag.ItemCodeList = new SelectList(fillItemMasterList, "ItemCode", "ItemCode");
            //ViewBag.ItemNameList = new SelectList(fillItemMasterList, "ItemCode", "ItemName");

            //code to bind Manufacturre dropdown
            DataTable dt = new DataTable();
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(BindManufacturer);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = await client.GetAsync(BindManufacturer);
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    //table = Newtonsoft.Json.JsonConvert.DeserializeObject<System.Data.DataTable>(data);
                    //list = Newtonsoft.Json.JsonConvert.DeserializeObject<ItemMasterModel>(data);
                    dt = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(data);

                }
            }
            List<ItemMasterModel> ManuFactList = new List<ItemMasterModel>();
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    ManuFactList.Add(new ItemMasterModel()
                    {
                        ManufacturerId = Convert.ToInt32(dt.Rows[i]["ManufacturerId"]),
                        ManufacturerName = dt.Rows[i]["ManufacturerName"].ToString()
                    });

                }
            }
            var ManufacturereList = ManuFactList;
            ViewBag.ManuList = new SelectList(ManufacturereList, "ManufacturerId", "ManufacturerName");
            // End Of the Manufacturere Binding Code dropdown

            //Code to bind Item Category dropdown
            DataTable tableIC = new DataTable();
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(BindItemCategory);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = await client.GetAsync(BindItemCategory);
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    //table = Newtonsoft.Json.JsonConvert.DeserializeObject<System.Data.DataTable>(data);
                    //list = Newtonsoft.Json.JsonConvert.DeserializeObject<ItemMasterModel>(data);
                    tableIC = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(data);

                }
            }
            List<ItemMasterModel> ItemCategoryList = new List<ItemMasterModel>();
            if (tableIC.Rows.Count > 0)
            {
                for (int i = 0; i < tableIC.Rows.Count; i++)
                {
                    ItemCategoryList.Add(new ItemMasterModel()
                    {
                        //ItemCategoryId = Convert.ToInt32(tableIC.Rows[i]["CategoryId"]),
                        CategoryId = Convert.ToInt32(tableIC.Rows[i]["CategoryId"]),
                        CategoryName = tableIC.Rows[i]["CategoryName"].ToString()
                    });

                }
            }
            var CategoryList = ItemCategoryList;
            ViewBag.CList = new SelectList(CategoryList, "CategoryId", "CategoryName");

            // End Of the Item Category Code dropdown

            //Code to Bind  Color Master dropdown

            DataTable TableColor = new DataTable();
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(BindColorMaster);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = await client.GetAsync(BindColorMaster);
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    //table = Newtonsoft.Json.JsonConvert.DeserializeObject<System.Data.DataTable>(data);
                    //list = Newtonsoft.Json.JsonConvert.DeserializeObject<ItemMasterModel>(data);
                    TableColor = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(data);

                }
            }
            List<ItemMasterModel> ColorList = new List<ItemMasterModel>();
            if (TableColor.Rows.Count > 0)
            {
                for (int i = 0; i < TableColor.Rows.Count; i++)
                {
                    ColorList.Add(new ItemMasterModel()
                    {
                        ColourId = Convert.ToInt32(TableColor.Rows[i]["ColourId"]),
                        ColourName = TableColor.Rows[i]["ColourName"].ToString()
                    });

                }
            }
            var ColorName = ColorList;
            ViewBag.ColorList = new SelectList(ColorName, "ColourId", "ColourName");

            // End Of the color Bind Master

            //Code to Bind  Unit Master dropdown

            DataTable TableUnitMaster = new DataTable();
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(BindUnitMaster);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = await client.GetAsync(BindUnitMaster);
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    //table = Newtonsoft.Json.JsonConvert.DeserializeObject<System.Data.DataTable>(data);
                    //list = Newtonsoft.Json.JsonConvert.DeserializeObject<ItemMasterModel>(data);
                    TableUnitMaster = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(data);

                }
            }
            List<ItemMasterModel> UnitList = new List<ItemMasterModel>();
            if (TableUnitMaster.Rows.Count > 0)
            {
                for (int i = 0; i < TableUnitMaster.Rows.Count; i++)
                {
                    UnitList.Add(new ItemMasterModel()
                    {
                        UnitId = Convert.ToInt32(TableUnitMaster.Rows[i]["UnitId"]),
                        UnitName = TableUnitMaster.Rows[i]["UnitName"].ToString()
                    });

                }
            }
            var UnitMasterName = UnitList;
            ViewBag.UnitMater = new SelectList(UnitMasterName, "UnitId", "UnitName");

            // End Of the Unit Master

            return View();

        }

        [HttpPost]
        public async Task<ActionResult> GetItemSubCategory(int? CategoryId)
        {
            string BindSubCategory = "http://localhost:62335/ItemMaster/BindSubCategory1?CategoryId=" + CategoryId;

            DataTable TableSubCatgeory = new DataTable();
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(BindSubCategory);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = await client.GetAsync(BindSubCategory);
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    //table = Newtonsoft.Json.JsonConvert.DeserializeObject<System.Data.DataTable>(data);
                    //list = Newtonsoft.Json.JsonConvert.DeserializeObject<ItemMasterModel>(data);
                    TableSubCatgeory = Newtonsoft.Json.JsonConvert.DeserializeObject<DataTable>(data);

                }
            }
            List<ItemMasterModel> SubCategory = new List<ItemMasterModel>();
            if (TableSubCatgeory.Rows.Count > 0)
            {
                for (int i = 0; i < TableSubCatgeory.Rows.Count; i++)
                {
                    SubCategory.Add(new ItemMasterModel()
                    {
                        SubCategoryId = Convert.ToInt32(TableSubCatgeory.Rows[i]["SubCategoryId"]),
                        SubCategoryName = TableSubCatgeory.Rows[i]["SubCategoryName"].ToString()
                    });

                }
            }
            return Json(SubCategory, JsonRequestBehavior.AllowGet);

        }

        //Code to bind Item Name Code Against Item Code

        [HttpPost]
        public async Task<ActionResult> FillItemMaster()
        {
            string FillItemMaster = "http://localhost:62335/ItemMaster/FillItemMaster";

            // Code to bind FillItemMaster dropdown
            List<ItemMasterModel> listFillItemMaster = new List<ItemMasterModel>();
            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(FillItemMaster);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = await client.GetAsync(FillItemMaster);
                if (response.IsSuccessStatusCode)
                {

                    var data = await response.Content.ReadAsStringAsync();
                    //table = Newtonsoft.Json.JsonConvert.DeserializeObject<System.Data.DataTable>(data);
                    //list = Newtonsoft.Json.JsonConvert.DeserializeObject<ItemMasterModel>(data);
                    listFillItemMaster = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ItemMasterModel>>(data);

                }
            }

            var fillItemMasterList = listFillItemMaster.ToList();
            //ViewBag.ItemCodeList = new SelectList(fillItemMasterList, "ItemCode", "ItemCode");
            //ViewBag.ItemNameList = new SelectList(fillItemMasterList, "ItemCode", "ItemName");

            return Json(fillItemMasterList, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public async Task<ActionResult> SearchItemMaster(string ItemCode)
        {
            string SearchIM = "http://localhost:62335/ItemMaster/SearchItemMaster?ItemCode=" + ItemCode;
            ItemMasterModel itemMasterModel = new ItemMasterModel();
            DataTable dt = new DataTable();

            using (HttpClient client = new HttpClient())
            {
                client.BaseAddress = new Uri(SearchIM);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = await client.GetAsync(SearchIM);
                if (response.IsSuccessStatusCode)
                {
                    var data = await response.Content.ReadAsStringAsync();
                    //table = Newtonsoft.Json.JsonConvert.DeserializeObject<System.Data.DataTable>(data);
                    //list = Newtonsoft.Json.JsonConvert.DeserializeObject<ItemMasterModel>(data);
                    itemMasterModel = Newtonsoft.Json.JsonConvert.DeserializeObject<ItemMasterModel>(data);

                }
            }
            //List<ItemMasterModel> SearchItemMaster = new List<ItemMasterModel>();
            //if (dt.Rows.Count > 0)
            //{
            //    for (int i = 0; i < dt.Rows.Count; i++)
            //    {
            //        SearchItemMaster.Add(new ItemMasterModel()
            //        {
            //            ItemCode = dt.Rows[i]["ItemCode"].ToString(),
            //            ItemName = dt.Rows[i]["ItemCode"].ToString(),
            //            ManufacturerId = Convert.ToInt32(dt.Rows[i]["ManufacturerId"]),
            //            Material = dt.Rows[i]["Material"].ToString(),
            //            CategoryId = Convert.ToInt32(dt.Rows[i]["CategoryId"]),
            //            SubCategoryId = Convert.ToInt32(dt.Rows[i]["SubCategoryId"]),
            //            ColourId = Convert.ToInt32(dt.Rows[i]["ColourId"]),
            //            UnitId = Convert.ToInt32(dt.Rows[i]["UnitId"]),
            //            HSNCODE = dt.Rows[i]["HSNCODE"].ToString(),
            //            GSTRate = Convert.ToDecimal(dt.Rows[i]["GSTRate"]),
            //            PurchaseCost = Convert.ToDecimal(dt.Rows[i]["PurchaseCost"]),
            //            SellingPrice = Convert.ToDecimal(dt.Rows[i]["SellingPrice"]),

            //        });

            //    }
            //}
            var SearchIMaster = itemMasterModel;
            return Json(SearchIMaster, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public async Task<ActionResult> ItemMasterFromWebApi(ItemMasterModel model)
        {

            if (ModelState.IsValid)
            {
                string SaveItemMasterModel = "http://localhost:62335/ItemMaster/SaveData";

                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(SaveItemMasterModel);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                    HttpResponseMessage response = await client.GetAsync(SaveItemMasterModel);
                    if (response.IsSuccessStatusCode)
                    {
                        var data = await response.Content.ReadAsStringAsync();
                        //table = Newtonsoft.Json.JsonConvert.DeserializeObject<System.Data.DataTable>(data);
                        //list = Newtonsoft.Json.JsonConvert.DeserializeObject<ItemMasterModel>(data);
                        model = Newtonsoft.Json.JsonConvert.DeserializeObject<ItemMasterModel>(data);

                    }
                }
                if (model != null)
                {
                    return RedirectToAction("DefaultDashboard", "Master");
                }
                else
                {
                    ViewBag.Alert = "Error Occured While Saving data";
                }

            }

            return View();
        }

        public ActionResult ItemMasterGridView()
        {
            return View();
        }

        ////////////////////////////////////////ItemMasterMVC////////////////////////////////
        ItemMasterMVCBAL bal = new ItemMasterMVCBAL();

        [HttpGet]
        public ActionResult ItemList()
        {
            DataTable dt = new DataTable();
            dt = bal.ItemList();
            List<ItemMasterMVCModal> lst = new List<ItemMasterMVCModal>();
            foreach (DataRow item in dt.Rows)
            {
                lst.Add(new ItemMasterMVCModal()
                {
                    ItemCode = item["ItemCode"].ToString(),
                    ItemFullName = item["ItemName"].ToString(),
                    ManufacturerName = item["ManufacturerName"].ToString(),
                    ItemCategoryName = item["CategoryName"].ToString(),
                    ItemSubCategoryName = item["SubCategoryName"].ToString(),
                    ColourName = item["ColourName"].ToString(),
                    UnitName = item["UnitName"].ToString(),
                    Material = item["Material"].ToString(),
                    HSNCODE = item["HSNCODE"].ToString(),
                    GSTRate = Convert.ToDecimal(item["GSTRate"]),
                    PurchaseCost = Convert.ToDecimal(item["PurchaseCost"]),
                    SellingPrice = Convert.ToDecimal(item["SellingPrice"])
                });
            }
            return View(lst);
        }

        public List<ItemMasterMVCModal> GetAllCategory()
        {
            DataTable dt = new DataTable();
            dt = bal.GetAllCategory();
            List<ItemMasterMVCModal> lst = new List<ItemMasterMVCModal>();
            foreach (DataRow item in dt.Rows)
            {
                lst.Add(new ItemMasterMVCModal()
                {
                    ItemCategoryId = Convert.ToInt32(item["CategoryId"]),
                    ItemCategoryName = item["CategoryName"].ToString()
                });
            }
            return lst;
        }

        public List<ItemMasterMVCModal> GetAllSubCategory()
        {
            DataTable dt1 = new DataTable();
            dt1 = bal.GetAllSubCategory();
            List<ItemMasterMVCModal> lst1 = new List<ItemMasterMVCModal>();
            foreach (DataRow item in dt1.Rows)
            {
                lst1.Add(new ItemMasterMVCModal()
                {
                    ItemSubCategoryId = Convert.ToInt32(item["SubCategoryId"]),
                    ItemSubCategoryName = item["SubCategoryName"].ToString()
                });
            }
            return lst1;
        }

        public List<ItemMasterMVCModal> GetAllUnit()
        {
            DataTable dt2 = new DataTable();
            dt2 = bal.GetAllUnit();
            List<ItemMasterMVCModal> lst2 = new List<ItemMasterMVCModal>();
            foreach (DataRow item in dt2.Rows)
            {
                lst2.Add(new ItemMasterMVCModal()
                {
                    UnitId = Convert.ToInt32(item["UnitId"]),
                    UnitName = item["UnitName"].ToString()
                });
            }
            return lst2;
        }
        public List<ItemMasterMVCModal> GetAllManufacturer()
        {
            DataTable dt3 = new DataTable();

            dt3 = bal.GetAllManufacturer();

            List<ItemMasterMVCModal> lst3 = new List<ItemMasterMVCModal>();
            foreach (DataRow item in dt3.Rows)
            {
                lst3.Add(new ItemMasterMVCModal()
                {
                    ManufacturerId = Convert.ToInt32(item["ManufacturerId"]),
                    ManufacturerName = item["ManufacturerName"].ToString(),

                });
            }
            return lst3;
        }
        public List<ItemMasterMVCModal> GetAllColour()
        {
            DataTable dt4 = new DataTable();
            dt4 = bal.GetAllColour();
            List<ItemMasterMVCModal> lst4 = new List<ItemMasterMVCModal>();
            foreach (DataRow item in dt4.Rows)
            {
                lst4.Add(new ItemMasterMVCModal()
                {
                    ColourId = Convert.ToInt32(item["ColourId"]),
                    ColourName = item["ColourName"].ToString()
                });
            }
            return lst4;
        }

        [HttpGet]
        public ActionResult CreateItem()
        {
            ViewData["YourId"] = null;
            ViewBag.list = GetAllCategory();
            ViewBag.list1 = GetAllSubCategory();
            ViewBag.list2 = GetAllUnit();
            ViewBag.list3 = GetAllManufacturer();
            ViewBag.list4 = GetAllColour();
            return PartialView("CreateItem");
        }
        // POST: ItemMaster/Create
        [HttpPost]
        public ActionResult CreateItem(ItemMasterMVCModal modal)
        {
            try
            {
                int res = bal.SaveItemAllData(modal);
                // TODO: Add insert logic here
                return RedirectToAction("ItemList");
            }
            catch
            {
                return View();
            }
        }
        [HttpGet]
        public ActionResult EditItem(string id)
        {
            try
            {
                ViewData["YourId"] = id;
                ViewBag.list = GetAllCategory();
                ViewBag.list1 = GetAllSubCategory();
                ViewBag.list2 = GetAllUnit();
                ViewBag.list3 = GetAllManufacturer();
                ViewBag.list4 = GetAllColour();

                DataTable dt5 = new DataTable();

                dt5 = bal.SeachItemAllData(id);

                ItemMasterMVCModal item1 = new ItemMasterMVCModal();
                item1.ItemCode = dt5.Rows[0]["ItemCode"].ToString();
                item1.ItemFullName = dt5.Rows[0]["ItemName"].ToString();
                item1.ManufacturerId = Convert.ToInt32(dt5.Rows[0]["ManufacturerId"]);
                item1.ItemCategoryId = Convert.ToInt32(dt5.Rows[0]["CategoryId"]);
                item1.ItemSubCategoryId = Convert.ToInt32(dt5.Rows[0]["SubCategoryId"]);
                item1.ColourId = Convert.ToInt32(dt5.Rows[0]["ColourId"]);
                item1.UnitId = Convert.ToInt32(dt5.Rows[0]["UnitId"]);
                item1.Material = dt5.Rows[0]["Material"].ToString();
                item1.HSNCODE = dt5.Rows[0]["HSNCODE"].ToString();
                item1.GSTRate = Convert.ToDecimal(dt5.Rows[0]["GSTRate"]);
                item1.PurchaseCost = Convert.ToDecimal(dt5.Rows[0]["PurchaseCost"]);
                item1.SellingPrice = Convert.ToDecimal(dt5.Rows[0]["SellingPrice"]);
                return PartialView("CreateItem", item1);
            }
            catch (Exception ex)
            {
                return View();
            }
        }
        // POST: ItemMaster/Edit/5
        [HttpPost]
        public ActionResult EditItem(ItemMasterMVCModal modal, string ItemCode)
        {
            try
            {

                int res = 0;
                res = bal.UpdateItemAllData(modal, ItemCode);
                // TODO: Add update logic here

                return RedirectToAction("ItemList");
            }
            catch
            {
                return View();
            }
        }
        //////////////////////////////////ItemMaster17Dec /////////////////////////////
        [HttpGet]
        public ActionResult ItemList17Dec()
        {

            return View();
        }
    }
}

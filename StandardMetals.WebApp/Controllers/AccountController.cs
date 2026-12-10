using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Mvc;
using StandardMetals.MODEL;
using System.Threading.Tasks;
using StandardMetals.BAL;

namespace StandardMetals.WebApp.Controllers
{
    public class AccountController : Controller
    {
        LoginDetails menuSubMenu = new LoginDetails();
        // GET: Account
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Login(LoginMaster Logindtl)
        {
            if (ModelState.IsValid)
            {
                LoginMaster objLoginDtl = new LoginMaster();
                string apiUrl = "http://localhost:62335/LoginDetail/LoginDetails?UserName=" + Logindtl.UserName.ToString() + "&" + "Password=" + Logindtl.Password.ToString();

                //string apiUrl = "http://localhost/StandardMetals.WebAPI/LoginDetail/LoginDetails?UserName=" + Logindtl.UserName.ToString()+"&"+ "Password=" + Logindtl.Password.ToString();
               // System.Data.DataTable table = new System.Data.DataTable() ;
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(apiUrl);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                    HttpResponseMessage response = await client.GetAsync(apiUrl);
                    if (response.IsSuccessStatusCode)
                    {
                   
                        var data = await response.Content.ReadAsStringAsync();
                        //table = Newtonsoft.Json.JsonConvert.DeserializeObject<System.Data.DataTable>(data);
                        objLoginDtl = Newtonsoft.Json.JsonConvert.DeserializeObject<LoginMaster>(data);

                    }
                }

                if (objLoginDtl != null)
                { 

                    Session["Username"] = objLoginDtl.UserName;
                    Session["Branch"] = objLoginDtl.BranchName;
                    Session["BranchId"] = objLoginDtl.BranchId;
                    Session["EmpCode"] = objLoginDtl.EmpCode;
                    Session["LoginUserId"] = objLoginDtl.LoginUserId;
                    
                    
                    //Got userlogin id from Model
                    int LoginUserId = objLoginDtl.LoginUserId;
                    List<LoginDetailsModel> MenuSubMenu = menuSubMenu.GetMenuDetail(LoginUserId);
                    Session["MenuSubMenu"] = MenuSubMenu;
                    
                    var palneTextByte = System.Text.Encoding.UTF8.GetBytes(Logindtl.UserName+":"+ Logindtl.Password);
                    string token = System.Convert.ToBase64String(palneTextByte);
                    Session["Token"] = token;


                    return RedirectToAction("DefaultDashboard", "Master");
                }

                else
                {
                    ViewBag.ErroMsg = "User name or password is incorrect...";
                }
            }

            return View();
        }

    }
}
using System;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Web.Mvc;
using TMS_IMSModule.ApiServices;
using TMS_IMSModule.Models;

namespace TMS_IMSModule.Controllers
{
    public class HomeController : Controller
    {

        WebServiceManager apiCall = new WebServiceManager();
        // GET: Home
        [HttpGet]
        public ActionResult Login()
        {
            Session.Abandon();
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> LoginAction(Login obj)
        {
            if (string.IsNullOrEmpty(obj.UserId) || string.IsNullOrEmpty(obj.Password))
                return RedirectToAction("Login", "Home");
            UserLogs obj1 = new UserLogs();
            obj.IPAddress = GetIPAddress();
            var result = await apiCall.UserLoginAPI(obj.UserId, obj.Password, obj.IPAddress);
            DataSet ds = result.Data;
            try
            {
                int groupidno = 0;
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    if (ds.Tables[0].Rows[0]["Msg"].ToString() == "4")
                    {
                        TempData["msg"] = "Login Failed! Wrong User Id or Pasword!";
                    }
                    groupidno = Convert.ToInt32(ds.Tables[0].Rows[0]["GroupId"]);
                    if (groupidno == 5 || groupidno == 8 || groupidno == 3 || groupidno == 10 || groupidno == 2 || groupidno == 13 || groupidno == 1 || groupidno == 9 || groupidno == 4 || groupidno == 7 || groupidno == 11 || groupidno == 12)
                    {
                        if (ds.Tables[0].Rows[0]["Msg"].ToString() == "1")
                        {
                            Session["UserId"] = ds.Tables[0].Rows[0]["UserId"].ToString();
                            Session["GroupId"] = ds.Tables[0].Rows[0]["GroupId"].ToString();
                            Session["LoginId"] = ds.Tables[0].Rows[0]["LoginId"].ToString();
                            Session["LoginPassword"] = ds.Tables[0].Rows[0]["LoginPassword"].ToString();
                            obj1.LoginTime = DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss");
                            obj1.FailureReason = "Successfully Login";
                            obj1.Password = Session["LoginPassword"].ToString();
                            obj1 = await UserLogInfo(obj1);
                        }
                        else if (ds.Tables[0].Rows[0]["Msg"].ToString() == "5")
                        {
                            if (obj.IPAddress == ds.Tables[0].Rows[0]["IPAddress"].ToString())
                            {
                                Session["UserId"] = ds.Tables[0].Rows[0]["UserId"].ToString();
                                Session["GroupId"] = ds.Tables[0].Rows[0]["GroupId"].ToString();
                                Session["LoginId"] = ds.Tables[0].Rows[0]["LoginId"].ToString();
                                Session["LoginPassword"] = ds.Tables[0].Rows[0]["LoginPassword"].ToString();
                                obj1.LoginTime = DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss");
                                obj1.FailureReason = "Successfully Login";
                                obj1.Password = Session["LoginPassword"].ToString();
                                obj1 = await UserLogInfo(obj1);
                                return RedirectToAction("IMS_Module", "IMS");
                            }
                            else
                            {
                                TempData["msg"] = ds.Tables[0].Rows[0]["Status"].ToString() + " and " + ds.Tables[0].Rows[0]["IPAddress"].ToString();
                                obj1.FailureReason = ds.Tables[0].Rows[0]["Status"].ToString() + " and " + ds.Tables[0].Rows[0]["IPAddress"].ToString();
                                obj1.LoginTime = DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss");
                                obj1.Password = obj.Password;
                                obj1 = await UserLogInfo(obj1);
                            }
                        }
                        else if (ds.Tables[0].Rows[0]["Msg"].ToString() == "2")
                        {
                            TempData["msg"] = ds.Tables[0].Rows[0]["Status"].ToString();
                            obj1.FailureReason = ds.Tables[0].Rows[0]["Status"].ToString();
                            obj1.LoginTime = DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss");
                            if (Session["UserId"] == null)
                            {
                                obj1.UserId = obj.UserId;
                            }
                            else
                            {
                                obj1.UserId = Convert.ToString(Session["UserId"]);
                            }

                            if (Session["GroupId"] == null)
                            {
                                obj1.Category = "";
                            }
                            else
                            {
                                obj1.Category = Convert.ToString(Session["GroupId"]);
                            }
                            obj1.Password = obj.Password;
                            obj1 = await UserLogInfo(obj1);
                            return RedirectToAction("Login", "Home");
                        }
                        else if (ds.Tables[0].Rows[0]["Msg"].ToString() == "3")
                        {
                            TempData["msg"] = ds.Tables[0].Rows[0]["Status"].ToString();
                            obj1.LoginTime = DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss");
                            obj1.FailureReason = "User Id Deleted";
                            obj1.Password = obj.Password;
                            if (Session["UserId"] == null)
                            {
                                obj1.UserId = obj.UserId;
                            }
                            else
                            {
                                obj1.UserId = Convert.ToString(Session["UserId"]);
                            }

                            if (Session["GroupId"] == null)
                            {
                                obj1.Category = "";
                            }
                            else
                            {
                                obj1.Category = Convert.ToString(Session["GroupId"]);
                            }
                            obj1 = await UserLogInfo(obj1);
                            return RedirectToAction("Login", "Home");
                        }
                        else
                        {
                            TempData["msg"] = ds.Tables[0].Rows[0]["Status"].ToString();
                            obj1.LoginTime = DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss");
                            obj1.FailureReason = "This User Id does not exits in database";
                            obj1.Password = obj.Password;
                            if (Session["UserId"] == null)
                            {
                                obj1.UserId = obj.UserId;
                            }
                            else
                            {
                                obj1.UserId = Convert.ToString(Session["UserId"]);
                            }

                            if (Session["GroupId"] == null)
                            {
                                obj1.Category = "";
                            }
                            else
                            {
                                obj1.Category = Convert.ToString(Session["GroupId"]);
                            }
                            obj1 = await UserLogInfo(obj1);
                            return RedirectToAction("Login", "Home");
                        }
                    }
                    else
                    {
                        TempData["msg"] = "Login Failed! You are not authorized user!";
                        return RedirectToAction("Login", "Home");
                    }
                }
            }
            catch(Exception ex)
            {
                obj1.Password = obj.Password;
                obj1.LoginTime = DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss");
                obj1.FailureReason = ex.Message.ToString();
                if (Session["UserId"] == null)
                {
                    obj1.UserId = obj.UserId;
                }
                else
                {
                    obj1.UserId = Convert.ToString(Session["UserId"]);
                }

                if (Session["GroupId"] == null)
                {
                    obj1.Category = "";
                }
                else
                {
                    obj1.Category = Convert.ToString(Session["GroupId"]);
                }
                TempData["msg"] = "Login Failed! Due to Network issue,Please try Again!";
                obj1 = await UserLogInfo(obj1);
                return RedirectToAction("Login", "Home");
            }
            return RedirectToAction("IMS_Module", "IMS");
        }
        [NonAction]
        public async Task<UserLogs> UserLogInfo(UserLogs obj)
        {
            if (Session["UserId"] == null)
            {
                obj.UserId = obj.UserId;
            }
            else
            {
                obj.UserId = Convert.ToString(Session["UserId"]);
            }
            obj.Shift = "";
            if (Session["GroupId"] == null)
            {
                obj.Category = obj.Category;
            }
            else
            {
                obj.Category = Convert.ToString(Session["GroupId"]);
            }
            obj.ApplicationName = "IMS";
            obj.IPAddress = GetIPAddress();
            obj.PlazaID = "113";
            DataSet ds = await obj.UserLoginInfo();
            try
            {
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    if (ds.Tables[0].Rows[0]["Msg"].ToString() == "1")
                    {
                        obj.Response = "Success";
                    }
                    else
                    {
                        TempData["Login"] = "Invalid LoginId or Password.";
                        obj.Response = "Error";
                    }
                }
            }
            catch (Exception)
            {
                TempData["Login"] = "Invalid LoginId or Password.";
                obj.Response = "Error";
            }
            return obj;
        }

        [NonAction]
        public string GetIPAddress()
        {
            string ipAddress = "";
            IPHostEntry ipHostInfo = Dns.GetHostEntry(Dns.GetHostName());
            ipAddress = Convert.ToString(ipHostInfo.AddressList.FirstOrDefault(address => address.AddressFamily == AddressFamily.InterNetwork));
            return ipAddress;
        }

        public async Task<ActionResult> Logout()
        {
            UserLogs obj1 = new UserLogs();
            try
            {
                if (Session["LoginId"] != null)
                {
                    Session.Abandon();
                    obj1.LogoutTime = DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss");
                    obj1.Password = Session["LoginPassword"].ToString();
                    obj1.FailureReason = "Logout";
                    obj1 = await UserLogInfo(obj1);
                    Session["UserId"] = "";
                    Response.AddHeader("Cache-Control", "no-cache, no-store,must-revalidate");
                    Response.AddHeader("Pragma", "no-cache");
                    Response.AddHeader("Expires", "0");
                    Session.Abandon();
                    Session.Clear();
                    Response.Cookies.Clear();
                    Session.RemoveAll();
                    return RedirectToAction("Login");
                }
                else
                {
                    Session.Abandon();
                    return RedirectToAction("Login");
                }
            }
            catch (Exception ex)
            {
                obj1.LogoutTime = DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss");
                obj1.FailureReason = ex.Message.ToString();
                obj1.Password = Session["LoginPassword"].ToString();
                obj1 = await UserLogInfo(obj1);
                Session.Abandon();
                return RedirectToAction("Login");
            }
        }
    }
}
using System.Data;
using System.Threading.Tasks;
using TMS_IMSModule.ApiServices;

namespace TMS_IMSModule.Models
{
    public class Login
    {
        public string Password { get; set; }
        public string UserId { get; set; }
        public string IPAddress { get; set; }
    }

    #region User Login Logs
    public class UserLogs
    {
        WebServiceManager apiCall = new WebServiceManager();
        public string UserId { get; set; }
        public string Password { get; set; }
        public string Shift { get; set; }
        public string Category { get; set; }
        public string LoginTime { get; set; }
        public string LogoutTime { get; set; }
        public string ApplicationName { get; set; }
        public string IPAddress { get; set; }
        public string FailureReason { get; set; }
        public string PlazaID { get; set; }
        public string Response { get; set; }
        public DataTable PermissionDBSet = new DataTable();
        public async Task<DataSet> UserLoginInfo()
        {
            var result = await apiCall.ExecuteQueryAPI("UserLoginInfo", UserId, Password, Shift, Category, LoginTime, LogoutTime, ApplicationName, IPAddress, FailureReason, PlazaID);
            DataSet ds = result.Data;
            return ds;
        }
    }
    #endregion
}
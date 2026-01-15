using System.Configuration;

namespace TMS_IMSModule.ApiServices
{
    public class Constants
    {
        public static AppSettingsReader appread = new AppSettingsReader();
        public static string BaseUrl = appread.GetValue("BaseUrl", "string".GetType()).ToString();

        public const string UserLogin = "UserLogin";
        public const string GetBltDownloadStatus = "GetBltDownloadStatus";
        public const string ExecuteQuery = "ExecuteQuery";
        public const string ExecuteDataTable = "ExecuteDataTable";
        public const string ExecuteMaxDataDataTable = "ExecuteMaxDataDataTable";
        public const string ExecuteSingleQuery = "ExecuteSingleQuery";
        public const string ExicuteSingleValue = "ExicuteSingleValue";
        public const string ExecuteSqlTransaction = "ExecuteSqlTransaction";
    }
}
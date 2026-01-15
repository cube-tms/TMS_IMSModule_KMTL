namespace TMS_IMSModule.ApiServices
{
    public class WebServiceResult : IWebServiceResult
    {
        public int ErrorCode
        {
            get;
            set;
        }
        public string ErrorMessage
        {
            get;
            set;
        }

        public bool IsSuccess
        {
            get
            {
                return ErrorCode == 200 ? true : false;
            }
        }

        public WebServiceResult()
        {

        }
    }
    public class WebServiceResult<TData> : WebServiceResult, IWebServiceResult<TData>
    {
        public TData Data
        {
            get;
            set;
        }
    }
}
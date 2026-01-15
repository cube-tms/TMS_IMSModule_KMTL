using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TMS_IMSModule.ApiServices
{
    public interface IWebServiceResult
    {
        int ErrorCode
        {
            get;
            set;
        }
        string ErrorMessage
        {
            get;
            set;
        }
        bool IsSuccess
        {
            get;

        }
    }
    public interface IWebServiceResult<TData> : IWebServiceResult
    {
        TData Data
        {
            get;
            set;
        }
    }
}

using System.Text;
using System.Threading.Tasks;

namespace TMS_IMSModule.ApiServices
{
    public interface IWebService
    {
        Task<WebServiceResult<T>> PostAsync<T>(string action, string objectdata);
        Task<WebServiceResult<T>> GetAsync<T>(string action, string objectdata);
    }
}

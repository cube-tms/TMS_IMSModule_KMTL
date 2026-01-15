using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace TMS_IMSModule.ApiServices
{
    public class WebService : Constants, IWebService
    {
        private async Task<WebServiceResult<T>> SendRequest<T>(string action, string parameters, string method)
        {
            WebServiceResult<object> dataResult = null;
            try
            {
                HttpClient httpClient = new HttpClient()
                {
                    BaseAddress = new Uri(BaseUrl)
                };

                HttpResponseMessage response = null;
                WebServiceResult<T> result = new WebServiceResult<T>();
                if (method == "POST")
                {
                    HttpContent Content = new StringContent(parameters, Encoding.UTF8, "application/json");
                    response = await httpClient.PostAsync(action, Content);
                }
                else if (method == "GET")
                {
                    HttpRequestMessage req1 = new HttpRequestMessage(HttpMethod.Get, action)
                    {
                        Content = new StringContent(parameters, Encoding.UTF8, "application/json")
                    };
                    response = await httpClient.GetAsync(req1.RequestUri);
                }
                if (response.IsSuccessStatusCode)
                {
                    var responseString = await response.Content.ReadAsStringAsync();

                    if (!string.IsNullOrEmpty(responseString))
                    {
                        dataResult = JsonConvert.DeserializeObject<WebServiceResult<object>>(responseString);
                        var datavalue = JsonConvert.DeserializeObject<T>(dataResult.Data.ToString());
                        result.Data = datavalue;
                        result.ErrorCode = dataResult.ErrorCode;
                        result.ErrorMessage = dataResult.ErrorMessage;
                    }
                    else
                    {
                        result.ErrorCode = 1;
                        result.ErrorMessage = response.ReasonPhrase;
                    }
                }
                else
                {
                    result.ErrorCode = 1;
                    result.ErrorMessage = response.ReasonPhrase;
                }
                return result;
            }
            catch (Exception)
            {
                 return new WebServiceResult<T>() { ErrorCode = dataResult.ErrorCode, ErrorMessage = dataResult.ErrorMessage };
            }
        }

        public Task<WebServiceResult<T>> SendRequestAsync<T>(string action, string parameters, string method)
        {
            return Task.Run(() =>
            {
                return SendRequest<T>(action, parameters, method);
            });
        }
        public Task<WebServiceResult<T>> GetAsync<T>(string action, string objectData)
        {
            return SendRequestAsync<T>(action, objectData, "GET");
        }

        public Task<WebServiceResult<T>> PostAsync<T>(string action, string objectData)
        {
            return SendRequestAsync<T>(action, objectData, "POST");
        }

        public WebService()
        {

        }
    }
}
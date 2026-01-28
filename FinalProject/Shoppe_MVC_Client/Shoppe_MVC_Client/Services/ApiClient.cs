using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;


namespace Shoppe_MVC_Client.Services
{
    public class ApiClient
    {


        protected readonly HttpClient _http;

        public ApiClient()
        {
            _http = new HttpClient
            {
                BaseAddress = new Uri(ConfigurationManager.AppSettings["ApiBaseUrl"])
            };
        }


        private void ApplyAuthHeader()
        {
            var token = HttpContext.Current?.Session?["Jwt"] as string;
            if (!string.IsNullOrEmpty(token))
            {
                var current = _http.DefaultRequestHeaders.Authorization?.Parameter;
                if (!string.Equals(current, token, StringComparison.Ordinal))
                {
                    _http.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", token);
                }

            }
            else
            {
                _http.DefaultRequestHeaders.Authorization = null;
            }
        }

        public async Task<HttpResponseMessage> GetAsync(string url)
        {
            ApplyAuthHeader();
            return await _http.GetAsync(url);
        }

        public async Task<HttpResponseMessage> PostAsync<T>(string url, T body)
        {
            ApplyAuthHeader();
            return await _http.PostAsJsonAsync(url, body);
        }

        public async Task<HttpResponseMessage> PutAsync<T>(string url, T body)
        {
            ApplyAuthHeader();
            return await _http.PutAsJsonAsync(url, body);
        }

        public async Task<HttpResponseMessage> DeleteAsync(string url)
        {
            ApplyAuthHeader();
            return await _http.DeleteAsync(url);
        }


    }
}
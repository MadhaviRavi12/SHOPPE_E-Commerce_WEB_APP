using Shoppe_MVC_Client.Models;
using Shoppe_MVC_Client.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;

namespace Shoppe_MVC_Client.Services
{
    public class RetailerApi:ApiClient
    {

        public async Task<RetailerProfileDto> GetProfileAsync(int accountId)
        {
            var res = await GetAsync($"api/retailer/dashboard/profile/{accountId}");
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadAsAsync<RetailerProfileDto>();
        }


        public async Task<List<RetailerProductDto>> GetMyProductsAsync(int retailerId)
        {
            var res = await GetAsync($"api/retailer/dashboard/products/{retailerId}");
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadAsAsync<List<RetailerProductDto>>();
        }


        public async Task<List<RetailerProductDto>> GetProductsMgmtAsync(int retailerId)
        {
            var res = await GetAsync($"api/retailer/products/my/{retailerId}");
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadAsAsync<List<RetailerProductDto>>();
        }


        public async Task<HttpResponseMessage> AddProductAsync(ProductAddRequest req)
                    => await PostAsync("api/retailer/products/add", req);

        public async Task<HttpResponseMessage> UpdateStockAsync(int productId, int qty)
            => await PutAsync($"api/retailer/products/stock/update?productId={productId}&quantity={qty}", (object)null);


        public async Task<HttpResponseMessage> DeleteUnapprovedAsync(int productId)
                    => await DeleteAsync($"api/retailer/products/delete/{productId}");



       



    }
}
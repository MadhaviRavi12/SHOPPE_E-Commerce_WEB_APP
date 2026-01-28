using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;

namespace Shoppe_MVC_Client.Services
{
    public class AdminApi:ApiClient
    {


        public async Task<AdminStatsDto> GetStatsAsync()
        {
            var res = await GetAsync("api/admin/dashboard/stats");
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadAsAsync<AdminStatsDto>();
        }


        public async Task<List<PendingRetailerDto>> GetPendingRetailersAsync()
        {


            var res = await GetAsync("api/admin/retailers/pending");  // GET
            if (!res.IsSuccessStatusCode)
            {
                // Log or inspect res.StatusCode if you want
                return new List<PendingRetailerDto>(); // return an empty list rather than null
            }
            
            var data = await res.Content.ReadAsAsync<List<PendingRetailerDto>>();

            return data ?? new List<PendingRetailerDto>();

        }


        public async Task<HttpResponseMessage> ApproveRetailerAsync(int retailerId)
                    => await PutAsync($"api/admin/retailers/approve/{retailerId}", (object)null);


        public async Task<List<PendingProductDto>> GetPendingProductsAsync()
        {
            var res = await GetAsync("api/admin/products/pending");
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadAsAsync<List<PendingProductDto>>();
        }


        public async Task<HttpResponseMessage> ApproveProductAsync(int productId, bool approve)
                   => await PutAsync($"api/admin/products/approve?productId={productId}&approve={approve}", (object)null);



        public async Task<List<AdminOrderDto>> GetAllOrdersAsync()
        {
            var res = await GetAsync("api/admin/orders");
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadAsAsync<List<AdminOrderDto>>();
        }



        public async Task<AdminOrderDetailsDto> GetOrderDetailsAsync(int orderId)
        {
            var res = await GetAsync($"api/admin/orders/{orderId}");
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadAsAsync<AdminOrderDetailsDto>();
        }



        public async Task<HttpResponseMessage> UpdateOrderStatusAsync(int orderId, string status, string remarks)
                    => await PutAsync($"api/admin/orders/status/update?orderId={orderId}&status={status}&remarks={remarks}", (object)null);


    }
}
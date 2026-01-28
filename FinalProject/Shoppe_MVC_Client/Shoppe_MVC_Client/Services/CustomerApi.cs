using Shoppe_MVC_Client.Models.Auth;
using Shoppe_MVC_Client.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using Shoppe_MVC_Client.Models;
using System.Net.Http.Formatting;

namespace Shoppe_MVC_Client.Services
{
    public class CustomerApi:ApiClient
    {

        public async Task<List<HomeProductDto>> GetHomeProductsAsync()
        {
            var res = await GetAsync("api/customer/products/home");
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadAsAsync<List<HomeProductDto>>();
        }

        public async Task<HomeProductDto> GetProductDetailsAsync(int productId)
        {
            var res = await GetAsync($"api/customer/products/{productId}");
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadAsAsync<HomeProductDto>();
        }

        public async Task<List<HomeProductDto>> SearchAsync(string q)
        {
            var res = await GetAsync($"api/customer/products/search?q={q}");
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadAsAsync<List<HomeProductDto>>();
        }



        public async Task<CustomerProfileDto> GetProfileAsync(int accountId)
        {
            var res = await GetAsync($"api/customer/dashboard/profile/{accountId}");
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadAsAsync<CustomerProfileDto>();
        }


        public async Task<List<OrderBriefDto>> GetOrdersAsync(int customerId)
        {
            var res = await GetAsync($"api/customer/dashboard/orders/{customerId}");
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadAsAsync<List<OrderBriefDto>>();
        }


        public async Task<List<WishlistItemDto>> GetWishlistAsync(int customerId)
        {
            var res = await GetAsync($"api/customer/dashboard/wishlist/{customerId}");
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadAsAsync<List<WishlistItemDto>>();
        }


        public async Task<List<CompareProductDto>> GetCompareAsync(int customerId)
        {
            var res = await GetAsync($"api/customer/compare/{customerId}");
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadAsAsync<List<CompareProductDto>>();
        }


        public async Task<HttpResponseMessage> AddToCompareAsync(int customerId, int productId)
            => await PostAsync($"api/customer/compare/add?customerId={customerId}&productId={productId}", (object)null);


        public async Task<HttpResponseMessage> RemoveFromCompareAsync(int customerId, int productId)
            => await DeleteAsync($"api/customer/compare/remove?customerId={customerId}&productId={productId}");



        public async Task<HttpResponseMessage> AddToWishlistAsync(int customerId, int productId)
                    => await PostAsync($"api/customer/wishlist/add?customerId={customerId}&productId={productId}", (object)null);




        public async Task<HttpResponseMessage> RemoveWishlistAsync(int customerId, int productId)
                    => await DeleteAsync($"api/customer/wishlist/remove?customerId={customerId}&productId={productId}");



        public async Task<List<CartItemDto>> GetCartAsync(int customerId)
        {
            var res = await GetAsync($"api/customer/cart/{customerId}");
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadAsAsync<List<CartItemDto>>();
        }


        public async Task<HttpResponseMessage> AddToCartAsync(int customerId, int productId, int qty)
                    => await PostAsync($"api/customer/cart/add?customerId={customerId}&productId={productId}&quantity={qty}", (object)null);

        public async Task<HttpResponseMessage> UpdateCartAsync(int customerId, int productId, int qty)
            => await PutAsync($"api/customer/cart/update?customerId={customerId}&productId={productId}&quantity={qty}", (object)null);


        public async Task<HttpResponseMessage> RemoveFromCartAsync(int customerId, int productId)
                    => await DeleteAsync($"api/customer/cart/remove?customerId={customerId}&productId={productId}");



        public async Task<HttpResponseMessage> PlaceOrderAsync(int customerId)
                    => await PostAsync($"api/orders/place/{customerId}", (object)null);

        public async Task<List<OrderTimelineDto>> TrackOrderAsync(int orderId)
        {
            var res = await GetAsync($"api/orders/track/{orderId}");
            res.EnsureSuccessStatusCode();
            return await res.Content.ReadAsAsync<List<OrderTimelineDto>>();
        }



    }
}
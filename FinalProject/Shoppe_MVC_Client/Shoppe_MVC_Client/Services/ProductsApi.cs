using Shoppe_MVC_Client.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Shoppe_MVC_Client.Models;
using System.Threading.Tasks;
using System.Net.Http.Formatting;

namespace Shoppe_MVC_Client.Services
{
   
        public class ProductsApi : ApiClient
        {
            
            public async Task<HomeProductDto> GetDetailsAsync(int productId)
            {
                var res = await GetAsync($"api/customer/products/{productId}");
                res.EnsureSuccessStatusCode();
                var json = await res.Content.ReadAsStringAsync();

                return Newtonsoft.Json.JsonConvert.DeserializeObject<HomeProductDto>(json);
            }
        }
    

}
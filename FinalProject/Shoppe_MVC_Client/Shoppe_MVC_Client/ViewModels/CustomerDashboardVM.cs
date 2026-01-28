using Shoppe_MVC_Client.Models;
using System.Collections.Generic;

namespace Shoppe_MVC_Client.ViewModels
{
    public class CustomerDashboardVm
    {
       
        public CustomerProfileDto Profile { get; set; }

        
        public List<OrderBriefDto> RecentOrders { get; set; } = new List<OrderBriefDto>();

       
        public int WishlistCount { get; set; }
        public int CompareCount { get; set; }
        public int CartCount { get; set; }

        
        public List<WishlistItemDto> WishlistPreview { get; set; } = new List<WishlistItemDto>();
        public List<CompareProductDto> ComparePreview { get; set; } = new List<CompareProductDto>();
        public List<CartItemDto> CartPreview { get; set; } = new List<CartItemDto>();
    }
}
using Shoppe_MVC_Client.Services;
using System.Collections.Generic;

namespace Shoppe_MVC_Client.ViewModels
{
    public class AdminDashboardVm
    {
        
        public AdminStatsDto Stats { get; set; }

        
        public List<AdminOrderDto> RecentOrders { get; set; } = new List<AdminOrderDto>();

       
        public List<PendingRetailerDto> PendingRetailersPreview { get; set; } = new List<PendingRetailerDto>();

       
        public List<PendingProductDto> PendingProductsPreview { get; set; } = new List<PendingProductDto>();
    }
}
using Shoppe_MVC_Client.Services;
using System.Collections.Generic;
using System.Linq;

namespace Shoppe_MVC_Client.ViewModels
{
    public class RetailerDashboardVm
    {
       
        public RetailerProfileDto Profile { get; set; }

        
        public List<RetailerProductDto> MyProducts { get; set; } = new List<RetailerProductDto>();

      
        public int TotalProducts => MyProducts?.Count ?? 0;
        public int PendingApprovalCount => MyProducts?.Count(p => !p.IsApproved) ?? 0;
        public int OutOfStockCount => MyProducts?.Count(p => p.IsOutOfStock) ?? 0;

       
        public List<RetailerProductDto> RecentProducts => MyProducts?.OrderByDescending(p => p.ProductId).Take(5).ToList() ?? new List<RetailerProductDto>();
    }
}

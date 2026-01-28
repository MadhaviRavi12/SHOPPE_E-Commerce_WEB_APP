using Shoppe_MVC_Client.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Shoppe_MVC_Client.ViewModels
{
    public class HomeViewModel
    {

        public List<HomeProductDto> Products { get; set; } = new List<HomeProductDto>();

        public string SearchText { get; set; } = string.Empty;

       
        public string Sort { get; set; } = string.Empty;

    }
}
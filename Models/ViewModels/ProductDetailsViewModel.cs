using SportShop.Models;
using SportShop.Models.DTO;
using System.Collections.Generic;

namespace SportShop.Models.ViewModels
{
    public class ProductDetailsViewModel
    {
        public Product? Product { get; set; }
        public ReviewDto? Review { get; set; }
        public List<Review>? Reviews { get; set; }
    }
}
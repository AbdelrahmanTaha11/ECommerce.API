using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.DTOs.Baskets
{
    public class BasketItemDto
    {
        [Required(ErrorMessage = "Id is required")]
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Product name is required")]   
        public string ProductName { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;
        [Range(1 , int.MaxValue, ErrorMessage = "Price must be a positive number")]
        public decimal Price { get; set; }
        [Range(1 , 50, ErrorMessage = "Quantity must be a positive number")]
        public int Quantity { get; set; }

    }
}

using ECommerce.Application.DTOs.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.DTOs.Oeders
{
    public class OrderDto
    {
        [Required]
        public string BasketId { get; set; } = default!;

        [Required]
        public int DeliveryMethodId { get; set; }

        [Required]
        public AddressDto ShipToAdress { get; set; } = default!;


    }
}

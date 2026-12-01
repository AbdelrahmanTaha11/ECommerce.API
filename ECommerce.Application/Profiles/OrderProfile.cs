using AutoMapper;
using ECommerce.Application.DTOs.Identity;
using ECommerce.Application.DTOs.Oeders;
using ECommerce.Domain.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Profiles
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<AddressDto, OrderAddress>();
            CreateMap<Order, OrderToReturnDto>()
                .ForMember(dest => dest.DeliveryMethod , opt=>opt.MapFrom(src=>src.DeliveryMethod.ShortName))
                .ForMember(dest => dest.DeliveryMethodCost , opt=>opt.MapFrom(src=>src.DeliveryMethod.Price));

            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.Product.ProductId))
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.ProductName));
                //.ForMember(dest => dest.PictureUrl, opt => opt.MapFrom(src => src.Product.PictureUrl));

            CreateMap<DeliveryMethod, DeliveryMethodDto>()
                .ForMember(dest => dest.Cost, opt => opt.MapFrom(src => src.Price));
        }

    }
}

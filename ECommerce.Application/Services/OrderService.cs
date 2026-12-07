using AutoMapper;
using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Oeders;
using ECommerce.Application.Specification;
using ECommerce.Application.Specification.Order;
using ECommerce.Application.Specification.Product;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Orders;
using ECommerce.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IBasketRepository basketRepository;
        private readonly IMapper mapper;

        public OrderService(IUnitOfWork unitOfWork , IBasketRepository basketRepository , IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.basketRepository = basketRepository;
            this.mapper = mapper;
        }
        public async Task<Result<OrderToReturnDto>> CreateOrderAsync(OrderDto orderDto, string email, CancellationToken ct)
        {
            var basket = await basketRepository.GetBasketAsync(orderDto.BasketId);
            if (basket == null) return Error.NotFount("Basket Not Found", $"Basket With Id {orderDto.BasketId} Is Not Found");
            if (basket.Items.Count == 0) return Error.Validation("Basket Is Empty", $"Cnnot Create Order With Basket {orderDto.BasketId}");

            ArgumentNullException.ThrowIfNull(basket.PaymentIntentId);

            var _orderRepo = unitOfWork.GenericRepostiory<Order, Guid>();


           var existingOrders  = await _orderRepo.GetByIdAsync(new OrderWithPaymentIntentSpecification(basket.PaymentIntentId));

            if (existingOrders is not null) _orderRepo.Remove(existingOrders);
           



            var orderItems = new List<OrderItem>(basket.Items.Count);   
            var productIds = basket.Items.Select(b => b.Id).ToHashSet();

            var products = (await unitOfWork.GenericRepostiory<Products, int>().
                                GetAllAsync(new ProductWithIdSpecifications(productIds))).ToDictionary(x=>x.Id);

            foreach(var basketitem in basket.Items)
            {

                products.TryGetValue(basketitem.Id, out var originalProduct);

                orderItems.Add(new OrderItem()
                {
                    Quantity = basketitem.Quantity,
                    Price = originalProduct.Price,
                    Product = new ProductItemOrdered()
                    {
                        PictureUrl = originalProduct.PictureUrl,
                        ProductName = originalProduct.Name,
                        ProductId = originalProduct.Id,
                    }

                });

            }


            var orderAddress = mapper.Map<OrderAddress>(orderDto.ShipToAdress);

            var deliveryMethod =await unitOfWork.GenericRepostiory<DeliveryMethod, int>().GetByIdAsync(orderDto.DeliveryMethodId);

            if (deliveryMethod == null) return Error.NotFount("Delivery Method Not Found", $"Delivery Method With Id {orderDto.DeliveryMethodId} Is Not Found");

            var supTotal = orderItems.Sum(x => x.Quantity * x.Price);

            var order = new Order(email, orderAddress, orderItems, deliveryMethod.Id, supTotal , basket.PaymentIntentId);

            _orderRepo.Add(order);

            var result = await unitOfWork.SaveChangesAsync();

            if (result == 0) 
            { 
                return Error.Failure("Order Save Fail", "Cannot Create Order");
            }
            else
            {
                await basketRepository.DeleteBasketAsync(orderDto.BasketId);
                return mapper.Map<OrderToReturnDto>(order);
            }



        }



        public async Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethodsAsync(CancellationToken ct = default)
        {
            var deliveryMethods = await unitOfWork.GenericRepostiory<DeliveryMethod, int>().GetAllAsync();
            if(deliveryMethods.Any())
            {
                return Result<IReadOnlyList<DeliveryMethodDto>>.Ok(mapper.Map<IReadOnlyList<DeliveryMethodDto>>(deliveryMethods));
            }
            else
            {
                return Error.NotFount("Delivery Methods Not Found", "No Delivery Methods Found");
            }
        }

        public async Task<Result<OrderToReturnDto>> GetOrderByIdAndEmailForUserAsync(Guid id, string email, CancellationToken ct = default)
        {
            var order = await unitOfWork.GenericRepostiory<Order, Guid>().GetByIdAsync(new OrderSpecification(id, email));
            if (order != null)
            {
                return Result<OrderToReturnDto>.Ok(mapper.Map<OrderToReturnDto>(order));
            }
            else
            {

                return Error.NotFount("Orders Not Found", $" Order With Id {id} Not Found For User {email}");
            }
        }

        public async Task<Result<IReadOnlyList<OrderToReturnDto>>> GetOrdersForUserAsync(string email, CancellationToken ct = default)
        {
            var orders = await unitOfWork.GenericRepostiory<Order, Guid>().GetAllAsync(new OrderSpecification(email) , ct);
            if (orders.Any())
            {
                return Result<IReadOnlyList<OrderToReturnDto>>.Ok(mapper.Map<IReadOnlyList<OrderToReturnDto>>(orders));
            }
            else
            {

                return Error.NotFount("Orders Not Found", $"No Orders Found For User {email}");
            }


        }
    }
}

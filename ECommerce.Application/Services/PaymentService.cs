using AutoMapper;
using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Baskets;
using ECommerce.Application.Specification;
using ECommerce.Application.Specification.Order;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Orders;
using ECommerce.Domain.Entities.Products;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IBasketRepository basketRepository;
        private readonly IUnitOfWork unitOfWork;
        private readonly IPaymentGetWay paymentGetWay;
        private readonly IMapper mapper;
        private readonly PaymentGeteWaySettings paymentGetWaySettings;

        public PaymentService(IBasketRepository basketRepository , IUnitOfWork unitOfWork , IPaymentGetWay paymentGetWay,
                                IOptions<PaymentGeteWaySettings> options,
                                IMapper mapper)
        {
            this.basketRepository = basketRepository;
            this.unitOfWork = unitOfWork;
            this.paymentGetWay = paymentGetWay;
            this.mapper = mapper;
            this.paymentGetWaySettings = options.Value;
        }

        public async Task<Result<BasketDto>> CreateOrUpdatePaymentIntentAsync(string basketId, CancellationToken ct = default)
        {
            // 1) Get Basket By Id [Validations]
            var basket =await basketRepository.GetBasketAsync(basketId, ct);
            if(basket == null)
                return Result<BasketDto>.Fail(Error.NotFount("Basket Not Found" , "Not Found"));

            if(basket.Items.Count == 0)
                return Result<BasketDto>.Fail(Error.Validation("Validation Error", "Basket is empty"));

            // 2) Get DeliveryMethod Cost
            if(!basket.DeliveryMethodId.HasValue)
                return Result<BasketDto>.Fail(Error.NotFount("Not Found Error", "Delivery Method is not selected"));

            var deliveryMethod = await unitOfWork.GenericRepostiory<DeliveryMethod , int>().GetByIdAsync(basket.DeliveryMethodId.Value, ct);
            if(deliveryMethod == null)
                return Result<BasketDto>.Fail(Error.NotFount("Not Found Error", "Delivery Method is not found"));

            basket.ShippingPrice = deliveryMethod.Price;

            // 3) Product Prices

            var productIds = basket.Items.Select(b => b.Id).ToHashSet();

            var products = (await unitOfWork.GenericRepostiory<Products, int>().
                                GetAllAsync(new ProductWithIdSpecifications(productIds))).ToDictionary(x => x.Id);

            foreach (var item in basket.Items)
            {
               if(!products.TryGetValue(item.Id, out var product))
                    return Result<BasketDto>.Fail(Error.NotFount("Not Found Error", $"Product with Id {item.Id} is not found"));
                
               item.Price = product.Price;
            }


            // 4) Total Amount

            var supTotal = basket.Items.Sum(i => i.Price * i.Quantity);
            var amount =(long)((supTotal + deliveryMethod.Price) * 100m); // m => decimal

            // 5) Create Payment Intent
            if(string.IsNullOrEmpty(basket.PaymentIntentId))
            {
                var result = await paymentGetWay.CreatePaymentIntentAsync(amount,paymentGetWaySettings.DefaultCurrency, ct);
                basket.PaymentIntentId = result.PaymentIntentId;
                basket.ClientSecret = result.ClientSecret;
            }
            else
            {
                 await paymentGetWay.UpdatePaymentIntentAsync(amount, basket.PaymentIntentId, ct);
              
            }
            await basketRepository.CreateOrUpdateBasketAsync(basket, ct: ct);

            return Result<BasketDto>.Ok(mapper.Map<BasketDto>(basket));
        }



        public async Task UpdatePayemntReceivedAsync(string paymentItentId)
        {
            var repo = unitOfWork.GenericRepostiory<Order, Guid>();
            var existingOrder = await repo.GetByIdAsync(new OrderWithPaymentIntentSpecification(paymentItentId));
            if (existingOrder is null) return;
            if (existingOrder.Status == OrderStatus.PaymentReceived) return;

            existingOrder.Status = OrderStatus.PaymentReceived;
            repo.Update(existingOrder);
            await unitOfWork.SaveChangesAsync();
        }

        public async Task UpdatePayemntFailedAsync(string paymentItentId)
        {
            var repo = unitOfWork.GenericRepostiory<Order, Guid>();
            var existingOrder = await repo.GetByIdAsync(new OrderWithPaymentIntentSpecification(paymentItentId));
            if (existingOrder is null || existingOrder.Status == OrderStatus.PaymentReceived) return;

            existingOrder.Status = OrderStatus.PaymendFailed;
            repo.Update(existingOrder);
            await unitOfWork.SaveChangesAsync();
        }

    }   
}

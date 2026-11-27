using AutoMapper;
using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Baskets;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Services
{
    public class BasketService : IBasketService
    {
        private readonly IBasketRepository basketRepository;
        private readonly IMapper mapper;

        public BasketService(IBasketRepository basketRepository , IMapper mapper) // لاستخدام ال DI
        {
            this.basketRepository = basketRepository;
            this.mapper = mapper;
        }
 



        public async Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket, TimeSpan? TLV = null, CancellationToken ct = default)
        {
           var customerBasket = mapper.Map<CustomerBasket>(basket); // لازم اعملهم بروفايل
            var basketResult = await basketRepository.CreateOrUpdateBasketAsync(customerBasket, TLV, ct);

            return basketResult ==null ? Result<BasketDto>.Fail(Error.Failure("Failed to create or update basket" , "Cannot create or update basket")) : Result<BasketDto>.Ok(basket);


        }

        public async Task<Result<bool>> DeleteBasketAsync(string basketId, CancellationToken ct = default)
        {
           var result =await basketRepository.DeleteBasketAsync(basketId, ct);
            return result ? Result<bool>.Ok(true) : Result<bool>.Fail(Error.Failure("Failed to delete basket", "Cannot delete basket"));
        }

        public async Task<Result<BasketDto>> GetBasketAsync(string basketId, CancellationToken ct = default)
        {
            var basket = await basketRepository.GetBasketAsync(basketId, ct);
            return basket == null ? Result<BasketDto>.Fail(Error.NotFount("Basket not found", "Cannot find basket")) : Result<BasketDto>.Ok(mapper.Map<BasketDto>(basket));
        }
    }
}

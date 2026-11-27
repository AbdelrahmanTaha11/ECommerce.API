using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Baskets;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace ECommerce.API.Controllers
{
    public class BasketController : ApiBaseController
    {
        private readonly IBasketService basketService;

        public BasketController(IBasketService basketService) //  لازم ال DI
        {
            this.basketService = basketService;
        }

        [HttpGet("{Id}")]
        public async Task<ActionResult<BasketDto>> GetBasket(string id, CancellationToken ct)
        {
            var result = await basketService.GetBasketAsync(id, ct);
            return ToActionResult(result);

        }

        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasket(BasketDto basket, CancellationToken ct)
        {
            var result = await basketService.CreateOrUpdateBasketAsync(basket, ct: ct);
            return ToActionResult(result);

        }

        [HttpDelete("{Id}")]
        public async Task<ActionResult<bool>> DeleteBasket(string id , CancellationToken ct)
        {
            var result = await basketService.DeleteBasketAsync(id, ct);
            return  ToActionResult(result);


        }




    }
}

using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Baskets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Stripe;

namespace ECommerce.API.Controllers
{
    public class PaymentController : ApiBaseController
    {
        private readonly IPaymentService paymentService;
        private readonly PaymentGeteWaySettings _paymentSettings;

        public PaymentController(IPaymentService paymentService, IOptions<PaymentGeteWaySettings> options)
        {
            this.paymentService = paymentService;
            _paymentSettings = options.Value;
        }

        // POST: api/payment/{basketId}
        [Authorize]
        [HttpPost("{basketId}")]
        public async Task<ActionResult<BasketDto>> CreateOrUpdatePaymentIntent(string basketId, CancellationToken ct)
        {
            var result = await paymentService.CreateOrUpdatePaymentIntentAsync(basketId, ct);
            return ToActionResult(result);
        }

        // POST: api/payment/webhook  (Stripe بس هو اللي بينادي عليه)
        [HttpPost("webhook")]
        public async Task<IActionResult> Webhook()
        {
            var json = await new StreamReader(Request.Body).ReadToEndAsync();

            Event stripeEvent;
            try
            {
                stripeEvent = EventUtility.ConstructEvent(
                    json,
                    Request.Headers["Stripe-Signature"],
                    _paymentSettings.WebHookSecret,
                    throwOnApiVersionMismatch: false);
            }
            catch (StripeException)
            {
                return BadRequest();
            }

            if (stripeEvent.Data.Object is PaymentIntent paymentIntent)
            {
                switch (stripeEvent.Type)
                {
                    case EventTypes.PaymentIntentSucceeded:
                        await paymentService.UpdatePayemntReceivedAsync(paymentIntent.Id);
                        break;

                    case EventTypes.PaymentIntentPaymentFailed:
                    case EventTypes.PaymentIntentCanceled:
                        await paymentService.UpdatePayemntFailedAsync(paymentIntent.Id);
                        break;
                }
            }

            return Ok();
        }
    }
}
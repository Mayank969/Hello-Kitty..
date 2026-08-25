using Microsoft.AspNetCore.Mvc;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Orders;
using Nop.Web.Framework.Controllers;
using PdfRpt.Core.Contracts;
using Stripe;
using Tmotions.Plugin.Payments.StripeInvoice.Models;

namespace Tmotions.Plugin.Payments.StripeInvoice.Controllers;

[Route("api/stripe-invoice")]
public class StripeInvoiceWebhookController : BaseController
{
    private readonly ISettingService _settingService;
    private readonly IOrderService _orderService;
    private readonly IOrderProcessingService _orderProcessingService;
    private readonly ILocalizationService _localizationService;

    public StripeInvoiceWebhookController(
        ISettingService settingService,
        IOrderService orderService,
        IOrderProcessingService orderProcessingService,
        ILocalizationService localizationService)
    {
        _settingService = settingService;
        _orderService = orderService;
        _orderProcessingService = orderProcessingService;
        _localizationService = localizationService;
    }

    [HttpPost("webhook")]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Webhook()
    {
        var settings = await _settingService.LoadSettingAsync<StripeInvoiceSettings>();

        var json = await new StreamReader(Request.Body).ReadToEndAsync();

        var signature = Request.Headers["Stripe-Signature"].FirstOrDefault();

        if (string.IsNullOrEmpty(signature))
            return BadRequest();

        try
        {
            var stripeEvent = EventUtility.ConstructEvent(json, signature, settings.WebhookSecret);

            if (stripeEvent.Type != "invoice.paid")
                return Ok();

            var invoice = stripeEvent.Data.Object as Invoice;

            if (invoice == null)
                return BadRequest();

            if (invoice.Metadata == null || !invoice.Metadata.TryGetValue("nopCommerceOrderId", out var orderIdValue))
            {
                return BadRequest(await _localizationService.GetResourceAsync("Plugins.Payments.StripeInvoice.OrderIdNotFound")); //Order ID not found in invoice metadata.
            }

            if (!int.TryParse(orderIdValue, out var orderId))
                return BadRequest(await _localizationService.GetResourceAsync("Plugins.Payments.StripeInvoice.InvalidOrderId")); //Invalid nopCommerce order ID.

            var order = await _orderService.GetOrderByIdAsync(orderId);

            if (order == null)
                return NotFound();

            // Already paid - don't process the same webhook again
            if (order.PaymentStatus == PaymentStatus.Paid)
                return Ok();

            // Mark order as paid
            await _orderProcessingService.MarkOrderAsPaidAsync(order);

            // Optional: add Stripe information to order notes
            await _orderService.InsertOrderNoteAsync(new OrderNote
            {
                OrderId = order.Id,
                Note = $"Stripe invoice paid. Invoice ID: {invoice.Id}",
                DisplayToCustomer = false,
                CreatedOnUtc = DateTime.UtcNow
            });

            return Ok();
        }
        catch (StripeException)
        {
            return BadRequest();
        }
    }
}
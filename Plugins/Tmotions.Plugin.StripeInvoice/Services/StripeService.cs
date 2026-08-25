using System.Net.Http.Headers;
using System.Text;
using Nop.Core.Domain.Messages;
using Nop.Core.Domain.Orders;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Customers;
using Nop.Services.Messages;
using Nop.Services.Orders;
using Tmotions.Plugin.Payments.StripeInvoice.Models;

namespace Tmotions.Plugin.Payments.StripeInvoice.Services;

public class StripeService : IStripeService
{

    #region Fields

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ICustomerService _customerService;
    private readonly IGenericAttributeService _genericAttributeService;
    private readonly IOrderService _orderService;
    private readonly IProductService _productService;
    private readonly ISettingService _settingService;

    #endregion

    public StripeService(
    IHttpClientFactory httpClientFactory,
    ICustomerService customerService,
    IGenericAttributeService genericAttributeService,
    IOrderService orderService, 
    IProductService productService,
    ISettingService settingService)
    {
        _httpClientFactory = httpClientFactory;
        _customerService = customerService;
        _genericAttributeService = genericAttributeService;
        _orderService = orderService;
        _productService = productService;
        _settingService = settingService;
    }

    public async Task<HttpClient> CreateStripeClient()
    {
        var settings = await _settingService.LoadSettingAsync<StripeInvoiceSettings>();

        if (string.IsNullOrEmpty(settings.SecretKey))
            throw new Exception("Stripe Secret Key is not configured. Please set it in Admin Panel.");

        var client = _httpClientFactory.CreateClient("StripeClient");

        var credentials = $"{settings.SecretKey}:";
        var encodedCredentials = Convert.ToBase64String(Encoding.UTF8.GetBytes(credentials));

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", encodedCredentials);

        return client;
    }

    public virtual async Task<string> GetOrCreateStripeCustomerAsync(Order order)
    {
        using var client = await CreateStripeClient();

        var customer = await _customerService.GetCustomerByIdAsync(order.CustomerId);

        var existingStripeCustomerId = await _genericAttributeService.GetAttributeAsync<string>(customer, "StripeCustomerId");

        if (!string.IsNullOrEmpty(existingStripeCustomerId))
            return existingStripeCustomerId;

        var fullName = $"{customer.FirstName} {customer.LastName}".Trim();

        var data = new Dictionary<string, string>
        {
            ["email"] = customer.Email,
            ["name"] = string.IsNullOrWhiteSpace(fullName) ? customer.Email : fullName,
            ["metadata[nopCommerceCustomerId]"] = customer.Id.ToString()
        };

        var result = await PostToStripeAsync(client, "customers", data);
        var stripeCustomerId = result["id"].GetString();

        await _genericAttributeService.SaveAttributeAsync(customer, "StripeCustomerId", stripeCustomerId);

        return stripeCustomerId;
    }


    public virtual async Task<Dictionary<string, System.Text.Json.JsonElement>> PostToStripeAsync(
        HttpClient client, string endpoint, Dictionary<string, string> data)
    {
        using var content = new FormUrlEncodedContent(data);
        var response = await client.PostAsync($"https://api.stripe.com/v1/{endpoint}", content);

        var responseBody = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new Exception($"Stripe API error ({endpoint}): {responseBody}");

        return System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, System.Text.Json.JsonElement>>(responseBody);
    }

    public virtual async Task CreateInvoiceItemsAsync(string stripeCustomerId, Order order)
    {
        using var client = await CreateStripeClient();

        var orderItems = await _orderService.GetOrderItemsAsync(order.Id);

        foreach (var item in orderItems)
        {
            var product = await _productService.GetProductByIdAsync(item.ProductId);

            var data = new Dictionary<string, string>
            {
                ["customer"] = stripeCustomerId,
                ["amount"] = ((int)Math.Round(item.PriceInclTax * 100)).ToString(),
                ["currency"] = order.CustomerCurrencyCode.ToLowerInvariant(),
                ["description"] = $"{product.Name} (Qty: {item.Quantity})",
                ["metadata[nopCommerceOrderId]"] = order.Id.ToString()
            };

            await PostToStripeAsync(client, "invoiceitems", data);
        }

        if (order.OrderShippingInclTax > 0)
        {
            var shippingData = new Dictionary<string, string>
            {
                ["customer"] = stripeCustomerId,
                ["amount"] = ((int)Math.Round(order.OrderShippingInclTax * 100)).ToString(),
                ["currency"] = order.CustomerCurrencyCode.ToLowerInvariant(),
                ["description"] = "Shipping",
                ["metadata[nopCommerceOrderId]"] = order.Id.ToString()
            };

            await PostToStripeAsync(client, "invoiceitems", shippingData);
        }

        if (order.OrderDiscount > 0)
        {
            var discountData = new Dictionary<string, string>
            {
                ["customer"] = stripeCustomerId,
                ["amount"] = ((int)Math.Round(-order.OrderDiscount * 100)).ToString(),
                ["currency"] = order.CustomerCurrencyCode.ToLowerInvariant(),
                ["description"] = "Discount",
                ["metadata[nopCommerceOrderId"] = order.Id.ToString()
            };

            await PostToStripeAsync(client, "invoiceitems", discountData);
        }
    }

    public virtual async Task<string> CreateInvoiceAsync(string stripeCustomerId, Order order)
    {
        using var client = await CreateStripeClient();
        var settings = await _settingService.LoadSettingAsync<StripeInvoiceSettings>();
        var data = new Dictionary<string, string>
        {
            ["customer"] = stripeCustomerId,
            ["collection_method"] = "send_invoice",
            ["days_until_due"] = settings.DaysUntilDue.ToString(),
            ["pending_invoice_items_behavior"] = "include",
            ["metadata[nopCommerceOrderId]"] = order.Id.ToString()
        };

        var result = await PostToStripeAsync(client, "invoices", data);
        return result["id"].GetString();
    }

    public virtual async Task<(string HostedUrl, string PdfUrl)> FinalizeInvoiceAsync(string invoiceId)
    {
        using var client = await CreateStripeClient();
        var result = await PostToStripeAsync(client, $"invoices/{invoiceId}/finalize", new Dictionary<string, string>());
        var hostedUrl = result["hosted_invoice_url"].GetString();
        var pdfUrl = result["invoice_pdf"].GetString();
        return (hostedUrl, pdfUrl);
    }

    public virtual async Task SendInvoiceAsync(string invoiceId)
    {
        using var client = await CreateStripeClient();
        await PostToStripeAsync(client, $"invoices/{invoiceId}/send", new Dictionary<string, string>());
    }

}

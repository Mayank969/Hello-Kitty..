using System.Net.Http.Headers;
using System.Text;
using Microsoft.AspNetCore.Http;
using Nop.Core.Domain.Messages;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Payments;
using Nop.Services.Catalog;
using Nop.Services.Cms;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Logging;
using Nop.Services.Messages;
using Nop.Services.Orders;
using Nop.Services.Payments;
using Nop.Services.Plugins;
using Nop.Web.Framework.Infrastructure;
using Tmotions.Plugin.Payments.StripeInvoice.Components;
using Tmotions.Plugin.Payments.StripeInvoice.Models;
using Tmotions.Plugin.Payments.StripeInvoice.Services;

namespace Tmotions.Plugin.Payments.StripeInvoice;

public class StripeInvoicePaymentMethod : BasePlugin, IPaymentMethod, IWidgetPlugin
{
    #region IWidgetPlugin members

    public bool HideInWidgetList => false;

    public Task<IList<string>> GetWidgetZonesAsync()
    {
        return Task.FromResult<IList<string>>(new List<string>
        {
            PublicWidgetZones.CheckoutPaymentMethodBottom
        });
    }

    public Type GetWidgetViewComponent(string widgetZone)
    {
        return typeof(StripeInvoiceLogoWidgetViewComponent);
    }

    #endregion

    #region Fields

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ICustomerService _customerService;
    private readonly IGenericAttributeService _genericAttributeService;
    private readonly ILogger _logger;
    private readonly StripeInvoiceSettings _settings;
    private readonly IQueuedEmailService _queuedEmailService;
    private readonly IEmailAccountService _emailAccountService;
    private readonly EmailAccountSettings _emailAccountSettings;

    private readonly IStripeService _stripeService;

    #endregion

    #region ctor
    public StripeInvoicePaymentMethod(IHttpClientFactory httpClientFactory,
        ICustomerService customerService, IGenericAttributeService genericAttributeService,
        IOrderService orderService, IProductService productService,
        ILogger logger, StripeInvoiceSettings settings,
        IQueuedEmailService queuedEmailService,IEmailAccountService emailAccountService,   
        EmailAccountSettings emailAccountSettings, IStripeService stripeService)
    {
        _httpClientFactory = httpClientFactory;
        _customerService = customerService;
        _genericAttributeService = genericAttributeService;
        _logger = logger;
        _settings = settings;
        _queuedEmailService = queuedEmailService;
        _emailAccountService = emailAccountService;
        _emailAccountSettings = emailAccountSettings;
        _stripeService = stripeService;
    }
    #endregion

    #region properties
    public string PaymentMethodSystemName => "Payments.StripeInvoice";
    
    public bool SupportCapture => false;
    
    public bool SupportPartiallyRefund => false;
    
    public bool SupportRefund => false;
    
    public bool SupportVoid => false;
    
    public RecurringPaymentType RecurringPaymentType => RecurringPaymentType.NotSupported;
    
    public PaymentMethodType PaymentMethodType => PaymentMethodType.Standard;
    
    public bool SkipPaymentInfo => true;
    #endregion

    #region Utilities

    protected virtual HttpClient CreateStripeClient()
    {
        var client = _httpClientFactory.CreateClient("StripeClient");

        if (string.IsNullOrEmpty(_settings.SecretKey))
            throw new Exception("Stripe Secret Key is not configured. Please set it in Admin Panel.");

        var credentials = $"{_settings.SecretKey}:";
        var encodedCredentials = Convert.ToBase64String(Encoding.UTF8.GetBytes(credentials));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", encodedCredentials);

        return client;
    }
    #endregion

    #region methods

    public Task<bool> HidePaymentMethodAsync(IList<ShoppingCartItem> cart)
    {
        return Task.FromResult(false);
    }
    
    public Task<ProcessPaymentRequest> GetPaymentInfoAsync(IFormCollection form)    
    {
        return Task.FromResult(new ProcessPaymentRequest());
    }

    public Task<ProcessPaymentResult> ProcessPaymentAsync(ProcessPaymentRequest processPaymentRequest)
    {
        return Task.FromResult(new ProcessPaymentResult
        {
            NewPaymentStatus = PaymentStatus.Pending
        });
    }

    public async Task PostProcessPaymentAsync(PostProcessPaymentRequest postProcessPaymentRequest)
    {
        var order = postProcessPaymentRequest.Order;
        using var client = CreateStripeClient();
        try
        {
            // Create a new customer
            var stripeCustomerId = await _stripeService.GetOrCreateStripeCustomerAsync(order);

            // Create invoice items for orders
            await _stripeService.CreateInvoiceItemsAsync(stripeCustomerId, order);

            // Create Invoice
            var invoiceId = await _stripeService.CreateInvoiceAsync(stripeCustomerId, order);

            // Get URL
            var (hostedUrl, pdfUrl) = await _stripeService.FinalizeInvoiceAsync(invoiceId);

            // Save data to GenericAttribute
            await _genericAttributeService.SaveAttributeAsync(order, "StripeInvoiceId", invoiceId);
            await _genericAttributeService.SaveAttributeAsync(order, "StripeHostedInvoiceUrl", hostedUrl);
            await _genericAttributeService.SaveAttributeAsync(order, "StripeInvoicePdfUrl", pdfUrl);
            await _stripeService.SendInvoiceAsync(invoiceId);
        }
        catch (Exception ex)
        {
            await _logger.ErrorAsync("Stripe Invoice creation failed", ex);
            throw new Exception($"Payment processing failed: {ex.Message}");
        }
    }   

    public Task<CapturePaymentResult> CaptureAsync(CapturePaymentRequest capturePaymentRequest)
    {
        return Task.FromResult(new CapturePaymentResult
        {
            Errors = new[] { "Capture is not supported." }
        });
    }
    
    public Task<RefundPaymentResult> RefundAsync(RefundPaymentRequest refundPaymentRequest)
    {
        return Task.FromResult(new RefundPaymentResult
        {
            Errors = new[] { "Refund is not supported." }
        });
    }
    
    public Task<VoidPaymentResult> VoidAsync(VoidPaymentRequest voidPaymentRequest)
    {
        return Task.FromResult(new VoidPaymentResult
        {    
            Errors = new[] { "Void is not supported." }
        });
    }

    public Task<IList<string>> ValidatePaymentFormAsync(IFormCollection form)
    {
        var warnings = new List<string>();
        return Task.FromResult<IList<string>>(warnings);
    }

    public Task<bool> CanRePostProcessPaymentAsync(Order order)
    {
        return Task.FromResult(false);
    }
    
    public override async Task InstallAsync()
    {
        await base.InstallAsync();
    }
    public override async Task UninstallAsync()
    {
        await base.UninstallAsync();
    }

    public Task<decimal> GetAdditionalHandlingFeeAsync(IList<ShoppingCartItem> cart)
    {
        return Task.FromResult(0m);
    }

    public Task<ProcessPaymentResult> ProcessRecurringPaymentAsync(ProcessPaymentRequest processPaymentRequest)
    {
        return Task.FromResult(new ProcessPaymentResult
        {
            NewPaymentStatus = PaymentStatus.Pending
        });
    }

    public Task<CancelRecurringPaymentResult> CancelRecurringPaymentAsync(CancelRecurringPaymentRequest cancelPaymentRequest)
    {
        return Task.FromResult(new CancelRecurringPaymentResult());
    }

    public Type GetPublicViewComponent()
    {
        return typeof(StripeInvoicePaymentInfoViewComponent);
    }

    public Task<string> GetPaymentMethodDescriptionAsync()
    {
        return Task.FromResult("Pay using Stripe Invoice");
    }

    public override string GetConfigurationPageUrl()
    {
        return "/Admin/StripeInvoiceAdmin/Configure";
    }
    #endregion
}
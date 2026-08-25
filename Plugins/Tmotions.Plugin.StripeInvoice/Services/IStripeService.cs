using System.Text.Json;
using Nop.Core.Domain.Orders;

namespace Tmotions.Plugin.Payments.StripeInvoice.Services;

public interface IStripeService
{

    Task<string> GetOrCreateStripeCustomerAsync(Order order);

    Task CreateInvoiceItemsAsync(string stripeCustomerId, Order order);

    Task<string> CreateInvoiceAsync(string stripeCustomerId, Order order);

    Task<(string HostedUrl, string PdfUrl)> FinalizeInvoiceAsync(string invoiceId);

    Task SendInvoiceAsync(string invoiceId);

}

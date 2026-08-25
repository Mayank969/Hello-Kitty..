using Nop.Core.Configuration;

namespace Tmotions.Plugin.Payments.StripeInvoice.Models;

public class StripeInvoiceSettings : ISettings
{
    /// <summary>
    /// Stripe Secret Key (server-side API calls ke liye — kabhi bhi frontend/client pe expose mat karna)
    /// </summary>
    public string SecretKey { get; set; }

    /// <summary>
    /// Stripe Publishable Key (agar kabhi client-side Stripe.js use karna pade)
    /// </summary>
    public string PublishableKey { get; set; }

    /// <summary>
    /// Invoice place hone ke kitne din baad due honi chahiye (e.g. Net 15, Net 30)
    /// </summary>
    public int DaysUntilDue { get; set; } = 15;

    /// <summary>
    /// Webhook signing secret — webhook events verify karne ke liye (baad mein use hoga)
    /// </summary>
    public string WebhookSecret { get; set; }

    /// <summary>
    /// Test mode hai ya Live mode — admin panel se toggle karne ke liye
    /// </summary>
    public bool TestMode { get; set; } = true;
}
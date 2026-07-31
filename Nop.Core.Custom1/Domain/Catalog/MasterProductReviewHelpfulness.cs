namespace Nop.Core.Custom1.Domain.Catalog

/// <summary>
/// Represents a Master product review helpfulness
/// </summary>
public partial class MasterProductReviewHelpfulness : BaseEntity
{
    /// <summary>
    /// Gets or sets the Master product review identifier
    /// </summary>
    public int MasterProductReviewId { get; set; }

    /// <summary>
    /// A value indicating whether a review a helpful
    /// </summary>
    public bool WasHelpful { get; set; }

    /// <summary>
    /// Gets or sets the customer identifier
    /// </summary>
    public int CustomerId { get; set; }
}
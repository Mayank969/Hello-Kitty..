using Nop.Core.Domain.Localization;

namespace Nop.Core.Custom1.Domain.Catalog

/// <summary>
/// Represents a Master product review and review type mapping
/// </summary>
public partial class MasterProductReviewReviewTypeMapping : BaseEntity, ILocalizedEntity
{
    /// <summary>
    /// Gets or sets the Master product review identifier
    /// </summary>
    public int MasterProductReviewId { get; set; }

    /// <summary>
    /// Gets or sets the review type identifier
    /// </summary>
    public int ReviewTypeId { get; set; }

    /// <summary>
    /// Gets or sets the rating
    /// </summary>
    public int Rating { get; set; }
}
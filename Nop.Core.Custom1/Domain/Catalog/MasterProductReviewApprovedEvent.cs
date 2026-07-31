namespace Nop.Core.Custom1.Domain.Catalog

/// <summary>
/// Master Product review approved event
/// </summary>
public partial class MasterProductReviewApprovedEvent
{
    /// <summary>
    /// Ctor
    /// </summary>
    /// <param name="masterproductReview">Product review</param>
    public MasterProductReviewApprovedEvent(MasterProductReview masterproductReview)
    {
        MasterProductReview = masterproductReview;
    }

    /// <summary>
    /// MasterProduct review
    /// </summary>
    public MasterProductReview MasterProductReview { get; }
}
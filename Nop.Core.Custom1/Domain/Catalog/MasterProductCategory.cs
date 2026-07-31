namespace Nop.Core.Custom1.Domain.Catalog

/// <summary>
/// Represents a Master product category mapping
/// </summary>
public partial class MasterProductCategory : BaseEntity
{
    /// <summary>
    /// Gets or sets the Master product identifier
    /// </summary>
    public int MasterProductId { get; set; }

    /// <summary>
    /// Gets or sets the category identifier
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the Master product is featured
    /// </summary>
    public bool IsFeaturedProduct { get; set; }

    /// <summary>
    /// Gets or sets the display order
    /// </summary>
    public int DisplayOrder { get; set; }
}
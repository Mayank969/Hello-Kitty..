namespace Nop.Core.Custom1.Domain.Catalog

/// <summary>
/// Represents a product manufacturer mapping
/// </summary>
public partial class MasterProductManufacturer : BaseEntity
{
    /// <summary>
    /// Gets or sets the Master product identifier
    /// </summary>
    public int MasterProductId { get; set; }

    /// <summary>
    /// Gets or sets the manufacturer identifier
    /// </summary>
    public int ManufacturerId { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the Master product is featured
    /// </summary>
    public bool IsFeaturedMasterProduct { get; set; }

    /// <summary>
    /// Gets or sets the display order
    /// </summary>
    public int DisplayOrder { get; set; }
}
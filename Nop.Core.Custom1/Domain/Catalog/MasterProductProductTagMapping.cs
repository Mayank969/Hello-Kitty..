namespace Nop.Core.Custom1.Domain.Catalog

/// <summary>
/// Represents a Master product-product tag mapping class
/// </summary>
public partial class MasterProductProductTagMapping : BaseEntity
{
    /// <summary>
    /// Gets or sets the Master product identifier
    /// </summary>
    public int MasterProductId { get; set; }

    /// <summary>
    /// Gets or sets the Master product tag identifier
    /// </summary>
    public int MasterProductTagId { get; set; }
}
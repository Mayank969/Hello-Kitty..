namespace Nop.Core.Custom1.Domain.Catalog

/// <summary>
/// Represents a related Master product
/// </summary>
public partial class RelatedMasterProduct : BaseEntity
{
    /// <summary>
    /// Gets or sets the first Master product identifier
    /// </summary>
    public int MasterProductId1 { get; set; }

    /// <summary>
    /// Gets or sets the second Master product identifier
    /// </summary>
    public int MasterProductId2 { get; set; }

    /// <summary>
    /// Gets or sets the display order
    /// </summary>
    public int DisplayOrder { get; set; }
}
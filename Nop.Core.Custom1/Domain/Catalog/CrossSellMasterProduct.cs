namespace Nop.Core.Custom1.Domain.Catalog

/// <summary>
/// Represents a cross-sell master product
/// </summary>
public partial class CrossSellMasterProduct : BaseEntity
{
    /// <summary>
    /// Gets or sets the first master product identifier
    /// </summary>
    public int MasterProductId1 { get; set; }

    /// <summary>
    /// Gets or sets the second master product identifier
    /// </summary>
    public int MasterProductId2 { get; set; }
}
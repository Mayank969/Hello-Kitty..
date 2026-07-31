namespace Nop.Core.Custom1.Domain.Catalog

/// <summary>
/// Represents a record to manage Master product inventory per warehouse
/// </summary>
public partial class MasterProductWarehouseInventory : BaseEntity
{
    /// <summary>
    /// Gets or sets the Master product identifier
    /// </summary>
    public int MasterProductId { get; set; }

    /// <summary>
    /// Gets or sets the warehouse identifier
    /// </summary>
    public int WarehouseId { get; set; }

    /// <summary>
    /// Gets or sets the stock quantity
    /// </summary>
    public int StockQuantity { get; set; }

    /// <summary>
    /// Gets or sets the reserved quantity (ordered but not shipped yet)
    /// </summary>
    public int ReservedQuantity { get; set; }
}
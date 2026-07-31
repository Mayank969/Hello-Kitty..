namespace Nop.Core.Custom1.Domain.Catalog

/// <summary>
/// Represents a Master product picture mapping
/// </summary>
public partial class MasterProductPicture : BaseEntity
{
    /// <summary>
    /// Gets or sets the Master product identifier
    /// </summary>
    public int MasterProductId { get; set; }

    /// <summary>
    /// Gets or sets the picture identifier
    /// </summary>
    public int PictureId { get; set; }

    /// <summary>
    /// Gets or sets the display order
    /// </summary>
    public int DisplayOrder { get; set; }
}
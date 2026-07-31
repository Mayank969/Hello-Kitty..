namespace Nop.Core.Custom1.Domain.Catalog

/// <summary>
/// Represents a Master product video mapping
/// </summary>
public partial class MasterProductVideo : BaseEntity
{
    /// <summary>
    /// Gets or sets the Master product identifier
    /// </summary>
    public int MasterProductId { get; set; }

    /// <summary>
    /// Gets or sets the video identifier
    /// </summary>
    public int VideoId { get; set; }

    /// <summary>
    /// Gets or sets the display order
    /// </summary>
    public int DisplayOrder { get; set; }
}
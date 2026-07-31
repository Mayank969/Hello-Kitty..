namespace Nop.Core.Custom1.Domain.Catalog

/// <summary>
/// Represents a Master product attribute combination picture
/// </summary>
public partial class MasterProductAttributeCombinationPicture : BaseEntity
{
    /// <summary>
    /// Gets or sets the Master product attribute combination id
    /// </summary>
    public int MasterProductAttributeCombinationId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of picture associated with this combination
    /// </summary>
    public int PictureId { get; set; }
}
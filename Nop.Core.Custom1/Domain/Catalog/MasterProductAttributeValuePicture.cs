namespace Nop.Core.Custom1.Domain.Catalog

/// <summary>
/// Represents a Master product attribute value picture
/// </summary>
public partial class MasterProductAttributeValuePicture : BaseEntity
{
    /// <summary>
    /// Gets or sets the Master product attribute value id
    /// </summary>
    public int MasterProductAttributeValueId { get; set; }

    /// <summary>
    /// Gets or sets the picture (identifier) associated with this value. This picture should replace a product main picture once clicked (selected).
    /// </summary>
    public int PictureId { get; set; }
}
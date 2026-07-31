namespace Nop.Core.Custom1.Domain.Catalog

/// <summary>
/// Represents a Master product template
/// </summary>
public partial class MasterProductTemplate : BaseEntity
{
    /// <summary>
    /// Gets or sets the template name
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the view path
    /// </summary>
    public string ViewPath { get; set; }

    /// <summary>
    /// Gets or sets the display order
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Gets or sets a comma-separated list of Master product type identifiers NOT supported by this template
    /// </summary>
    public string IgnoredProductTypes { get; set; }
}
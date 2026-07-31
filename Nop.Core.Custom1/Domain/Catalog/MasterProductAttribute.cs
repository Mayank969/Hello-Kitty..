using Nop.Core.Domain.Localization;

namespace Nop.Core.Custom1.Domain.Catalog

/// <summary>
/// Represents a Master product attribute
/// </summary>
public partial class MasterProductAttribute : BaseEntity, ILocalizedEntity
{
    /// <summary>
    /// Gets or sets the name
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the description
    /// </summary>
    public string Description { get; set; }
}
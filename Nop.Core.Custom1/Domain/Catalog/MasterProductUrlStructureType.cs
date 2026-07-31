namespace Nop.Core.Custom1.Domain.Catalog

/// <summary>
/// Represents the Master product URL structure type enum
/// </summary>
public enum MasterProductUrlStructureType
{
    /// <summary>
    /// Master Product only (e.g. '/product-seo-name')
    /// </summary>
    MasterProduct = 0,

    /// <summary>
    /// Category (the most nested), then Master product (e.g. '/category-seo-name/product-seo-name')
    /// </summary>
    CategoryMasterProduct = 10,

    /// <summary>
    /// Manufacturer, then Master product (e.g. '/manufacturer-seo-name/product-seo-name')
    /// </summary>
    ManufacturerMasterProduct = 20
}
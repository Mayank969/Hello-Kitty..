namespace Nop.Core.Custom1.Domain.Catalog

/// <summary>
/// Post copy Master product event
/// </summary>
public partial class PostCopyMasterProductEvent
{
    /// <summary>
    /// Ctor
    /// </summary>
    /// <param name="originalProduct">Original master product</param>
    /// <param name="copyProduct">Copy master product</param>
    public PostCopyMasterProductEvent(MasterProduct originalMasterProduct, MasterProduct copyMasterProduct)
    {
        OriginalMasterProduct = originalMasterProduct;
        CopyMasterProduct = copyMasterProduct;
    }

    /// <summary>
    /// Original Master product
    /// </summary>
    public MasterProduct OriginalMasterProduct { get; }

    /// <summary>
    /// Copy Masterproduct
    /// </summary>
    public MasterProduct CopyMasterProduct { get; }
}
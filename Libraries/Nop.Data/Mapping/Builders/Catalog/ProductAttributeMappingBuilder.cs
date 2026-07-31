using FluentMigrator.Builders.Create.Table;
using Nop.Core.Domain.Catalog;
using Nop.Data.Extensions;

namespace Nop.Data.Mapping.Builders.Catalog;

/// <summary>
/// Represents a product attribute mapping entity builder
/// </summary>
public partial class ProductAttributeMappingBuilder : NopEntityBuilder<MasterProductAttributeMapping>
{
    #region Methods

    /// <summary>
    /// Apply entity configuration
    /// </summary>
    /// <param name="table">Create table expression builder</param>
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(MasterProductAttributeMapping.ProductAttributeId)).AsInt32().ForeignKey<ProductAttribute>()
            .WithColumn(nameof(MasterProductAttributeMapping.ProductId)).AsInt32().ForeignKey<Product>();
    }

    #endregion
}
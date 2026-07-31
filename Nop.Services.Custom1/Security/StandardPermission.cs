
namespace Nop.Services.Security;


/// <summary>
/// Standard permission
/// </summary>
public partial class StandardPermission
{
    public partial class Catalog
    {
        public const string MASTER_PRODUCTS_VIEW = $"{nameof(Catalog)}.MasterProductsView"; 
        public const string MASTER_PRODUCTS_CREATE_EDIT_DELETE = $"{nameof(Catalog)}.MasterProductsCreateEditDelete";
        public const string MASTER_PRODUCTS_IMPORT_EXPORT = $"{nameof(Catalog)}.MasterProductsImportExport";
        public const string MASTER_PRODUCT_TAGS_VIEW = $"{nameof(Catalog)}.MasterProductTagsView";
        public const string MASTER_PRODUCT_TAGS_CREATE_EDIT_DELETE = $"{nameof(Catalog)}.MasterProductTagsCreateEditDelete";
        public const string MASTER_PRODUCT_REVIEWS_VIEW = $"{nameof(Catalog)}.MasterProductReviewsView";
        public const string MASTER_PRODUCT_REVIEWS_CREATE_EDIT_DELETE = $"{nameof(Catalog)}.MasterProductReviewsCreateEditDelete";

    }

    public partial class MasterOrders
    {
        public const string CURRENT_CARTS_MANAGE = $"{nameof(MasterOrders)}.CurrentCartsManage";
        public const string MASTER_ORDERS_VIEW = $"{nameof(MasterOrders)}.MasteOrdersView";
        public const string MASTER_ORDERS_CREATE_EDIT_DELETE = $"{nameof(MasterOrders)}.MasteOrdersCreateEditDelete";
        public const string MASTER_ORDERS_IMPORT_EXPORT = $"{nameof(MasterOrders)}.MasteOrdersImportExport";
        public const string SHIPMENTS_VIEW = $"{nameof(MasterOrders)}.ShipmentsView";
        public const string SHIPMENTS_CREATE_EDIT_DELETE = $"{nameof(MasterOrders)}.ShipmentsCreateEditDelete";
        public const string RETURN_REQUESTS_VIEW = $"{nameof(MasterOrders)}.ReturnRequestsView";
        public const string RETURN_REQUESTS_CREATE_EDIT_DELETE = $"{nameof(MasterOrders)}.ReturnRequestsCreateEditDelete";
        public const string RECURRING_PAYMENTS_VIEW = $"{nameof(MasterOrders)}.RecurringPaymentsView";
        public const string RECURRING_PAYMENTS_CREATE_EDIT_DELETE = $"{nameof(MasterOrders)}.RecurringPaymentsCreateEditDelete";
        public const string GIFT_CARDS_VIEW = $"{nameof(MasterOrders)}.GiftCardsView";
        public const string GIFT_CARDS_CREATE_EDIT_DELETE = $"{nameof(MasterOrders)}.GiftCardsCreateEditDelete";
    }
}
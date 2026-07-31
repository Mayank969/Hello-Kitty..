
using FluentMigrator;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Localization;
using Nop.Core.Domain.Security;
using Nop.Data;
using Nop.Data.Migrations;
using Nop.Services.Security;
using static Nop.Services.Security.StandardPermission;

namespace Nop.Web.Framework.Custom1.Migrations.UpgradeToParentPay
{
    [NopMigration("2026-07-14 05:37:28", "ACL. Added advanced permissions for MasterOrders")]
    public class AclMigration : Migration
    {
        protected readonly IRepository<CustomerRole> _customerRoleRepository;
        protected readonly IRepository<Language> _languageRepository;
        protected readonly IRepository<LocaleStringResource> _localeStringRepository;
        protected readonly IRepository<PermissionRecord> _permissionRepository;
        protected readonly IRepository<PermissionRecordCustomerRoleMapping> _permissionRecordCustomerRoleMappingRepository;

        public AclMigration(IRepository<CustomerRole> customerRoleRepository,
            IRepository<Language> languageRepository,
            IRepository<LocaleStringResource> localeStringRepository,
            IRepository<PermissionRecord> permissionRepository,
            IRepository<PermissionRecordCustomerRoleMapping> permissionRecordCustomerRoleMappingRepository)
        {
            _customerRoleRepository = customerRoleRepository;
            _languageRepository = languageRepository;
            _localeStringRepository = localeStringRepository;
            _permissionRepository = permissionRepository;
            _permissionRecordCustomerRoleMappingRepository = permissionRecordCustomerRoleMappingRepository;
        }

        public override void Down()
        {
            throw new NotImplementedException();
        }

        public override void Up()
        {
            var dbPermissions = _permissionRepository.Table.OrderBy(pr => pr.Id).ToList();

            PermissionRecord getPermissionRecord(string systemName)
            {
                if (string.IsNullOrWhiteSpace(systemName))
                    return null;

                return dbPermissions.FirstOrDefault(pr => pr.SystemName == systemName);
            }

            void insertNewPermissionRecord(string name, string systemName, string category)
            {
                if (getPermissionRecord(systemName) != null)
                    return;

                try
                {
                    var permissionRecord = new PermissionRecord
                    {
                        Name = name,
                        SystemName = systemName,
                        Category = category
                    };

                    _permissionRepository.Insert(permissionRecord);
                    dbPermissions.Add(permissionRecord); // Keep local list updated
                }
                catch
                {
                    // Ignore
                }
            }

            var adminRole = _customerRoleRepository.Table.FirstOrDefault(x => x.IsSystemRole &&
                x.SystemName == NopCustomerDefaults.AdministratorsRoleName);

            #region Catalog

            // Master Products
            insertNewPermissionRecord("Admin area. Master Products. View",
                Catalog.MASTER_PRODUCTS_VIEW, "Catalog");

            insertNewPermissionRecord("Admin area. Master Products. Create, Edit, Delete",
                Catalog.MASTER_PRODUCTS_CREATE_EDIT_DELETE, "Catalog");

            insertNewPermissionRecord("Admin area. Master Products. Import, Export",
                Catalog.MASTER_PRODUCTS_IMPORT_EXPORT, "Catalog");

            insertNewPermissionRecord("ManageMasterProductTags", 
                Catalog.MASTER_PRODUCT_TAGS_CREATE_EDIT_DELETE, "Catalog");

            insertNewPermissionRecord("ManageMasterProductTags",
                Catalog.MASTER_PRODUCT_TAGS_VIEW, "Catalog");

            insertNewPermissionRecord("MasterProductReviewsView",
                Catalog.MASTER_PRODUCT_REVIEWS_VIEW, "Catalog");

            insertNewPermissionRecord("MasterProductReviewsCreateEditDelete",
                Catalog.MASTER_PRODUCT_REVIEWS_CREATE_EDIT_DELETE, "Catalog");


            #endregion

            #region Orders

            insertNewPermissionRecord(
                "Admin area. Master Orders. View",
                MasterOrders.MASTER_ORDERS_VIEW,
                "Orders");

            insertNewPermissionRecord(
                "Admin area. Master Orders. Create, Edit, Delete",
                MasterOrders.MASTER_ORDERS_CREATE_EDIT_DELETE,
                "Orders");

            insertNewPermissionRecord(
                "Admin area. Master Orders. Import, Export",
                MasterOrders.MASTER_ORDERS_IMPORT_EXPORT,
                "Orders");

            insertNewPermissionRecord(
                "Admin area. Master Shipments. View",
                MasterOrders.SHIPMENTS_VIEW,
                "Orders");

            insertNewPermissionRecord(
                "Admin area. Master Shipments. Create, Edit, Delete",
                MasterOrders.SHIPMENTS_CREATE_EDIT_DELETE,
                "Orders");

            #endregion

            if (adminRole != null)
            {
                var permissions = new[]
                {
                    Catalog.MASTER_PRODUCTS_VIEW,
                    Catalog.MASTER_PRODUCTS_CREATE_EDIT_DELETE,
                    Catalog.MASTER_PRODUCTS_IMPORT_EXPORT,
                    Catalog.MASTER_PRODUCT_TAGS_VIEW,
                    Catalog.MASTER_PRODUCT_TAGS_CREATE_EDIT_DELETE,
                    Catalog.MASTER_PRODUCT_REVIEWS_VIEW,
                    Catalog.MASTER_PRODUCT_REVIEWS_CREATE_EDIT_DELETE,
                    // Master Orders
                    MasterOrders.MASTER_ORDERS_VIEW,
                    MasterOrders.MASTER_ORDERS_CREATE_EDIT_DELETE,
                    MasterOrders.MASTER_ORDERS_IMPORT_EXPORT,
                    MasterOrders.SHIPMENTS_VIEW,
                    MasterOrders.SHIPMENTS_CREATE_EDIT_DELETE
                };

                foreach (var systemName in permissions)
                {
                    var permission = _permissionRepository.Table.FirstOrDefault(x => x.SystemName == systemName);

                    if (permission != null &&
                        !_permissionRecordCustomerRoleMappingRepository.Table.Any(x =>
                            x.CustomerRoleId == adminRole.Id &&
                            x.PermissionRecordId == permission.Id))
                    {
                        _permissionRecordCustomerRoleMappingRepository.Insert(new PermissionRecordCustomerRoleMapping
                        {
                            CustomerRoleId = adminRole.Id,
                            PermissionRecordId = permission.Id
                        });
                    }
                }
            }
        }
    }
}

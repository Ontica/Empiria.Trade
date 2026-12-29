/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Packing Management                         Component : Use cases Layer                         *
*  Assembly : Empiria.Trade.ShippingAndHandling.dll      Pattern   : Use case interactor class               *
*  Type     : PackagingUseCases                          License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Use cases used to build packaging orders.                                                      *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System;
using System.Linq;
using Empiria.Services;
using Empiria.StateEnums;
using Empiria.Trade.Core;
using Empiria.Trade.Inventory.UseCases;
using Empiria.Trade.Packaging.Adapters;
using Empiria.Trade.Sales;
using Empiria.Trade.Sales.Adapters;
using Empiria.Trade.Sales.UseCases;

namespace Empiria.Trade.Packaging.UseCases {


  /// <summary>Use cases used to build packaging orders.</summary>
  public class PackagingUseCases : UseCase {


    #region Constructors and parsers

    protected PackagingUseCases() {
      // no-op
    }

    static public PackagingUseCases UseCaseInteractor() {
      return CreateInstance<PackagingUseCases>();
    }


    #endregion Constructors and parsers


    #region Use cases

    public ISalesOrderDto GetPackagingHolder(string pickingUID) {

      PackingEntry packingEntry = GetPackagingByPicking(pickingUID);

      InventoryOrder picking = InventoryOrder.Parse(pickingUID);

      SalesOrder order = SalesOrderUseCases.GetOrder(picking.ParentOrder.UID, QueryType.SalesPacking, pickingUID);

      //return Adapters.PackagingMapper.MapPackagingHolder(order, pickingUID);

      return Adapters.PackagingMapper.MapPackagingHolderForPicking(order, packingEntry);
    }


    public PackageType GetPackageTypeById(int packageTypeId) {
      
      PackageType packageType = PackingHelper.GetPackageTypeById(packageTypeId);

      return packageType;
    }


    public FixedList<INamedEntity> GetPackageTypeList() {

      var builder = new PackagingBuilder();

      return builder.GetPackageTypeList();
    }


    public PackagedData GetPackagedData(string orderUid) {

      var builder = new PackagingBuilder();
      return builder.GetPackagedData(orderUid);
    }


    public FixedList<PackingItem> GetPackingItemsByOrderPackingUID(string orderPackingUID) {

      var builder = new PackagingBuilder();
      return builder.GetPackingItemsByOrderPackingUID(orderPackingUID);
    }


    public PackagingEntry GetPackagingByUID(string Uid) {

      return PackagingEntry.Parse(Uid);
    }


    public PackagingItem GetPackingOrderItemByUID(string Uid) {

      return PackagingItem.Parse(Uid);
    }

    
    public FixedList<PackagedForItem> GetPackagedForItemList(string orderUID) {
      
      var builder = new PackagingBuilder();
      return builder.GetPackagedForItemList(orderUID);
    }


    static public PackingEntry GetPackagingByPicking(string pickingUID) {

      PickingData pickingData = PackingHelper.GetPickingData(pickingUID);

      FixedList<PackagingEntry> packagings = PackagingData.GetPackagingsByPicking(pickingUID);
      
      //OMS_Packaging with items
      FixedList<PackagedForItem> packagesByPicking = PackingHelper.GetPackagingWithItemsByPicking(pickingUID,
                                                                                                 packagings);

      PackagedData packingData = PackingHelper.GetPackingData(pickingData.OrderUID, packagesByPicking);

      FixedList<MissingItem> missingItems = PackingHelper.GetMissingItemsByPicking(pickingUID,
                                                                                   packagesByPicking);

      //return Core.PackagingMapper.MapPackingDto(packaging);
      //return new PackingDto();

      return new PackingEntry {
        PickingData = pickingData,
        Data = packingData,
        PackagedItems = packagesByPicking,
        MissingItems = missingItems,
      };
    }


    public PackingDto GetPackagingForOrder(string orderUid, string pickingUID = "") {

      return GetPackaging(orderUid, pickingUID);
    }


    public ISalesOrderDto CreatePackingItem(string pickingUID, PackagingEntryFields fields) {

      PackagingEntry packagingOrder = new PackagingEntry(pickingUID, fields, string.Empty);

      packagingOrder.Save();

      return GetPackagingHolder(pickingUID);
    }


    public FixedList<ISalesOrderDto> SearchPickingOrders(SearchOrderFields fields) {
      Assertion.Require(fields, "fields");

      var orderHelper = new SalesOrderHelper(fields);

      FixedList<SalesOrder> salesOrders = orderHelper.GetOrdersToPacking();

      return Adapters.PackagingMapper.MapPickingDescriptors(salesOrders);
    }


    public ISalesOrderDto UpdatePackingItem(string pickingUID, string orderPackingUID,
                                                  PackagingEntryFields fields) {

      var picking = InventoryOrder.Parse(pickingUID);

      var packagingEntry = PackagingEntry.Parse(orderPackingUID);
      packagingEntry.Picking_Order = picking;

      packagingEntry.Update(fields, orderPackingUID);

      packagingEntry.Save();

      return GetPackagingHolder(pickingUID);
    }


    public ISalesOrderDto UpdatePickingEntry(string pickingUID, InventoryOrderFields fields) {
      
      var inventoryUseCases = new InventoryOrderUseCases();
      inventoryUseCases.UpdateInventoryOrder(pickingUID, fields);

      return GetPackagingHolder(pickingUID);
    }


    public ISalesOrderDto DeletePackingItem(string pickingUID, string orderPackingUID) {

      var data = new PackagingData();

      data.DeletePackingItem(orderPackingUID);

      return GetPackagingHolder(pickingUID);
    }


    public ISalesOrderDto CreateMissPackingItemEntry(string pickingUID, string orderPackingUID,
                                                 MissingItemField entryFields) {

      var packagingOrder = new PackagingItem(orderPackingUID, entryFields);

      packagingOrder.Save();

      return GetPackagingHolder(pickingUID);
    }


    public ISalesOrderDto DeletePackingItemEntry(string pickingUID,
                                 string orderPackingUID, string packingItemEntryUID) {

      var data = new PackagingData();

      data.DeletePackingOrderItem(packingItemEntryUID);

      return GetPackagingHolder(pickingUID);
    }


    public ISalesOrderDto ClosePickingToSupply(string pickingUID) {

      InventoryOrder picking  = InventoryOrder.Parse(pickingUID);

      PackagingData.UpdatePackagingStatus(picking.Id, EntityStatus.Closed);

      var order = SalesOrderUseCases.ApplySalesOrderToShipping(picking.ParentOrder.UID);

      return GetPackagingHolder(pickingUID);
    }

    #endregion Use cases


    #region Private methods

    private PackingDto GetPackaging(string orderUid, string pickingUID = "") {

      var builder = new PackagingBuilder();
      var packaging = builder.GetPackagingEntriesWithItemsByOrder(orderUid, pickingUID);
      
      return Core.PackagingMapper.MapPackingDto(packaging);
    }

    #endregion Private methods

  } // class PackagingUseCases

} // namespace Empiria.Trade.ShippingAndHandling.UseCases

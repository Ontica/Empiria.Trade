/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Packing Management                         Component : Use cases Layer                         *
*  Assembly : Empiria.Trade.ShippingAndHandling.dll      Pattern   : Use case interactor class               *
*  Type     : PackagingUseCases                          License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Use cases used to build packaging orders.                                                      *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System.Collections.Generic;
using Empiria.Services;
using Empiria.Trade.Core;
using Empiria.Trade.Core.Catalogues;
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


    public PackageType GetPackageTypeById(int packageTypeId) {
      var helper = new PackingHelper();
      PackageType packageType = helper.GetPackageTypeById(packageTypeId);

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


    public PackingDto GetPackagingForOrder(string orderUid, string pickingUID = "") {

      return GetPackaging(orderUid, pickingUID);
    }


    public ISalesOrderDto CreatePackingItem(string pickingUID, PackagingEntryFields fields) {

      PackagingEntry packagingOrder = new PackagingEntry(pickingUID, fields, string.Empty);

      packagingOrder.Save();

      var usecases = SalesOrderUseCases.UseCaseInteractor();
      return usecases.GetPackagingHolder(pickingUID);
    }


    public ISalesOrderDto UpdatePackingItem(string pickingUID, string orderPackingUID,
                                                  PackagingEntryFields fields) {

      var picking = InventoryOrder.Parse(pickingUID);

      var packagingEntry = PackagingEntry.Parse(orderPackingUID);
      packagingEntry.Picking_Order = picking;

      packagingEntry.Update(fields, orderPackingUID);

      packagingEntry.Save();

      var usecases = SalesOrderUseCases.UseCaseInteractor();
      return usecases.GetPackagingHolder(pickingUID);
    }


    public ISalesOrderDto UpdatePickingEntry(string pickingUID) {
      //TODO PICKING UPDATE
      var usecases = SalesOrderUseCases.UseCaseInteractor();
      return usecases.GetPackagingHolder(pickingUID);
    }


    public ISalesOrderDto DeletePackingItem(string pickingUID, string orderPackingUID) {

      var data = new PackagingData();

      data.DeletePackingItem(orderPackingUID);

      var usecases = SalesOrderUseCases.UseCaseInteractor();
      return usecases.GetPackagingHolder(pickingUID);
    }


    public ISalesOrderDto CreateMissPackingItemEntry(string pickingUID, string orderPackingUID,
                                                 MissingItemField entryFields) {

      var packagingOrder = new PackagingItem(orderPackingUID, entryFields);

      packagingOrder.Save();

      var usecases = SalesOrderUseCases.UseCaseInteractor();
      return usecases.GetPackagingHolder(pickingUID);
    }


    public ISalesOrderDto DeletePackingItemEntry(string pickingUID,
                                 string orderPackingUID, string packingItemEntryUID) {

      var data = new PackagingData();

      data.DeletePackingOrderItem(packingItemEntryUID);

      var usecases = SalesOrderUseCases.UseCaseInteractor();
      return usecases.GetPackagingHolder(pickingUID);
    }


    #endregion Use cases


    #region Private methods


    private PackingDto GetPackaging(string orderUid, string pickingUID = "") {

      var builder = new PackagingBuilder();
      var packaging = builder.GetPackagingEntriesWithItemsByOrder(orderUid, pickingUID);
      
      return PackagingMapper.MapPackingDto(packaging);
    }


    private ISalesOrderDto GetSalesOrder(string orderUID) {

      using (var usecases = SalesOrderUseCases.UseCaseInteractor()) {

        return usecases.GetSalesOrder(orderUID, QueryType.SalesPacking);
      }
    }

    #endregion Private methods

  } // class PackagingUseCases

} // namespace Empiria.Trade.ShippingAndHandling.UseCases

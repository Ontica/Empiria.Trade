/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Packaging Management                       Component : Domain Layer                            *
*  Assembly : Empiria.Trade.ShippingAndHandling.dll      Pattern   : Partitioned Type / Information Holder   *
*  Type     : PackagingBuilder                           License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Generate data for packaging.                                                                   *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System;
using System.Collections.Generic;
using System.IO.Packaging;
using System.Linq;

using Empiria.Trade.Core.Catalogues;

namespace Empiria.Trade.Core
{


    /// <summary>Generate data for packaging.</summary>
    public class PackagingBuilder {


    #region Constructor

    public PackagingBuilder() {

    }


    #endregion Constructor


    #region Public methods

    static public PackingEntry GetPackagingByPicking(string pickingUID) {

      //OMS_Packaging
      FixedList<PackagingEntry> packagingEntries = PackagingData.GetPackagingsByPicking(pickingUID);

      //return MergePackagesIntoPackingEntry(orderUID, packagingEntries, pickingOrderUID);
      return new PackingEntry();
    }


    public PackingEntry GetPackagingEntriesWithItemsByOrder(string orderUID, string pickingUID = "") {
      
      //OMS_Packaging
      FixedList<PackagingEntry> packagingEntries = PackagingData.GetPackagingEntriesByOrder(orderUID, pickingUID);

      return MergePackagesIntoPackingEntry(orderUID, packagingEntries, pickingUID);
    }


    public PackagedData GetPackagedData(string orderUID) {

      var helper = new PackingHelper();

      FixedList<PackagedForItem> packagesForItems = GetPackagedForItemList(orderUID);

      PackagedData packingData = helper.GetPackingData(orderUID, packagesForItems);

      return packingData;
    }


    public FixedList<PackagedForItem> GetPackagedForItemList(string orderUID) {
      
      FixedList<PackagingEntry> packsForItems = PackagingData.GetPackagingEntriesByOrder(orderUID);

      var helper = new PackingHelper();

      return helper.GetPackagesByOrder(orderUID, packsForItems);
    }


    public FixedList<INamedEntity> GetPackageTypeList() {

      FixedList<PackageType> packageTypes = PackageType.GetList();

      return MergePackageTypeToNamedDto(packageTypes);
    }


    #endregion Public methods


    #region Private methods

    private FixedList<INamedEntity> MergePackageTypeToNamedDto(FixedList<PackageType> packageTypes) {

      var returnedNamed = new List<INamedEntity>();

      foreach (var package in packageTypes) {
        string length = package.Length > 0 ? $"largo {package.Length}, " : "";
        string width = package.Width > 0 ? $"ancho {package.Width}, " : "";
        string height = package.Height > 0 ? $"alto {package.Height}" : "";

        var packageName = $"{package.Name} " +
                          $"({length}" +
                          $"{width}" +
                          $"{height})";

        var namedDto = new NamedEntity(package.UID, packageName);

        returnedNamed.Add(namedDto);
      }

      return returnedNamed.ToFixedList();
    }


    private PackingEntry MergePackagesIntoPackingEntry(string orderUID,
                                FixedList<PackagingEntry> packagingEntries,
                                string pickingUID = "") {

      var helper = new PackingHelper();

      //OMS_Packaging
      FixedList<PackagedForItem> packagesForItems = helper.GetPackagesByOrder(orderUID,
                                                     packagingEntries, pickingUID);

      FixedList<MissingItem> missingItems = helper.GetMissingItems(
        orderUID, packagesForItems, pickingUID);

      PickingData pickingData = GetPickingData(orderUID, pickingUID);

      PackagedData packingData = helper.GetPackingData(orderUID, packagesForItems);

      var packingEntry = new PackingEntry();
      packingEntry.PickingData = pickingData;
      packingEntry.PackagedItems = packagesForItems;
      packingEntry.Data = packingData;
      packingEntry.MissingItems = missingItems;

      return packingEntry;
    }


    private PickingData GetPickingData(string orderUID, string pickingUID = "") {

      SalesOrder order = SalesOrder.Parse(orderUID);
      //ACTUALMENTE EXISTE SOLO UNA ORDEN DE INVENTARIO PARA PICKING
      //TODO V2 CARGAR ARRAY DE ORDENES DE INVENTARIO PARA PICKING

      var inventoryOrders = InventoryOrder.GetInventoryOrdersByParent(order.Id, pickingUID);

      if (inventoryOrders.Count == 0) {
        return new PickingData();
      }
      //TODO CARGAR ORDENES DE INVENTARIO POR ORDEN DE VENTA
      return new PickingData {
        OrderUID = inventoryOrders.FirstOrDefault().UID,
        InventoryOrderTypeId = inventoryOrders.FirstOrDefault().InventoryType.Id,
        InventoryOrderNo = inventoryOrders.FirstOrDefault().OrderNo,
        ResponsibleId = inventoryOrders.FirstOrDefault().RequestedBy.Id,
        AssignedToId = inventoryOrders.FirstOrDefault().Responsible.Id,
        Warehouse = inventoryOrders.FirstOrDefault().Warehouse,
        Notes = inventoryOrders.FirstOrDefault().Observations,
      };
    }


    public FixedList<PackingItem> GetPackingItemsByOrderPackingUID(string orderPackingUID) {

      var packageForItem = PackagingEntry.Parse(orderPackingUID);
      
      var helper = new PackingHelper();

      return helper.GetPackingItems(packageForItem.OrderPackingId);
    }


    #endregion Private methods

  } // class PackagingBuilder


} // namespace Empiria.Trade.ShippingAndHandling.Domain

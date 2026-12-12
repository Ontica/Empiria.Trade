/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Packing Management                         Component : Domain Layer                            *
*  Assembly : Empiria.Trade.ShippingAndHandling.dll      Pattern   : Partitioned Type / Information Holder   *
*  Type     : PackingHelper                              License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Helper methods to build packing structure.                                                     *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System;
using System.Collections.Generic;
using System.Linq;

using Empiria.Locations;
using Empiria.Products;
using Empiria.StateEnums;
using Empiria.Trade.Core.Catalogues;
using Empiria.Trade.Products;

namespace Empiria.Trade.Core {

  /// <summary>Helper methods to build packing structure.</summary>
  public class PackingHelper {

    #region Public methods

    static public FixedList<MissingItem> GetMissingItemsByPicking(string pickingUID,
                                        FixedList<PackagedForItem> packagesForItems) {

      var data = new PackagingData();

      InventoryOrder picking = InventoryOrder.Parse(pickingUID);
      
      var orderItems = data.GetOrderItems(picking.ParentOrder.UID);

      var packingOrderItems = packagesForItems.SelectMany(x => x.OrderItems).ToList();

      var pickingItems = InventoryData.GetInventoryItemsByInventoryOrder(picking);

      List<OrderItemTemp> itemsByPicking = new List<OrderItemTemp>();

      foreach (var item in orderItems) {

        item.PickingItemQuantity = item.Quantity;

        var itemsInPackingItem = pickingItems.FindAll(x => x.Product.Id == item.ProductId);

        if (itemsInPackingItem.Count > 0) {
          item.PickingItemQuantity = itemsInPackingItem.Sum(x => x.Quantity);
          itemsByPicking.Add(item);
        }
      }

      if (itemsByPicking.Count > 0) {
        orderItems = itemsByPicking.ToFixedList();
      }

      var missingItems = new List<MissingItem>();

      foreach (var item in orderItems) {

        var quantityOrderItems = packingOrderItems
                                  .Where(x => x.OrderItemUID == item.OrderItemUID)
                                  .Sum(x => x.Quantity);

        if (item.PickingItemQuantity > quantityOrderItems) {

          var orderItem = SalesOrderItem.Parse(item.OrderItemId);

          var missing = new MissingItem();
          missing.OrderItemUID = item.OrderItemUID;
          missing.Quantity = item.PickingItemQuantity - quantityOrderItems;
          missing.MergeCommonFieldsData(orderItem);
          missing.ItemWeight = missing.Quantity * (missing.Product.Peso * missing.Product.PackingSmallBag);
          missing.WarehouseBins = GetWarehouseBinsByPicking(item, pickingUID);

          missingItems.Add(missing);
        }
      }
      return missingItems.Where(x => x.WarehouseBins.Count > 0).ToFixedList();
    }


    public FixedList<MissingItem> GetMissingItems(string orderUid,
                                        FixedList<PackagedForItem> packagesForItems,
                                        string pickingOrderUID = "") {

      var data = new PackagingData();

      var orderItems = data.GetOrderItems(orderUid);

      var packingOrderItems = packagesForItems.SelectMany(x => x.OrderItems).ToList();

      var missingItems = new List<MissingItem>();

      foreach (var item in orderItems) {

        var quantityOrderItems = packingOrderItems
                                  .Where(x => x.OrderItemUID == item.OrderItemUID)
                                  .Sum(x => x.Quantity);

        if (item.Quantity > quantityOrderItems) {

          var orderItem = SalesOrderItem.Parse(item.OrderItemId);

          var missing = new MissingItem();

          missing.OrderItemUID = item.OrderItemUID;
          missing.Quantity = item.Quantity - quantityOrderItems;
          missing.MergeCommonFieldsData(orderItem);
          missing.ItemWeight = missing.Quantity * (missing.Product.Peso * missing.Product.PackingSmallBag);
          missing.WarehouseBins = GetWarehouseBins(item, pickingOrderUID);

          missingItems.Add(missing);
        }
      }

      return missingItems.ToFixedList();
    }


    public FixedList<PackagedForItem> GetPackagesByOrder(string orderUid,
                                          FixedList<PackagingEntry> packagingEntries,
                                          string pickingOrderUID = "") {

      if (packagingEntries.Count == 0) {
        return new FixedList<PackagedForItem>();
      }

      var packagesList = new List<PackagedForItem>();

      foreach (var entry in packagingEntries) { // CADA PACKAGIN ENTRY ES UN PICKING - WAREHOUSE

        PackageType packageType = GetPackageTypeById(entry.PackageType.Id);

        var package = new PackagedForItem();
        package.UID = entry.OrderPackingUID;
        package.OrderUID = orderUid;
        package.PackageID = entry.PackageID;
        package.PickingOrderUID = pickingOrderUID;
        package.PackageTypeUID = packageType.UID;
        package.PackageTypeName = packageType.Name;
        package.OrderItems = GetPackingItems(entry.OrderPackingId); // TODO PackingItems POR PICKING
        package.PackageWeight = package.OrderItems.Sum(x => x.ItemWeight);
        package.PackageVolume = packageType.TotalVolume;

        packagesList.Add(package);

      }

      return packagesList.ToFixedList();
    }


    static public FixedList<PackagedForItem> GetPackagingWithItemsByPicking(string pickingUID,
                                          FixedList<PackagingEntry> packagingEntries) {

      if (packagingEntries.Count == 0) {
        return new FixedList<PackagedForItem>();
      }

      var packagesList = new List<PackagedForItem>();

      foreach (var entry in packagingEntries) {

        PackageType packageType = GetPackageTypeById(entry.PackageType.Id);

        var package = new PackagedForItem();
        package.UID = entry.OrderPackingUID;
        package.PickingOrderUID = entry.Picking_Order.UID;
        package.OrderUID = entry.SalesOrder.UID;
        package.PackageID = entry.PackageID;
        package.PackageTypeUID = entry.PackageType.UID;
        package.PackageTypeName = entry.PackageType.Name;
        package.OrderItems = GetPackingItemsV2(entry.OrderPackingId); // TODO PackingItems POR PICKING
        package.PackageWeight = package.OrderItems.Sum(x => x.ItemWeight);
        package.PackageVolume = entry.PackageType.TotalVolume;

        packagesList.Add(package);
      }

      return packagesList.ToFixedList();
    }


    static public PackageType GetPackageTypeById(int packageTypeId) {

      var packageType = PackageType.Parse(packageTypeId);
      return packageType;
    }


    static public PackagedData GetPackingData(string orderUid, FixedList<PackagedForItem> packageForItemsList) {

      if (packageForItemsList.Count == 0) {
        return new PackagedData();
      }

      var data = new PackagedData();

      decimal volume = 0, weight = 0;

      foreach (var item in packageForItemsList) {

        var type = PackageType.Parse(item.PackageTypeUID);

        if (type != null) {

          volume += type.TotalVolume;
        }
        weight += item.PackageWeight;
      }

      data.OrderUID = orderUid;
      data.Volume = volume;
      data.Weight = weight;
      data.TotalPackages = packageForItemsList.Count();

      return data;
    }


    static public FixedList<PackingItem> GetPackingItemsV2(int orderPackingId) {

      var data = new PackagingData();
      var packingItems = data.GetPackingOrderItems(orderPackingId);

      var packingOrderItems = new List<PackingItem>();

      foreach (var item in packingItems) {

        var location = Location.Parse(item.WarehouseBinId);
        var warehouse = InventoryBuilder.GetRootLocation(location);
        var orderItem = SalesOrderItem.Parse(item.OrderItemId);

        var packingOrderItem = new PackingItem();

        packingOrderItem.MergeCommonFieldsData(orderItem);

        packingOrderItem.UID = item.PackingItemUID;
        packingOrderItem.OrderPackingUID = item.OrderPacking.OrderPackingUID;
        packingOrderItem.Quantity = item.Quantity;
        packingOrderItem.ItemWeight = item.Quantity * (packingOrderItem.Product.Peso *
                                                       packingOrderItem.Product.PackingSmallBag);
        packingOrderItem.WarehouseForPacking = MergeWarehouseForPackingV2(warehouse);
        packingOrderItem.WarehouseBinForPacking = MergeWarehouseBinForPackingV2(orderItem, location, warehouse.Name);
        packingOrderItems.Add(packingOrderItem);
      }

      return packingOrderItems.ToFixedList();
    }


    public FixedList<PackingItem> GetPackingItems(int orderPackingId) {

      var data = new PackagingData();
      var packingItems = data.GetPackingOrderItems(orderPackingId);

      var packingOrderItems = new List<PackingItem>();

      foreach (var item in packingItems) {

        var location = Location.Parse(item.WarehouseBinId);
        var warehouse = InventoryBuilder.GetRootLocation(location);
        var orderItem = SalesOrderItem.Parse(item.OrderItemId);

        var packingOrderItem = new PackingItem();

        packingOrderItem.MergeCommonFieldsData(orderItem);

        packingOrderItem.UID = item.PackingItemUID;
        packingOrderItem.OrderPackingUID = item.OrderPacking.OrderPackingUID;
        packingOrderItem.Quantity = item.Quantity;
        packingOrderItem.ItemWeight = item.Quantity * (packingOrderItem.Product.Peso *
                                                       packingOrderItem.Product.PackingSmallBag);
        packingOrderItem.WarehouseForPacking = MergeWarehouseForPacking(warehouse);
        packingOrderItem.WarehouseBinForPacking = MergeWarehouseBinForPacking(orderItem, location, warehouse.Name);
        packingOrderItems.Add(packingOrderItem);
      }

      return packingOrderItems.ToFixedList();
    }

    #endregion Public methods


    #region Private methods

    static private FixedList<WarehouseBinForPacking> GetWarehouseBinsByPicking(OrderItemTemp orderItem,
                                                                               string pickingOrderUID) {

      FixedList<InventoryStockEntry> inventoryStocks =
        CataloguesUseCases.GetInventoryStockByProduct(orderItem.ProductId)
        .FindAll(x => x.Stock > 0);

      var inventoryStocksByPicking = GetInventoryStockByPicking(pickingOrderUID, orderItem);

      if (inventoryStocksByPicking.Count > 0) {

        inventoryStocks = inventoryStocksByPicking;
      }

      var product = ProductEntry.ParseId(orderItem.ProductId);

      var warehouseBins = new List<WarehouseBinForPacking>();

      foreach (var inventoryStock in inventoryStocks) {

        var warehouseRoot = InventoryBuilder.GetRootLocation(inventoryStock.Location);
        var warehouseName = warehouseRoot.Id == -1 ? "VW" : $"{warehouseRoot.ShortName}";
        var locationName = inventoryStock.Location.Name == "-1" ? "LOC. VIRTUAL" : inventoryStock.Location.Name;

        WarehouseBinForPacking warehouseBin = new WarehouseBinForPacking {
          UID = inventoryStock.Location.LocationUID,
          OrderItemUID = orderItem.OrderItemUID,
          Name = locationName,
          WarehouseName = warehouseName,
          Description = $"{warehouseName} - {locationName} {inventoryStock.Stock}",
          Stock = inventoryStock.Stock,
        };

        warehouseBins.Add(warehouseBin);
      }

      return warehouseBins.ToFixedList();
    }


    private FixedList<WarehouseBinForPacking> GetWarehouseBins(OrderItemTemp orderItem, string pickingOrderUID = "") {

      FixedList<InventoryStockEntry> inventoryStocks =
        CataloguesUseCases.GetInventoryStockByProduct(orderItem.ProductId)
        .FindAll(x => x.Stock > 0);

      var product = ProductEntry.ParseId(orderItem.ProductId);

      var warehouseBins = new List<WarehouseBinForPacking>();

      foreach (var inventoryStock in inventoryStocks) {

        decimal stockByLocation = product.GetPackingSmallBagStockByLocation(inventoryStock,
                                                                            inventoryStock.InventoryUnit);

        var warehouseRoot = InventoryBuilder.GetRootLocation(inventoryStock.Location);
        var warehouseName = warehouseRoot.Id == -1 ? "VW" : $"{warehouseRoot.ShortName}";
        var locationName = inventoryStock.Location.Name == "-1" ? "LOC. VIRTUAL" : inventoryStock.Location.Name;

        WarehouseBinForPacking warehouseBin = new WarehouseBinForPacking {
          UID = inventoryStock.Location.LocationUID,
          OrderItemUID = orderItem.OrderItemUID,
          Name = locationName,
          WarehouseName = warehouseName,
          Description = $"{warehouseName} - {locationName} {inventoryStock.Stock}",
          Stock = stockByLocation,
        };

        warehouseBins.Add(warehouseBin);
      }

      return warehouseBins.ToFixedList();
    }


    static private FixedList<InventoryStockEntry> GetInventoryStockByPicking(string pickingOrderUID,
                                                                      OrderItemTemp orderItem) {

      InventoryOrder picking = InventoryOrder.Parse(pickingOrderUID);

      var pickingItems = InventoryData.GetInventoryItemsByInventoryOrder(picking)
                                      .Where(x => x.Product.Id == orderItem.ProductId).ToList();

      List<InventoryStockEntry> inventoryStocks = new List<InventoryStockEntry>();

      foreach (var pickingItem in pickingItems) {

        var inventoryEntriesByPickingItem = InventoryData.GetInventoryEntriesByOrderItem(pickingItem);

        foreach (var inventoryEntry in inventoryEntriesByPickingItem) {

          InventoryStockEntry invStockByEntry = new InventoryStockEntry {
            ProductId = inventoryEntry.Product.Id,
            InventoryUnit = inventoryEntry.Unit,
            Location = inventoryEntry.Location,
            Stock = inventoryEntry.OutputQuantity
          };
          inventoryStocks.Add(invStockByEntry);
        }
      }
      return new FixedList<InventoryStockEntry>(inventoryStocks);
    }

    private WarehouseBinForPacking MergeWarehouseBinForPacking(SalesOrderItem orderItem,
                                                               Location location, string warehouseName) {

      return new WarehouseBinForPacking {
        UID = location.UID,
        OrderItemUID = orderItem.OrderItemUID,
        WarehouseName = warehouseName == "-1" ? "" : warehouseName,
        Description = location.Id == -1 ? "" : location.Description,
        Name = location.Id == -1 ? "LOCALIZACION VIRTUAL" : location.Name
      };
    }


    private WarehouseForPacking MergeWarehouseForPacking(Location warehouse) {

      return new WarehouseForPacking {
        UID = warehouse.UID,
        Code = warehouse.Id == -1 ? "VW" : $"{warehouse.ShortName}",
        Name = warehouse.Id == -1 ? "ALMACEN VIRTUAL" : $"{warehouse.Name}"
      };
    }


    static private WarehouseBinForPacking MergeWarehouseBinForPackingV2(SalesOrderItem orderItem,
                                                               Location location, string warehouseName) {

      return new WarehouseBinForPacking {
        UID = location.UID,
        OrderItemUID = orderItem.OrderItemUID,
        WarehouseName = warehouseName == "-1" ? "" : warehouseName,
        Description = location.Id == -1 ? "" : location.Description,
        Name = location.Id == -1 ? "LOCALIZACION VIRTUAL" : location.Name
      };
    }


    static private WarehouseForPacking MergeWarehouseForPackingV2(Location warehouse) {

      return new WarehouseForPacking {
        UID = warehouse.UID,
        Code = warehouse.Id == -1 ? "VW" : $"{warehouse.ShortName}",
        Name = warehouse.Id == -1 ? "ALMACEN VIRTUAL" : $"{warehouse.Name}"
      };
    }


    static public PickingData GetPickingData(string pickingUID) {

      InventoryOrder picking = InventoryOrder.Parse(pickingUID);
      
      return new PickingData {
        OrderUID = picking.UID,
        InventoryOrderTypeId = picking.InventoryType.Id,
        InventoryOrderNo = picking.OrderNo,
        ResponsibleId = picking.RequestedBy.Id,
        AssignedToId = picking.Responsible.Id,
        Warehouse = picking.Warehouse,
        Notes = picking.Observations,
      };
    }


    #endregion Private methods

  } // class PackingHelper
} // namespace Empiria.Trade.ShippingAndHandling.Domain

/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Product Management                         Component : Domain Layer                            *
*  Assembly : Empiria.Trade.Core.dll                     Pattern   : Partitioned Type / Information Holder   *
*  Type     : InventoryBuilder                           License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Generate data for Inventory.                                                                   *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System;
using System.Collections.Generic;
using System.Linq;

using Empiria.Locations;
using Empiria.Measurement;
using Empiria.Orders;
using Empiria.Products;
using Empiria.Trade.Core.Inventories.Adapters;
using Empiria.Trade.Products;

namespace Empiria.Trade.Core {


  /// <summary>Generate data for Inventory.</summary>
  public class InventoryBuilder {


    #region Constructors and parsers

    public InventoryBuilder() {

    }


    #endregion Constructor and parsers


    #region Public methods


    static public FixedList<InventoryStockEntry> GetInventoryStockByProduct(
      int productId, string warehouseBinClauses="") {

      return InventoryData.GetInventoryStockByProduct(productId, warehouseBinClauses);
    }


    static public FixedList<InventoryStockEntry> GetInventoryStockForItems(FixedList<SalesOrderItem> items) {

      List<InventoryStockEntry> inventoryStock = new List<InventoryStockEntry>();

      foreach (var item in items) {

        var stockByItem = InventoryData.GetInventoryStockByProduct(item.ProductEntry.Id);

        inventoryStock.AddRange(stockByItem);
      }

      return inventoryStock.ToFixedList();
    }


    static public FixedList<InventoryStockTotals> GetTotalStockByWarehouse(
                                                  FixedList<InventoryStockEntry> inventoryStock) {
      //TODO VALIDAR SI SE VA A NECESITAR InventoryStockEntry
      var groupByUnitType = inventoryStock.GroupBy(x => x.InventoryUnit);

      List<InventoryStockTotals> stockTotals = new List<InventoryStockTotals>();

      foreach (var groupUnit in groupByUnitType) {

        var itemsByGroup = inventoryStock.FindAll(x => x.InventoryUnit.Id == groupUnit.Key.Id);

        InventoryStockTotals stockByGroup = new InventoryStockTotals {
          InventoryUnit = groupUnit.Key,
          Warehouse = GetRootLocation(itemsByGroup.FirstOrDefault().Location),
          InventoryStock = itemsByGroup
        };

        stockTotals.Add(stockByGroup);
      }

      return stockTotals.ToFixedList();
    }


    static public decimal GetItemExistence(int productId) {

      FixedList<InventoryStockEntry> inventoryStock = GetInventoryStockByProduct(productId, "");

      ProductEntry productEntry = ProductEntry.ParseId(productId);

      return ProductBuilder.GetPackingSmallBagStockByInventoryUnit(inventoryStock, productEntry);
    }


    static public Location GetRootLocation(Location location) {
      var current = location;

      while (!current.IsRoot) {
        var parent = current.GetParent<Location>();
        current = parent;
      }

      return current;
    }


    static public void GenerateInventoryOrdersForSale(SalesOrder order,
                                                      FixedList<SalesOrderItem> orderItems,
                                                      FixedList<InventoryStockEntry> inventoryStocks) {

      DeleteInventoryOrdersBySalesOrder(order);
      
      var warehousesOrdered = GetWarehousesOrdered(inventoryStocks);

      decimal inventoryItemsSum = 0;
      decimal itemsSum = orderItems.Sum(x => x.Quantity);
      
      foreach (var warehouse in warehousesOrdered) {

        InventoryOrder picking = ValuateExistenceByWarehouse(warehouse, order, orderItems, inventoryStocks);

        foreach (var item in picking.InventoryItems) {
          item.Save();

          CreateInventoryEntryByItem(picking, item);
        }

        foreach (var inventoryItem in picking.InventoryItems) {
          
          inventoryItem.ProductEntry = ProductEntry.ParseId(inventoryItem.Product.Id);
          inventoryItemsSum += inventoryItem.ProductEntry.GetPackingSmallBagStockByInventoryUnit(
                                                inventoryItem.Quantity, inventoryItem.ProductUnit);
        }
        if (inventoryItemsSum == itemsSum) {
          break;
        }
      }
    }


    static private List<Location> GetWarehousesOrdered(FixedList<InventoryStockEntry> inventoryStocks) {
      
      var groupByWarehouse = inventoryStocks.GroupBy(x => x.Warehouse);

      List<Location> warehouses = new List<Location>();
      foreach (var item in groupByWarehouse) {
        warehouses.Add(item.Key);
      }
      return warehouses.OrderByDescending(x => x.Id).ToList();
    }


    static private InventoryOrder ValuateExistenceByWarehouse(Location warehouse, SalesOrder order,
                                                    FixedList<SalesOrderItem> orderItems,
                                                    FixedList<InventoryStockEntry> inventoryStocks) {

      InventoryOrder inventoryOrder = new InventoryOrder();

      foreach (var item in orderItems) {

        decimal inventoryOrdersItemsSum = GetInventoryItemsByInventoryOrder(order.Id, item);

        var stockByWarehouse = inventoryStocks.FindAll(x => x.ProductId == item.ProductEntry.Id &&
                                                       x.Warehouse.Id == warehouse.Id && x.Stock > 0);

        if (stockByWarehouse.Count > 0) {

          var stockSmallBags = item.ProductEntry.GetPackingSmallBagStockByInventoryUnit(
                                                stockByWarehouse.Sum(x=>x.Stock), stockByWarehouse[0].InventoryUnit);
          
          decimal itemQuantity = item.Quantity - inventoryOrdersItemsSum;

          if (itemQuantity > 0 && itemQuantity <= stockSmallBags) {

            decimal registroSalida = 0;
            
            if (warehouse.Name == "SUJETSA") {

              decimal empaquesPorCaja = item.ProductEntry.PackagingSize / item.ProductEntry.PackingSmallBag;
              registroSalida = Math.Truncate(itemQuantity / empaquesPorCaja);
            }

            if (warehouse.Name == "MINIMOS") {

              registroSalida = itemQuantity;
            }

            if (warehouse.Name == "SUJEPAK") {

              //registroSalida = Math.Truncate(itemQuantity * item.ProductEntry.PackingSmallBag);
              registroSalida = itemQuantity;
            }

            if (registroSalida > 0) {

              if (inventoryOrder.Id == 0) {
                inventoryOrder = GenerateInventoryOrderForSaleV2(order, warehouse);
              }

              InventoryOrderItemFields fields = InventoryOrderItemFields.CreateBaseItemFields(inventoryOrder,
                                                  item, registroSalida, stockByWarehouse[0]);

              var itemType = OrderItemType.InventoryOrderItemType;

              InventoryOrderItem inventoryItem = new InventoryOrderItem(itemType, inventoryOrder,
                                                                        stockByWarehouse[0].Location);
              //inventoryItem.ProductEntry = item.ProductEntry;

              inventoryItem.Update(fields);

              inventoryOrder.AddItem(inventoryItem);
              inventoryOrder.InventoryItems.Add(inventoryItem);
            }
          }
        }
      }
      return inventoryOrder;
    }


    static private void CreateInventoryEntryByItem(InventoryOrder order, InventoryOrderItem orderItem) {

      InventoryEntryFields fields = new InventoryEntryFields();

      fields.ProductUID = orderItem.Product.UID;
      fields.LocationUID = orderItem.Location.UID;
      fields.Quantity = orderItem.Quantity;
      //fields.EnsureIsValid(order, orderItem);

      var inventoryEntry = new InventoryEntry(InventoryEntryType.InventoryEntryItemType,
                                              order, orderItem);

      inventoryEntry.OutputEntry(fields);

      inventoryEntry.Save();
    }

    static private decimal GetInventoryItemsByInventoryOrder(int orderId, SalesOrderItem item) {

      var inventoryOrdersItems = new List<InventoryOrderItem>();

      var inventoriesByParent = InventoryData.GetInventoryOrdersByParent(orderId);

      foreach (var inventory in inventoriesByParent) {

        var inventoryItems = InventoryData.GetInventoryItemsByInventoryOrder(inventory);

        foreach (var inventoryItem in inventoryItems) {

          inventoryOrdersItems.Add(inventoryItem);
        }
      }

      decimal inventoryOrdersItemsSum = 0;

      foreach (var invItem in inventoryOrdersItems.Where(x => x.Product.Id == item.Product.Id)) {

        invItem.ProductEntry = ProductEntry.ParseId(item.Product.Id);
        inventoryOrdersItemsSum += invItem.ProductEntry.GetPackingSmallBagStockByInventoryUnit(
                                              invItem.Quantity, invItem.ProductUnit);
      }

      return inventoryOrdersItemsSum;
    }

    private static InventoryOrderItemFields AssignInventoryOrderItemFields(
                      InventoryOrder inventoryOrder, PurchaseOrderItem item) {

      var maxOrderItem = InventoryData.SearchMaxOrderItemPosition(inventoryOrder);

      return new InventoryOrderItemFields {
        Product = item.Product.InternalCode,
        Location = "A-001-01-01",
        Position = maxOrderItem.Count > 0 ? maxOrderItem.First().Position + 1 : 1,
        ProductUID = item.Product.UID,
        Description = item.Product.Description,
        ProductUnitUID = item.ProductUnit.UID,
        Quantity = item.Quantity,
        UnitPrice = item.UnitPrice,
      };
    }


    static public InventoryOrder GenerateInventoryOrderForSaleV2(SalesOrder order, Location warehouse) {

      var parentOrderUID = order.OrderUID == string.Empty ? order.UID : order.OrderUID;

      InventoryOrderFields inventoryFields = new InventoryOrderFields {
        ParentOrderUID = parentOrderUID,
        InventoryTypeUID = InventoryType.InventarioSalidasPorVenta.UID,
        Description = $"Generado por pedido: {order.OrderNo}",
        CurrencyUID = order.Currency.UID,
        ExchangeRate = order.ExchangeRate,
        RequestedByUID = order.RequestedBy.UID,
        ResponsibleUID = "Empty",
        WarehouseUID = warehouse.UID
      };

      InventoryOrder inventoryOrder = new InventoryOrder(inventoryFields.WarehouseUID,
                                                         OrderType.InventoryOrder);

      inventoryOrder.Update(inventoryFields);

      inventoryOrder.Save();

      return inventoryOrder;
    }

    #endregion Public methods


    #region Private methods

    static public void DeleteInventoryOrdersBySalesOrder(SalesOrder order) {

      var inventoryOrders = InventoryOrder.GetInventoryOrdersByParent(order.Id);

      foreach (var invOrder in inventoryOrders) {
        invOrder.Delete();
        invOrder.Save();

        InventoryData.DeleteEntryByInventoryOrder(invOrder.Id);
      }
    }

    #endregion

  } // class InventoryBuilder

} // namespace Empiria.Trade.Core

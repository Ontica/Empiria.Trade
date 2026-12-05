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
using Empiria.Orders;
using Empiria.Trade.Core.Catalogues;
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
      int productId, string warehouseBinClauses) {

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
                                                      FixedList<SalesOrderItem> items,
                                                      FixedList<InventoryStockEntry> inventoryStocks) {

      DeleteInventoryOrdersBySalesOrder(order);

      var groupByWarehouse = inventoryStocks.GroupBy(x => x.Warehouse);

      foreach (var warehouse in groupByWarehouse) {

        //ValuateExistenceByWarehouse(warehouse.Key, items, inventoryStocks);

        var warehouseStock = inventoryStocks.FindAll(x => x.Warehouse == warehouse.Key && x.Stock > 0);

        if (warehouseStock.Count > 0) {
          GenerateInventoryOrderForSaleV2(order, warehouse.Key);
        }
      }
    }


    static private void ValuateExistenceByWarehouse(Location warehouse, FixedList<SalesOrderItem> items,
                                                    FixedList<InventoryStockEntry> inventoryStocks) {

      foreach (var item in items) {
        var totalStock = inventoryStocks.FindAll(x=>x.ProductId == item.ProductEntry.Id &&
                                                 x.Warehouse.Id == warehouse.Id).Sum(x=>x.Stock);

        if (item.Quantity <= totalStock) {

        }

      }

      
    }


    static public void GenerateInventoryOrderForSaleV2(SalesOrder order, Location warehouse) {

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
    }

    #endregion Public methods


    #region Private methods

    static public void DeleteInventoryOrdersBySalesOrder(SalesOrder order) {

      var inventoryOrders = InventoryOrder.GetInventoryOrdersByParent(order.Id);

      foreach (var invOrder in inventoryOrders) {
        invOrder.Delete();
        invOrder.Save();
      }
    }

    #endregion

  } // class InventoryBuilder

} // namespace Empiria.Trade.Core

/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Trade Core                                 Component : Data Layer                              *
*  Assembly : Empiria.Trade.Core.dll                     Pattern   : Data Service                            *
*  Type     : InventoryData                              License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Provides data read methods for inventory.                                                      *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System;
using Empiria.Billing;
using Empiria.Data;
using Empiria.StateEnums;
using Empiria.Trade.Products;

namespace Empiria.Trade.Core {


  /// <summary>Provides data read methods for inventory.</summary>
  public class InventoryData {

    static public void DeleteEntryByInventoryOrder(int orderId) {

      string sql = $"UPDATE OMS_Inventory_Entries " +
                   $"SET Inv_Entry_Status = 'X' " +
                   $"WHERE Inv_Entry_Order_Id = {orderId} ";

      var dataOperation = DataOperation.Parse(sql);

      DataWriter.Execute(dataOperation);
    }


    static public void DeleteEntryByInventoryOrderItem(int orderId, int orderItemId) {

      string sql = $"UPDATE OMS_Inventory_Entries " +
                   $"SET Inv_Entry_Status = 'X' " +
                   $"WHERE Inv_Entry_Order_Id = {orderId} " +
                   $"AND Inv_Entry_Order_Item_Id = {orderItemId}";

      var dataOperation = DataOperation.Parse(sql);

      DataWriter.Execute(dataOperation);
    }


    static public FixedList<InventoryOrderItem> SearchMaxOrderItemPosition(InventoryOrder order) {

      var sql = $"SELECT TOP 1 * FROM OMS_Order_Items WHERE " +
                $"Order_Item_Status <> 'X' AND Order_Item_Order_Id = {order.Id} " +
                $"ORDER BY Order_Item_Position DESC";

      var op = DataOperation.Parse(sql);

      return DataReader.GetFixedList<InventoryOrderItem>(op);
    }


    static public FixedList<InventoryOrderItem> GetInventoryItemsByInventoryOrder(InventoryOrder order) {

      var sql = $"SELECT * FROM OMS_Order_Items WHERE " +
                $"Order_Item_Status <> 'X' AND Order_Item_Order_Id = {order.Id} ";

      var op = DataOperation.Parse(sql);

      return DataReader.GetFixedList<InventoryOrderItem>(op);
    }


    static internal FixedList<InventoryEntry> GetInventoryEntriesByOrderId(InventoryOrder order) {

      var sql = $"SELECT * FROM OMS_Inventory_Entries " +
                $"WHERE Inv_Entry_Status != 'X' " +
                $"AND Inv_Entry_Order_Id = {order.Id} ";

      var op = DataOperation.Parse(sql);

      return DataReader.GetFixedList<InventoryEntry>(op);
    }


    static internal FixedList<InventoryEntry> GetInventoryEntriesByOrderItem(InventoryOrderItem orderItem) {

      var sql = $"SELECT * FROM OMS_Inventory_Entries " +
                $"WHERE Inv_Entry_Status != 'X' " +
                $"AND Inv_Entry_Order_Id = {orderItem.Order.Id} " +
                $"AND Inv_Entry_Order_Item_Id = {orderItem.Id} ";

      var op = DataOperation.Parse(sql);

      return DataReader.GetFixedList<InventoryEntry>(op);
    }


    static internal FixedList<InventoryOrder> GetInventoryOrdersByParent(int orderId, string pickingOrderUID = "") {

      var pickingFilter = "";
      
      if (pickingOrderUID != string.Empty) {
        var pickingOrder = InventoryOrder.Parse(pickingOrderUID);

        pickingFilter = $"AND Order_Id = {pickingOrder.Id} ";
      }

      var sql = $"SELECT * FROM OMS_Orders WHERE Order_Status != 'X' AND Order_Parent_Id = {orderId} " +
                $"{pickingFilter} ";

      var dataOperation = DataOperation.Parse(sql);

      return DataReader.GetFixedList<InventoryOrder>(dataOperation);
    }


    static public FixedList<InventoryStockEntry> GetInventoryStockByProduct(
                                        int productId, string warehouseBinClauses = "") {

      if (warehouseBinClauses != string.Empty) {
        warehouseBinClauses = $"AND Warehouse_Bin_Id NOT IN ({warehouseBinClauses})";
      }

      string sql = $"SELECT * FROM VW_Inventory_Stock " +
                   $"WHERE Product_Id IN ({productId}) " +
                   $"{warehouseBinClauses} ";

      var dataOperation = DataOperation.Parse(sql);

      return DataReader.GetPlainObjectFixedList<InventoryStockEntry>(dataOperation);
    }


    static internal FixedList<InventoryStockEntry> GetInventoryStockByClauses(string clauses) {

      string sql = $"SELECT * FROM VW_Inventory_Stock {clauses}";
      var dataOperation = DataOperation.Parse(sql);

      return DataReader.GetPlainObjectFixedList<InventoryStockEntry>(dataOperation);
    }


    static internal string GetInventoryStockClauses(string vendorProducts, string warehouseBins) {
      var filters = new Filter();

      if (vendorProducts != string.Empty) {
        filters.AppendAnd($"VendorProductId IN ({vendorProducts})");
      }

      if (warehouseBins != string.Empty) {
        filters.AppendAnd($"WarehouseBinId IN ({warehouseBins})");
      }
      return filters.ToString().Length > 0 ? $"WHERE {filters}" : "";
    }


    internal static FixedList<InventoryStockEntry> GetInventoryStockByBaseProduct(ProductEntry baseProduct) {

      var filterByBaseProduct = $"Base_Product_Id IN ({baseProduct.Id}) AND " +
                                $"Product_Id NOT IN ({baseProduct.Id})";

      //var filterByProduct = $"Product_Id <> {baseProduct.Id}";

      var sql = $"SELECT * FROM VW_Inventory_Stock " +
                $"WHERE {filterByBaseProduct} " +
                $"ORDER BY Base_Product_Id, Product_Id";

      var op = DataOperation.Parse(sql);

      return DataReader.GetPlainObjectFixedList<InventoryStockEntry>(op);
    }


    internal static decimal GetProductPriceFromHistoricCost(string productName) {

      var productKey = productName.Split('-');

      var sql = $"SELECT top 1 Costo6  FROM Historic_Cost_Initial where Clave = '{productKey[0]}'" +
                $"  order by fecha desc ";

      var op = DataOperation.Parse(sql);

      return DataReader.GetScalar<decimal>(op);

    }


    internal static decimal GetProductPriceFromVirtualWarehouse(int productId) {

      var sql = $"SELECT TOP  1 Inv_Entry_Input_Cost FROM " +
                $"OMS_Inventory_Entries " +
                $"where Inv_Entry_Order_Id = -10 and Inv_Entry_Product_Id = {productId} " +
                $"order by Inv_Entry_Time ";

      var op = DataOperation.Parse(sql);

      return DataReader.GetScalar<decimal>(op);
    }


    internal static void WriteInventoryEntry(InventoryEntry entry) {

      var op = DataOperation.Parse("write_OMS_Inventory_Entry",
          entry.Id, entry.UID,
          entry.InventoryEntryItemType.Id,
          entry.Order.Id,
          entry.OrderItem.Id,
          entry.Product.Id,
          entry.Sku.Id,
          entry.Location.Id,
          entry.Observations,
          entry.Unit.Id,
          entry.InputQuantity,
          entry.InputCost, entry.OutputQuantity,
          entry.OutputCost, entry.CountingQuantity, entry.CountingCost,
          entry.EntryTime, entry.Tags, entry.ExtData.ToString(),
          entry.Keywords, entry.Position, entry.PostedBy.Id,
          entry.PostingTime, (char) entry.Status);

      DataWriter.Execute(op);
    }


    static public void UpdateInventoryOrdersByParent(int parentId, EntityStatus status) {

      var sql = $"UPDATE OMS_Orders " +
                $"SET Order_Status = '{(char) status}' " +
                $"WHERE Order_Parent_Id = {parentId}";

      var op = DataOperation.Parse(sql);

      DataWriter.Execute(op);
    }

    #region Private methods


    #endregion Private methods


  } // class InventoryData

} // namespace Empiria.Trade.Core

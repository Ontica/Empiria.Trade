/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Order Management                           Component : Data Layer                              *
*  Assembly : Empiria.Trade.Order.dll                    Pattern   : Data Service                            *
*  Type     : OrderItemsData                             License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Provides data layer for OrderItems.                                                            *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System;
using System.Data;
using Empiria.Data;

namespace Empiria.Trade.Core {

  /// <summary>Provides data layer for OrderItems. </summary>
  static public class SalesOrderItemsData {

    static public FixedList<SalesOrderItem> GetOrderItems(int orderId) {
      string sql = $"SELECT * FROM OMS_Order_Items " +
                   $"WHERE Order_Item_Order_Id = {orderId} AND Order_Item_Status <> 'X'";

      var op = DataOperation.Parse(sql);

      return DataReader.GetPlainObjectFixedList<SalesOrderItem>(op);
    }


    static public void CancelOrderItems(int orderId, int orderItemId=0) {

      string orderItemFilter = string.Empty;
      if (orderItemId != 0) {
        orderItemFilter = $"AND Order_Item_Id IN ({orderItemId})";
      }
      var sql = $"UPDATE OMS_Order_Items SET Order_Item_Status = 'X' " +
                $"WHERE Order_Item_Order_Id = {orderId} " +
                $"{orderItemFilter}";

      var op = DataOperation.Parse(sql);

      DataWriter.Execute(op);
    }

  } // class OrderItemsData

} // namespace Empiria.Trade.Sales.Data

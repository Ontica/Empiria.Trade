/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Material Management                        Component : Domain Layer                            *
*  Assembly : Empiria.Trade.Core.dll                     Pattern   : Information Holder                      *
*  Type     : InventoryOrderItemFields                   License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Represent Inventory Order Item Fields.                                                         *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System.Linq;
using Empiria.Locations;
using Empiria.Orders;

namespace Empiria.Trade.Core {

  /// <summary>Represent Inventory Order Item Fields.</summary>
  public class InventoryOrderItemFields : OrderItemFields {

    #region Properties

    public string Location { 
      get; set; 
    }

    public string Product {
      get; set;
    }

    #endregion Properties

    #region Public methods

    public override void EnsureValid() {
      base.EnsureValid();

      Assertion.Require(Location, "Necesito la localizacion del producto.");

      //_ = Location.Parse(Location);

    }


    static public InventoryOrderItemFields CreateBaseItemFields(InventoryOrder inventoryOrder,
                                                                SalesOrderItem item,
                                                                decimal registroSalida,
                                                                InventoryStockEntry inventoryStockEntry) {

      var maxOrderItem = InventoryData.SearchMaxOrderItemPosition(inventoryOrder);

      return new InventoryOrderItemFields {
        Product = item.Product.InternalCode,
        LocationUID = inventoryStockEntry.Location.UID,
        Location = inventoryStockEntry.Location.ShortName,
        Position = maxOrderItem.Count > 0 ? maxOrderItem.First().Position + 1 : 1,
        ProductUID = item.Product.UID,
        Description = item.Product.Description,
        ProductUnitUID = inventoryStockEntry.InventoryUnit.UID,
        Quantity = registroSalida,
        UnitPrice = item.UnitPrice,
      };
    }


    #endregion Public methods


  } // class InventoryOrderItemFields


} // namespace Empiria.Trade.Core
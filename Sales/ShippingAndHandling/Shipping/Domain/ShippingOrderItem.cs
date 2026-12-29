/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Shipping Management                        Component : Domain Layer                            *
*  Assembly : Empiria.Trade.ShippingAndHandling.dll      Pattern   : Information Holder                      *
*  Type     : ShippingOrderItem                          License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Represents a shipping order item entry.                                                        *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using Empiria.Trade.Core;
using Empiria.Trade.Sales.ShippingAndHandling.Data;

namespace Empiria.Trade.Sales {


  /// <summary>Represents a shipping order item entry.</summary>
  public class ShippingOrderItem : BaseObject {


    #region Constructors and parsers

    public ShippingOrderItem() {
      //no-op
    }

    static public ShippingOrderItem Parse(int id) => ParseId<ShippingOrderItem>(id);

    static public ShippingOrderItem Parse(string uid) => ParseKey<ShippingOrderItem>(uid);

    static public ShippingOrderItem Empty => ParseEmpty<ShippingOrderItem>();


    public ShippingOrderItem(string orderUID, ShippingEntry shipping) {

      this.SalesOrder = SalesOrder.Parse(orderUID);
      this.ShippingOrder = shipping;

      Update(orderUID, shipping);
    }

    #endregion Constructors and parsers


    #region Properties

    [DataField("Shipping_Order_Item_Id")]
    public int OrderForShippingId {
      get; internal set;
    }


    [DataField("Shipping_Order_Item_UID")]
    public string OrderForShippingUID {
      get; internal set;
    }


    [DataField("Shipping_Order_Id")]
    public ShippingEntry ShippingOrder {
      get; internal set;
    }


    [DataField("Order_Id")]
    public SalesOrder SalesOrder {
      get; internal set;
    }


    public FixedList<OrderPackageForShipping> OrderPackages {
      get; internal set;
    } = new FixedList<OrderPackageForShipping>();


    public decimal OrderTotal {
      get; set;
    }


    public int TotalPackages {
      get; set;
    }


    public decimal TotalWeight {
      get; set;
    }


    public decimal TotalVolume {
      get; set;
    }

    #endregion Properties


    #region Private methods

    static public ShippingOrderItem GetBaseShippingOrderItem(SalesOrder salesOrder) {

      return new ShippingOrderItem {
        OrderForShippingId = -1,
        OrderForShippingUID = "",
        ShippingOrder = ShippingEntry.Parse(-1),
        SalesOrder = salesOrder
      };
    }


    protected override void OnSave() {

      if (IsNew) {

        this.OrderForShippingId = this.Id;
        this.OrderForShippingUID = this.UID;
      }
      ShippingData.WriteShippingOrderItem(this);
    }


    private void Update(string orderUID, ShippingEntry shipping) {

      var existItem = ShippingData.GetShippingOrderItems(
                    shipping.UID).Find(o => o.SalesOrder.Id == this.SalesOrder.Id);

      if (existItem != null) {
        
        this.OrderForShippingId = existItem.OrderForShippingId;
        this.OrderForShippingUID = existItem.OrderForShippingUID;
      }

    }

    #endregion Private methods

  } // class ShippingOrderItem


  public class OrderPackageForShipping {

    public string PackingItemUID {
      get; set;
    }


    public string PackageID {
      get; set;
    }


    public string PackageTypeName {
      get; set;
    }


    public decimal TotalWeight {
      get; set;
    }


    public decimal TotalVolume {
      get; set;
    }
    
  } // class OrderPackageForShipping


} // namespace Empiria.Trade.Sales.ShippingAndHandling.Shipping.Domain

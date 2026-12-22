/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Order Management                           Component : Domain Layer                            *
*  Assembly : Empiria.Trade.Order.dll                    Pattern   : Partitioned Type / Information Holder   *
*  Type     : Order Item                                 License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Represents a Order item.                                                                       *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System;
using System.Linq;
using Empiria.Orders;
using Empiria.Products;
using Empiria.Trade.Products;

namespace Empiria.Trade.Core {

  /// <summary>Represents a Order item. </summary>
  public class SalesOrderItem : OrderItem {

    #region Constructors and parsers

    protected SalesOrderItem() {
      //no-op
    }

    protected SalesOrderItem(OrderItemType orderType) : base(orderType) {
      // Required by Empiria Framework for all partitioned types.
    }

    static public new SalesOrderItem Parse(int id) => ParseId<SalesOrderItem>(id);

    static public new SalesOrderItem Parse(string uid) => ParseKey<SalesOrderItem>(uid);

    static public SalesOrderItem Empty => ParseEmpty<SalesOrderItem>();

    public SalesOrderItem(SalesOrder salesOrder, SalesOrderItemsFields fields) {

      this.ProductUID = fields.VendorProductUID;
      this.SalesOrder = salesOrder;

      Update(fields, salesOrder.Beneficiary);
    }

    #endregion

    #region Public properties

    [DataField("ORDER_ITEM_ID")]
    public int OrderItemId {
      get; protected set;
    }


    [DataField("ORDER_ITEM_UID")]
    public string OrderItemUID {
      get; protected set;
    }


    public SalesOrder SalesOrder {
      get; set;
    }


    public string ProductUID {
      get; set;
    } = string.Empty;


    public ProductEntry ProductEntry {
      get {
        return ProductEntry.ParseUID(this.ProductUID == string.Empty ? this.Product.UID : this.ProductUID);
      }
    }


    public decimal ItemQuantity {
      get; private set;
    }


    public decimal IVA {
      get {
        return ExtData.Get("iva", 0.16M);
      }
      private set {
        ExtData.SetIfValue("iva", value);
      }
    }


    public decimal TaxesIVA {
      get; protected set;
    }


    public decimal ProductUnitPrice {
      get; private set;
    }


    public decimal ItemUnitPrice {
      get; private set;
    }


    public decimal SalesPrice {
      get; private set;
    }


    public decimal ItemDiscount {
      get; private set;
    }


    public decimal ItemSubtotal {
      get; set;
    }


    public decimal Shipment {
      get; protected set;
    }


    public decimal ItemTotal {
      get; private set;
    }


    public string DiscountPolicy {
      get; set;
    } = string.Empty;


    public decimal AdditionalDiscount {
      get {
        return ExtData.Get<decimal>("additionalDiscount", 0);
      }
      private set {
        ExtData.SetIfValue("additionalDiscount", value);
      }
    }


    public string Notes {
      get {
        return ExtData.Get("notes", string.Empty);
      }
      private set {
        ExtData.SetIfValue("notes", value);
      }
    }


    public SalesOrderItemsFields ItemFields {
      get; set;
    } = new SalesOrderItemsFields();

    #endregion Public properties

    #region Public methods

    internal void UpdateItem() {

      var product = ProductEntry.Parse(ItemFields.VendorProductUID);

      ItemFields.ProductUID = product.UID;
      ItemFields.ProductUnitUID = "2356A9C9-4E73-412B-84C7-4F975FE4FE6A"; //product.BaseUnit.UID;
      ItemFields.Discount = ItemFields.Discount1;
      //ItemFields.LocationUID = TODO OBTENER LOCALIZACION DE PRODUCTO ASIGNADO A ORDERITEM
      base.Update(ItemFields);
    }


    internal void Update(SalesOrderItemsFields fields, Parties.Party customer) {

      var productPriceByCustomer = ProductEntry.GetProductPrice(customer.ExtendedData
                                                                .Get<int>("ListaPrecios", 0));
      decimal unitPrice = productPriceByCustomer.Price;

      if (fields.UnitPrice > productPriceByCustomer.Price) {
        unitPrice = fields.UnitPrice;
      }

      this.OrderItemUID = fields.OrderItemUID;
      this.Notes = String.IsNullOrEmpty(fields.Notes) ? string.Empty : fields.Notes;
      this.ItemQuantity = fields.Quantity;
      this.ProductUnitPrice = unitPrice;
      this.ItemUnitPrice = unitPrice; //(this.ProductEntry.PackingSmallBag * fields.Quantity) * unitPrice;
      this.SalesPrice = GetSalesPrice();
      //this.DiscountPolicy = GetDiscount().ToString();
      this.ItemDiscount = fields.Discount1; //GetDiscount();
      this.AdditionalDiscount = fields.Discount2;
      this.ItemSubtotal = GetSubtotal();
      this.Shipment = 0;
      this.IVA = 16 / 100;
      this.TaxesIVA = this.ItemSubtotal * this.IVA;
      this.ItemTotal = this.ItemSubtotal + this.TaxesIVA + this.Shipment;
      this.ItemFields = fields;
    }


    public static void SaveSalesOrderItems(FixedList<SalesOrderItem> orderItems, int orderId) {

      foreach (SalesOrderItem orderItem in orderItems) {
        orderItem.SalesOrder = SalesOrder.Parse(orderId);
        orderItem.Save();
      }

    }


    public static FixedList<SalesOrderItem> GetOrderItems(int orderId) {

      var orderItems = SalesOrderItemsData.GetOrderItems(orderId);

      foreach (SalesOrderItem orderItem in orderItems) {
        orderItem.ItemQuantity = orderItem.Quantity;
        orderItem.ItemUnitPrice = orderItem.UnitPrice;
        orderItem.SalesPrice = orderItem.UnitPrice;
        orderItem.ItemDiscount = orderItem.Discount;

        orderItem.DiscountPolicy = string.Empty;
        orderItem.ItemSubtotal = CalculeSubtotal(orderItem);

        orderItem.TaxesIVA = orderItem.ItemSubtotal * 0.16M;
      }

      return orderItems;
    }

    #endregion Public methods


    #region Private methods

    private decimal GetDiscount() {
      return SalesDiscountData.GetCustomerDiscount(this.SalesOrder.Customer.Id);
    }


    private decimal GetAdditionalDiscount() {

      decimal additionalDiscount = 0;

      //var discounts = SalesDiscount.GetDiscountByVendor(this.VendorProduct, this.Order.OrderTime);
      var discounts = new FixedList<SalesDiscount>();

      foreach (SalesDiscount discount in discounts) {
        additionalDiscount += (this.ItemSubtotal * discount.Discount) / 100;
        this.ItemSubtotal = ItemSubtotal - ((this.ItemSubtotal * discount.Discount) / 100);
        this.Notes += $"Tiene un descuento de: {discount.Discount} % por {discount.Description}";
      }

      return additionalDiscount;

    }


    private decimal GetSalesPrice() {
      return (this.ItemQuantity * this.ItemUnitPrice);
    }


    private decimal GetSubtotal() {
      var subTotal = this.GetSalesPrice() - ((this.GetSalesPrice() * this.ItemDiscount) / 100); // this.Discount
      subTotal = subTotal - ((subTotal * AdditionalDiscount) / 100);

      return subTotal;
    }


    static private decimal CalculeSubtotal(SalesOrderItem orderItem) {
      var subTotal = orderItem.GetSalesPrice() - ((orderItem.GetSalesPrice() * orderItem.Discount) / 100);
      subTotal = subTotal - ((subTotal * orderItem.AdditionalDiscount) / 100);

      return subTotal;
    }

    #endregion Private methods

  }  //namespace Empiria.Trade.Sales

} // public class OrderItem

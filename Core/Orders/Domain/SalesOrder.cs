/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Sales Order Management                     Component : Domain Layer                            *
*  Assembly : Empiria.Trade.Sales.dll                    Pattern   : Partitioned Type / Information Holder   *
*  Type     : SalesOrder                                 License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Represents a sales order.                                                                      *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System;
using System.Collections.Generic;

using Empiria.Financial;
using Empiria.Orders;
using Empiria.Parties;
using Empiria.Trade.Products;


namespace Empiria.Trade.Core {

  /// <summary>Represents a sales order.</summary>
  public class SalesOrder : Order {

    #region Constructors and parsers

    public SalesOrder() {
      //no-op
    }

    protected SalesOrder(OrderType orderType) : base(orderType) {
      // Required by Empiria Framework for all partitioned types.
    }

    public SalesOrder(SalesOrderFields fields, OrderType orderType) : base(orderType) {
      Assertion.Require(fields, nameof(fields));

      if (IsNew) {
        OrderNo = "P-" + EmpiriaString.BuildRandomString(10).ToUpperInvariant();
        fields.OrderNumber = OrderNo;
        fields.Name = OrderNo;
      }

      Update(fields);
    }

    static public new SalesOrder Parse(int id) => ParseId<SalesOrder>(id);

    static public new SalesOrder Parse(string uid) => ParseKey<SalesOrder>(uid);

    static public new SalesOrder Empty => ParseEmpty<SalesOrder>();

    public override FixedList<IPayableEntity> GetPayableEntities() {

      return new FixedList<IPayableEntity>();
    }

    #endregion Constructors and parsers

    #region Public properties

    [DataField("ORDER_ID")]
    public int OrderId {
      get; protected set;
    }


    [DataField("Order_UID")]
    public string OrderUID {
      get; protected set;
    }


    public Party Customer {
      get; set;
    }


    public CustomerContact CustomerContact {
      get; protected set;
    }


    public CustomerAddress CustomerAddress {
      get; protected set;
    }


    public Party Supplier {
      get; set;
    }


    public ParcelSupplier ParcelSupplier {
      get; protected set;
    }


    public Party SalesAgent {
      get; set;
    }


    public FixedList<SalesOrderItem> SalesOrderItems {
      get; private set;
    } = new FixedList<SalesOrderItem>();


    public int ItemsCount {
      get; private set;
    } = 0;


    public decimal ItemsTotal {
      get; private set;
    } = 0m;


    public decimal Shipment {
      get; private set;
    } = 0m;


    public decimal Discount {
      get; private set;
    } = 0m;


    public decimal Tax {
      get; private set;
    } = 0m;


    public decimal OrderTotal {
      get; private set;
    } = 0m;


    public TransactionActions Actions {
      get; private set;
    } = new TransactionActions();


    public int SalesAgentId {
      get {
        return ExtData.Get("salesAgentId", -1);
      }
      private set {
        ExtData.SetIfValue("salesAgentId", value);
      }
    }


    public int CustomerContactId {
      get {
        return ExtData.Get("customerContactId", -1);
      }
      private set {
        ExtData.SetIfValue("customerContactId", value);
      }
    }


    public int CustomerAddressId {
      get {
        return ExtData.Get("customerAddressId", -1);
      }
      private set {
        ExtData.SetIfValue("customerAddressId", value);
      }
    }


    public DateTime ReceptionTime {
      get {
        return ConditionsData.Get("receptionTime", DateTime.MaxValue);
      }
      private set {
        ConditionsData.SetIfValue("receptionTime", value);
      }
    }


    public DateTime ScheduledTime {
      get {
        return ConditionsData.Get("scheduledTime", DateTime.MaxValue);
      }
      private set {
        ConditionsData.SetIfValue("scheduledTime", value);
      }
    }


    public string PedimentoImportacion {
      get {
        return ConditionsData.Get("pedimentoImportacion", string.Empty);
      }
      private set {
        ConditionsData.SetIfValue("pedimentoImportacion", value);
      }
    }


    public string CartaPorte {
      get {
        return ConditionsData.Get("cartaPorte", string.Empty);
      }
      private set {
        ConditionsData.SetIfValue("cartaPorte", value);
      }
    }


    public string ShippingMethod {
      get {
        return ConditionsData.Get("shippingMethod", string.Empty);
      }
      private set {
        ConditionsData.SetIfValue("shippingMethod", value);
      }
    }


    public string ParcelSupplierUID {
      get {
        return ConditionsData.Get("parcelSupplierUID", string.Empty);
      }
      private set {
        ConditionsData.SetIfValue("parcelSupplierUID", value);
      }
    }


    public string SalesOrderProcessStatus {
      get {
        return ExtData.Get("salesOrderProcessStatus", string.Empty);
      }
      private set {
        ExtData.SetIfValue("salesOrderProcessStatus", value);
      }
    }


    public string AuthorizationStatus {
      get {
        return ExtData.Get("authorizationStatus", string.Empty);
      }
      private set {
        ExtData.SetIfValue("authorizationStatus", value);
      }
    }


    public QueryType OrderQueryType {
      get; set;
    }


    public string PickingUIDTemp {
      get; set;
    } = string.Empty;

    #endregion

    #region Public methods

    public void AddSalesOrderItem(SalesOrderItem item, int orderId) {
      Assertion.Require(item, nameof(item));

      item.Order = Order.Parse(orderId);
      item.SalesOrder = SalesOrder.Parse(orderId);
      item.UpdateItem();
      item.Save();
    }


    public void Apply() {

      this.SalesOrderProcessStatus = OrderStatus.Applied.ToString();

      SetOrderValues();

      var actions = ActionsService.Load();
      actions.OnApply();
      this.Actions = actions.SetActions(this, QueryType.Sales);

      this.Save();
    }


    public void AuthorizeOrder() {

      //this.SalesOrderProcessStatus = OrderStatus.Authorized.ToString();
      this.SalesOrderProcessStatus = OrderStatus.Packing.ToString();

      this.Authorization();

      SetOrderValues();

      var actions = ActionsService.Load();
      actions.OnAuthorize();
      this.Actions = actions.SetActions(this, QueryType.SalesAuthorization);

      this.Save();
    }


    public void AuthorizePayment() {
      //this.AuthorizationStatus = Core.OrderStatus.ToSupply.ToString();

      this.SalesOrderProcessStatus = OrderStatus.Packing.ToString();

      this.SalesOrderProcessStatus = Core.OrderStatus.Packing.ToString();

      SetOrderValues();

      var actions = ActionsService.Load();
      actions.OnAuthorize();
      this.Actions = actions.SetActions(this, QueryType.SalesAuthorization);

      this.Save();
    }


    public void CalculateSalesOrder() {
      this.SetOrderValues();
    }


    public void Cancel() {
      //Status = OrderStatus.Cancelled;
      SalesOrderData.Write(this);
      SalesOrderItemsData.CancelOrderItems(this.Id);
      this.SalesOrderItems = SalesOrderItem.GetOrderItems(this.Id);

      SetOrderTotals();

      var actions = ActionsService.Load();
      this.Actions = actions.SetActions(this, QueryType.Sales);
    }


    public void Close() {

      this.SalesOrderProcessStatus = OrderStatus.Closed.ToString();

      this.Close(this.RequestedBy);

      this.Save();

      SetOrderValues();
    }


    public void Deauthorize() {
      this.SalesOrderProcessStatus = OrderStatus.Applied.ToString();
      this.Open();

      SetOrderValues();

      var actions = ActionsService.Load();
      actions.OnApply();
      this.Actions = actions.SetActions(this, QueryType.SalesAuthorization);

      this.Save();
    }


    public void Deliver() {

      this.SalesOrderProcessStatus = OrderStatus.Delivery.ToString();

      this.Save();

      SetOrderValues();
    }


    public CustomerAddress GetCustomerAddress() {

      this.CustomerAddress = CustomerAddress.Parse(this.CustomerAddressId);
      return this.CustomerAddress;
    }


    public CustomerContact GetCustomerContact() {

      this.CustomerContact = CustomerContact.Parse(this.CustomerContactId);
      return this.CustomerContact;
    }


    public void GetItemsAndOrderTotal() {
      this.SalesOrderItems = SalesOrderItem.GetOrderItems(this.Id == 0 ? this.OrderId : this.Id);

      SetOrderTotals();
    }


    public void GetParcelSupplier() {

      this.ParcelSupplier = ParcelSupplier.Parse(this.ParcelSupplierUID != string.Empty ?
                                  this.ParcelSupplierUID : "Empty");
    }


    public void GetSalesOrderItems() {

      this.SalesOrderItems = SalesOrderItem.GetOrderItems(this.Id);
    }


    public void SetOrderActions(QueryType queryType) {
      var actions = ActionsService.Load();

      this.Actions = actions.SetActions(this, queryType);
    }


    public void Supply() {

      this.SalesOrderProcessStatus = OrderStatus.Shipping.ToString();

      SetOrderValues();

      var actions = ActionsService.Load();
      actions.OnSuppy();
      this.Actions = actions.SetActions(this, QueryType.SalesShipping);
      //this.Actions = actions.SetActions(this, QueryType.SalesPacking);

      this.Save();
    }


    public void Update(SalesOrderFields fields) {

      this.Supplier = fields.GetSupplier();

      this.SalesAgent = fields.GetSalesAgent();
      this.SalesAgentId = fields.GetSalesAgent().Id;

      this.Customer = fields.GetCustomer();
      this.CustomerAddress = fields.GetCustomerAddress();
      this.CustomerAddressId = fields.GetCustomerAddress().Id;

      this.CustomerContact = fields.GetCustomerContact();
      this.CustomerContactId = fields.GetCustomerContact().Id;

      this.ScheduledTime = ExecutionServer.DateMaxValue;
      this.PaymentConditions = fields.PaymentConditions;
      
      this.ShippingMethod = fields.ShippingMethod.ToString();
      
      this.ParcelSupplier = fields.GetParcelSupplier();
      if (fields.ParcelSupplierUID != string.Empty) {

        this.ParcelSupplierUID = fields.ParcelSupplierUID;
      }

      this.ReceptionTime = ExecutionServer.DateMaxValue;
      this.PedimentoImportacion = string.Empty;
      this.CartaPorte = string.Empty;
      this.SalesOrderProcessStatus = fields.Status.ToString();

      this.SalesOrderItems = LoadSalesOrderItems(fields.Items, Customer);

      SetOrderTotals();

      var actions = ActionsService.Load();
      actions.OnCreate();
      this.Actions = actions.SetActions(this, QueryType.Sales);

      if (fields.CanUpdateOrder) {
        base.Update(fields);
      }
    }

    #endregion Public methods

    #region Helpers

    private void SetOrderValues() {
      GetItemsAndOrderTotal();
    }


    private FixedList<SalesOrderItem> LoadSalesOrderItems(FixedList<SalesOrderItemsFields> itemsFields,
                                                          Party customer) {

      List<SalesOrderItem> orderItems = new List<SalesOrderItem>();

      foreach (SalesOrderItemsFields itemFields in itemsFields) {

        if (itemFields.OrderItemUID != string.Empty) {

          itemFields.UID = itemFields.OrderItemUID;

          var saleOrderItem = SalesOrderItem.Parse(itemFields.OrderItemUID);

          saleOrderItem.ProductUID = itemFields.VendorProductUID;

          saleOrderItem.Update(itemFields, customer);

          orderItems.Add(saleOrderItem);

        } else {

          var saleOrderItem = new SalesOrderItem(this, itemFields);
          orderItems.Add(saleOrderItem);
        }
      }

      return orderItems.ToFixedList();
    }


    private void SetOrderTotals() {

      this.OrderTotal = 0;
      this.ItemsTotal = 0;
      this.Tax = 0;
      this.ItemsCount = this.SalesOrderItems.Count;

      foreach (SalesOrderItem item in this.SalesOrderItems) {

        //this.ItemsTotal += item.TotalAmount;
        this.ItemsTotal += item.ItemSubtotal;
        this.Shipment += item.Shipment;
        this.Discount += item.ItemDiscountAmount + item.AdditionalDiscountAmount;
        this.Tax += item.TaxesIVA;
      }
      this.OrderTotal += this.ItemsTotal + this.Tax + this.Shipment;
    }

    #endregion Helpers

  }  //  class SalesOrder

}  // namespace Empiria.Trade.Sales

/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Sales Order Management                     Component : Use cases Layer                         *
*  Assembly : Empiria.Trade.Orders.dll                   Pattern   : Use case interactor class               *
*  Type     : SalesOrderUseCases                         License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Use cases used to management Products.                                                         *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System;
using System.Collections.Generic;
using System.Linq;
using Empiria.Services;

using Empiria.StateEnums;
using Empiria.Orders;
using Empiria.Parties;
using Empiria.Trade.Core;
using Empiria.Trade.Core.UsesCases;
using Empiria.Trade.Financial.Adapters;
using Empiria.Trade.Financial.UseCases;
using Empiria.Trade.Inventory.UseCases;
using Empiria.Trade.Products;
using Empiria.Trade.Sales.Adapters;
using Empiria.Trade.Sales.ShippingAndHandling.Domain;

namespace Empiria.Trade.Sales.UseCases {

  /// <summary>Use cases used to management Orders.</summary>
  public class SalesOrderUseCases : UseCase {

    #region Constructors and parsers

    public SalesOrderUseCases() {
      // no-op
    }

    static public SalesOrderUseCases UseCaseInteractor() {
      return UseCase.CreateInstance<SalesOrderUseCases>();
    }

    #endregion Constructors and parsers

    #region Use cases

    public ISalesOrderDto ApplySalesOrder(string orderUID) {
      Assertion.Require(orderUID, "orderUID");

      var order = SalesOrder.Parse(orderUID);

      SetSalesOrderDefaultValues(order, QueryType.Sales);

      order.GetItemsAndOrderTotal();

      switch (order.PaymentConditions) {
        case "Contado":
          order.Apply();
          break;
        case "Crédito":
        case "Credito":
          SetCreditOrder(order);
          break;
      }

      InventoryOrderUseCases.GenerateInventoryOrdersForSale(order, order.SalesOrderItems);

      return SalesOrderMapper.Map(order);
    }


    public ISalesOrderDto CreateSalesOrder(SalesOrderFields fields) {

      Assertion.Require(fields, "fields");

      ValuateSalesOrder(fields);

      var orderType = OrderType.SalesOrder;

      fields.CanUpdateOrder = true;
      fields.Status = OrderStatus.Captured;

      fields.MapToOrderFields(orderType);

      var order = new SalesOrder(fields, orderType);

      order.Save();

      foreach (var item in order.SalesOrderItems) {

        order.AddSalesOrderItem(item, order.Id);

      }

      return SalesOrderMapper.Map(order);
    }


    public ISalesOrderDto DeliverySalesOrderWithMap(string orderUID) {

      Assertion.Require(orderUID, "orderUID");

      var order = SalesOrder.Parse(orderUID);

      order.Deliver();

      return SalesOrderMapper.Map(order);
    }


    public FixedList<NamedEntityDto> GetAuthorizationStatusList() {
      return SalesOrderStatusService.GetAuthorizationStatusList();
    }


    public FixedList<ISalesOrderDto> GetOrdersByCustomerUID(string customerUID) {
      var helper = new SalesOrderHelper();
      var customer = Party.Parse(customerUID);

      FixedList<SalesOrder> salesOrders = helper.GetOrdersByCustomer(customer.Id);

      return SearchSealesOrderMapper.MapBaseSalesOrders(salesOrders);
    }


    public FixedList<NamedEntityDto> GetPackingStatusList() {
      return SalesOrderStatusService.GetPackingStatusList();
    }


    public ISalesOrderDto GenerateSalesOrderBill(string orderUID) {


      return GetSalesOrder(orderUID, QueryType.Sales);
    }


    static public SalesOrder GetOrder(string orderUID, QueryType queryType, string pickingUID = "") {

      SalesOrder order = SalesOrder.Parse(orderUID);

      //order.PickingUIDTemp = pickingUID;

      SetSalesOrderDefaultValues(order, queryType);

      order.GetItemsAndOrderTotal();
      order.SetOrderActions(queryType);

      return order;
    }


    public ISalesOrderDto GetSalesOrder(string orderUID, QueryType queryType) {

      SalesOrder order = SalesOrder.Parse(orderUID);

      SetSalesOrderDefaultValues(order, queryType);

      order.GetItemsAndOrderTotal();
      order.SetOrderActions(queryType);

      return SalesOrderMapper.Map(order);
    }


    public FixedList<ISalesOrderDto> GetSalesOrders(string shippingOrderUID) {

      var ordersUID = ShippingBuilder.GetSalesOrdersUID(shippingOrderUID);

      List<ISalesOrderDto> salesOrders = new List<ISalesOrderDto>();

      foreach (string orderUID in ordersUID) {

        ISalesOrderDto order = GetSalesOrder(orderUID, QueryType.Sales);
        salesOrders.Add(order);
      }

      return new FixedList<ISalesOrderDto>(salesOrders);
    }


    public ISalesOrderDto GetSalesOrderForPacking(string orderUID, string pickingOrderUID) {

      QueryType queryType = QueryType.SalesPacking;

      SalesOrder order = SalesOrder.Parse(orderUID);

      SetSalesOrderDefaultValues(order, queryType);

      order.GetItemsAndOrderTotal();
      order.SetOrderActions(queryType);

      return SalesOrderMapper.MapForPacking(order, pickingOrderUID);
    }


    public ISalesOrderDto GetSalesOrderByNumber(string orderNumber) {
      SalesOrderHelper helper = new SalesOrderHelper();

      var order = helper.GetSalesOrder(orderNumber);

      return SalesOrderMapper.Map(order);
    }


    public FixedList<ISalesOrderDto> GetSalesOrdersForShipping(SearchOrderFields fields) {
      var helper = new SalesOrderHelper(fields);

      var salesOrdersList = helper.GetOrders();

      return SearchSealesOrderMapper.MapEntries(fields, salesOrdersList);
    }


    public FixedList<NamedEntityDto> GetStatusList() {
      return SalesOrderStatusService.GetStatusList();
    }


    public ISalesOrderDto ProcessSalesOrder(SalesOrderFields fields) {
      Assertion.Require(fields, "fields");

      ValuateSalesOrder(fields);

      SalesOrder order = InitializeSalesOrder(fields);
      
      return SalesOrderMapper.Map(order);
    }


    public SearchSalesOrderDto SearchSalesOrders(SearchOrderFields fields) {
      Assertion.Require(fields, "fields");

      //fields.EnsureIsValidSearch();

      var helper = new SalesOrderHelper(fields);

      switch (fields.QueryType) {

        case QueryType.Sales: {

          var salesOrdersList = helper.GetOrders();
          return SearchSealesOrderMapper.Map(fields, salesOrdersList);
        }
        case QueryType.SalesAuthorization: {

          FixedList<SalesOrder> salesOrders = helper.GetAuthorizationOrders();
          return SearchSealesOrderMapper.Map(fields, salesOrders);
        }
        case QueryType.SalesPacking: {

          FixedList<SalesOrder> salesOrders = helper.GetOrdersToPacking();
          return SearchSealesOrderMapper.Map(fields, salesOrders);
        }

        default: {
          throw Assertion.EnsureNoReachThisCode($"It is invalid queryType:{fields.QueryType}");
        }
      }
    }


    public ISalesOrderDto SetCreditInOrderToCanceled(string orderUID, DeauthorizeFields fields) {

      Assertion.Require(fields.Notes != string.Empty, "Especificar motivo por el cual se desautoriza el pedido");
      var order = SalesOrder.Parse(orderUID);
      SetSalesOrderDefaultValues(order, QueryType.SalesAuthorization);
      order.Deauthorize();

      var moneyAccountUseCase = MoneyAccountUseCases.UseCaseInteractor();
      moneyAccountUseCase.CancelTransaction(order.Id, fields.Notes);

      //TODO CANCELAR SALIDA DE INVENTARIOS

      return SalesOrderMapper.Map(order);
    }


    public ISalesOrderDto SetSalesOrderToAuthorized(string orderUID) {

      Assertion.Require(orderUID, "orderUID");

      var order = SalesOrder.Parse(orderUID);
      var orderStatus = EnumExtensions.GetOrderStatusEnum(order.SalesOrderProcessStatus);

      Assertion.Require(orderStatus == OrderStatus.Applied, $"It is only possible to Authorize orders " +
                        $"in the Applied status, your order status is: {order.Status}");


      order.AuthorizeOrder();

      AddCredit(order);

      order.Save();

      return SalesOrderMapper.Map(order);
    }


    public ISalesOrderDto SetSalesOrderToCanceled(string orderUID) {
      Assertion.Require(orderUID, "orderUID");

      var order = SalesOrder.Parse(orderUID);
      order.Cancel();

      return SalesOrderMapper.Map(order);
    }


    public void SetSalesOrdersToClosed(string[] ordersUID) {
      Assertion.Require(ordersUID, "ordersUID");

      foreach (var orderUID in ordersUID) {

        SalesOrder salesOrder = SalesOrder.Parse(orderUID);

        salesOrder.Close();
      }
    }


    public void SetSalesOrdersToDelivery(string[] ordersUID) {
      Assertion.Require(ordersUID, "ordersUID");

      foreach (var orderUID in ordersUID) {

        SalesOrder order = SalesOrder.Parse(orderUID);

        order.Deliver();
      }

    }


    public ISalesOrderDto SupplySalesOrder(string orderUID) {

      //TODO, CERRAR SURTIDOS DE ORDER PARA PASAR A ENVIO

      Assertion.Require(orderUID, "orderUID");

      var order = SalesOrder.Parse(orderUID);

      SetSalesOrderDefaultValues(order, QueryType.SalesPacking);

      order.GetItemsAndOrderTotal();

      Assertion.Require(order.SalesOrderProcessStatus == OrderStatus.Packing.ToString(),
                          $"It is only possible to Supply orders in the Packing status, " +
                          $"your order status is: {OrderStatus.Packing.ToString()}");

      order.Supply();

      return SalesOrderMapper.Map(order);
    }


    static public SalesOrder ApplySalesOrderToShipping(string orderUID) {

      Assertion.Require(orderUID, "orderUID");

      var order = SalesOrder.Parse(orderUID);

      var packagings = PackagingData.GetPackagingEntriesByOrder(order.UID);

      var closedPackagings = packagings.Where(x => x.Status == EntityStatus.Closed).Count();

      if (closedPackagings == packagings.Count()) {
        
        SetSalesOrderDefaultValues(order, QueryType.SalesPacking);

        order.GetItemsAndOrderTotal();

        Assertion.Require(order.SalesOrderProcessStatus == OrderStatus.Packing.ToString(),
                            $"It is only possible to Supply orders in the Packing status, " +
                            $"your order status is: {OrderStatus.Packing.ToString()}");

        order.Supply();
      }

      return order;
    }


    public ISalesOrderDto UpdateSalesOrder(string orderUID, SalesOrderFields fields) {
      Assertion.Require(fields, "fields");

      ValuateSalesOrder(fields, orderUID);

      SalesOrder order = SalesOrder.Parse(orderUID);

      fields.CanUpdateOrder = true;
      fields.OrderNumber = order.OrderNo;
      fields.MapToOrderFields(order.OrderType);

      order.Update(fields);
      order.Save();

      UpdateRemovedItems(order);

      foreach (var item in order.SalesOrderItems) {

        order.AddSalesOrderItem(item, order.Id);
      }

      return GetSalesOrder(orderUID, QueryType.Sales);
    }

    private void UpdateRemovedItems(SalesOrder order) {

      var actualItems = SalesOrderItemsData.GetOrderItems(order.Id);

      foreach (var actualItem in actualItems) {
        
        var removableItem = order.SalesOrderItems.Find(x => x.Id == actualItem.OrderItemId);
        if (removableItem == null) {
          
          SalesOrderItemsData.CancelOrderItems(order.Id, actualItem.OrderItemId);
        }
      }
    }

    #endregion Use cases


    #region Private methods

    private void AddCredit(SalesOrder order) {

      var trasnactionFields = new CreditTrasnactionFields() {
        CustomerId = order.Customer.Id,
        TransactionTime = DateTime.Now,
        CreditAmount = order.OrderTotal,
        PayableOrderId = order.Id,
        ExtData = order.OrderNo
      };

      var moneyAccountUseCase = MoneyAccountUseCases.UseCaseInteractor();

      moneyAccountUseCase.AddCreditTransaction(trasnactionFields);
    }


    static private decimal GetCusomerCreditLimit(int customerId) {
      var moneyAccountUseCases = MoneyAccountUseCases.UseCaseInteractor();

      return moneyAccountUseCases.GetMoneyAccountCreditLimit(customerId);
    }


    static private decimal GetCustomerTotalDebt(int customerId) {

      var moneyAccountUseCase = MoneyAccountUseCases.UseCaseInteractor();

      //return moneyAccountUseCase.GetMoneyAccountTotalDebt(customerId);
      return moneyAccountUseCase.GetMoneyAccountTotalDebits(customerId);
    }


    private SalesOrder InitializeSalesOrder(SalesOrderFields fields) {

      var orderType = OrderType.SalesOrder;

      fields.MapToOrderFields(orderType);

      if (fields.UID.Length > 0) {

        SalesOrder order = SalesOrder.Parse(fields.UID);
        order.Update(fields);
        return order;

      } else {

        return new SalesOrder(fields, orderType);
      }
    }


    private void SetCreditOrder(SalesOrder order) {

      var customerCreditLimit = order.Beneficiary.ExtendedData.Get<decimal>("LimiteCredito", 0);

      var customerDebit = GetCustomerTotalDebt(order.Beneficiary.Id);

      var debitTotal = customerDebit + order.OrderTotal;

      if (debitTotal <= customerCreditLimit) {

        //DEUDA <= CREDITO, PASA DIRECTO A SURTIR
        order.AuthorizeOrder();

        //TODO SINO EXISTE, AGREGAR DATOS DE CREDITO A OMS_MONEY_ACCOUNTS DE ESTA ORDER
        //TODO AGREGAR OMS_MONEY_ACCOUNT_TRANSACTIONS DE DESTA ORDER
        AddCredit(order);

      } else {

        order.Apply();
      }
    }


    static public void SetSalesOrderDefaultValues(SalesOrder order, QueryType queryType) {

      order.OrderQueryType = queryType;

      order.Customer = order.Beneficiary;
      order.GetCustomerContact();
      order.GetCustomerAddress();
      order.GetParcelSupplier();

      order.Supplier = Party.Parse(order.Provider.Id);
      order.SalesAgent = Party.Parse(order.SalesAgentId);
    }


    private void ValidateCustomer(string customerUID, string customerAddressUID) {

      var usescase = CustomerUseCases.UseCaseInteractor();
      var addresses = usescase.GetCustomerAddress(customerUID);

      if (usescase.GetCustomerAddress(customerUID).Contains(x => x.UID == customerAddressUID) == false) {
        Assertion.EnsureNoReachThisCode($"El Cliente no tiene registrada la dirección seleccionada");
      }
    }


    private void ValidateItemsFields(FixedList<SalesOrderItemsFields> itemsFields) {

      foreach (var fields in itemsFields) {

        var product = ProductEntry.Parse(fields.VendorProductUID);
        var productExistence = InventoryBuilder.GetItemExistence(product.Id);

        fields.ProductStock = productExistence;

        if (productExistence < fields.Quantity) {

          Assertion.EnsureNoReachThisCode($"No hay existencia suficiente del producto " +
            $"{product.InternalCode}");
        }

        Assertion.Require(fields.Discount1 >= 0 && fields.Discount1 <= 10, $"El Descuento 1 del producto " +
                          $"{product.InternalCode} no puede ser menor a 0% ni mayor a 10%");

        Assertion.Require(fields.Discount2 >= 0 && fields.Discount2 <= 5, $"El Descuento 2 del producto " +
                          $"{product.InternalCode} no puede ser menor a 0% ni mayor a 5%");
      }

    }


    private void ValidateShippingMethod(SalesOrderFields fields) {

      if ((fields.ShippingMethod != ShippingMethods.Ocurre) && (fields.CustomerAddressUID == string.Empty)) {
        throw Assertion.EnsureNoReachThisCode($"La dirección del cliente es obligatoria.");
      }
    }


    private void ValuateSalesOrder(SalesOrderFields fields, string orderUID = "") {

      if (orderUID != string.Empty && fields.Status != OrderStatus.Captured) {

        Assertion.RequireFail($"It is only possible to update orders in the Captured status, " +
                              $"your order status is:{fields.Status}");
      }

      ValidateCustomer(fields.CustomerUID, fields.CustomerAddressUID);
      //ValidateShippingMethod(fields);
      ValidateItemsFields(fields.Items);
    }

    #endregion Private methods

  } // class SalesOrderUseCases

} //namespace Empiria.Trade.Sales.UseCases




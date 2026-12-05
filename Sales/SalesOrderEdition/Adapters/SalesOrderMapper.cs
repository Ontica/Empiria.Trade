/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Order Management                           Component : Interface adapters                      *
*  Assembly : Empiria.Trade.Order.dll                    Pattern   : Mapper class                            *
*  Type     : OrderMapper                                License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Methods used to map Order.                                                                     *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System;
using System.Collections.Generic;
using Empiria.Parties;
using Empiria.Trade.Core;
using Empiria.Trade.Core.Adapters;
using Empiria.Trade.Financial.Adapters;
using Empiria.Trade.Financial.UseCases;
using Empiria.Trade.Packaging.UseCases;
using Empiria.Trade.Sales.ShippingAndHandling.Adapters;
using Empiria.Trade.Sales.ShippingAndHandling.UseCases;


namespace Empiria.Trade.Sales.Adapters {

  /// <summary> Methods used to map Order. </summary>
  static public class SalesOrderMapper {

    static public ISalesOrderDto Map(SalesOrder order) {

      var dto = new SalesOrderDto {
        OrderData = MapDataDto(order),
        Items = MapSalesOrderItems(order.SalesOrderItems),
        Authorization = MapAuthorizationDto(order),
        CustomerCredit = MapCustomerCredit(order),
        Packing = GetPacking(order.UID),
        Shipping = GetShipping(order.UID),// lista de shippings
        Pickings = GetPickingsForOrder(order.UID),
        Actions = TransactionActionsMapper.Map(order.Actions),
      };

      return dto;
    }


    static public ISalesOrderDto MapPackagingHolder(SalesOrder order, string pickingUID) {

      var dto = new PackagingHolderDto {
        OrderData = MapDataDto(order),
        Items = MapSalesOrderItems(order.SalesOrderItems),
        Packing = GetPackingForOrder(order.UID, pickingUID),
        Actions = TransactionActionsMapper.Map(order.Actions),
      };

      return dto;
    }


    static public ISalesOrderDto MapForPacking(SalesOrder order, string pickingOrderUID) {
      var dto = new SalesOrderDto {
        OrderData = MapDataDto(order),
        Items = MapSalesOrderItems(order.SalesOrderItems),
        CustomerCredit = MapCustomerCredit(order),
        Authorization = MapAuthorizationDto(order),
        Packing = GetPackingForOrder(order.UID, pickingOrderUID),
        Shipping = GetShipping(order.UID),
        Actions = TransactionActionsMapper.Map(order.Actions),
      };

      return dto;
    }


    static public FixedList<ISalesOrderDto> Map(FixedList<SalesOrder> salesOrders) {
      List<ISalesOrderDto> salesOrderDtoList = new List<ISalesOrderDto>();

      foreach (var salesOrder in salesOrders) {
        salesOrderDtoList.Add(Map(salesOrder));
      }

      return salesOrderDtoList.ToFixedList();
    }


    static public string MapOrderStatus(string status, QueryType queryType = QueryType.Sales) {

      switch (status) {

        case "Captured":
          return "Capturada";

        case "Applied":
          return "Aplicada";

        case "Authorized":
          if (queryType == QueryType.SalesPacking) {
            return "Por surtir";
          }
          return "Autorizada";

        case "Packing":
          return "Surtiéndose";

        case "Shipping":
          return "Envío";

        case "Delivery":
          return "Entrega";

        case "Closed":
          return "Cerrada";

        case "Cancelled":
          return "Cancelada";

        case "Pending":
          return "Por Autorizar";

        case "ToSupply":
          return "Por surtir";

        case "InProgress":
          return "En proceso";

        case "Suppled":
          return "Surtido";

        default:
          return "Capturada";
      }

    }

    #region Private methods

    private static OrderDataDto MapDataDto(SalesOrder order) {

      var dto = new OrderDataDto {
        UID = order.UID == string.Empty ? order.OrderUID : order.UID,
        OrderNumber = order.OrderNo,
        OrderTime = order.PostingTime >= new DateTime(2070, 01, 01) ? DateTime.Now : order.PostingTime,
        Notes = order.Observations,
        Customer = MapCustomer(order.Customer),
        CustomerContact = CustomerConctacMapper.MapCustomerContact(order.CustomerContact),
        CustomerAddress = CustomerAddressMapper.MapShortAddress(order.CustomerAddress),
        Supplier = order.Supplier.MapToNamedEntity(),
        SalesAgent = order.SalesAgent.MapToNamedEntity(),
        ShippingMethod = EnumExtensions.GetShippingMethodEnum(order.ShippingMethod),
        ParcelSupplier = order.ParcelSupplier.MapToNamedEntity(),
        PaymentConditions = order.PaymentConditions,
        ItemsCount = order.ItemsCount,
        ItemsTotal = order.ItemsTotal,
        Shipment = order.Shipment,
        Taxes = order.Tax,
        OrderTotal = order.OrderTotal,
        Status = EnumExtensions.GetOrderStatusEnum(order.SalesOrderProcessStatus), //order.Status,
        StatusName = MapOrderStatus(order.SalesOrderProcessStatus.ToString(), order.OrderQueryType),
      };

      return dto;
    }

    private static ContactDto MapCustomer(Party customer) {

      return PartyMapper.MapToCustomer(customer);
    }

    //TODO PARA QUE LO UTILIZA EL FRONT
    private static AuthorizationDto MapAuthorizationDto(SalesOrder order) {

      var dto = new AuthorizationDto {
        AuthorizationStatus = EnumExtensions.GetOrderStatusEnum(order.SalesOrderProcessStatus),
        AuthorizationTime = order.AuthorizationTime,
        AuthorizatedById = order.AuthorizedBy.Id
      };

      return dto;
    }

    private static ShippingEntryDto GetShipping(string orderUID) {

      if (orderUID == "") {
        return new ShippingEntryDto();
      }

      //var shippingUseCase = ShippingUseCases.UseCaseInteractor();
      //return shippingUseCase.GetShippingByOrderUID(orderUID);

      return new ShippingEntryDto();
    }

    private static IShippingAndHandling GetPacking(string orderUID) {
      if (orderUID == "") {
        return new PackingDto();
      }

      var packingUseCase = PackagingUseCases.UseCaseInteractor();
      return packingUseCase.GetPackagingForOrder(orderUID);
    }


    private static IShippingAndHandling GetPackingForOrder(string orderUID, string pickingOrderUID) {
      if (orderUID == "") {
        return new PackingDto();
      }

      var packingUseCase = PackagingUseCases.UseCaseInteractor();
      return packingUseCase.GetPackagingForOrder(orderUID, pickingOrderUID);
    }


    static public FixedList<ISalesOrderDto> GetPickingsForOrder(string orderUID) {

      if (orderUID == string.Empty) {
        return new FixedList<ISalesOrderDto>();
      }

      var order = SalesOrder.Parse(orderUID);

      var inventoryOrders = InventoryOrder.GetInventoryOrdersByParent(order.Id);

      List<ISalesOrderDto> returnedPickings = new List<ISalesOrderDto>();

      foreach (var inventoryOrder in inventoryOrders) {

        var dto = new BaseSalesOrderPackingDto {
          UID = order.OrderUID,
          PickingUID = inventoryOrder.UID,
          OrderUID = order.OrderUID,
          OrderNumber = order.OrderNo,
          PickingNumber = inventoryOrder.OrderNo,
          //Weight = GetWeightTotalPackageByOrder(order),
          //TotalPackages = GetTotalPackageByOrder(order),
          OrderTime = order.PostingTime,
          CustomerName = order.Beneficiary.Name,
          SalesAgentName = order.Responsible.Name,
          SupplierName = order.Provider.Name,
          OrderTotal = order.OrderTotal,
          StatusName = EnumExtensions.GetPackingStatusName(order.SalesOrderProcessStatus.ToString())
        };
        returnedPickings.Add(dto);
      }
      return returnedPickings.ToFixedList();
    }


    private static CustomerCreditDto MapCustomerCredit(SalesOrder order) {

      var dto = new CustomerCreditDto {
        TotalDebt = GetCustomerTotalDebits(order.Customer.Id), //order.TotalDebt,
        CreditLimit = order.Beneficiary.ExtendedData.Get<decimal>("LimiteCredito", 0), //GetCusomerCreditLimit(order.Customer.Id), //order.CreditLimit,
        CreditTransactions = GetCreditTransactions(order.Beneficiary.Id)
      };

      return dto;
    }

    static private decimal GetCustomerTotalDebits(int customerId) {
      var moneyAccountUseCase = MoneyAccountUseCases.UseCaseInteractor();

      return moneyAccountUseCase.GetMoneyAccountTotalDebits(customerId);
    }

    static private FixedList<SalesOrderItemDto> MapSalesOrderItems(
                        FixedList<SalesOrderItem> salesOrderItems) {

      List<SalesOrderItemDto> salesOrderItemsList = new List<SalesOrderItemDto>();

      foreach (var saleOrderItem in salesOrderItems) {
        salesOrderItemsList.Add(SalesOrderItemsMapper.Map(saleOrderItem));
      }

      return salesOrderItemsList.ToFixedList();
    }

    static private decimal GetCustomerTotalDebt(int customerId) {

      var moneyAccountUseCase = MoneyAccountUseCases.UseCaseInteractor();

      return moneyAccountUseCase.GetMoneyAccountTotalDebt(customerId);
    }

    static private decimal GetCusomerCreditLimit(int customerId) {
      var moneyAccountUseCases = MoneyAccountUseCases.UseCaseInteractor();

      return moneyAccountUseCases.GetMoneyAccountCreditLimit(customerId);
    }

    static private FixedList<CreditTransactionDto> GetCreditTransactions(int customerId) {
      var moneyAccountUseCase = MoneyAccountUseCases.UseCaseInteractor();

      return moneyAccountUseCase.GetCreditTransactions(customerId);
    }


    #endregion Private methods


  } // static internal class

} // namespace Empiria.Trade.Sales.Adapters

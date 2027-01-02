/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Core Management                            Component : Test cases                              *
*  Assembly : Empiria.Trade.Test.dll                     Pattern   : Use cases tests                         *
*  Type     : SalesTests                                 License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Test cases for sales.                                                                          *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System;
using System.Collections.Generic;
using System.Linq;
using Empiria.Tests;
using Empiria.Trade.Core;
using Empiria.Trade.Sales.Adapters;
using Empiria.Trade.Sales.UseCases;
using Xunit;

namespace Empiria.Trade.Tests.Sales {

  /// <summary>Test cases for sales.   </summary>
  public class SalesTest {

    #region Initialization


    public SalesTest() {
      TestsCommonMethods.Authenticate();
    }

    #endregion Initialization

    [Fact]
    public void CreateSalesOrderBill() {

      var salesOrderUseCase = SalesOrderBillingUseCases.UseCaseInteractor();

      string xmlB64 = salesOrderUseCase.CreateSalesOrderBill("073b00c9-d756-4071-96e5-affa59446f7e");

      Assert.NotNull(xmlB64);
    }


    [Fact]
    public void ShouldAuthorizeOrder() {

      using (var usecases = SalesOrderUseCases.UseCaseInteractor()) {
        
        var sut = usecases.SetSalesOrderToAuthorized("8ca76174-1a8c-4b30-975b-16a4eef46f67");

        Assert.NotNull(sut);
      }
    }


    [Fact]
    public void GetBarcodeTest() {

      //var salesOrderUseCase = SalesOrderUseCases.UseCaseInteractor();

      //var sut = (SalesOrderDto) salesOrderUseCase.GetSalesOrder("8f90b27b-933c-47e2-ae1f-2a9c25672b82", QueryType.Sales);
      //var codigo = $"{sut.OrderData.OrderNumber} {sut.OrderData.Customer.Name}";
      var codigo = "P-C67OYS54RR DIANA YARELI GARCIA ARANO";

      BarCodeBuilder.GenerarBarcode128(codigo, $@"E:\barcode_test\P-C67OYS54RR.png");
      BarCodeBuilder.GenerarBarcodeImagen(codigo, $@"E:\barcode_test\P-C67OYS54RR-PNG.png");
      var array = BarCodeBuilder.GetBarCodeBytes(codigo);

      Assert.True(true);
    }


    [Fact]
    public void GetSalesOrderByUID() {

      var salesOrderUseCase = SalesOrderUseCases.UseCaseInteractor();

      var sut = (SalesOrderDto) salesOrderUseCase.GetSalesOrder("b61a1d08-f996-4aa2-a12e-9e4c6e957c08", QueryType.Sales);

      Assert.NotNull(sut);
    }


    [Fact]
    public void GetSalesOrderByShipping() {

      var salesOrderUseCase = SalesOrderUseCases.UseCaseInteractor();

      FixedList<ISalesOrderDto> sut = salesOrderUseCase.GetSalesOrders("ea9ea9a0-1de6-4bba-be58-c552525abe97");

      Assert.NotNull(sut);
    }


    [Fact]
    public void GetSalesOrderForPacking() {

      var salesOrderUseCase = SalesOrderUseCases.UseCaseInteractor();

      var sut = salesOrderUseCase.GetSalesOrderForPacking("c3ddd018-f379-4ddc-af7b-7b53b95aaf3a",
                                                          "400f7849-400c-43ef-b89f-14116b6107c2");

      Assert.NotNull(sut);
    }


    [Fact]
    public void GetSalesOrderForShipping() {

      var salesOrderUseCase = SalesOrderUseCases.UseCaseInteractor();

      SearchOrderFields fields = new SearchOrderFields();

      fields.QueryType = QueryType.Sales;
      fields.Status = OrderStatus.Shipping;
      fields.ShippingMethod = ShippingMethods.Paqueteria;
      fields.Keywords = "P-H7NPUF6L4D";

      var sut = salesOrderUseCase.GetSalesOrdersForShipping(fields);

      Assert.NotNull(sut);
    }


    [Fact]
    public void ShouldCreateNewOrder() {

      SalesOrderFields orderFields = GetSalesOrderFields();

      var useCase = SalesOrderUseCases.UseCaseInteractor();
      var sut = useCase.CreateSalesOrder(orderFields);

      Assert.NotNull(sut);
    }


    [Fact]
    public void ShouldUpdateOrder() {

      SalesOrderFields orderFields = GetSalesOrderFields();

      var useCase = SalesOrderUseCases.UseCaseInteractor();
      var sut = useCase.UpdateSalesOrder("b61a1d08-f996-4aa2-a12e-9e4c6e957c08", orderFields);

      Assert.NotNull(sut);
    }


    [Fact]
    public void ProcessSalesOrderTest() {

      var usecases = SalesOrderUseCases.UseCaseInteractor();

      SalesOrderFields fields = GetSalesOrderFields();

      var sut = usecases.ProcessSalesOrder(fields);

      Assert.NotNull(sut);
    }


    [Fact]
    public void SearchSalesOrderTest() {

      var fields = new SearchOrderFields {
        CustomerUID = "",
        QueryType = QueryType.Sales,
        Keywords = "P-5AH18KE61W",
        //FromDate = new DateTime(2026,9,5),
        //ToDate = new DateTime(2026, 9, 11),
        //Status = OrderStatus.Shipping,
        //ShippingMethod = ShippingMethods.RutaLocal
      };

      var usecases = SalesOrderUseCases.UseCaseInteractor();

      SearchSalesOrderDto salesOrders = usecases.SearchSalesOrders(fields);

      Assert.NotNull(salesOrders);
    }


    [Fact]
    public void ShouldCancelOrder() {

      var order = SalesOrder.Parse("ead9f502-e94c-4b3c-aa75-367482f9ba2c");


      var orderDto = SalesOrderMapper.Map(order);

      Assert.NotNull(orderDto);
    }


    [Fact]
    public void ShouldCancelOrderItem() {

      var item = SalesOrderItem.Parse("d4ceaf5f-4b50-4320-86e4-03a2ef128982");
      Assert.NotNull(item);


    }


    [Fact]
    public void ShouldGetOrderStatusList() {
      var orderStatusList = Enum.GetNames(typeof(OrderStatus)).ToList();

      Assert.NotNull(orderStatusList);
    }


    [Fact]
    public void ShouldDeliverSalesOrder() {
      var order = SalesOrder.Parse("f3bcb4ad-faaa-4afa-8a0c-8e2986c80065");
      order.Deliver();

      var orderDto = SalesOrderMapper.Map(order);

      Assert.NotNull(orderDto);
    }


    [Fact]
    public void ShouldSupplySalesOrder() {

      var useCase = SalesOrderUseCases.UseCaseInteractor();

      var sut = useCase.SupplySalesOrder("a0194f91-9c1c-4405-8c1a-a0c284432533");
      
      Assert.NotNull(sut);
    }


    [Fact]
    public void ShouldDeauthorizeSalesOrder() {

      var salesOrderUseCase = SalesOrderUseCases.UseCaseInteractor();

      DeauthorizeFields fields = new DeauthorizeFields {
        Notes = "CANCELADO POR EL SISTEMA"
      };
      var x = salesOrderUseCase.SetCreditInOrderToCanceled("b1bdf729-c0e3-4476-95af-5bff62cdeb96", fields);

      Assert.NotNull(x);
    }


    [Fact]
    public void ShouldApplyCreditInOrder() {

      var salesOrderUseCase = SalesOrderUseCases.UseCaseInteractor();
      var sut = salesOrderUseCase.ApplySalesOrder("c3ddd018-f379-4ddc-af7b-7b53b95aaf3a");

      Assert.NotNull(sut);
    }


    [Fact]
    public void ShouldGetOrderByOrderNumber() {

      var salesOrderUseCase = SalesOrderUseCases.UseCaseInteractor();
      var x = salesOrderUseCase.GetSalesOrderByNumber("P-TYN9NOZ37B");

      Assert.NotNull(x);
    }

    #region Helpers

    private SalesOrderFields GetSalesOrderFields() {

      return new SalesOrderFields {
        UID = "b61a1d08-f996-4aa2-a12e-9e4c6e957c08",
        CustomerUID = "125c4c22-7f3d-4309-92c7-81a2c906258c",
        CustomerContactUID = "1f53c4ae-8c37-4d5b-9b46-3bf8cde676e4",
        CustomerAddressUID = "4f4efa93-18d8-4daf-b776-9a01ac3899b8",
        SalesAgentUID = "7dc0b0bb-cac3-469e-8da9-309efda127ef",
        SupplierUID = "4c0c43e4-8bdc-4b7d-b91e-3fb385441120",
        PaymentConditions = "Credito",
        OrderNumber = "P-ZZMDWP9DHF",
        ShippingMethod = ShippingMethods.Paqueteria,
        ParcelSupplierUID = "cf4cad15-73e5-4ef6-a8f6-43b4b94f5a5a", //"4ca3efd0-5397-4291-bc37-5d61b4bdfd64",
        //OrderTime = DateTime.Now,
        Status = OrderStatus.Captured,
        Notes = "CREDITO - PAQUETERIA",
        Items = GetSalesOrderItemFields()
      };
    }


    private FixedList<SalesOrderItemsFields> GetSalesOrderItemFields() {

      List<SalesOrderItemsFields> itemsFields = new List<SalesOrderItemsFields>();

      var fields = new SalesOrderItemsFields {
        OrderItemUID = "e505190f-0040-4d27-86a9-c0b84c9143ab",
        VendorProductUID = "fb4cba1a-693c-4828-b1e9-d76379c555f2",
        Quantity = 20,
        UnitPrice = 1.25098m,
        DiscountPolicy = "",
        Discount1 = 0,
        Discount2 = 0,
        Subtotal = 2501.96m
      };

      itemsFields.Add(fields);

      //var fields2 = new SalesOrderItemsFields {
      //  OrderItemUID = "d304d013-ae2c-4767-9f88-1e12b40ff5d2",
      //  VendorProductUID = "488707a1-924f-483c-8429-d02975cd0b56",
      //  Quantity = 5,
      //  UnitPrice = 1.00674m,
      //  DiscountPolicy = "",
      //  Discount1 = 0,
      //  Discount2 = 0,
      //  Subtotal = 8.05392m
      //};
      //itemsFields.Add(fields2);

      return new FixedList<SalesOrderItemsFields>(itemsFields);
    }

    #endregion Helpers

  } // public class SalesTest

} // namespace Empiria.Trade.Tests.Sales

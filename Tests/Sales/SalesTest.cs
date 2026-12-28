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

      string xmlB64 = salesOrderUseCase.CreateSalesOrderBill("471326e4-ebdf-4ed1-9d95-216b68bf0136");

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

      var sut = (SalesOrderDto) salesOrderUseCase.GetSalesOrder("073b00c9-d756-4071-96e5-affa59446f7e", QueryType.Sales);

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
      var sut = useCase.UpdateSalesOrder("073b00c9-d756-4071-96e5-affa59446f7e", orderFields);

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
        //Keywords = "",
        //FromDate = new DateTime(2026,9,5),
        //ToDate = new DateTime(2026, 9, 11),
        Status = OrderStatus.Shipping,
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
        UID = "073b00c9-d756-4071-96e5-affa59446f7e",
        CustomerUID = "b93a9627-39a0-479a-8c94-21d2c9723455",
        CustomerContactUID = "12a7591f-df22-4616-b0f1-b9738ec38d6b",
        CustomerAddressUID = "1cae479a-1574-423a-bfb9-a158dff6a4e1",
        SalesAgentUID = "7dc0b0bb-cac3-469e-8da9-309efda127ef",
        SupplierUID = "4c0c43e4-8bdc-4b7d-b91e-3fb385441120",
        PaymentConditions = "Credito",
        OrderNumber = "P-EC9EZCMOUU",
        ShippingMethod = ShippingMethods.Paqueteria,
        ParcelSupplierUID = "4ca3efd0-5397-4291-bc37-5d61b4bdfd64", //"4ca3efd0-5397-4291-bc37-5d61b4bdfd64",
        //OrderTime = DateTime.Now,
        Status = OrderStatus.Captured,
        Notes = "CREDITO - PAQUETERIA",
        Items = GetSalesOrderItemFields()
      };
    }


    private FixedList<SalesOrderItemsFields> GetSalesOrderItemFields() {

      List<SalesOrderItemsFields> itemsFields = new List<SalesOrderItemsFields>();

      var fields = new SalesOrderItemsFields {
        OrderItemUID = "52dc01ae-1ef7-4b12-8f98-750fe7d3171e",
        VendorProductUID = "cc7a63a1-6886-4c5a-a802-8366563d1c49",
        Quantity = 5,
        UnitPrice = 1.80741m,
        DiscountPolicy = "",
        Discount1 = 10,
        Discount2 = 0,
        Subtotal = 5.42223m
      };

      itemsFields.Add(fields);

      var fields2 = new SalesOrderItemsFields {
        OrderItemUID = "d304d013-ae2c-4767-9f88-1e12b40ff5d2",
        VendorProductUID = "488707a1-924f-483c-8429-d02975cd0b56",
        Quantity = 5,
        UnitPrice = 1.00674m,
        DiscountPolicy = "",
        Discount1 = 0,
        Discount2 = 0,
        Subtotal = 8.05392m
      };
      itemsFields.Add(fields2);

      return new FixedList<SalesOrderItemsFields>(itemsFields);
    }

    #endregion Helpers

  } // public class SalesTest

} // namespace Empiria.Trade.Tests.Sales

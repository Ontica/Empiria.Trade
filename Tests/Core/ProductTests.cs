/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Product Management                         Component : Test cases                              *
*  Assembly : Empiria.Trade.Products.dll                 Pattern   : Use cases tests                         *
*  Type     : ProductTests                               License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Test cases for products.                                                                       *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System.Threading.Tasks;
using Xunit;

using Empiria.Trade.Products;
using Empiria.Trade.Products.Adapters;
using Empiria.Trade.Products.UseCases;
using Empiria.Trade.Sales.Adapters;
using Empiria.Trade.Sales.UseCases;
using Empiria.Trade.Core;
using Empiria.Trade.Products.Data;
using System.Collections.Generic;

namespace Empiria.Trade.Tests.Core {

  /// <summary>Test cases for products.</summary>
  public class ProductTests {

    #region Initialization

    public ProductTests() {
      //TestsCommonMethods.Authenticate();
    }

    #endregion Initialization


    #region Facts

    [Fact]
    public void GetProductPriceTest() {

      FixedList<ProductPrices> sut = ProductDataService.GetProductPrices(-27883);
      
      Assert.NotNull(sut);
      Assert.NotEmpty(sut);
    }


    [Fact]
    public void GetProductPriceTypeTest() {

      FixedList<ProductPriceType> sut = ProductPriceType.GetList();
      
      Assert.NotNull(sut);
      Assert.NotEmpty(sut);
    }


    [Fact]
    public async Task GetProductsForOrderTest() {

      var usecase = ProductForOrderUseCases.UseCaseInteractor();

      var items = new List<SalesOrderItemsFields>();

      var item = new SalesOrderItemsFields {
        OrderItemUID = "f0df9117-7730-420a-9b07-a32caf089bb5",
        Quantity = 15,
        Subtotal = 105.15585m,
        UnitPrice = 7.01039m,
        VendorProductUID = "ac849175-60f6-4ebc-8ccf-886f064123d2"
      };

      items.Add(item);

      ProductOrderQuery query = new ProductOrderQuery {
        Keywords = "TMG12X412-10",
        OnStock = true,
        Order = {
          UID = "e4b9856d-fbe4-4c32-a93f-2e1b808909ba",
          CustomerUID = "5fb372d5-40fc-4f5a-a1da-fbc066f0f51f",
          CustomerAddressUID = "53746829-9f2c-4ae6-ac44-1b2983032bd1",
          CustomerContactUID = "f5d3a5a0-8d87-4be4-b6c9-99784b7b49ec",
          //PaymentConditions = "Credito",
          SalesAgentUID = "7dc0b0bb-cac3-469e-8da9-309efda127ef",
          OrderNumber = "P-LUAHG9G1FF",
          ShippingMethod = ShippingMethods.Paqueteria,
          SupplierUID = "4d462287-9cee-400d-bd63-e2f31b171315",
          //OrderTime = new System.DateTime(2026, 08, 12),
          Status = OrderStatus.Captured,
          Items = items.ToFixedList()
        }
      };

      FixedList<ProductForSearchingDto> sut = await usecase.GetProductsForOrder(query).ConfigureAwait(false);

      Assert.NotNull(sut);
      Assert.NotEmpty(sut);
    }


    [Fact]
    public void GetProductForSearcherTest() {

      var usecase = ProductUseCases.UseCaseInteractor();
      ProductQuery query = new ProductQuery {
        Keywords = "TMG12X412-10", //TG5G516X3 TCC12X1
        OnStock = true
      };

      FixedList<ProductForSearchingDto> sut = usecase.GetProductsForSearcher(query);

      Assert.NotNull(sut);
      Assert.NotEmpty(sut);
    }


    [Fact]
    public void GetProductsForPurchaseOrderTest() {

      var usecase = ProductUseCases.UseCaseInteractor();
      ProductQuery query = new ProductQuery {
        Keywords = "TMG12X1-35", //TG5G516X3 TCC12X1
        OnStock = false, 
        SupplierUID = ""
      };

      FixedList<ProductForSearchingDto> sut = usecase.GetProductsForPurchaseOrder(query);

      Assert.NotNull(sut);
      Assert.NotEmpty(sut);
    }


    [Fact]
    public async Task GetProductListV1Test() {

      var usecase = ProductUseCases.UseCaseInteractor();
      ProductQuery query = new ProductQuery {
        Keywords = "PPBTA14X34-3500",
        OnStock= false
      };

      FixedList<IProductEntryDto> sut = await usecase.GetProductsListV1(query).ConfigureAwait(false);

      Assert.NotNull(sut);
      Assert.NotEmpty(sut);
    }


    [Fact]
    public void GetProductPresentationTest() {

      var usecase = ProductUseCases.UseCaseInteractor();

      string uid = "6012ea18-82d2-4e0e-9fe2-f81a1d076b94";

      ProductPresentation sut = usecase.GetProductPresentation(uid);

      Assert.NotNull(sut);
    }


    [Fact]
    public void GetProductGroupTest() {

      var usecase = ProductUseCases.UseCaseInteractor();

      string uid = "382dd00c-5be5-43b3-aeca-5d5addb72fb2";

      ProductGroup sut = usecase.GetProductGroup(uid);

      Assert.NotNull(sut);
    }


    [Fact]
    public void GetProductSubgroupTest() {

      var usecase = ProductUseCases.UseCaseInteractor();

      string uid = "UID-SUBGROUP-0000-001";

      ProductSubgroup sut = usecase.GetProductSubgroup(uid);

      Assert.NotNull(sut);
    }


    #endregion Facts


  } // class ProductTests

} // namespace Empiria.Trade.Tests.Products

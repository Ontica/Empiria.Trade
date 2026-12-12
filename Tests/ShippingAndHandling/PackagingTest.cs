/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Shipping and handling Management           Component : Test cases                              *
*  Assembly : Empiria.Trade.Shipping.dll                 Pattern   : Use cases tests                         *
*  Type     : PackagingTest                              License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Test cases for packaging.                                                                      *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System;
using System.Threading.Tasks;
using Empiria.DataTypes;
using Empiria.Services;
using Empiria.Tests;
using Empiria.Trade.Core;
using Empiria.Trade.Inventory.Adapters;
using Empiria.Trade.Packaging.UseCases;
using Empiria.Trade.Sales.Adapters;
using Empiria.Trade.Sales.ShippingAndHandling;
using Empiria.Trade.Sales.ShippingAndHandling.Adapters;
using Empiria.Trade.Sales.ShippingAndHandling.UseCases;
using Empiria.Trade.Sales.UseCases;
using Xunit;

namespace Empiria.Trade.Tests {


  /// <summary>Test cases for packaging.</summary>
  public class PackagingTest {


    #region Initialization

    public PackagingTest() {
      TestsCommonMethods.Authenticate();
    }

    #endregion Initialization


    #region Facts

    [Fact]
    public void ClosePickingToSupplyTest() {

      var usecase = PackagingUseCases.UseCaseInteractor();

      var sut = usecase.ClosePickingToSupply("c1e1fed1-d450-4d72-80f4-8e7799a97d4c");

      Assert.NotNull(sut);
    }


    [Fact]
    public void GetPackagingHolder() {

      var usecase = PackagingUseCases.UseCaseInteractor();

      var sut = usecase.GetPackagingHolder("5d8ad1c1-bc21-43c7-b137-a8944a575ac6");

      Assert.NotNull(sut);
    }


    [Fact]
    public void GetPackagingTest() {

      var usecase = PackagingUseCases.UseCaseInteractor();
      string uid = "aea8c732-e518-498f-94a9-2476202c7561";
      Trade.Core.PackagingEntry sut = usecase.GetPackagingByUID(uid);

      Assert.NotNull(sut);

    }


    [Fact]
    public void GetPackingOrderItemTest() {

      var usecase = PackagingUseCases.UseCaseInteractor();
      string uid = "63e22d5b-0a2d-49a5-8aa8-64b97e46a283";
      PackagingItem sut = usecase.GetPackingOrderItemByUID(uid);

      Assert.NotNull(sut);

    }


    [Fact]
    public void GetPackagedDataTest() {

      var usecase = PackagingUseCases.UseCaseInteractor();
      string uid = "e1513326-ffa6-4a3d-af32-6e9d41316606";

      PackagedData sut = usecase.GetPackagedData(uid);

      Assert.NotNull(sut);

    }


    [Fact]
    public void GetPackagingForOrderTest() {

      var usecase = PackagingUseCases.UseCaseInteractor();
      string orderUid = "13489f86-1d3d-4e93-a59c-f2c555298f5d";//"e1513326-ffa6-4a3d-af32-6e9d41316606";

      PackingDto sut = usecase.GetPackagingForOrder(orderUid);

      Assert.NotNull(sut);
    }


    [Fact]
    public void CreatePackagingTest() {

      var usecase = PackagingUseCases.UseCaseInteractor();

      string pickingOrderUID = "2ffc8db7-5ec2-4d77-91d1-262b6cd1d6b4";

      var packingItemFields = new PackagingEntryFields {
        OrderUID = "",
        PackageID = "CAJA 2",
        PackageTypeUID = "qwerty9e-7bbc-4169-8645-99274f785858"
      };

      ISalesOrderDto sut = usecase.CreatePackingItem(pickingOrderUID, packingItemFields);

      Assert.NotNull(sut);
    }


    [Fact]
    public void UpdatePackagingTest() {

      var usecase = PackagingUseCases.UseCaseInteractor();

      string pickingUID = "2ffc8db7-5ec2-4d77-91d1-262b6cd1d6b4";
      string orderPackingUID = "2d5b04fd-5140-44ec-ac42-6fe0f5412e79";

      var packingItemFields = new PackagingEntryFields {
        OrderUID = "c369fea9-955e-48db-b18f-263100db8e16",
        PackageID = "CAJA LARGA PRUEBA 1-1",
        PackageTypeUID = "qwerty9e-7bbc-4169-8645-99274f785858"
      };

      ISalesOrderDto sut = usecase.UpdatePackingItem(pickingUID, orderPackingUID, packingItemFields);

      Assert.NotNull(sut);
    }


    [Fact]
    public void DeletePackageForItemTest() {

      var usecase = PackagingUseCases.UseCaseInteractor();

      string orderUID = "e1513326-ffa6-4a3d-af32-6e9d41316606";
      string packageForItemUID = "41c4cfe0-18d4-4242-ad4e-b7ca3dc9c287";

      ISalesOrderDto sut = usecase.DeletePackingItem(orderUID, packageForItemUID);

      Assert.NotNull(sut);

    }


    [Fact]
    public void CreatePackingOrderItemFieldsTest() {

      var usecase = PackagingUseCases.UseCaseInteractor();

      string pickingUID = "2ffc8db7-5ec2-4d77-91d1-262b6cd1d6b4";
      string orderPackingUID = "2d5b04fd-5140-44ec-ac42-6fe0f5412e79";

      var missingItemFields = new MissingItemField {
        orderItemUID = "8884c93d-726b-4111-ad8e-238d1b98ac1b",
        //WarehouseUID = "2f6dfb0d-137b-4309-94ac-c5f7b8fbc9df",
        WarehouseBinUID = "32CA5095-01FD-430C-A513-418BCEF99F03",
        Quantity = 1
      };

      ISalesOrderDto sut = usecase.CreateMissPackingItemEntry(
                                  pickingUID, orderPackingUID, missingItemFields);

      Assert.NotNull(sut);
    }


    [Fact]
    public void DeletePackingOrderItemFieldsTest() {

      var usecase = PackagingUseCases.UseCaseInteractor();

      string orderUID = "c75a25fc-92e6-493e-aefb-fc24a312898a";
      string packingItemUID = "789bc9f2-1304-488e-b573-d2da58f04515";
      string packingItemEntryUID = "f67be6b1-2a47-46c5-9d68-a49b8382165f";

      ISalesOrderDto sut = usecase.DeletePackingItemEntry(
                                  orderUID, packingItemUID, packingItemEntryUID);

      Assert.NotNull(sut);

    }


    [Fact]
    public void GetPackageTypesTest() {

      var usecase = PackagingUseCases.UseCaseInteractor();

      FixedList<INamedEntity> sut = usecase.GetPackageTypeList();

      Assert.NotNull(sut);
    }


    [Fact]
    public void SearchPickingDescriptorsTest() {

      var usecases = PackagingUseCases.UseCaseInteractor();

      SearchOrderFields fields = new SearchOrderFields {
        QueryType = QueryType.SalesPacking
      };

      FixedList<ISalesOrderDto> sut = usecases.SearchPickingOrders(fields);

      Assert.NotNull(sut);
    }

    #endregion Facts



  } // class PackagingTest

} // namespace Empiria.Trade.Tests

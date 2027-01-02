/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Inventory and handling Management          Component : Test cases                              *
*  Assembly : Empiria.Trade.Inventory.dll                Pattern   : Use cases tests                         *
*  Type     : InventoryTests                             License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Test cases for inventory order.                                                                *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System;

using Empiria.StateEnums;
using Empiria.Tests;
using Empiria.Trade.Core;
using Empiria.Trade.Inventory.Adapters;
using Empiria.Trade.Inventory.UseCases;

using Xunit;

namespace Empiria.Trade.Tests.Procurement {


  public class InventoryTests {

    #region Initialization

    public InventoryTests() {
      TestsCommonMethods.Authenticate();
    }

    #endregion Initialization

    #region Facts

    [Fact]
    public void CloseOrderTest() {

      var usecase = InventoryOrderUseCases.UseCaseInteractor();

      string orderUID = "0234e47b-8df5-44cd-bf98-f4f43d7cdda6";

      InventoryHolderDto sut = usecase.CloseInventoryOrder(orderUID);

      Assert.NotNull(sut);
    }


    [Fact]
    public void CreateInventoryEntryTest() {

      string orderUID = "067a713e-7b5f-449e-b892-1ac9b94ecdd3";
      string orderItemUID = "b4130e48-ae19-4084-899a-63daafabcaa2";

      InventoryEntryFields fields = new InventoryEntryFields {
        Location = "A-001-01-02",
        Quantity = 10
      };

      var usecase = InventoryEntryUseCases.UseCaseInteractor();

      InventoryHolderDto sut = usecase.CreateInventoryEntry(orderUID, orderItemUID, fields);

      Assert.NotNull(sut);
    }


    [Fact]
    public void CreateInventoryOrderTest() {

      var usecase = InventoryOrderUseCases.UseCaseInteractor();

      InventoryOrderFields fields = new InventoryOrderFields {
        Description = "ABCDE",
        InventoryTypeUID = "D3042817-63FA-4728-BF5B-BED68FECA3FC",
        RequestedByUID = "72b902de-8840-4985-81aa-46700d915ea7",
        ResponsibleUID = "d5527139-02e5-49b1-9e8f-827c5b8630ca",
        WarehouseUID = "C5D74E47-CFEE-4B31-81B8-D9B102EDDE8F"
      };

      InventoryHolderDto sut = usecase.CreateInventoryOrder(fields);

      Assert.NotNull(sut);
    }


    [Fact]
    public void GetInventoryOrderTest() {

      var usecase = InventoryOrderUseCases.UseCaseInteractor();

      string orderUID = "bbd5b4e0-25d0-4af1-a706-537d3e9f0b93";

      InventoryHolderDto sut = usecase.GetInventoryOrder(orderUID);

      Assert.NotNull(sut);
    }


    [Fact]
    public void SearchInventoryOrderTest() {

      var query = new InventoryOrderQuery {
        InventoryTypeUID = "",
        Keywords = "INV-TTS4JZY7",
        WarehouseUID = "",
        Status = EntityStatus.All
      };

      using (var usecases = InventoryOrderUseCases.UseCaseInteractor()) {

        InventoryOrderDataDto inventoryOrderDto = usecases.SearchInventoryOrder(query);

        Assert.NotNull(inventoryOrderDto);
      }

    }


    [Fact]
    public void UpdateInventoryOrderTest() {
      TestsCommonMethods.Authenticate();
      var usecase = InventoryOrderUseCases.UseCaseInteractor();

      string orderUID = "496caf42-2cef-4757-a2b3-4b960d1331ec";

      InventoryOrderFields fields = new InventoryOrderFields {
        Description = "Generado desde: OC-1XWOCG4U",
        InventoryTypeUID = "D3042817-63FA-4728-BF5B-BED68FECA3FC",
        RequestedByUID = "e4b5e0f9-c259-44dc-80ef-6b9c8f48324d",
        ResponsibleUID = "e4b5e0f9-c259-44dc-80ef-6b9c8f48324d",
        WarehouseUID = "C7AF150C-4F4A-4ABE-A22A-402C64F24AEE"
      };

      InventoryHolderDto sut = usecase.UpdateInventoryOrder(orderUID, fields);
      Assert.NotNull(sut);
    }


    [Fact]
    public void UpdateInventoryItemTest() {
      TestsCommonMethods.Authenticate();
      var usecase = InventoryOrderUseCases.UseCaseInteractor();

      string orderUID = "8a97f5c8-bec2-4c8d-8296-19a291be4efb";

      InventoryOrderItemFields fields = new InventoryOrderItemFields() {
        Product = "ST9640-12",
        Location = "M-024-05-24",
        Quantity = 1,
        RequestedByUID = "e4b5e0f9-c259-44dc-80ef-6b9c8f48324d",
      };

      InventoryHolderDto sut = usecase.CreateInventoryOrderItem(orderUID, fields);
      Assert.NotNull(sut);
    }


    [Fact]
    public void GetInventoryOrderTypeTest() {

      var usecase = InventoryOrderUseCases.UseCaseInteractor();
      var sut = usecase.GetOrderTypes();

      Assert.NotNull(sut);
    }


    [Fact]
    public void GetWarehousesTest() {

      var usecase = InventoryOrderUseCases.UseCaseInteractor();
      var sut = usecase.GetWarehouses();

      Assert.NotNull(sut);
    }


    [Fact]
    public void GetPartiesByRolTest() {

      var usecase = InventoryOrderUseCases.UseCaseInteractor();
      
      string[] partyRols = new string[] { "Inventory-manager", "Warehouseman" }; 
      
      var sut = usecase.GetPartiesByRol(partyRols[1]);

      Assert.NotNull(sut);
    }

    #endregion Facts

  }
}

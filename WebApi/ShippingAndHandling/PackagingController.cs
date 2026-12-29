/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Packaging Management                          Component : Web Api                              *
*  Assembly : Empiria.Trade.WebApi.ShippingAndHandling.dll  Pattern   : Controller                           *
*  Type     : PackagingController                           License   : Please read LICENSE.txt file         *
*                                                                                                            *
*  Summary  : Query web API used to manage order packaging.                                                  *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System;
using System.Web.Http;
using Empiria.Trade.Core;
using Empiria.Trade.Packaging.UseCases;
using Empiria.Trade.Sales.UseCases;
using Empiria.WebApi;
//using Empiria.Trade.Shipping.UseCases;

namespace Empiria.Trade.WebApi.ShippingAndHandling {

  /// <summary>Query web API used to manage order packaging.</summary>
  public class PackagingController : WebApiController {


    #region Web Apis

    [HttpGet]
    [Route("v4/trade/orders/pickings/{pickingUID:guid}")]
    public SingleObjectModel GetPickingsForSalesOrder([FromUri] string pickingUID) {

      base.RequireResource(pickingUID, "pickingUID");

      using (var usecases = PackagingUseCases.UseCaseInteractor()) {

        ISalesOrderDto orderDto = usecases.GetPackagingHolder(pickingUID);

        return new SingleObjectModel(this.Request, orderDto);
      }
    }


    [HttpGet]
    [Route("v4/trade/orders/pickings/package-types")]
    public CollectionModel GetPackageTypeList() {

      using (var usecases = PackagingUseCases.UseCaseInteractor()) {

        FixedList<INamedEntity> packingDetail = usecases.GetPackageTypeList();

        return new CollectionModel(this.Request, packingDetail);
      }
    }


    [HttpPost]
    [Route("v4/trade/orders/pickings/search")]
    public CollectionModel SearchPickingOrders([FromBody] SearchOrderFields fields) {

      base.RequireBody(fields);
      using (var usecases = PackagingUseCases.UseCaseInteractor()) {

        FixedList<ISalesOrderDto> salesOrders = usecases.SearchPickingOrders(fields);

        return new CollectionModel(base.Request, salesOrders);
      }
    }


    [HttpGet]
    [Route("v4/trade/sales/packing/{orderUID:guid}")]
    public SingleObjectModel GetPackagingForOrder([FromUri] string orderUID) {

      using (var usecases = PackagingUseCases.UseCaseInteractor()) {

        PackingDto packageForItems = usecases.GetPackagingForOrder(orderUID);

        return new SingleObjectModel(this.Request, packageForItems);
      }
    }


    [HttpPost]
    [Route("v4/trade/orders/pickings/{pickingUID:guid}/packing-items")]
    public SingleObjectModel CreatePackingItem([FromUri] string pickingUID,
                                              [FromBody] PackagingEntryFields packingItemFields) {

      base.RequireBody(packingItemFields);

      using (var usecases = PackagingUseCases.UseCaseInteractor()) {

        ISalesOrderDto packingItem = usecases.CreatePackingItem(pickingUID, packingItemFields);

        return new SingleObjectModel(this.Request, packingItem);
      }
    }


    [HttpPut]
    [Route("v4/trade/orders/pickings/{pickingUID:guid}/packing-items/{packingItemUID:guid}")]
    public SingleObjectModel UpdatePackingItem([FromUri] string pickingUID,
                                                [FromUri] string packingItemUID,
                                                [FromBody] PackagingEntryFields packingItemFields) {

      base.RequireBody(packingItemFields);

      using (var usecases = PackagingUseCases.UseCaseInteractor()) {

        ISalesOrderDto packagingHolder = usecases.UpdatePackingItem(pickingUID, packingItemUID, packingItemFields);

        return new SingleObjectModel(this.Request, packagingHolder);
      }
    }


    [HttpPut]
    //[Route("v4/trade/orders/pickings/{pickingUID:guid}/picking")]
    [Route("v4/trade/orders/pickings/{pickingUID:guid}")]
    public SingleObjectModel UpdatePicking([FromUri] string pickingUID,
                                           [FromBody] InventoryOrderFields fields) {

      using (var usecases = PackagingUseCases.UseCaseInteractor()) {

        ISalesOrderDto packagingHolder = usecases.UpdatePickingEntry(pickingUID, fields);

        return new SingleObjectModel(this.Request, packagingHolder);
      }
    }


    [HttpDelete]
    [Route("v4/trade/orders/pickings/{pickingUID:guid}/packing-items/{packingItemUID:guid}")]
    public SingleObjectModel DeletePackingItem([FromUri] string pickingUID, [FromUri] string packingItemUID) {

      using (var usecases = PackagingUseCases.UseCaseInteractor()) {

        ISalesOrderDto packagingHolder = usecases.DeletePackingItem(pickingUID, packingItemUID);

        return new SingleObjectModel(this.Request, packagingHolder);
      }
    }


    [HttpPost]
    [Route("v4/trade/orders/pickings/{pickingUID:guid}/packing-items/{packingItemUID:guid}/entries")]
    public SingleObjectModel CreatePackingItemEntry([FromUri] string pickingUID,
                                                [FromUri] string packingItemUID,
                                                [FromBody] MissingItemField entryFields) {

      base.RequireBody(entryFields);

      using (var usecases = PackagingUseCases.UseCaseInteractor()) {

        ISalesOrderDto packagingHolder = usecases.CreateMissPackingItemEntry(pickingUID, packingItemUID,
                                                                         entryFields);

        return new SingleObjectModel(this.Request, packagingHolder);
      }
    }


    [HttpDelete]
    [Route("v4/trade/orders/pickings/{pickingUID:guid}/packing-items/" +
           "{packingItemUID:guid}/entries/{packingItemEntryUID:guid}")]
    public SingleObjectModel DeletePackingItemEntry([FromUri] string pickingUID,
                                                          [FromUri] string packingItemUID,
                                                          [FromUri] string packingItemEntryUID) {

      using (var usecases = PackagingUseCases.UseCaseInteractor()) {

        ISalesOrderDto packingOrderItemFields = usecases.DeletePackingItemEntry(
                                                  pickingUID, packingItemUID, packingItemEntryUID);

        return new SingleObjectModel(this.Request, packingOrderItemFields);
      }
    }


    [HttpPost]
    //[Route("v4/trade/sales/orders/{orderUID:guid}/supply")]
    [Route("v4/trade/orders/pickings/{pickingUID:guid}/supply")]
    public SingleObjectModel SupplySalesOrder([FromUri] string pickingUID) {

      base.RequireResource(pickingUID, "pickingUID");

      using (var usecases = PackagingUseCases.UseCaseInteractor()) {
        ISalesOrderDto orderDto = usecases.ClosePickingToSupply(pickingUID);

        return new SingleObjectModel(this.Request, orderDto);
      }
    }

    #endregion Web Apis


  } // Class PackagingController

} // namespace Empiria.Trade.WebApi.ShippingAndHandling

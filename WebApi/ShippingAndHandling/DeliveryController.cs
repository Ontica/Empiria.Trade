/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Delivery Management                           Component : Web Api                              *
*  Assembly : Empiria.Trade.WebApi.ShippingAndHandling.dll  Pattern   : Controller                           *
*  Type     : DeliveryController                            License   : Please read LICENSE.txt file         *
*                                                                                                            *
*  Summary  : Query web API used to manage shippings for delivery.                                           *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System.Web.Http;
using Empiria.Storage;
using Empiria.Trade.Reporting;
using Empiria.Trade.Sales.Adapters;
using Empiria.Trade.Sales.ShippingAndHandling.Adapters;
using Empiria.Trade.Sales.ShippingAndHandling.UseCases;
using Empiria.Trade.Sales.UseCases;
using Empiria.WebApi;

namespace Empiria.Trade.WebApi.ShippingAndHandling {


  /// <summary>Query web API used to manage shippings for delivery.</summary>
  public class DeliveryController : WebApiController {


    #region Web apis


    [HttpPost]
    [Route("v4/trade/sales/shipping/search-for-delivery")]
    public CollectionModel GetShippingList([FromBody] ShippingQuery query) {

      using (var usecases = DeliveryUseCase.UseCaseInteractor()) {

        FixedList<ShippingEntryDto> shippingList = usecases.GetShippingsForDelivery(query);

        return new CollectionModel(this.Request, shippingList);
      }
    }


    [HttpPost]
    [Route("v4/trade/sales/shipping/{shippingOrderUID:guid}/close-shipping")]
    public SingleObjectModel SetShippingOrderToClosed([FromUri] string shippingOrderUID) {

      using (var usecases = DeliveryUseCase.UseCaseInteractor()) {

        ShippingDto shippingOrder = usecases.SetShippingOrderToClosed(shippingOrderUID);

        return new SingleObjectModel(this.Request, shippingOrder);
      }
    }


    [HttpGet]
    [Route("v4/trade/sales/shipping/{shippingOrderUID:guid}/print-bills")]
    public SingleObjectModel PrintShippingOrderBills([FromUri] string shippingOrderUID)
    {
      var shippingUsecases = new ShippingUseCases();
      var salesUsecases = SalesOrderUseCases.UseCaseInteractor();

      var shipping = shippingUsecases.GetShippingOrder(shippingOrderUID, ShippingQueryType.Delivery);

      var orders = salesUsecases.GetSalesOrders(shippingOrderUID).Select(x => (SalesOrderDto) x).ToFixedList();

      using (var reportingService = SalesOrderReportingService.ServiceInteractor()) {
          FileDto file = reportingService.ExportSaleOrdersToPdf(orders, shipping.ShippingData.ShippingNumber);

          return new SingleObjectModel(base.Request, file);
      }
    }


    [HttpGet]
    [Route("v4/trade/sales/shipping/{shippingOrderUID:guid}/print-labels")]
    public SingleObjectModel PrintShippingOrderLabels([FromUri] string shippingOrderUID)
    {
      var shippingUsecases = new ShippingUseCases();

      ShippingDto shipping = shippingUsecases.GetShippingOrder(shippingOrderUID, ShippingQueryType.Delivery);

      using (var reportingService = SalesOrderReportingService.ServiceInteractor()) {
          FileDto file = reportingService.ExportShippingLabelsToPdf(shipping);

          return new SingleObjectModel(base.Request, file);
      }
    }

    #endregion Web apis

    } // class DeliveryController


} // namespace Empiria.Trade.WebApi.ShippingAndHandling

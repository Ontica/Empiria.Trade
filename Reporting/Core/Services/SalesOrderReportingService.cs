/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Reporting Services                          Component : Reporting Services                     *
*  Assembly : Empiria.Trade.ReportingServices.dll         Pattern   : Service provider                       *
*  Type     : SalesOrderReportingService                  License   : Please read LICENSE.txt file           *
*                                                                                                            *
*  Summary  : Provides services used to generate sales order reports.                                        *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using Empiria.Services;
using Empiria.Storage;
using Empiria.Trade.Sales.Adapters;
using Empiria.Trade.Sales.ShippingAndHandling.Adapters;

namespace Empiria.Trade.Reporting {

  /// <summary>Provides services used to generate sales orders reports.</summary>
  public class SalesOrderReportingService : Service {

    #region Constructors and parsers

    private SalesOrderReportingService() {
      // no-op
    }


    static public SalesOrderReportingService ServiceInteractor() {
      return Service.CreateInstance<SalesOrderReportingService>();
    }

    #endregion Constructors and parsers

    #region Services

    public FileDto ExportSaleOrderToPdf(SalesOrderDto order) {
      Assertion.Require(order, nameof(order));

      var templateUID = $"ReportingServicesTemplate.ExportSalesOrderToPdf";

      var templateConfig = FileTemplateConfig.Parse(templateUID);

      var exporter = new SalesOrderBuilder(templateConfig);

      return exporter.CreateSaleOrder(order);
    }


    public FileDto ExportSaleOrdersToPdf(FixedList<SalesOrderDto> orders, string shippingNumber) {
      Assertion.Require(orders, nameof(orders));

      var templateUID = $"ReportingServicesTemplate.ExportSalesOrderToPdf";

      var templateConfig = FileTemplateConfig.Parse(templateUID);

      var exporter = new SalesOrderBuilder(templateConfig);

      return exporter.CreateSalesOrders(orders, shippingNumber);
    }


    public FileDto ExportShippingLabelsToPdf(ShippingDto shipping) {
      Assertion.Require(shipping, nameof(shipping));

      var templateUID = $"ReportingServicesTemplate.ExportShippingLabelsToPdf";

      var templateConfig = FileTemplateConfig.Parse(templateUID);

      var exporter = new ShippingLabelsBuilder(templateConfig);

      return exporter.CreateShippingLabels(shipping);
    }

    #endregion Services

    } // class SalesOrderReportingService

} // namespace Empiria.Trade.Reporting

/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Core Management                            Component : Test cases                              *
*  Assembly : Empiria.Trade.Test.dll                     Pattern   : Use cases tests                         *
*  Type     : SalesTests                                 License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Test cases for sales.                                                                          *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using Empiria.Storage;
using Empiria.Tests;
using Empiria.Trade.Core;
using Empiria.Trade.Procurement.UseCases;
using Empiria.Trade.Reporting;
using Empiria.Trade.Sales.Adapters;
using Empiria.Trade.Sales.UseCases;
using Empiria.Trade.Sales.ShippingAndHandling.Adapters;
using Empiria.Trade.Sales.ShippingAndHandling.UseCases;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Empiria.Trade.Tests.Reporting {

  /// <summary>Test cases for sales.   </summary>
  public class ReportingServicesTest {

    #region Initialization


    public ReportingServicesTest() {
      TestsCommonMethods.Authenticate();
    }

        #endregion Initialization

        [Fact]
        public void PrintSalesOrderTest()
        {
            string orderUID = "471326e4-ebdf-4ed1-9d95-216b68bf0136";
         
            var usecases = SalesOrderUseCases.UseCaseInteractor();

            SalesOrderDto orderDto = (SalesOrderDto)usecases.GetSalesOrder(orderUID, QueryType.Sales);

            using (var reportingService = SalesOrderReportingService.ServiceInteractor())
            {
                FileDto file = reportingService.ExportSaleOrderToPdf(orderDto);

                Assert.NotNull(file);
            }
        }


        [Fact]
        public void PrintShippingOrderBillsTest()
        {
            //string shippingOrderUID = "c3f4dc32-d7ed-41f0-88b0-e5abe5530ea6"; // shipping order with 1 sales orders
            string shippingOrderUID = "ea9ea9a0-1de6-4bba-be58-c552525abe97"; // shipping order with 2 sales orders

            var shippingUsecases = new ShippingUseCases();
            var salesUsecases = SalesOrderUseCases.UseCaseInteractor();

            var shipping = shippingUsecases.GetShippingOrder(shippingOrderUID, ShippingQueryType.Delivery);

            var orders = salesUsecases.GetSalesOrders(shippingOrderUID).Select(x => (SalesOrderDto)x).ToFixedList();

            using (var reportingService = SalesOrderReportingService.ServiceInteractor())
            {
                FileDto file = reportingService.ExportSaleOrdersToPdf(orders, shipping.ShippingData.ShippingNumber);

                Assert.NotNull(file);
            }
        }


        [Fact]
        public void PrintShippingOrderLabelsTest()
        {
            //string shippingOrderUID = "c3f4dc32-d7ed-41f0-88b0-e5abe5530ea6"; // shipping order with 1 sales orders
            string shippingOrderUID = "ea9ea9a0-1de6-4bba-be58-c552525abe97"; // shipping order with 2 sales orders

            var shippingUsecases = new ShippingUseCases();

            var shipping = shippingUsecases.GetShippingOrder(shippingOrderUID, ShippingQueryType.Delivery);

            using (var reportingService = SalesOrderReportingService.ServiceInteractor())
            {
                FileDto file = reportingService.ExportShippingLabelsToPdf(shipping);

                Assert.NotNull(file);
            }
        }

    } // public class SalesTest

} // namespace Empiria.Trade.Tests.Sales

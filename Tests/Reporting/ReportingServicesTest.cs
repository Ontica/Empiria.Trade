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

            var usecases = SalesOrderUseCases.UseCaseInteractor();

            string orderUID = "471326e4-ebdf-4ed1-9d95-216b68bf0136";

            SalesOrderDto orderDto = (SalesOrderDto)usecases.GetSalesOrder(orderUID, QueryType.Sales);

            using (var reportingService = SalesOrderReportingService.ServiceInteractor())
            {
                FileDto file = reportingService.ExportSaleOrderToPdf(orderDto);

                Assert.NotNull(file);
            }
        }

    } // public class SalesTest

} // namespace Empiria.Trade.Tests.Sales

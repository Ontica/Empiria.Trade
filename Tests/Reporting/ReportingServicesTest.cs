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
using Empiria.Storage;
using Empiria.Tests;
using Empiria.Trade.Core;
using Empiria.Trade.Procurement.UseCases;
using Empiria.Trade.Sales.Adapters;
using Empiria.Trade.Sales.UseCases;
using Xunit;

namespace Empiria.Trade.Tests.Reporting {

  /// <summary>Test cases for sales.   </summary>
  public class ReportingServicesTest {

    #region Initialization


    public ReportingServicesTest() {
      TestsCommonMethods.Authenticate();
    }

    #endregion Initialization

    //[Fact]
    //public void ExportPurchaseOrderItemsTest() {

    //  using (var usecases = PurchaseOrderUseCases.UseCaseInteractor()) {

    //    string orderUID = "3aefae94-50bd-4a54-a58a-128b9a479945";

    //    IOrderDto reportentries = usecases.GetPurchaseOrderDto(orderUID);

    //    var exporterService = new OrdersReportingService();

    //    FileDto excelFileDto = exporterService.Export(reportentries);

    //    Assert.NotNull(excelFileDto);
    //  }
    //}

  } // public class SalesTest

} // namespace Empiria.Trade.Tests.Sales

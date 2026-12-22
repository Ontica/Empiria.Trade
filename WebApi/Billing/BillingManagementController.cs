/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Sales Management                           Component : Web Api                                 *
*  Assembly : Empiria.Trade.WebApi.dll                   Pattern   : Controller                              *
*  Type     : BillingManagementController                License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Web API used to handle billing.                                                                *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System.Web.Http;
using Empiria.Billing;
using Empiria.WebApi;
using Empiria.Trade.Core;

namespace Empiria.Trade.Billing.WebApi {

  /// <summary>Web API used to handle billing.</summary>
  public class BillingManagementController : WebApiController {

    [HttpPost]
    [Route("v2/billing-management/bills/search")]
    public CollectionModel SearchBills([FromBody] BillQuery query) {

      var bills = new FixedList<Bill>();

      //using (var service = BillAppServices.UseCaseInteractor()) {
      //  FixedList<BillDescriptorDto> bills = service.SearchBills(query);

      //  return new CollectionModel(this.Request, bills);
      //}

      return new CollectionModel(base.Request, bills);
    }


  }

} // namespace Empiria.Trade.Billing.WebApi

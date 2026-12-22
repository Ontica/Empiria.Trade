/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Billing Management                         Component : Interface adapters                      *
*  Assembly : Empiria.Trade.Core.dll                     Pattern   : Data Transfer Object                    *
*  Type     : BillQuery                                  License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Query to search bills.                                                                         *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System;
using Empiria.Billing;

namespace Empiria.Trade.Core {

  /// <summary>Query to search bills.</summary>
  public class BillQuery {

    public string BillTypeUID {
      get; set;
    } = string.Empty;


    public string BillCategoryUID {
      get; set;
    } = string.Empty;


    public string ManagedByUID {
      get; set;
    } = string.Empty;


    public string Keywords {
      get; set;
    } = string.Empty;


    public string ConceptsKeywords {
      get; set;
    } = string.Empty;


    public string[] Tags {
      get; set;
    } = new string[0];


    public DateTime FromDate {
      get; set;
    } = ExecutionServer.DateMinValue;


    public DateTime ToDate {
      get; set;
    } = ExecutionServer.DateMinValue;


    public BillStatus Status {
      get; set;
    } = BillStatus.All;

  } // class BillQuery

} // namespace Empiria.Trade.Core

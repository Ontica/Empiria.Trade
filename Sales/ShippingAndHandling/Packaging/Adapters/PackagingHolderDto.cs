/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Order Management                           Component : Interface adapters                      *
*  Assembly : Empiria.Trade.Sales.dll                    Pattern   : Data Transfer Object                    *
*  Type     : PackagingHolderDto                            License   : Please read LICENSE.txt file         *
*                                                                                                            *
*  Summary  : Output DTO used to return packaging holder data.                                               *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System;
using Empiria.Trade.Core;
using Empiria.Trade.Sales.Adapters;

namespace Empiria.Trade.Packaging.Adapters {

  /// <summary>Output DTO used to return packaging holder data. </summary>
  public class PackagingHolderDto : ISalesOrderDto {

    public OrderDataDto OrderData {
      get; internal set;
    }


    public FixedList<SalesOrderItemDto> Items {
      get; internal set;
    }


    public IShippingAndHandling Packing {
      get; internal set;
    }


    public TransactionActionsDto Actions {
      get; internal set;
    }

  } // class PackagingHolderDto

} // namespace Empiria.Trade.Packaging.Adapters

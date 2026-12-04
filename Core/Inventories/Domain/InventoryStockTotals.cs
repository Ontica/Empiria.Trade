/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Inventory Management                       Component : Domain Layer                            *
*  Assembly : Empiria.Trade.Core.dll                     Pattern   : Information Holder                      *
*  Type     : InventoryStockTotals                       License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Represents inventory stock total by warehouse and unit type.                                   *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System;
using Empiria.Locations;
using Empiria.Products;

namespace Empiria.Trade.Core {

  /// <summary>Represents inventory stock total by warehouse and unit type.</summary>
  public class InventoryStockTotals {

    #region Properties

    public ProductUnit InventoryUnit {
      get; set;
    }


    public Location Warehouse {
      get; set;
    }


    public FixedList<InventoryStockEntry> InventoryStock {
      get; set;
    }

    #endregion Properties

  } // class InventoryStockTotals

} // namespace Empiria.Trade.Core

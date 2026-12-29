/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Packaging Management                       Component : Interface adapters                      *
*  Assembly : Empiria.Trade.ShippingAndHandling.dll      Pattern   : Mapper class                            *
*  Type     : PackagingMapper                            License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Methods used to map packaging.                                                                 *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System;
using System.Collections.Generic;
using System.Linq;
using Empiria.Locations;
using Empiria.StateEnums;
using Empiria.Trade.Core;
using Empiria.Trade.Core.Catalogues;
using Empiria.Trade.Packaging.UseCases;
using Empiria.Trade.Products;
using Empiria.Trade.Products.Adapters;
using Empiria.Trade.Sales.Adapters;

namespace Empiria.Trade.Packaging.Adapters {


  /// <summary>Methods used to map packaging.</summary>
  static public class PackagingMapper {


    #region Public methods

    static public FixedList<ISalesOrderDto> GetPickingsForOrder(string orderUID) {

      if (orderUID == string.Empty) {
        return new FixedList<ISalesOrderDto>();
      }

      var order = SalesOrder.Parse(orderUID);
      var inventoryOrders = InventoryOrder.GetInventoryOrdersByParent(order.Id);
      List<ISalesOrderDto> returnedPickings = new List<ISalesOrderDto>();

      foreach (var inventoryOrder in inventoryOrders) {

        string packagingStatus = GetPackagingProcessStatus(order, inventoryOrder.UID);

        var dto = new BaseSalesOrderPackingDto {
          UID = order.OrderUID,
          PickingUID = inventoryOrder.UID,
          OrderUID = order.OrderUID,
          OrderNumber = order.OrderNo,
          PickingNumber = inventoryOrder.OrderNo,
          //TotalPackages = GetTotalPackageByOrder(order),
          //Weight = GetWeightTotalPackageByOrder(order),
          OrderTime = order.PostingTime,
          CustomerName = order.Beneficiary.Name,
          SalesAgentName = order.Responsible.Name,
          SupplierName = order.Provider.Name,
          OrderTotal = order.OrderTotal,
          StatusName = packagingStatus // EnumExtensions.GetPackingStatusName(order.SalesOrderProcessStatus.ToString())
        };
        returnedPickings.Add(dto);
      }
      return returnedPickings.ToFixedList();
    }

    
    static public ISalesOrderDto MapPackagingHolderForPicking(SalesOrder order, PackingEntry packaging) {

      var dto = new PackagingHolderDto {
        OrderData = SalesOrderMapper.MapDataDto(order),
        Items = SalesOrderMapper.MapSalesOrderItems(order.SalesOrderItems),
        Packing = Core.PackagingMapper.MapPackingDto(packaging),
        //Packing = PackagingUseCases.GetPackagingByPicking(pickingUID),
        Actions = TransactionActionsMapper.Map(order.Actions),
      };

      return dto;
    }


    static internal FixedList<ISalesOrderDto> MapPickingDescriptors(FixedList<SalesOrder> salesOrders) {

      List<ISalesOrderDto> returnedPickings = new List<ISalesOrderDto>();
      foreach (var order in salesOrders) {

        //FixedList<ISalesOrderDto> pickings = GetPickingsForOrder(order.OrderUID);
        returnedPickings.AddRange(GetPickingsForOrder(order.OrderUID));
      }

      return new FixedList<ISalesOrderDto>(returnedPickings);
    }

    #endregion Public methods


    #region Private methods

    static private string GetPackagingProcessStatus(SalesOrder order, string pickingUID) {

      var packagings = PackagingData.GetPackagingEntriesByOrder(order.UID, pickingUID);
      var closedPackagings = packagings.Where(x => x.Status == EntityStatus.Closed).Count();

      if (closedPackagings < packagings.Count() || packagings.Count() == 0) {

        return "En proceso";
      }

      return "Surtido";
    }

    #endregion Private methods


  } // class PackagingMapper

} // namespace Empiria.Trade.ShippingAndHandling.Adapters

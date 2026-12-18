/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Shipping Management                        Component : Domain Layer                            *
*  Assembly : Empiria.Trade.ShippingAndHandling.dll      Pattern   : Partitioned Type / Information Holder   *
*  Type     : ShippingHelper                             License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Helper methods to build shipping structure.                                                    *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System;
using System.Collections.Generic;
using System.Linq;
using Empiria.Trade.Core;
using Empiria.Trade.Packaging.UseCases;
using Empiria.Trade.Sales.ShippingAndHandling.Adapters;
using Empiria.Trade.Sales.ShippingAndHandling.Data;
using Empiria.Trade.Sales.ShippingAndHandling.UseCases;

namespace Empiria.Trade.Sales.ShippingAndHandling.Domain {

  /// <summary>Helper methods to build shipping structure.</summary>
  internal class ShippingHelper {

    #region Constructor and parsers


    public ShippingHelper() {

    }


    #endregion Constructor and parsers


    #region Public methods


    internal FixedList<ShippingEntry> GetOrderingShippingList(
      ShippingQuery query, FixedList<ShippingEntry> shippingList) {

      FixedList<ShippingEntry> orderingShippingList = new FixedList<ShippingEntry>();

      orderingShippingList = shippingList.OrderByDescending(x => x.Status)
                         .ThenBy(x => x.ParcelSupplier.Name)
                         .ThenBy(x => x.ShippingDate)
                         .ThenBy(x => x.ShippingGuide).ToFixedList();

      return orderingShippingList;
    }


    internal void GetSalesOrdersForShippings(FixedList<ShippingEntry> shippingList) {

      foreach (var shipping in shippingList) {

        FixedList<ShippingOrderItem> ordersForShipping =
          ShippingData.GetShippingOrderItems(shipping.ShippingOrderUID);

        GetShippingOrderItemsMeasurementUnits(ordersForShipping);

        if (ordersForShipping.Count>0) {

          shipping.ShippingOrderItems = ordersForShipping;
          shipping.OrdersTotal = ordersForShipping.Sum(x => x.OrderTotal);
          shipping.Customer = ordersForShipping.First().SalesOrder.Beneficiary;
        }
      }
    }


    internal FixedList<ShippingOrderItem> GetShippingOrderItemsByOrdersUID(string[] orders) {

      FixedList<ShippingOrderItem> shippingOrderItems =
                                   ShippingData.GetShippingOrderItemsByOrdersUID(orders);

      FixedList<ShippingOrderItem> shippingOrderItemByPackingOrder =
                                   GetShippingOrderItemsIfNotExist(orders, shippingOrderItems);

      GetShippingOrderItemsMeasurementUnits(shippingOrderItemByPackingOrder);

      return shippingOrderItemByPackingOrder;
    }


    internal ShippingEntry GetShippingEntry(string[] orders) {

      FixedList<ShippingOrderItem> ordersForShipping =
                                   ShippingData.GetShippingOrderItemsByOrdersUID(orders);

      FixedList<ShippingOrderItem> ordersList;

      if (ordersForShipping.Count > 0) {

        ordersList = ShippingData.GetShippingOrderItems(
              ordersForShipping.First().ShippingOrder.UID);

        ValidateGetOrdersByShipping(orders, ordersList);

      } else {

        ordersList = GetOrdersWithoutShipping(orders);
      }

      ValidateShippingByCustomer(ordersList);

      ValidateOrdersStatusForParcelDelivery(ordersList);

      ValidateShippingMethodForOrders(ordersList);

      GetShippingOrderItemsMeasurementUnits(ordersList.ToFixedList());

      ShippingEntry shippingEntry = GetShippingWithOrders("", ordersList);

      GetShippingNumber(shippingEntry);

      GetShippingWithPallets(shippingEntry);

      return shippingEntry;
    }


    internal void GetShippingNumber(ShippingEntry shipping) {

      shipping.ShippingNumber = $"S{(char) shipping.ShippingMethod}-" +
                                $"{shipping.ShippingDate.ToString("yyyyMMdd")}-" +
                                $"{shipping.ShippingOrderId.ToString().PadLeft(6, '0')}";

      if (shipping.Status == ShippingStatus.EnProceso || shipping.Status == ShippingStatus.Cerrado) {
        
        shipping.DeliveryNumber = $"E{(char) shipping.ShippingMethod}-" +
                                  $"{shipping.DeliveryDate.ToString("yyyyMMdd")}-" +
                                  $"{shipping.ShippingOrderId.ToString().PadLeft(6, '0')}";
      }

    }


    internal ShippingEntry GetShippingWithOrders(string shippingUID,
      FixedList<ShippingOrderItem> orderForShippingList) {

      if (shippingUID == string.Empty && orderForShippingList.Count == 0) {
        return new ShippingEntry();
      }

      ShippingEntry shipping = new ShippingEntry();

      if (shippingUID != string.Empty && orderForShippingList.Count == 0) {

        shipping = ShippingData.GetShippingOrdersByUID(shippingUID).FirstOrDefault();
      } else {

        shipping = ShippingData.GetShippingOrdersByUID(
                                orderForShippingList.First().ShippingOrder.ShippingOrderUID)
                               .FirstOrDefault();

        shipping.Customer = orderForShippingList.First().SalesOrder.Beneficiary;
        shipping.ShippingOrderItems = orderForShippingList;
        //shipping.CanEdit = orderForShippingList.First().Order.Status == OrderStatus.Shipping ? true : false;
        shipping.OrdersTotal = orderForShippingList.Sum(x => x.OrderTotal);
      }

      return shipping;
    }


    internal void GetShippingOrderItemsMeasurementUnits(FixedList<ShippingOrderItem> shippingOrderItems) {

      foreach (var shippingOrderItem in shippingOrderItems) {

        var usecasePackage = PackagingUseCases.UseCaseInteractor();

        PackagedData packageInfo = usecasePackage.GetPackagedData(shippingOrderItem.SalesOrder.UID);

        if (packageInfo.OrderUID != string.Empty) {

          var salesOrder = SalesOrder.Parse(shippingOrderItem.SalesOrder.UID);
          salesOrder.CalculateSalesOrder();

          shippingOrderItem.OrderTotal = salesOrder.OrderTotal;
          shippingOrderItem.TotalPackages = packageInfo.TotalPackages;
          shippingOrderItem.TotalWeight = packageInfo.Weight;
          shippingOrderItem.TotalVolume = packageInfo.Volume;

          var packagedList = usecasePackage.GetPackagedForItemList(shippingOrderItem.SalesOrder.UID);

          shippingOrderItem.OrderPackages = GetPackagedListByOrder(packagedList);
        }
      }
    }


    private void GetTotalsForPackagesByPallet(ShippingPallet pallet,
      FixedList<ShippingPackage> shippingPackages) {

      foreach (var shippingPackage in shippingPackages) {

        var usecasePackage = PackagingUseCases.UseCaseInteractor();

        FixedList<PackingItem> packingItems = usecasePackage.GetPackingItemsByOrderPackingUID(
                                   shippingPackage.OrderPacking.OrderPackingUID);

        var packagingEntry = PackagingEntry.Parse(shippingPackage.OrderPacking.OrderPackingUID);

        pallet.TotalWeight += packingItems.Sum(x => x.ItemWeight);
        pallet.TotalVolume += packagingEntry.PackageType.TotalVolume;
      }
    }


    internal void GetShippingWithPallets(ShippingEntry shippingEntry) {

      if (shippingEntry.ShippingOrderId == -1) {

        shippingEntry.ShippingPallets = new FixedList<ShippingPallet>();

      } else {

        var shippingPallets = ShippingData.GetPalletByShippingOrder(shippingEntry.ShippingOrderUID);

        foreach (var pallet in shippingPallets) {

          var shippingPackages = ShippingData.GetShippingPackagesByPallet(pallet.ShippingPalletUID);

          pallet.ShippingPackages = shippingPackages.Select(x => x.OrderPacking.OrderPackingUID).ToArray();
          pallet.TotalPackages = shippingPackages.Count();
          GetTotalsForPackagesByPallet(pallet, shippingPackages);
        }

        shippingEntry.ShippingPallets = shippingPallets;
      }
    }


    internal void ShippingValidations(FixedList<ShippingOrderItem> shippingOrderItems) {

      ValidateOrdersStatusForParcelDelivery(shippingOrderItems);
      ValidateShippingByCustomer(shippingOrderItems);
    }


    internal void ValidateIfExistOrderForShipping(string orderUID) {

      var order = SalesOrder.Parse(orderUID);
      var ordersForShipping = ShippingData.GetShippingOrderItemsByOrdersID(order.Id.ToString());

      if (ordersForShipping.Count > 0) {
        Assertion.EnsureFailed($"El pedido {order.OrderNo} ya pertenece a un envío.");
      }
    }


    #endregion Public methods


    #region Private methods


    private FixedList<ShippingOrderItem> GetShippingOrderItemsIfNotExist(string[] orders,
              FixedList<ShippingOrderItem> shippingOrderItemList) {

      var shippingOrderItems = new List<ShippingOrderItem>(shippingOrderItemList);

      foreach (var orderUID in orders) {

        var existShippingOrderItem = shippingOrderItems.FirstOrDefault(x => x.SalesOrder.UID == orderUID);

        if (existShippingOrderItem == null) {

          var order = SalesOrder.Parse(orderUID);
          var orderItem = new ShippingOrderItem();

          orderItem.OrderForShippingId = -1;
          orderItem.OrderForShippingUID = "";
          orderItem.ShippingOrder = ShippingEntry.Parse(-1);
          orderItem.SalesOrder = order;

          shippingOrderItems.Add(orderItem);
        }
      }

      return shippingOrderItems.ToFixedList();
    }


    private FixedList<ShippingOrderItem> GetOrdersWithoutShipping(string[] orders) {

      var ordersList = new List<ShippingOrderItem>();

      foreach (var orderUID in orders) {
        var order = SalesOrder.Parse(orderUID);
        ordersList.Add(ShippingOrderItem.GetBaseShippingOrderItem(order));
      }

      return ordersList.ToFixedList();
    }


    private FixedList<OrderPackageForShipping> GetPackagedListByOrder(
            FixedList<PackagedForItem> packagedForItem) {

      var packages = new List<OrderPackageForShipping>();

      foreach (var packaging in packagedForItem) {

        var package = new OrderPackageForShipping();

        package.PackingItemUID = packaging.UID;
        package.PackageID = packaging.PackageID;
        package.PackageTypeName = packaging.PackageTypeName;
        package.TotalVolume = packaging.PackageVolume;
        package.TotalWeight = packaging.PackageWeight;

        packages.Add(package);
      }

      return packages.ToFixedList();
    }


    private void ValidateGetOrdersByShipping(string[] orders,
                    FixedList<ShippingOrderItem> ordersByShipping) {

      foreach (var order in orders) {
        var orderForShipping = ordersByShipping.FirstOrDefault(x => x.SalesOrder.UID == order);

        if (orderForShipping == null) {
          Assertion.EnsureFailed("Uno o más pedidos no pertenecen al mismo envío.");
        }
      }

    }


    internal void ValidateIfExistShippingPackages(string[] packages) {

      string failPackages = string.Empty;

      foreach (var packageUID in packages) {

        var package = PackagingEntry.Parse(packageUID);

        var shippingPackages = ShippingData.GetShippingPackagesByPackageId(package.Id);

        if (shippingPackages.Count > 0) {

          failPackages += $"{package.PackageID}. ";
        }
      }

      if (failPackages != string.Empty) {
        Assertion.EnsureFailed($"Los paquetes {failPackages} ya estan en una tarima.");
      }
    }


    internal void ValidateIfExistPackageInPallet(string[] packages, ShippingPallet pallet) {

      string failMessage = string.Empty;

      foreach (var packageUID in packages) {

        var package = Core.PackagingEntry.Parse(packageUID);

        FixedList<ShippingPackage> shippingPackages =
          ShippingData.GetShippingPackagesByPackageId(package.Id);

        if (shippingPackages.FindAll(x => x.ShippingPallet.Id == pallet.Id).Count > 0) {
          failMessage += $"El paquete {package.PackageID} ya existe en: {pallet.ShippingPalletName}. ";
        }
      }


      if (failMessage != string.Empty) {
        Assertion.EnsureFailed(failMessage);
      }

    }


    internal void ValidateOrdersStatusForParcelDelivery(FixedList<ShippingOrderItem> shippingOrderItems) {

      foreach (var item in shippingOrderItems) {

        if (item.SalesOrder.SalesOrderProcessStatus != OrderStatus.Shipping.ToString() &&
            item.SalesOrder.SalesOrderProcessStatus != OrderStatus.Delivery.ToString() &&
            item.SalesOrder.SalesOrderProcessStatus != OrderStatus.Closed.ToString()
           ) {
          Assertion.EnsureFailed("El estatus de los pedidos debe ser 'Envío' o 'Entrega'.");
        }
      }
    }


    internal void ValidateShippingByCustomer(FixedList<ShippingOrderItem> shippingOrderItems) {

      foreach (var item in shippingOrderItems) {

        var countCustomerId = shippingOrderItems.FindAll(x =>
                              x.SalesOrder.Beneficiary.Id == item.SalesOrder.Beneficiary.Id).Count;

        if (countCustomerId != shippingOrderItems.Count) {
          Assertion.EnsureFailed("Uno o más pedidos no pertenecen al mismo cliente.");
        }
      }
    }


    private void ValidateShippingMethodForOrders(FixedList<ShippingOrderItem> ordersForShipping) {

      foreach (var order in ordersForShipping) {

        if (order.SalesOrder.ShippingMethod != ShippingMethods.Paqueteria.ToString()) {

          Assertion.EnsureFailed("La forma de envío de uno o mas pedidos no es 'Paquetería'.");
        }
      }
    }


    internal void ValidateOrdersByCustomer(string shippingOrderUID, string orderUID) {

      var ordersForShipping = ShippingData.GetShippingOrderItems(shippingOrderUID);
      var order = SalesOrder.Parse(orderUID);

      if (ordersForShipping.Select(x => x.SalesOrder.Beneficiary.Id).FirstOrDefault() != order.Beneficiary.Id) {
        Assertion.EnsureFailed($"El pedidos {order.OrderNo} no pertenecen al mismo cliente.");
      }

    }


    internal ShippingActions GetActionsByShippingQueryType(
       ShippingStatus status, ShippingQueryType queryType) {

      ShippingActions shippingActions = new ShippingActions();

      if (queryType == ShippingQueryType.Shipping && status == ShippingStatus.EnCaptura) {

        shippingActions.CanEdit = true;
        shippingActions.CanDelete = true;
        shippingActions.CanCloseEdit = true;

      } else if (queryType == ShippingQueryType.Delivery && status == ShippingStatus.EnProceso) {

        shippingActions.CanPrintShippingLabel = true;
        shippingActions.CanPrintOrder = true;
        shippingActions.CanCloseShipping = true;

      }

      return shippingActions;
    }


    #endregion Private methods


  } // class ShippingHelper


} // namespace Empiria.Trade.Sales.ShippingAndHandling.Domain

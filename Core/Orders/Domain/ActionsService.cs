/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Sales Order Actions Management             Component : Domain Layer                            *
*  Assembly : Empiria.Trade.Sales.dll                    Pattern   : Partitioned Type / Information Holder   *
*  Type     : SalesOrderActions                          License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Represents a sales order transaction actions.                                                  *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using System;

namespace Empiria.Trade.Core {

  /// <summary>Represents a sales order actions service. </summary>
  public class ActionsService {

    #region Constructors and parsers

    public ActionsService() {

    }

    static public ActionsService Load() {
      return new ActionsService();
    }

    #endregion Constructors and parsers

    #region Public Properties

    public bool OnApplyEvent {
      get; private set;
    } = false;

    public bool OnAuthorizeEvent {
      get; private set;
    } = false;

    public bool OnSupplyEvent {
      get; private set;
    } = false;

    public bool OnCreateEvent {
      get; private set;
    } = false;

    #endregion Public Properties

    #region Public Methods

    public void OnCreate() => OnCreateEvent = true;

    public void OnApply() => OnApplyEvent = true;

    public void OnAuthorize() => OnAuthorizeEvent = true;

    public void OnSuppy() => OnSupplyEvent = true;

    public TransactionActions SetActions(SalesOrder salesOrder, QueryType queryType) {

      TransactionActions Actions = new TransactionActions();

      Actions.Show.OrderData = ValidateShowOrderData(queryType);
      Actions.Show.CreditData = ValidateShowCreditEdtior(queryType);
      Actions.Show.PickingData = ValidateShowPickingEditor(queryType);
      Actions.Show.PackingData = ValidateShowPackingEditor(queryType);
      Actions.Show.ShippingData = ValidateShippingEditor(queryType);
      Actions.Show.BillData = ValidateShowBillData(queryType);
      Actions.Show.SendShippingData = ValidateSendShippingEditor(queryType);


      Actions.Can.Apply = ValidateApply(queryType, salesOrder);
      Actions.Can.Update = ValidateUpdate(queryType, salesOrder);
      Actions.Can.Cancel = ValidateCancel(queryType, salesOrder);
      Actions.Can.Authorize = ValidateAuthorize(queryType, salesOrder);
      Actions.Can.Deauthorize = ValidateDeauthorize(queryType, salesOrder);
      Actions.Can.EditPicking = ValidateEditPicking(queryType, salesOrder);
      Actions.Can.EditPacking = ValidateEditPacking(queryType, salesOrder);
      Actions.Can.ClosePacking = ValidateEditClosePacking(queryType, salesOrder);
      Actions.Can.EditShipping = ValidateEditShipping(salesOrder);
      Actions.Can.SendShipping = ValidateEditSendShipping(salesOrder);
      Actions.Can.GenerateBill = ValidateCreateBillData(queryType, salesOrder);

      return Actions;
    }

    #endregion Public Methods

    #region Private Methods

    private bool ValidateApply(QueryType queryType, SalesOrder salesOrder) {

      return (salesOrder.SalesOrderProcessStatus == OrderStatus.Captured.ToString() &&
              queryType == QueryType.Sales && !OnApplyEvent) || OnCreateEvent;
    }


    private bool ValidateCancel(QueryType queryType, SalesOrder salesOrder) {

      return (salesOrder.SalesOrderProcessStatus == OrderStatus.Captured.ToString() &&
              queryType == QueryType.Sales) || OnCreateEvent;
    }


    private bool ValidateCreateBillData(QueryType queryType, SalesOrder salesOrder) {
      return queryType == QueryType.Sales;
    }


    private bool ValidateUpdate(QueryType queryType, SalesOrder salesOrder) {

      return (salesOrder.SalesOrderProcessStatus == OrderStatus.Captured.ToString() &&
              queryType == QueryType.Sales) || OnCreateEvent;
    }

    private bool ValidateAuthorize(QueryType queryType, SalesOrder salesOrder) {

      return salesOrder.SalesOrderProcessStatus == OrderStatus.Applied.ToString() &&
             queryType == QueryType.SalesAuthorization && !OnAuthorizeEvent;
    }

    private bool ValidateDeauthorize(QueryType queryType, SalesOrder salesOrder) {

      return salesOrder.SalesOrderProcessStatus == OrderStatus.Authorized.ToString() &&
             queryType == QueryType.SalesAuthorization;
    }

    private bool ValidateEditPacking(QueryType queryType, SalesOrder salesOrder) {

      if (queryType != QueryType.SalesPacking) {
        return false;
      }

      if (salesOrder.SalesOrderProcessStatus != OrderStatus.Packing.ToString() &&
          salesOrder.SalesOrderProcessStatus != OrderStatus.Authorized.ToString()) {
        return false;
      }

      if (OnSupplyEvent) {
        return false;
      }

      return true;

    }

    private bool ValidateEditPicking(QueryType queryType, SalesOrder salesOrder) {

      if (queryType != QueryType.SalesPacking) {
        return false;
      }

      if (salesOrder.SalesOrderProcessStatus != OrderStatus.Packing.ToString() &&
          salesOrder.SalesOrderProcessStatus != OrderStatus.Authorized.ToString()) {
        return false;
      }

      if (OnSupplyEvent) {
        return false;
      }

      return true;

    }

    private bool ValidateEditClosePacking(QueryType queryType, SalesOrder salesOrder) {
      
      if (queryType != QueryType.SalesPacking) {
        return false;
      }

      if (salesOrder.SalesOrderProcessStatus != OrderStatus.Packing.ToString() &&
          salesOrder.SalesOrderProcessStatus != OrderStatus.Authorized.ToString()) {
        return false;
      }

      if (OnSupplyEvent) {
        return false;
      }

      var builder = new PackagingBuilder();
      var packingOrder = builder.GetPackagingEntriesWithItemsByOrder(salesOrder.UID, salesOrder.PickingUIDTemp);

      if (packingOrder.MissingItems.Count == 0) {
        return true;
      } else {
        return false;
      }

    }

    private bool ValidateEditShipping(SalesOrder salesOrder) {
      return salesOrder.SalesOrderProcessStatus == OrderStatus.Shipping.ToString();
    }

    private bool ValidateEditSendShipping(SalesOrder salesOrder) {

      return salesOrder.SalesOrderProcessStatus == OrderStatus.Shipping.ToString();
    }



    private bool ValidateShowOrderData(QueryType queryType) {
      return queryType == QueryType.Sales || queryType == QueryType.SalesAuthorization || queryType == QueryType.SalesShipping;
    }

    private bool ValidateShowCreditEdtior(QueryType queryType) {
      return queryType == QueryType.SalesAuthorization;
    }

    private bool ValidateShowPickingEditor(QueryType queryType) {
      return queryType == QueryType.Sales || queryType == QueryType.SalesPacking;
    }

    private bool ValidateShowPackingEditor(QueryType queryType) {
      return queryType == QueryType.SalesPacking;
    }

    private bool ValidateShippingEditor(QueryType queryType) {
      return queryType == QueryType.Sales || queryType == QueryType.SalesShipping;
    }

    private bool ValidateShowBillData(QueryType queryType) {
      return queryType == QueryType.Sales;
    }

    private bool ValidateSendShippingEditor(QueryType queryType) {
      return queryType == QueryType.Sales || queryType == QueryType.SalesShipping;
    }

    #endregion Private Methods

  } // class ActionsService

} // namespace Empiria.Trade.Sales


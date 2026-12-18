/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Sales Order Management                     Component : Use cases Layer                         *
*  Assembly : Empiria.Trade.Orders.dll                   Pattern   : Use case interactor class               *
*  Type     : SalesOrderBillingUseCases                  License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Use cases used to management sales order billing.                                              *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Empiria.Billing.SATMexicoImporter;
using Empiria.Financial;
using Empiria.Services;
using Empiria.Trade.Core;

namespace Empiria.Trade.Sales.UseCases {

  /// <summary>Use cases used to management sales order billing.</summary>
  public class SalesOrderBillingUseCases : UseCase {

    #region Constructors and parsers

    public SalesOrderBillingUseCases() {
      // no-op
    }

    static public SalesOrderBillingUseCases UseCaseInteractor() {
      return UseCase.CreateInstance<SalesOrderBillingUseCases>();
    }

    #endregion Constructors and parsers


    #region Public methods

    public void CreateSalesOrderBill(string orderUID) {

      SalesOrder order = GetSalesOrder(orderUID);

      MapToBillDocument(order);
    }

    #endregion Public methods


    #region Private methods

    private SalesOrder GetSalesOrder(string orderUID) {
      SalesOrder order = SalesOrder.Parse(orderUID);

      SalesOrderUseCases.SetSalesOrderDefaultValues(order, QueryType.Sales);

      order.GetItemsAndOrderTotal();

      return order;
    }


    private void MapToBillDocument(SalesOrder order) {

      FixedList<SATBillConceptDto> _conceptos = MapToConceptosData(order.SalesOrderItems);

      var creator = new SATBillXmlCreator();
      SATBillDto bill = new SATBillDto() {
        DatosGenerales = MapToGeneralData(order),
        Emisor = MapToEmisorData(order),
        Receptor = MapToReceptorData(order),
        Conceptos = _conceptos,
        //GeneralTaxes = MapToImpuestosGeneralesData(order, _conceptos),
      };

      XmlDocument sut = creator.CreateXmlDocument(bill);
      sut.Save($@"E:\Xml_Test\{order.OrderNo}_cfdi_test.xml");
    }


    private SATBillGeneralTaxesDto MapToImpuestosGeneralesData(SalesOrder order,
                                                               FixedList<SATBillConceptDto> conceptos) {
      var impuestosGenerales = new SATBillGeneralTaxesDto();

      var tiposImpuestos = conceptos.GroupBy(x => x.Impuestos);

      foreach (var tipoImpuesto in tiposImpuestos) {
        
      }

      return impuestosGenerales;
    }


    private FixedList<SATBillConceptDto> MapToConceptosData(FixedList<SalesOrderItem> salesOrderItems) {

      List<SATBillConceptDto> billConcepts = new List<SATBillConceptDto>();

      foreach (var item in salesOrderItems) {

        var billConcept = new SATBillConceptDto() {
          ClaveProdServ = "31161727", // CREAR CATALOGO SAT
          Cantidad = item.Quantity,
          ClaveUnidad = "H87", // CREAR CATALOGO SAT
          Unidad = item.ProductUnit.Name,
          Descripcion = item.ProductEntry.Description,
          ValorUnitario = item.UnitPrice,
          Importe = item.Subtotal,
          Descuento = item.DiscountsTotal,
          NoIdentificacion = item.ProductCode,
          ObjetoImp ="02", 
          Impuestos = MapImpuestosDeConcepto(item) // TODO IDENTIFICAR TRASLADO Y RETENCION
        };

        billConcepts.Add(billConcept);
      }

      return new FixedList<SATBillConceptDto>(billConcepts);
    }

    private FixedList<SATBillTaxDto> MapImpuestosDeConcepto(SalesOrderItem item) {

      List<SATBillTaxDto> taxes = new List<SATBillTaxDto>();

      SATBillTaxDto tax = new SATBillTaxDto {
        MetodoAplicacion = Billing.BillTaxMethod.Traslado,
        Base = item.Subtotal, // base = subtotal - descuento
        Impuesto = "002",
        TipoFactor = "Tasa",
        TasaOCuota = 0.160000M,
        Importe = item.Subtotal / 0.160000M //importe = base / tasaOCuota
      };
      taxes.Add(tax);

      return new FixedList<SATBillTaxDto>(taxes);
    }

    private SATBillOrganizationDto MapToEmisorData(SalesOrder order) {

      return new SATBillOrganizationDto {
        RFC = order.Provider.Code,
        Nombre = order.Provider.Name,
        RegimenFiscal = "601", // CREAR CATALOGO SAT
      };
    }

    private SATBillOrganizationDto MapToReceptorData(SalesOrder order) {

      return new SATBillOrganizationDto {
        RFC = order.Beneficiary.Code,
        Nombre = order.Beneficiary.Name,
        RegimenFiscal = "601", // CREAR CATALOGO SAT
        DomicilioFiscal = "C.P.",
        UsoCFDI = "G01" // CREAR CATALOGO SAT
      };
    }

    private SATBillGeneralDataDto MapToGeneralData(SalesOrder order) {

      return new SATBillGeneralDataDto {
        Serie = "A",
        Folio = "12345", // CREAR CONSECUTIVO POR EMPRESA
        Moneda = order.Currency.Code,
        SubTotal = order.Subtotal,
        Total = order.Total,
        Descuento = order.Discount,
        TipoCambio = order.Currency.Code == Currency.Default.Code ? 1 : 0,
        TipoDeComprobante = "I", // CREAR CATALOGO SAT
        FormaPago = "99", // CREAR CATALOGO SAT
        MetodoPago = "PPD", // CREAR CATALOGO SAT
        CondicionesPago = "", // INGRESOS O EGRESOS, PUEDE NO APLICAR
        LugarExpedicion = "20326", //CP DE QUIEN EMITE order.Provider.Identificators
        Exportacion = "01", //CREAR CATALOGO SAT
        NoCertificado = "00001000000704351005", // SE OBTIENE CON .CER Y .KEY
        Certificado = "MIIGOTCCBCGgAwIBAgIUMDAwMDEwMDAwMDA3MDQzNTEwMDUwDQYJKoZIhvcNAQELBQAwggGVMTUwMwY", // SE OBTIENE CON .CER Y .KEY
        Sello = ""
      };
    }

    #endregion Private methods

  } // class SalesOrderBillingUseCases

} // namespace Empiria.Trade.Sales.UseCases

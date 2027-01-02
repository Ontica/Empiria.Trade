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
using System.Globalization;
using System.Linq;
using System.Text;
using System.Xml;
using Empiria.Billing;
using Empiria.Billing.SATMexicoImporter;
using Empiria.Financial;
using Empiria.Services;
using Empiria.Trade.Core;
using Org.BouncyCastle.Utilities.Encoders;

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

    public string CreateSalesOrderBill(string orderUID) {

      SalesOrder order = GetSalesOrder(orderUID);

      XmlDocument xmlDocument = MapToBillDocument(order);

      //xmlDocument.Save($@"E:\Xml_Test\{order.OrderNo}_cfdi_test.xml");

      return SATBillXmlCreator.ConvertXmlDocumentToBase64(xmlDocument);
    }

    #endregion Public methods


    #region Private methods

    private SalesOrder GetSalesOrder(string orderUID) {
      SalesOrder order = SalesOrder.Parse(orderUID);

      SalesOrderUseCases.SetSalesOrderDefaultValues(order, QueryType.Sales);

      order.GetItemsAndOrderTotal();

      return order;
    }


    private XmlDocument MapToBillDocument(SalesOrder order) {

      FixedList<SATBillConceptDto> _conceptos = MapToConceptosData(order.SalesOrderItems);

      SATBillDto bill = new SATBillDto() {
        DatosGenerales = MapToGeneralData(order),
        Emisor = MapToEmisorData(order),
        Receptor = MapToReceptorData(order),
        Conceptos = _conceptos,
        GeneralTaxes = MapToImpuestosGeneralesData(order, _conceptos),
      };

      var creator = new SATBillXmlCreator();
      
      return creator.CreateXmlDocument(bill);
    }


    private SATBillGeneralTaxesDto MapToImpuestosGeneralesData(SalesOrder order,
                                                               FixedList<SATBillConceptDto> conceptos) {
      var impuestosGenerales = new SATBillGeneralTaxesDto();

      var tiposImpuestos = conceptos.SelectMany(x => x.Impuestos).ToList();
      var traslados = tiposImpuestos.FindAll(x => x.MetodoAplicacion == Billing.BillTaxMethod.Traslado);
      var retenciones = tiposImpuestos.FindAll(x => x.MetodoAplicacion == Billing.BillTaxMethod.Retencion);

      impuestosGenerales.TotalImpuestosTrasladados = traslados.Sum(x => x.Importe);
      impuestosGenerales.TotalImpuestosRetenidos = retenciones.Sum(x => x.Importe);

      List<SATBillTaxDto> impuestos = new List<SATBillTaxDto>();

      if (impuestosGenerales.TotalImpuestosTrasladados > 0) {

        SATBillTaxDto _traslado = new SATBillTaxDto {
          Base = Math.Round(traslados.Sum(x => x.Base), 2, MidpointRounding.AwayFromZero),
          Impuesto = "002", //TODO CUAL APLICA
          TipoFactor = "Tasa", //TODO CUAL APLICA
          TasaOCuota = traslados.First().TasaOCuota,
          Importe = Math.Round(traslados.Sum(x => x.Importe), 2, MidpointRounding.AwayFromZero),
          MetodoAplicacion = BillTaxMethod.Traslado
        };
        impuestos.Add(_traslado);
      }

      if (impuestosGenerales.TotalImpuestosRetenidos > 0) {

        SATBillTaxDto _retencion = new SATBillTaxDto {
          //Base = Math.Round(retenciones.Sum(x => x.Base), 2, MidpointRounding.AwayFromZero),,
          Impuesto = "002", //TODO CUAL APLICA
          //TipoFactor = "Tasa", //TODO CUAL APLICA
          //TasaOCuota = retenciones.First().TasaOCuota,
          Importe = Math.Round(retenciones.Sum(x => x.Importe), 2, MidpointRounding.AwayFromZero),
          MetodoAplicacion = BillTaxMethod.Retencion
        };
        impuestos.Add(_retencion);
      }

      impuestosGenerales.Impuestos = impuestos.ToFixedList();

      return impuestosGenerales;
    }


    private FixedList<SATBillConceptDto> MapToConceptosData(FixedList<SalesOrderItem> salesOrderItems) {

      List<SATBillConceptDto> billConcepts = new List<SATBillConceptDto>();

      foreach (var item in salesOrderItems) {

        var billConcept = new SATBillConceptDto() {
          ClaveProdServ = item.ProductEntry.ClaveProdServSAT,
          Cantidad = item.Quantity,
          ClaveUnidad = "H87", // CREAR CATALOGO SAT
          Unidad = item.ProductUnit.Name,
          Descripcion = item.ProductEntry.Description,
          ValorUnitario = item.UnitPrice,
          Importe = item.ItemSubtotal,
          Descuento = item.DiscountsTotal,
          NoIdentificacion = item.ProductCode,
          ObjetoImp = "02",
          Impuestos = MapImpuestosDeConcepto(item) // TODO IDENTIFICAR TRASLADO Y RETENCION
        };

        billConcepts.Add(billConcept);
      }

      return new FixedList<SATBillConceptDto>(billConcepts);
    }

    private FixedList<SATBillTaxDto> MapImpuestosDeConcepto(SalesOrderItem item) {

      List<SATBillTaxDto> taxes = new List<SATBillTaxDto>();

      SATBillTaxDto tax = new SATBillTaxDto {
        MetodoAplicacion = BillTaxMethod.Traslado,
        Base = item.ItemSubtotal, // base = subtotal - descuento
        Impuesto = "002",
        TipoFactor = "Tasa",
        TasaOCuota = item.IVA,
        Importe = Math.Round(item.TaxesIVA, 2, MidpointRounding.AwayFromZero) //importe = base / tasaOCuota
      };
      taxes.Add(tax);

      return new FixedList<SATBillTaxDto>(taxes);
    }

    private SATBillOrganizationDto MapToEmisorData(SalesOrder order) {

      return new SATBillOrganizationDto {
        RFC = "EKU9003173C9",//order.Provider.Code,
        Nombre = "ESCUELA KEMPER URGATE",//order.Provider.Name,
        RegimenFiscal = "601", // CREAR CATALOGO SAT
      };
    }

    private SATBillOrganizationDto MapToReceptorData(SalesOrder order) {

      return new SATBillOrganizationDto {
        RFC = order.Beneficiary.Code,
        Nombre = order.Beneficiary.Name,
        RegimenFiscal = "626", // CREAR CATALOGO SAT
        DomicilioFiscal = "95281", //C.P.
        UsoCFDI = "G01" // CREAR CATALOGO SAT
      };
    }

    private SATBillGeneralDataDto MapToGeneralData(SalesOrder order) {

      string fechaFormato = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");

      DateTime fecha = DateTime.ParseExact(
          fechaFormato,
          "yyyy-MM-ddTHH:mm:ss",
          CultureInfo.InvariantCulture
      );

      return new SATBillGeneralDataDto {
        Serie = "A",
        Folio = "12345", // CREAR CONSECUTIVO POR EMPRESA
        Fecha = fecha,
        Moneda = order.Currency.ISOCode,
        SubTotal = order.ItemsTotal,
        Total = order.OrderTotal,
        Descuento = order.Discount,
        TipoCambio = order.Currency.Code == Currency.Default.Code ? 1 : 0,
        TipoDeComprobante = "I", // CREAR CATALOGO SAT
        FormaPago = "03", // CREAR CATALOGO SAT
        MetodoPago = "PUE", // CREAR CATALOGO SAT
        CondicionesPago = "45", // INGRESOS O EGRESOS, PUEDE NO APLICAR
        LugarExpedicion = "20326", //CP DE QUIEN EMITE order.Provider.Identificators
        Exportacion = "01", //CREAR CATALOGO SAT
        NoCertificado = "", // SE OBTIENE CON .CER Y .KEY
        Certificado = "", // SE OBTIENE CON .CER Y .KEY
        Sello = "" // SE OBTIENE CON .CER Y .KEY
      };
    }

    #endregion Private methods

  } // class SalesOrderBillingUseCases

} // namespace Empiria.Trade.Sales.UseCases

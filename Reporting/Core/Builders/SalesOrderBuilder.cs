/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Reporting Services                            Component : Reporting Services                   *
*  Assembly : Empiria.Trade.ReportingServices.dll           Pattern   : Report builder                       *
*  Type     : SaleOrderBuilder                              License   : Please read LICENSE.txt file         *
*                                                                                                            *
*  Summary  : Builds a Pdf file with a sale order.                                                           *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using Empiria.Office;
using Empiria.Storage;
using Empiria.Trade.Sales.Adapters;
using System;
using System.IO;
using System.Text;

namespace Empiria.Trade.Reporting {

  /// <summary>Builds a Pdf file with a sale order.</summary>
  internal class SalesOrderBuilder {

    private readonly FileTemplateConfig _templateConfig;
    private readonly string _htmlTemplate;

    public SalesOrderBuilder(FileTemplateConfig templateConfig) {
      Assertion.Require(templateConfig, nameof(templateConfig));

      _templateConfig = templateConfig;
      _htmlTemplate = File.ReadAllText(_templateConfig.TemplateFullPath);
    }


    internal FileDto CreateSaleOrder(SalesOrderDto order) {
      Assertion.Require(order, nameof(order));

      return CreateSalesOrders(new FixedList<SalesOrderDto>(new[] { order }), null);
    }


    internal FileDto CreateSalesOrders(FixedList<SalesOrderDto> orders, string shippingNumber) {
      Assertion.Require(orders, nameof(orders));

      string html = BuildDocumentHtml(orders);
      string filename = GetPdfFileName(orders, shippingNumber);
      SaveHtmlAsPdf(html, filename, shippingNumber);

      return ToFileDto(filename, shippingNumber);
    }

    #region Builders

    private string BuildDocumentHtml(FixedList<SalesOrderDto> orders) {
      var html = new StringBuilder();

      foreach (SalesOrderDto order in orders) {
        html.Append(BuildHtml(order));
      }

      return ReplaceOrderTemplate(html);
    }


    private string BuildHtml(SalesOrderDto order) {
      StringBuilder html = new StringBuilder(GetOrderTemplate());

      html = BuildHeader(html, order.OrderData);
      html = BuildEntries(html, order.Items);
      html = BuildTotals(html, order.OrderData);

      return html.ToString();
    }


    private StringBuilder BuildHeader(StringBuilder html, OrderDataDto order) {
      const string GENERIC_RFC = "XAXX010101000";
      const string DEFAULT_ADDRESS= "Av. Siglo XXI No. 7801 Pob. Los Negritos, C.P. 20310 Aguascalientes, Ags. México";

      html.Replace("{{SYSTEM.DATETIME}}", $"Impresión: {DateTime.Now.ToString("dd/MMM/yyyy HH:mm")}");
      html.Replace("{{REPORT.TITLE}}", _templateConfig.Title.ToUpper());

      html.Replace("{{ORDER_NO}}", order.OrderNumber);
      html.Replace("{{ORDER_TIME}}", order.OrderTime.ToString("dd/MMM/yyyy"));
      html.Replace("{{STATUS}}", order.StatusName);

      html.Replace("{{SUPPLIER.NAME}}", order.Supplier.Name.ToUpper());
      html.Replace("{{SUPPLIER.CODE}}", GENERIC_RFC);
      html.Replace("{{SUPPLIER.ADDRESS}}", DEFAULT_ADDRESS.ToUpper());

      html.Replace("{{CUSTUMER.ID}}", order.Customer.Name);
      html.Replace("{{CUSTUMER.NAME}}", order.Customer.Name);
      html.Replace("{{CUSTUMER.CODE}}", GENERIC_RFC);
      html.Replace("{{CUSTOMER.CONTACT}}", $"{order.CustomerContact.Name} ({order.CustomerContact.Phone})");
      html.Replace("{{CUSTUMER.ADDRESS}}", $"{order.CustomerAddress.Name} - {order.CustomerAddress.Description}");

      html.Replace("{{SALES_AGENT}}", order.SalesAgent.Name);
      html.Replace("{{SHIPPING_METHOD}}", order.ShippingMethod.ToString());
      html.Replace("{{PAYMENT_CONDITIONS}}", order.PaymentConditions);
      html.Replace("{{PARCEL_SUPPLIER}}", order.ParcelSupplier.Name == "-1" ? "-" : order.ParcelSupplier.Name);

      return html;
    }


    private StringBuilder BuildEntries(StringBuilder html, FixedList<SalesOrderItemDto> entries) {
      string TEMPLATE = GetEntriesTemplate();

      var entriesHtml = new StringBuilder();

      foreach (var entry in entries) {
        var entryHtml = new StringBuilder(TEMPLATE.Replace("{{ENTRY.PRODUCT_CODE}}", entry.Product.ProductCode));

        entryHtml.Replace("{{ENTRY.PRODUCT_PRESENTATION}}", entry.Presentation.Description);
        entryHtml.Replace("{{ENTRY.PRODUCT_DESCRIPTION}}", entry.Product.Description);
        entryHtml.Replace("{{ENTRY.QUANTITY}}", entry.Quantity.ToString("N0"));
        entryHtml.Replace("{{ENTRY.UNIT_PRICE}}", entry.UnitPrice.ToString("N2"));
        entryHtml.Replace("{{ENTRY.SALES_PRICE}}", entry.SalesPrice.ToString("N2"));
        entryHtml.Replace("{{ENTRY.DISCOUNT_POLICY}}", entry.DiscountPolicy == "" ? "-" : entry.DiscountPolicy);
        entryHtml.Replace("{{ENTRY.DISCOUNT_1}}", entry.Discount1.ToString("N2"));
        entryHtml.Replace("{{ENTRY.DISCOUNT_2}}", entry.Discount2.ToString("N2"));
        entryHtml.Replace("{{ENTRY.SUBTOTAL}}", entry.Subtotal.ToString("N2"));

        entriesHtml.Append(entryHtml);
      }

      return ReplaceEntriesTemplate(html, entriesHtml);
    }


    private StringBuilder BuildTotals(StringBuilder html, OrderDataDto order) {
      html.Replace("{{TOTALS.TOTALS.TEXT}}", $"{EmpiriaSpeech.SpeechMoney(order.OrderTotal)}");

      html.Replace("{{TOTALS.ITEMS}}", order.ItemsTotal.ToString("N2"));
      html.Replace("{{TOTALS.SHIPMENT}}", order.Shipment.ToString("N2"));
      html.Replace("{{TOTALS.TAXES}}", order.Taxes.ToString("N2"));
      html.Replace("{{TOTALS.ORDER}}", order.OrderTotal.ToString("N2"));

      html.Replace("{{NOTES}}", order.Notes);

      return html;
    }


    private string ReplaceOrderTemplate(StringBuilder ordersHtml) {
      int startIndex = _htmlTemplate.IndexOf("{{ORDER.TEMPLATE.START}}");
      int endIndex = _htmlTemplate.IndexOf("{{ORDER.TEMPLATE.END}}");

      var documentHtml = new StringBuilder(_htmlTemplate);

      documentHtml.Remove(startIndex, endIndex - startIndex);
      documentHtml.Replace("{{ORDER.TEMPLATE.END}}", ordersHtml.ToString());

      return documentHtml.ToString();
    }


    private string GetOrderTemplate() {
      int startIndex = _htmlTemplate.IndexOf("{{ORDER.TEMPLATE.START}}");
      int endIndex = _htmlTemplate.IndexOf("{{ORDER.TEMPLATE.END}}");

      var template = _htmlTemplate.Substring(startIndex, endIndex - startIndex);

      return template.Replace("{{ORDER.TEMPLATE.START}}", string.Empty);
    }


    private string GetEntriesTemplate() {
      int startIndex = _htmlTemplate.IndexOf("{{ORDER_ENTRY.TEMPLATE.START}}");
      int endIndex = _htmlTemplate.IndexOf("{{ORDER_ENTRY.TEMPLATE.END}}");

      var template = _htmlTemplate.Substring(startIndex, endIndex - startIndex);

      return template.Replace("{{ORDER_ENTRY.TEMPLATE.START}}", string.Empty);
    }


    private StringBuilder ReplaceEntriesTemplate(StringBuilder html, 
                                                 StringBuilder entriesHtml) {
      int startIndex = html.ToString().IndexOf("{{ORDER_ENTRY.TEMPLATE.START}}");
      int endIndex = html.ToString().IndexOf("{{ORDER_ENTRY.TEMPLATE.END}}");

      html.Remove(startIndex, endIndex - startIndex);

      return html.Replace("{{ORDER_ENTRY.TEMPLATE.END}}", entriesHtml.ToString());
    }

    #endregion Builders

    #region Helpers

    private string GetFileName(string filename, string shippingNumber) {
      if (shippingNumber != null)
      {
        return Path.Combine(FileTemplateConfig.GenerationStoragePath + "/sales.shipping/", filename);
      }

      return Path.Combine(FileTemplateConfig.GenerationStoragePath + "/sales.orders/", filename);
    }


    private string GetPdfFileName(FixedList<SalesOrderDto> orders, string shippingNumber) {
      string fileNamePart = shippingNumber;

      if (String.IsNullOrWhiteSpace(fileNamePart)) {
        fileNamePart = orders.Count > 0 ? orders[0].OrderData.OrderNumber : "sin-pedidos";
      }

      return $"comprobante.pedidos.{fileNamePart}.{DateTime.Now.ToString("yyyy.MM.dd-HH.mm.ss")}.pdf";
    }


    private void SaveHtmlAsPdf(string html, string filename, string shippingNumber) {
      string fullpath = GetFileName(filename, shippingNumber);

      var pdfConverter = new HtmlToPdfConverter();

      var options = new PdfConverterOptions {
        BaseUri = FileTemplateConfig.TemplatesStoragePath,
      };

      pdfConverter.Convert(html, fullpath, options);
    }


    private FileDto ToFileDto(string filename, string shippingNumber) {
      if (shippingNumber != null)
      {
        return new FileDto(FileType.Pdf, FileTemplateConfig.GeneratedFilesBaseUrl + "/sales.shipping/" + filename);
      }

      return new FileDto(FileType.Pdf, FileTemplateConfig.GeneratedFilesBaseUrl + "/sales.orders/" + filename);
    }

    #endregion Helpers

  } // class SaleOrderBuilder

} // namespace Empiria.Trade.Reporting

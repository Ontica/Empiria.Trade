/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Reporting Services                            Component : Reporting Services                   *
*  Assembly : Empiria.Trade.ReportingServices.dll           Pattern   : Report builder                       *
*  Type     : ShippingLabelsBuilder                         License   : Please read LICENSE.txt file         *
*                                                                                                            *
*  Summary  : Builds a Pdf file with shipping labels.                                                        *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/

using Empiria.Office;
using Empiria.Storage;
using Empiria.Trade.Core;
using Empiria.Trade.Sales.ShippingAndHandling.Adapters;
using System;
using System.IO;
using System.Linq;
using System.Text;

namespace Empiria.Trade.Reporting {

  /// <summary>Builds a Pdf file with shipping labels.</summary>
  internal class ShippingLabelsBuilder {

    private readonly FileTemplateConfig _templateConfig;
    private readonly string _htmlTemplate;

    public ShippingLabelsBuilder(FileTemplateConfig templateConfig) {
      Assertion.Require(templateConfig, nameof(templateConfig));

      _templateConfig = templateConfig;
      _htmlTemplate = File.ReadAllText(_templateConfig.TemplateFullPath);
    }


    internal FileDto CreateShippingLabels(ShippingDto shipping) {
      Assertion.Require(shipping, nameof(shipping));

      string html = BuildDocumentHtml(shipping);
      string filename = GetPdfFileName(shipping.ShippingData.DeliveryNumber);
      SaveHtmlAsPdf(html, filename);

      return ToFileDto(filename);
    }

    #region Builders

    private string BuildDocumentHtml(ShippingDto shipping) {
      var packageHtml = new StringBuilder();
      var palletHtml = new StringBuilder();
      string packageTemplate = GetPackageTemplate();

      var pallets = shipping.ShippingPalletsWithPackages.ToArray();

      if (pallets.Length > 0) {
        string palletTemplate = GetPalletTemplate();

        for (int palletIndex = 0; palletIndex < pallets.Length; palletIndex++) {
          var packages = pallets[palletIndex].Packages.ToArray();
          string palletId = $"{palletIndex + 1}/{pallets.Length}";

          for (int packageIndex = 0; packageIndex < packages.Length; packageIndex++) {
            string packageId = $"{packageIndex + 1}/{packages.Length}";

            packageHtml.Append(BuildPackageHtml(packageTemplate, shipping, packageId, $"{palletIndex + 1}"));
          }

          palletHtml.Append(BuildPalletHtml(palletTemplate, shipping, palletId, packages.Length.ToString()));
        }

      } else {
        var packages = shipping.OrdersForShipping.SelectMany(order => order.Packages).ToArray();

        for (int packageIndex = 0; packageIndex < packages.Length; packageIndex++) {
          string packageId = $"{packageIndex + 1}/{packages.Length}";

          packageHtml.Append(BuildPackageHtml(packageTemplate, shipping, packageId));
        }
      }

      string documentHtml = ReplacePackageTemplate(packageHtml);

      if (pallets.Length > 0) {
        documentHtml = ReplacePalletTemplate(palletHtml, documentHtml);
      } else {
        documentHtml = RemovePalletTemplate(documentHtml);
      }

      return documentHtml;
    }

    private string BuildPalletHtml(string template, ShippingDto shipping,
                                   string palletId, string packageTotal) {
      var html = new StringBuilder(template);

      html = BuildHeader(html, shipping);
      html.Replace("{{PALLET.PALLET_NO}}", palletId);
      html.Replace("{{PALLET.PACKAGES}}", packageTotal);
      html.Replace("{{PALLET.BUNDLES}}", "0");
      html.Replace("{{PALLET.SACKS}}", "0");
      html.Replace("{{PALLET.CONTENT}}", "Por definir");

      var barcode = $"{shipping.ShippingData.DeliveryNumber}-T{palletId}";
      
      //var barcodeFileName = GetBarcodeFileName(barcode);
      //SaveBarcode(barcode, barcodeFileName);
      //var barcodeFile = BarcodeToFileDto(barcodeFileName);

      html.Replace("{{BARCODE.IMAGE}}", "http://192.168.1.209/trade.output.files/shipping.barcode/demo.png");
      html.Replace("{{BARCODE.VALUE}}", barcode);

      return html.ToString();
    }

    private string BuildPackageHtml(string template, ShippingDto shipping,
                                    string packageId,
                                    string packagePalletId = "") {
      var html = new StringBuilder(template);

      html = BuildHeader(html, shipping);
      html.Replace("{{PACKAGE_NO}}", packageId);
      html.Replace("{{PACKAGE_PALLET}}", packagePalletId != null ? "Tarima " + packagePalletId : "");

      var packageName = packagePalletId != null ? $"T{packagePalletId}-P{packageId}" : $"P{packageId}";

      var barcode = $"{shipping.ShippingData.DeliveryNumber}-{packageName}";
      
      //var barcodeFileName = GetBarcodeFileName(barcode);
      //SaveBarcode(barcode, barcodeFileName);
      //var barcodeFile = BarcodeToFileDto(barcodeFileName);

      html.Replace("{{BARCODE.IMAGE}}", "http://192.168.1.209/trade.output.files/shipping.barcode/demo.png");
      html.Replace("{{BARCODE.VALUE}}", barcode);

      return html.ToString();
    }

    private StringBuilder BuildHeader(StringBuilder html, ShippingDto shipping) {
      const string SUPPLIER = "SUJETSA";
      const string GENERIC_RFC = "XAXX010101000";
      const string DEFAULT_ADDRESS = "Av. Siglo XXI No. 7801 Pob. Los Negritos, C.P. 20310 Aguascalientes, Ags. México";

      var orderNumbers = string.Join(", ", shipping.OrdersForShipping.Select(o => o.OrderNumber));

      html.Replace("{{SYSTEM.DATETIME}}", $"Impresión: {DateTime.Now.ToString("dd/MMM/yyyy HH:mm")}");

      html.Replace("{{SUPPLIER.NAME}}", SUPPLIER);
      html.Replace("{{SUPPLIER.CODE}}", GENERIC_RFC);
      html.Replace("{{SUPPLIER.ADDRESS}}", DEFAULT_ADDRESS.ToUpper());

      html.Replace("{{CUSTUMER.ID}}", shipping.ShippingData.CustomerCode);
      html.Replace("{{CUSTUMER.NAME}}", shipping.ShippingData.Customer.Name);
      html.Replace("{{CUSTUMER.CODE}}", shipping.ShippingData.TaxID);
      html.Replace("{{CUSTUMER.ADDRESS}}", shipping.ShippingData.CustomerAddress);
      html.Replace("{{CUSTOMER.CONTACT}}", shipping.ShippingData.CustomerContact);

      html.Replace("{{DELIVERY_NO}}", shipping.ShippingData.DeliveryNumber);
      html.Replace("{{SHIPPING_METHOD}}", shipping.ShippingData.ShippingMethod == ShippingMethods.Paqueteria ? "Paquetería" : shipping.ShippingData.ShippingMethod.ToString());
      html.Replace("{{PARCEL_SUPPLIER}}", shipping.ShippingData.ParcelSupplier.Name != null ? " - " + shipping.ShippingData.ParcelSupplier.Name : "");
      html.Replace("{{SHIPMENT.ORDERS}}", orderNumbers);

      return html;
    }

    private string ReplacePackageTemplate(StringBuilder packagesHtml) {
      int startIndex = _htmlTemplate.IndexOf("{{PACKAGE.TEMPLATE.START}}");
      int endIndex = _htmlTemplate.IndexOf("{{PACKAGE.TEMPLATE.END}}");

      var documentHtml = new StringBuilder(_htmlTemplate);

      documentHtml.Remove(startIndex, endIndex - startIndex);
      documentHtml.Replace("{{PACKAGE.TEMPLATE.END}}", packagesHtml.ToString());

      return documentHtml.ToString();
    }

    private string GetPackageTemplate() {
      int startIndex = _htmlTemplate.IndexOf("{{PACKAGE.TEMPLATE.START}}");
      int endIndex = _htmlTemplate.IndexOf("{{PACKAGE.TEMPLATE.END}}");

      var template = _htmlTemplate.Substring(startIndex, endIndex - startIndex);

      return template.Replace("{{PACKAGE.TEMPLATE.START}}", string.Empty);
    }


    private string ReplacePalletTemplate(StringBuilder palletsHtml, string sourceHtml) {
      int startIndex = sourceHtml.IndexOf("{{PALLET.TEMPLATE.START}}");
      int endIndex = sourceHtml.IndexOf("{{PALLET.TEMPLATE.END}}");

      var documentHtml = new StringBuilder(sourceHtml);

      documentHtml.Remove(startIndex, endIndex - startIndex);
      documentHtml.Replace("{{PALLET.TEMPLATE.END}}", palletsHtml.ToString());

      return documentHtml.ToString();
    }


    private string RemovePalletTemplate(string sourceHtml) {
      int startIndex = sourceHtml.IndexOf("{{PALLET.TEMPLATE.START}}");
      int endIndex = sourceHtml.IndexOf("{{PALLET.TEMPLATE.END}}");

      if (startIndex < 0 || endIndex < 0) {
        return sourceHtml;
      }

      var documentHtml = new StringBuilder(sourceHtml);

      documentHtml.Remove(startIndex, endIndex - startIndex);
      documentHtml.Replace("{{PALLET.TEMPLATE.END}}", string.Empty);

      return documentHtml.ToString();
    }


    private string GetPalletTemplate() {
      int startIndex = _htmlTemplate.IndexOf("{{PALLET.TEMPLATE.START}}");
      int endIndex = _htmlTemplate.IndexOf("{{PALLET.TEMPLATE.END}}");

      var template = _htmlTemplate.Substring(startIndex, endIndex - startIndex);

      return template.Replace("{{PALLET.TEMPLATE.START}}", string.Empty);
    }

    #endregion Builders

    #region Helpers

    private string GetFileName(string filename) {
      return Path.Combine(FileTemplateConfig.GenerationStoragePath + "/shipping.labels/", filename);
    }


    private string GetPdfFileName(string deliveryNumber) {
      return $"embarque.etiquetas.{deliveryNumber}.{DateTime.Now.ToString("yyyy.MM.dd-HH.mm.ss")}.pdf";
    }


    private void SaveHtmlAsPdf(string html, string filename) {
      string fullpath = GetFileName(filename);

      var pdfConverter = new HtmlToPdfConverter();

      var options = new PdfConverterOptions {
        BaseUri = FileTemplateConfig.TemplatesStoragePath,
        Label = true,
      };

      pdfConverter.Convert(html, fullpath, options);
    }


    private FileDto ToFileDto(string filename) {
      return new FileDto(FileType.Pdf, FileTemplateConfig.GeneratedFilesBaseUrl + "/shipping.labels/" + filename);
    }


    private string GetBarcodeFileName(string contentId)
    {
      return $"embarque.barcode.{contentId}.{DateTime.Now.ToString("yyyy.MM.dd-HH.mm.ss")}.png";
    }


   private void SaveBarcode(string contentId, string filename) {
     BarCodeBuilder.GenerarBarcode128(contentId, FileTemplateConfig.GeneratedFilesBaseUrl + "/shipping.barcode/" + filename);
   }


    private FileDto BarcodeToFileDto(string filename) {
      return new FileDto(FileType.Unknown, FileTemplateConfig.GeneratedFilesBaseUrl + "/shipping.barcode/" + filename);
    }

    #endregion Helpers

    } // class ShippingLabelsBuilder

} // namespace Empiria.Trade.Reporting

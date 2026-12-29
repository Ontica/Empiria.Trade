/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Trade Management                           Component : Domain Layer                            *
*  Assembly : Empiria.Trade.Core.dll                     Pattern   : Partitioned Type / Information Holder   *
*  Type     : BarCodeBuilder                             License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Generate bar code from given data.                                                             *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using C1.Win.C1BarCode;

namespace Empiria.Trade.Core {

  /// <summary></summary>
  public class BarCodeBuilder {

    #region Public methods

    static public void GenerarBarcode128(string codigo, string rutaSalida) {

      C1BarCode barcode = GenerarBarcodes(codigo);

      using (Bitmap bmp = new Bitmap(barcode.Width, barcode.Height)) {

        barcode.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
        bmp.Save(rutaSalida, ImageFormat.Png);
      }
    }


    static public void GenerarBarcodeImagen(string codigo, string rutaSalida) {

      C1BarCode barcode = GenerarBarcodes(codigo);

      Directory.CreateDirectory(Path.GetDirectoryName(rutaSalida)); // Asegura que la carpeta exista

      using (MemoryStream ms = new MemoryStream()) {
        barcode.Image.Save(ms, ImageFormat.Png);
        File.WriteAllBytes(rutaSalida, ms.ToArray());
      }
    }


    static public byte[] GetBarCodeBytes(string codigo) {

      C1BarCode barcode = GenerarBarcodes(codigo);

      using (MemoryStream ms = new MemoryStream()) {
        barcode.Image.Save(ms, ImageFormat.Png);
        return ms.ToArray();
      }
      
    }

    #endregion Public methods


    #region Private methods

    static private C1BarCode GenerarBarcodes(string codigo) {

      C1BarCode barcode = new C1BarCode();

      barcode.CodeType = CodeTypeEnum.Code128;
      barcode.Text = codigo;
      barcode.ShowText = false;
      barcode.Size = new Size(455, 100);
      barcode.BarHeight = 80;
      barcode.Name = $"test-{EmpiriaString.BuildRandomString(10).ToUpperInvariant()}";
      barcode.CreateControl();

      return barcode;

    }

    #endregion Private methods

  } // class BarCodeBuilder

} // namespace Empiria.Trade.Core

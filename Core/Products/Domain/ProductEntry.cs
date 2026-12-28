/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Product Management                         Component : Domain Layer                            *
*  Assembly : Empiria.Trade.Products.dll                 Pattern   : Partitioned Type / Information Holder   *
*  Type     : ProductEntry                               License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Represents a product.                                                                          *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System;
using System.Collections.Generic;
using System.Linq;
using Empiria.Locations;
using Empiria.Ontology;
using Empiria.Parties;
using Empiria.Products;
using Empiria.Trade.Core;
using Empiria.Trade.Products.Data;

namespace Empiria.Trade.Products {

  /// <summary>Represents a product.</summary>
  [PartitionedType(typeof(ProductType))]
  public class ProductEntry : Product {

    private Lazy<FixedList<ProductEntry>> _presentations;

    #region Constructors and parsers

    protected ProductEntry(ProductType productType) : base(productType) {
      // Required by Empiria Framework for all partitioned types.
    }

    internal ProductEntry(ProductType productType, ProductFields data) : base(productType) {
      LoadData(data);
    }

    static public ProductEntry ParseId(int id) => ParseId<ProductEntry>(id);

    static public ProductEntry ParseUID(string uid) => ParseKey<ProductEntry>(uid);


    protected override void OnLoad() {

      _presentations = new Lazy<FixedList<ProductEntry>>(() => ProductDataService.GetProductsPresentations(this));
    }

    #endregion Constructors and parsers

    #region Properties

    [DataField("BASE_PRODUCT_ID")]
    internal int BaseProductId {
      get; private set;
    }


    public ProductEntry BaseProduct {
      get {
        return ParseId(BaseProductId);
      }
    }


    [DataField("VENDOR_ID")]
    public Party Vendor {
      get; private set;
    }


    internal FixedList<Location> Locations {
      get; set;
    }


    public decimal Stock {
      get; set;
    }


    internal string VendorProductUID {
      get {
        return this.UID;
      }
    }


    internal ProductPresentation ProductPresentation {
      get; private set;
    }


    public FixedList<ProductEntry> Presentations {
      get {
        return _presentations.Value;
      }
    }


    public FixedList<ProductPrices> ProductPrices {
      get {
        return ProductDataService.GetProductPrices(this.Id);
      }
    }


    public string Descripcion_Ing {
      get {
        return Attributes.Get("Descripcion_Ing", string.Empty);
      }
      private set {
        Attributes.SetIfValue("Descripcion_Ing", value);
      }
    }


    public string Diametro {
      get {
        return Attributes.Get("Diametro", string.Empty);
      }
    }


    public string Largo {
      get {
        return Attributes.Get("Largo", string.Empty);
      }
      private set {
        Attributes.SetIfValue("Largo", value);
      }
    }


    public string Hilos {
      get {
        return Attributes.Get("Hilos", string.Empty);
      }
      private set {
        Attributes.SetIfValue("Hilos", value);
      }
    }


    public decimal Peso {
      get {
        return Attributes.Get<decimal>("Peso", 0);
      }
      private set {
        Attributes.SetIfValue("Peso", value);
      }
    }


    public string Color {
      get {
        return Attributes.Get("Color", string.Empty);
      }
      private set {
        Attributes.SetIfValue("Color", value);
      }
    }


    public string FragileProduct {
      get {
        return ExtensionData.Get("fragileProduct", string.Empty);
      }
      private set {
        ExtensionData.SetIfValue("fragileProduct", value);
      }
    }


    public decimal PackingSmallBag {
      get {
        return ExtensionData.Get<decimal>("packingSmallBag", 1);
      }
      private set {
        ExtensionData.SetIfValue("packingSmallBag", value);
      }
    }


    public decimal PackagingSize {
      get {
        return ExtensionData.Get<decimal>("packagingSize", 1);
      }
      private set {
        ExtensionData.SetIfValue("packagingSize", value);
      }
    }


    public string ClaveProdServSAT {
      get {
        return ExtensionData.Get("ClaveProdServSAT", string.Empty);
      }
      private set {
        ExtensionData.SetIfValue("ClaveProdServSAT", value);
      }
    }


    public FixedList<Attributes> ProductAttributes {
      get {
        return GetProductAttributes();
      }
    }


    internal bool IsBaseProduct {
      get; set;
    }


    internal decimal PriceList1 {
      get; private set;
    }


    internal decimal PriceList2 {
      get; private set;
    }


    internal decimal PriceList3 {
      get; private set;
    }


    internal decimal PriceList4 {
      get; private set;
    }


    internal decimal PriceList5 {
      get; private set;
    }


    internal decimal PriceList6 {
      get; private set;
    }


    internal decimal PriceList7 {
      get; private set;
    }


    internal decimal PriceList8 {
      get; private set;
    }


    internal decimal PriceList9 {
      get; private set;
    }


    internal decimal PriceList10 {
      get; private set;
    }


    internal decimal PriceList {
      get; set;
    }


    public string ProductImageUrl => $"http://apps.sujetsa.com.mx:8080/imagenes-productos/{this.InternalCode}.jpg";

    #endregion Properties

    #region Methods

    private void LoadData(ProductFields data) {
      throw new NotImplementedException();
    }


    private FixedList<Attributes> GetProductAttributes() {

      List<Attributes> attrs = new List<Attributes>();

      if (this.Diametro != string.Empty) {

        attrs.Add(new Attributes {
          Name = "Diametro",
          Value = this.Diametro
        });
      }

      if (this.Largo != string.Empty) {

        attrs.Add(new Attributes {
          Name = "Largo",
          Value = this.Largo
        });
      }

      if (this.Hilos != string.Empty) {

        attrs.Add(new Attributes {
          Name = "Hilos",
          Value = this.Hilos
        });
      }

      if (this.Peso > 0) {

        attrs.Add(new Attributes {
          Name = "Peso",
          Value = this.Peso.ToString()
        });
      }

      if (this.Color != string.Empty) {

        attrs.Add(new Attributes {
          Name = "Color",
          Value = this.Color.ToString()
        });
      }

      return attrs.ToFixedList();
    }



    internal ProductPrices GetProductPrice(int priceListNo) {

      var priceList3 = ProductPrices.Find(a => a.PriceType.Name == "Lista Precios 3") ?? new ProductPrices();

      switch (priceListNo) {
        case 1:
          if (ProductPrices.Find(a => a.PriceType.Name == "Lista Precios 1") == null) {
            return priceList3;
          }
          return ProductPrices.Find(a => a.PriceType.Id == -25676);
        case 2:
          if (ProductPrices.Find(a => a.PriceType.Name == "Lista Precios 2") == null) {
            return priceList3;
          }
          return ProductPrices.Find(a => a.PriceType.Id == -25677);
        case 3:
          return priceList3;
        case 4:
          return priceList3;
        case 5:
          if (ProductPrices.Find(a => a.PriceType.Name == "Lista Precios 5") == null) {
            return priceList3;
          }
          return ProductPrices.Find(a => a.PriceType.Id == -25679);
        case 6:
          return priceList3;
        case 7:
          if (ProductPrices.Find(a => a.PriceType.Name == "Lista Precios 7") == null) {
            return priceList3;
          }
          return ProductPrices.Find(a => a.PriceType.Id == -25680);
        default:
          return priceList3;
      }
    }


    public decimal GetPackingSmallBagStockByInventoryUnit(decimal stockByProductUnit,
                                       ProductUnit productUnit) {
      var bag = this.PackagingSize; // unidades por caja
      var smallBag = this.PackingSmallBag; //unidades por empaque
      var quantity = stockByProductUnit;

      if (productUnit.Name == "Caja" || productUnit.Name == "Kilogramo") {

        if (bag == smallBag) {
          
          return quantity;

        } else {
          var cantidadEmpaques = Math.Truncate(bag * quantity / smallBag);

          var unidadBase = bag * quantity - (cantidadEmpaques * smallBag);

          return cantidadEmpaques;
        }
      }

      if (productUnit.Name == "Pieza") {

        var cantidadEmpaques = Math.Truncate(quantity / smallBag);
        var unidadBase = quantity - (cantidadEmpaques * smallBag);

        return cantidadEmpaques;

      } else {

        return quantity;
      }
    }


    internal decimal GetPackingSmallBagStockByLocation(InventoryStockEntry inventoryEntryStock,
                                                       ProductUnit inventoryUnit) {
      var bag = this.PackagingSize;
      var smallBag = this.PackingSmallBag;
      var quantity = inventoryEntryStock.Stock;

      if (inventoryUnit.Name == "Caja" || inventoryUnit.Name == "Kilogramo") {

        if (bag == smallBag) {

          return quantity;

        } else {
          var cantidadEmpaques = Math.Truncate(bag * quantity / smallBag);

          var unidadBase = bag * quantity - (cantidadEmpaques * smallBag);

          return cantidadEmpaques;
        }
      }

      if (inventoryUnit.Name == "Pieza") {

        var cantidadEmpaques = Math.Truncate(quantity / smallBag);
        var unidadBase = quantity - (cantidadEmpaques * smallBag);

        return cantidadEmpaques;

      } else {

        return quantity;
      }
    }

    #endregion Methods

  }  // class Product

}  // namespace Empiria.Trade.Products

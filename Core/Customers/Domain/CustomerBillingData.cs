/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Party Management                           Component : Domain Layer                            *
*  Assembly : Empiria.Trade.Core.dll                     Pattern   : Partitioned Type / Information Holder   *
*  Type     : PartyContact                               License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Represents a contact for customers.                                                            *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System;
using System.Linq;
using Empiria.Billing;
using Empiria.Parties;
using Empiria.Payments;
using Empiria.StateEnums;
using Empiria.Trade.Core.Data;

namespace Empiria.Trade.Core {

  /// <summary>class CustomerBillingData</summary>
  internal class CustomerBillingData : BaseObject {

    #region Constructors and parsers

    public CustomerBillingData() {
      //no-op
    }

    public static CustomerBillingData Parse(int id) => BaseObject.ParseId<CustomerBillingData>(id);

    public static CustomerBillingData Parse(string uid) => BaseObject.ParseKey<CustomerBillingData>(uid);

    public static CustomerBillingData Empty => BaseObject.ParseEmpty<CustomerBillingData>();


    #endregion Constructors and parsers


    #region Properties

    [DataField("Party_Id")]
    public Party Customer {
      get; private set;
    }


    [DataField("RFC")]
    public string RFC {
      get; private set;
    }


    [DataField("Customer_Name")]
    public string NombreRazonSocial {
      get; private set;
    }


    [DataField("Postal_Code")]
    public string CodigoPostalFiscal {
      get; private set;
    }


    [DataField("Email")]
    public string Email {
      get; private set;
    }


    [DataField("Tax_Regime_Id")]
    public BillTaxRegime RegimenFiscal {
      get; private set;
    }


    [DataField("CFDI_Usage_Id")]
    public BillCFDIUsage CFDIUsage {
      get; private set;
    }


    [DataField("Payment_Method_Id")]
    public PaymentMethod PaymentMethod {
      get; private set;
    }


    [DataField("Payment_Form_Id")]
    public BillPaymentForm PaymentForm {
      get; private set;
    }


    [DataField("Party_Billing_Status", Default = EntityStatus.Active)]
    public EntityStatus Status {
      get; private set;
    }

    #endregion Properties


    #region Public methods

    protected override void OnSave() {
      
    }


    static internal CustomerBillingData GetBillingData(int customerId) {

      return CustomerContactData.GetCustomerBillingData(customerId).FirstOrDefault();
    }

    #endregion

  }// class CustomerBillingData

} //namespace Empiria.Trade.Core

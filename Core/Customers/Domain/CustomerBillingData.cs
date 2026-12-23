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
using Empiria.Parties;
using Empiria.StateEnums;

namespace Empiria.Trade.Core {

  /// <summary>class CustomerBillingData</summary>
  internal class CustomerBillingData {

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
    public string RegimenFiscal {
      get; private set;
    }


    [DataField("CFDI_Usage_Id")]
    public string CFDIUsage {
      get; private set;
    }


    [DataField("Payment_Method_Id")]
    public string PaymentMethod {
      get; private set;
    }


    [DataField("Payment_Form_Id")]
    public string PaymentForm {
      get; private set;
    }


    [DataField("Party_Billing_Status", Default = EntityStatus.Active)]
    public EntityStatus Status {
      get; private set;
    }

  }// class CustomerBillingData

} //namespace Empiria.Trade.Core

/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Core Management                            Component : Interface adapters                      *
*  Assembly : Empiria.Trade.Core.dll                     Pattern   : Data Transfer Object                    *
*  Type     : CustomerAddressDto                         License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Output DTO used to return customer billing data entries.                                       *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System;

namespace Empiria.Trade.Core.Adapters {

  /// <summary>Output DTO used to return customer billing data entries.</summary>
  public class CustomerBillingDataDto {

    public string RFC {
      get; set;
    }


    public string NombreRazonSocial {
      get; set;
    }


    public string CodigoPostalFiscal {
      get; set;
    }


    public string RegimenFiscal {
      get; set;
    }


    public string UsoCFDI {
      get; set;
    }


    public string MetodoPago {
      get; set;
    }


    public string FormaPago {
      get; set;
    }


    public string Email {
      get; set;
    }

  } // class CustomerBillingDataDto


  /// <summary>Input fields DTO used to create and update customer billing data.</summary>
  public class CustomerBillFields : CustomerBillingDataDto {


  } // class CustomerBillFields

} // namespace Empiria.Trade.Core.Adapters

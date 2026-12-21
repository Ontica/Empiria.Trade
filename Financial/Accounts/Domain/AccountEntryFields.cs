/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Account Entries Management                 Component : Interface adapters                      *
*  Assembly : Empiria.Trade.Financial                    Pattern   : Information Holder                      *
*  Type     : AccountEntryFields                       License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Input DTO for Account Entries.                                                  *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System;

namespace Empiria.Trade.Financial {
  /// Input DTO for Account Entries.
  public class AccountEntryFields {

    public int TypeID {
      get; set;
    } = -1;


    public string AccountUID {
      get; set;
    } = string.Empty;


    // TODO: Catalogue   
    public int OperationId {
      get; set;
    } = -1;


    // TODO: Catalogue
    public int PaymentMethodId {
      get; set;
    } = -1;


    // TODO: Catalogue
    public int DepositAccountId {
      get; set;
    } = -1;


    public string ControlNumber {
      get; set;
    } = string.Empty;


    public int EntityId {
      get; set;
    } = -1;


    public int EntityTypeId {
      get; set;
    } = -1;


    //TODO: Revisar como se usa
    public int CurrencyId {
      get; set;
    }


    public decimal Amount {
      get; set;
    } = 0m;


    //Todo: Revisar como se usa
    public decimal ExchangeRate {
      get; set;
    } = 0m;


    public int RelatedAccountId {
      get; set;
    } = -1;


    public string Description {
      get; set;
    } = string.Empty;


    public string Justification {
      get; set;
    } = string.Empty;


    public string Identificators {
      get; set;
    } = string.Empty;


    public int RelatedEntryId {
      get; set;
    } = -1;


    public int Position {
      get; set;
    } = -1;

  } // class AccountEntryFields


  /// <summary>Extension methods for BudgetEntryFields type.</summary>
  static internal class AccountEntryFieldsExtensions {

    static public void EnsureIsValid(this AccountEntryFields fields) {

      //fields.AccountUID = Patcher.CleanUID(fields.AccountUID);

      fields.Description = EmpiriaString.Clean(fields.Description);
      fields.Justification = EmpiriaString.Clean(fields.Justification);

      //_ = BudgetAccount.Parse(fields.BudgetAccountUID);
      //_ = BalanceColumn.Parse(fields.BalanceColumnUID);


      Assertion.Require(fields.Amount > 0,
                        "El importe debe ser maoyor a cero.");

      if (fields.Amount > 0) {
        fields.Amount = Math.Abs(fields.Amount);
      }
    }

  } //class AccountEntryFieldsExtensions

} // namespace Empiria.Trade.Financial

/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Account Entries Management                 Component : Data Layer                              *
*  Assembly : Empiria.Trade.Financial                    Pattern   : Data Service                            *
*  Type     : AccountEntryData                           License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Provides data read and write methods for account entries.                                      *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using Empiria.Data;

namespace Empiria.Trade.Financial.Data {

  /// <summary>Provides data read and write methods for account entries.</summary>
  static internal class AccountEntryData {

    static internal void Write(AccountEntry o) {
      var op = DataOperation.Parse("write_Account_Entry",
                     o.Id, o.UID, o.TypeId, o.TransactionId, o.AccountUID,
                     o.DepositAccountId, o.OperationId, o.PaymentMethodId, o.ControlNumber,
                     o.EntityTypeId, o.EntityId, o.CurrencyId,
                     o.Amount, o.Withdrawal, o.Deposit, o.ExchangeRate,
                     o.RelatedAccountId, o.Description, o.Justification,
                     o.Identificators, o.Tags, o.ExtData, o.Keywords,
                     o.RelatedEntryId, o.Position,
                     o.PostedById, o.AuthorizedById, o.PostingTime,
                     (char) o.Status, o.Dif);

      DataWriter.Execute(op);
    }

  }  // class AccountEntryData

}  // namespace Empiria.Trade.Financial.Data
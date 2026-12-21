/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Account Entries Management                 Component : Use cases Layer                         *
*  Assembly : Empiria.Trade.Financial                    Pattern   : Use case interactor class               *
*  Type     : AccountEntryUseCases                       License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Use cases used to manage account entries.                                                      *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using Empiria.Services;

using Empiria.Trade.Financial.Adapters;

namespace Empiria.Trade.Financial.UseCases {

  /// <summary>Use cases used to manage account entries.</summary>
  public class AccountEntryUseCases : UseCase {

    #region Constructors and parsers

    protected AccountEntryUseCases() {
      // no-op
    }

    static public AccountEntryUseCases UseCaseInteractor() {
      return CreateInstance<AccountEntryUseCases>();
    }

    #endregion Constructors and parsers

    #region Use cases 

    // TODO: Regresar AccountEntryDto cuando exista AccountEntryMapper.
    public AccountEntry CreateAccountEntry(AccountEntryFields fields) {
      Assertion.Require(fields, nameof(fields));

      fields.EnsureIsValid();

      var entry = new AccountEntry("",fields);

      entry.Save();

      return entry;
    }


    // TODO: Regresar AccountEntryDto cuando exista AccountEntryMapper.
    public AccountEntry GetAccountEntry(string accountEntryUID) {
      Assertion.Require(accountEntryUID, nameof(accountEntryUID));

      return AccountEntry.Parse(accountEntryUID);
    }

    #endregion Use cases

  }  // class AccountEntryUseCases

}  // namespace Empiria.Trade.Financial.UseCases

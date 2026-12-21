/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Account  Management                   Component : Domain Layer                            *
*  Assembly : Empiria.Trade.dll                          Pattern   : Partitioned Type / Information Holder   *
*  Type     : Money Account Transaction Types            License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Represents money account transaction types.                                                    *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System;

namespace Empiria.Trade.Financial {
  ///  Represents money account transaction types.      
  public class AccountEntryOperationType : CommonStorage {

    #region Constructor and parsers


    public AccountEntryOperationType() {
      //no-op
    }

    static public AccountEntryOperationType Parse(int id) => ParseId<AccountEntryOperationType>(id);

    static public AccountEntryOperationType Parse(string uid) => ParseKey<AccountEntryOperationType>(uid);

    static public AccountEntryOperationType Empty => ParseEmpty<AccountEntryOperationType>();


    #endregion Constructor and parsers

  } // class AccountEntryOperationType

} // namespace Empiria.Trade.Financial

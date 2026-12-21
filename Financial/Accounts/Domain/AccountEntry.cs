/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Credit Account Management                  Component : Domain Layer                            *
*  Assembly : Empiria.Trade.dll                          Pattern   : Partitioned Type / Information Holder   *
*  Type     : Credit Account entry                       License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Represents credit account entries.                                                             *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using System;

using Empiria.StateEnums;
using Empiria.Trade.Financial.Adapters;
using Empiria.Trade.Financial.Data;


namespace Empiria.Trade.Financial {
  ///<summary> Represents credit account entries. </summary> 
  public class  AccountEntry  : BaseObject {

    #region Constructors and parsers

    protected AccountEntry() {
      //no-op
    }

    public AccountEntry(string accountUID, AccountEntryFields fields) {
      //this.MoneyAccountTransaction = MoneyAccountTransaction.Parse(moneyAccountTransactionUID);
      Update(fields);
    }

    static public AccountEntry Empty => BaseObject.ParseEmpty<AccountEntry>();

    static public AccountEntry Parse(int id) {
      return BaseObject.ParseId<AccountEntry>(id);
    }

    static public AccountEntry Parse(string uid) {
      return BaseObject.ParseKey<AccountEntry>(uid);
    }


    #endregion Constructors and parsers

    #region Properties

    [DataField("ACT_ENTRY_TYPE_ID")]
    public int TypeId {
      get; private set;
    }


    [DataField("ACT_ENTRY_TXN_ID")]
    public int TransactionId {          
      get; private set;
    } = -1;


    [DataField("ACT_ENTRY_ACCT_ID")]
    public int AccountUID {
      get; private set;
    } 
    

    [DataField("ACT_ENTRY_OPERATION_ID")]
    public int OperationId {
      get; private set;
    } = -1;


    [DataField("ACT_ENTRY_METHOD_ID")]
    public int PaymentMethodId   {
      get; private set;
    }


    [DataField("ACT_ENTRY_DEPOSIT_ACCT_ID")]
    public int DepositAccountId {
      get; private set;
    }


    [DataField("ACT_ENTRY_CONTROL_NO")]
    public string ControlNumber {
      get; private set;
    } 


    [DataField("ACT_ENTRY_ENTITY_TYPE_ID")]
    public int EntityTypeId {
      get; private set;
    }


    [DataField("ACT_ENTRY_CURRENCY_ID")]
    public int CurrencyId {
      get; private set;
    }


    [DataField("ACT_ENTRY_ENTITY_ID")]
    public int EntityId {
      get; private set;
    }


    [DataField("ACT_ENTRY_AMOUNT")]
    public decimal Amount {
      get; private set;
    } = 0m;


    [DataField("ACT_ENTRY_WITHDRAWALS")]
    public decimal Withdrawal {
      get; private set;
    } = 0m;


    [DataField("ACT_ENTRY_DEPOSITS")]
    public decimal Deposit {
      get; private set;
    } = 0m;


    [DataField("ACT_ENTRY_EXCHANGE_RATE")]
    public decimal ExchangeRate {
      get; private set;
    }


    [DataField("ACT_ENTRY_RELATED_ACCT_ID")]
    public int RelatedAccountId {
      get; private set;
    }


    [DataField("ACT_ENTRY_DESCRIPTION")]
    public string Description {
      get; private set;
    } = string.Empty;


    [DataField("ACT_ENTRY_JUSTIFICATION")]
    public string Justification {
      get; private set;
    } = string.Empty;


    [DataField("ACT_ENTRY_IDENTIFICATORS")]
    public string Identificators {
      get; private set;
    } = string.Empty;


    [DataField("ACT_ENTRY_TAGS")]
    public string Tags {
      get; private set;
    } = string.Empty;


    [DataField("ACT_ENTRY_EXT_DATA")]
    public string ExtData {
      get; private set;
    } = string.Empty;

        
    public string Keywords {
      get {
        return EmpiriaString.BuildKeywords(this.ControlNumber, this.Description, this.Identificators);
      }
    }


    [DataField("ACT_ENTRY_RELATED_ENTRY_ID")]
    public int RelatedEntryId {
      get; private set;
    }


    [DataField("ACT_ENTRY_POSITION")]
    public int Position {
      get; private set;
    }


    [DataField("ACT_ENTRY_POSTED_BY_ID")]
    public int PostedById {
      get; private set;
    }


    [DataField("ACT_ENTRY_AUTHORIZED_BY_ID")]
    public int AuthorizedById {
      get; private set;
    }


    [DataField("ACT_ENTRY_POSTING_TIME")]
    public DateTime PostingTime {
      get; private set;
    }


    [DataField("ACT_ENTRY_STATUS",  Default = EntityStatus.Active)]
    public EntityStatus Status {
      get; private set;
    } = EntityStatus.Active;


    [DataField("ACT_ENTRY_DIF")]
    public string Dif {
      get; private set;
    } = string.Empty;

    #endregion Properties     


    #region Methods

    public void Delete() {
      Assertion.Require(this.Status != EntityStatus.Deleted,
                        "El movimiento ya está cancelado.");

      this.Status = EntityStatus.Deleted;
    }


    public void Update(AccountEntryFields fields) {
      Assertion.Require(fields, nameof(fields));
      Assertion.Require(this.Status == EntityStatus.Active,
                        "Solo se pueden modificar movimientos activos.");

      fields.EnsureIsValid();

      this.TypeId = 230; //fields.TypeId;
      this.OperationId = fields.OperationId;
      this.PaymentMethodId = fields.PaymentMethodId;
      this.DepositAccountId = fields.DepositAccountId;
      this.ControlNumber = fields.ControlNumber;
      this.EntityId = fields.EntityId;
      this.EntityTypeId = fields.EntityTypeId;
      this.CurrencyId = fields.CurrencyId;
      this.ExchangeRate = fields.ExchangeRate;
      this.RelatedAccountId = fields.RelatedAccountId;
      this.RelatedEntryId = fields.RelatedEntryId;
      this.Description = fields.Description;
      this.Justification = fields.Justification;
      this.Identificators = fields.Identificators;
      this.Position = fields.Position;

      SetAmounts(fields.Amount);
    }


    protected override void OnSave() {
      AccountEntryData.Write(this);
    }

    #endregion Methods

    #region Helpers

    // TODO: Ajustar cuando se defina en la reunión Amount vs Deposit/Withdrawal.
    private void SetAmounts(decimal amount) {
      this.Amount = amount;
      this.Deposit = amount;
      this.Withdrawal = 0m;
    }

    #endregion Helpers

  } // class AccountEntry


} // namespace Empiria.Trade.Financial


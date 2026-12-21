/* Empiria Trade *********************************************************************************************
*                                                                                                            *
*  Module   : Account Entries Management                 Component : Test cases                              *
*  Assembly : Empiria.Trade.Financial.Tests.dll          Pattern   : Unit tests                              *
*  Type     : AccountEntryTests                          License   : Please read LICENSE.txt file            *
*                                                                                                            *
*  Summary  : Unit tests for AccountEntry type.                                                              *
*                                                                                                            *
************************* Copyright(c) La Vía Óntica SC, Ontica LLC and contributors. All rights reserved. **/
using Xunit;

using Empiria.StateEnums;

using Empiria.Trade.Financial;
using Empiria.Trade.Financial.Adapters;

namespace Empiria.Tests.Trade.Financial {

  /// <summary>Unit tests for AccountEntry type.</summary>
  public class AccountEntryTests {

    #region Facts

    [Fact]
    public void Should_Delete_AccountEntry() {
      AccountEntry sut = TestsObjects.TryGetObject<AccountEntry>();

      Assert.NotNull(sut);

      sut.Delete();

      Assert.Equal(EntityStatus.Deleted, sut.Status);
    }


    [Fact]
    public void Should_Read_Empty_AccountEntry() {
      var sut = AccountEntry.Empty;

      Assert.NotNull(sut);
      Assert.Equal(-1, sut.Id);
    }


    [Fact]
    public void Should_Update_AccountEntry() {
      AccountEntry sut = TestsObjects.TryGetObject<AccountEntry>((x) => x.Status == EntityStatus.Active);

      Assert.NotNull(sut);

      var fields = new AccountEntryFields {
        AccountUID = string.Empty,
        Amount = 2500m,
        ExchangeRate = 1m,
        Description = "Abono actualizado"
      };

      sut.Update(fields);
      sut.Save();

      Assert.Equal(fields.Amount, sut.Amount);
      Assert.Equal(fields.Description, sut.Description);
    }

    #endregion Facts

  }  // class AccountEntryTests

}  // namespace Empiria.Tests.Trade.Financial
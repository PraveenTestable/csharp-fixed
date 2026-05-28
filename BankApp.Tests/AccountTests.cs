namespace BankApp.Tests;

public class AccountTests
{
    [Fact]
    public void Constructor_ValidArgs_CreatesActiveAccount()
    {
        var a = new Account("T-01", "REF-A", 100m);
        Assert.Equal("T-01", a.AcctCode);
        Assert.Equal(AccountStatus.Active, a.Status);
        Assert.True(a.IsActive());
    }

    [Fact] public void Constructor_EmptyCode_Throws() => Assert.Throws<ArgumentException>(() => new Account("", "REF-A", 100m));
    [Fact] public void Constructor_EmptyRef_Throws()  => Assert.Throws<ArgumentException>(() => new Account("T-01", "", 100m));
    [Fact] public void Constructor_NegativeBalance_Throws() => Assert.Throws<ArgumentOutOfRangeException>(() => new Account("T-01", "REF-A", -1m));
    [Fact] public void Constructor_ZeroBalance_Allowed() => Assert.Equal(0m, new Account("T-01", "REF-A", 0m).Balance);

    [Fact]
    public void SetBalance_Positive_Updates() { var a = new Account("T-01", "REF-A", 100m); a.SetBalance(300m); Assert.Equal(300m, a.Balance); }

    [Fact]
    public void SetBalance_Negative_Throws() { var a = new Account("T-01", "REF-A", 100m); Assert.Throws<ArgumentOutOfRangeException>(() => a.SetBalance(-10m)); }

    [Fact]
    public void Close_ChangesStatus() { var a = new Account("T-01", "REF-A", 100m); a.Close(); Assert.False(a.IsActive()); }

    [Fact]
    public void ToString_ContainsCode() { var a = new Account("T-01", "REF-A", 100m); Assert.Contains("T-01", a.ToString()); }
}

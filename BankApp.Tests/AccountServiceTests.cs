namespace BankApp.Tests;

public class AccountServiceTests
{
    private const string AcctA = "SVC-001", AcctB = "SVC-002";
    private const string RefA = "CODE-A", RefB = "CODE-B";

    private AccountService NewService() => new();

    [Fact]
    public void CreateAccount_ValidArgs_ReturnsActive()
    {
        var svc = NewService();
        Assert.True(svc.CreateAccount(AcctA, RefA, 500m).IsActive());
    }

    [Fact]
    public void CreateAccount_Duplicate_Throws()
    {
        var svc = NewService(); svc.CreateAccount(AcctA, RefA, 100m);
        Assert.Throws<InvalidOperationException>(() => svc.CreateAccount(AcctA, RefB, 50m));
    }

    [Fact] public void CreateAccount_EmptyCode_Throws() => Assert.Throws<ArgumentException>(() => NewService().CreateAccount("", RefA, 100m));

    [Fact]
    public void Deposit_IncreasesBalance()
    {
        var svc = NewService(); svc.CreateAccount(AcctA, RefA, 100m);
        svc.Deposit(AcctA, 50m);
        Assert.Equal(150m, svc.FindAccount(AcctA)!.Balance);
    }

    [Fact] public void Deposit_Zero_Throws() { var svc = NewService(); svc.CreateAccount(AcctA, RefA, 100m); Assert.Throws<ArgumentOutOfRangeException>(() => svc.Deposit(AcctA, 0m)); }

    [Fact]
    public void Withdraw_DecreasesBalance()
    {
        var svc = NewService(); svc.CreateAccount(AcctA, RefA, 100m);
        svc.Withdraw(AcctA, 40m);
        Assert.Equal(60m, svc.FindAccount(AcctA)!.Balance);
    }

    [Fact] public void Withdraw_Overdraft_Throws() { var svc = NewService(); svc.CreateAccount(AcctA, RefA, 100m); Assert.Throws<InvalidOperationException>(() => svc.Withdraw(AcctA, 200m)); }

    [Fact]
    public void Withdraw_ClosedAccount_Throws()
    {
        var svc = NewService(); svc.CreateAccount(AcctA, RefA, 100m); svc.CloseAccount(AcctA);
        Assert.Throws<InvalidOperationException>(() => svc.Withdraw(AcctA, 10m));
    }

    [Fact]
    public void Transfer_MovesFunds()
    {
        var svc = NewService(); svc.CreateAccount(AcctA, RefA, 200m); svc.CreateAccount(AcctB, RefB, 50m);
        svc.Transfer(AcctA, AcctB, 100m);
        Assert.Equal(100m, svc.FindAccount(AcctA)!.Balance);
        Assert.Equal(150m, svc.FindAccount(AcctB)!.Balance);
    }

    [Fact]
    public void Transfer_Insufficient_Throws()
    {
        var svc = NewService(); svc.CreateAccount(AcctA, RefA, 200m); svc.CreateAccount(AcctB, RefB, 50m);
        Assert.Throws<InvalidOperationException>(() => svc.Transfer(AcctA, AcctB, 500m));
    }

    [Fact] public void GetTotalBalance_Empty_ReturnsZero() => Assert.Equal(0m, NewService().GetTotalBalance());

    [Fact]
    public void GetTotalBalance_SumsActiveOnly()
    {
        var svc = NewService(); svc.CreateAccount(AcctA, RefA, 300m); svc.CreateAccount(AcctB, RefB, 150m);
        svc.CloseAccount(AcctB);
        Assert.Equal(300m, svc.GetTotalBalance());
    }

    [Fact]
    public void BatchDeposit_MultipleDeposits()
    {
        var svc = NewService(); svc.CreateAccount(AcctA, RefA, 100m); svc.CreateAccount(AcctB, RefB, 50m);
        svc.BatchDeposit(new Dictionary<string, decimal> { [AcctA] = 10m, [AcctB] = 20m });
        Assert.Equal(70m, svc.FindAccount(AcctB)!.Balance);
    }

    [Fact]
    public void FindActiveCodes_ExcludesClosed()
    {
        var svc = NewService(); svc.CreateAccount(AcctA, RefA, 100m); svc.CreateAccount(AcctB, RefB, 50m);
        svc.CloseAccount(AcctB);
        Assert.Contains(AcctA, svc.FindActiveCodes());
        Assert.DoesNotContain(AcctB, svc.FindActiveCodes());
    }
}

namespace BankApp;

/// <summary>
/// Core business-logic service for bank account operations.
/// </summary>
public class AccountService
{
    private readonly Dictionary<string, Account> _accounts = new();

    /// <summary>Creates and registers a new account.</summary>
    public Account CreateAccount(string acctCode, string refCode, decimal balance)
    {
        Validator.ValidateAcctCode(acctCode);
        Validator.ValidateRef(refCode);
        if (_accounts.ContainsKey(acctCode)) throw new InvalidOperationException($"Account '{acctCode}' already exists");
        var account = new Account(acctCode, refCode, balance);
        _accounts[acctCode] = account;
        return account;
    }

    /// <summary>Deposits amount into account.</summary>
    public void Deposit(string acctCode, decimal amount)
    {
        Validator.ValidateAcctCode(acctCode);
        Validator.ValidateAmount(amount);
        var account = GetActive(acctCode);
        account.SetBalance(account.Balance + amount);
    }

    /// <summary>Withdraws amount from account.</summary>
    public void Withdraw(string acctCode, decimal amount)
    {
        Validator.ValidateAcctCode(acctCode);
        Validator.ValidateAmount(amount);
        var account = GetActive(acctCode);
        if (amount > account.Balance) throw new InvalidOperationException("Insufficient balance");
        account.SetBalance(account.Balance - amount);
    }

    /// <summary>Transfers amount between two accounts.</summary>
    public void Transfer(string fromCode, string toCode, decimal amount)
    {
        Validator.ValidateAmount(amount);
        var src = GetActive(fromCode);
        var dst = GetActive(toCode);
        if (amount > src.Balance) throw new InvalidOperationException("Insufficient balance for transfer");
        src.SetBalance(src.Balance - amount);
        dst.SetBalance(dst.Balance + amount);
    }

    /// <summary>Closes an active account.</summary>
    public void CloseAccount(string acctCode)
    {
        Validator.ValidateAcctCode(acctCode);
        GetActive(acctCode).Close();
    }

    /// <summary>Returns account or null if not found.</summary>
    public Account? FindAccount(string acctCode) => _accounts.GetValueOrDefault(acctCode);

    /// <summary>Sums balances of all active accounts.</summary>
    public decimal GetTotalBalance()
    {
        decimal total = 0;
        foreach (var account in _accounts.Values)
        {
            if (account.IsActive()) total += account.Balance;
        }
        return total;
    }

    /// <summary>Returns list of active account codes.</summary>
    public IReadOnlyList<string> FindActiveCodes()
    {
        var active = new List<string>();
        foreach (var (code, account) in _accounts)
        {
            if (account.IsActive()) active.Add(code);
        }
        return active;
    }

    /// <summary>Batch deposit — deposits multiple amounts in one call.</summary>
    public void BatchDeposit(IDictionary<string, decimal> deposits)
    {
        foreach (var (code, amt) in deposits)
        {
            if (_accounts.TryGetValue(code, out var acc) && acc.IsActive() && amt > 0)
            {
                acc.SetBalance(acc.Balance + amt);
            }
        }
    }

    private Account GetActive(string acctCode)
    {
        if (!_accounts.TryGetValue(acctCode, out var account)) throw new KeyNotFoundException($"Account '{acctCode}' not found");
        if (!account.IsActive()) throw new InvalidOperationException($"Account '{acctCode}' is closed");
        return account;
    }
}

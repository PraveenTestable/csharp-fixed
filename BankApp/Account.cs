namespace BankApp;

/// <summary>
/// Bank account entity.
/// Whitebox constraints: CC &lt;= 2 per method, no PII stored.
/// </summary>
public sealed class Account
{
    private decimal _balance;

    /// <summary>Gets the opaque account code.</summary>
    public string AcctCode { get; }

    /// <summary>Gets the opaque holder reference (non-PII).</summary>
    public string RefCode { get; }

    /// <summary>Gets the current balance.</summary>
    public decimal Balance => _balance;

    /// <summary>Gets the account status.</summary>
    public AccountStatus Status { get; private set; }

    /// <summary>Initialises a new active account.</summary>
    public Account(string acctCode, string refCode, decimal balance)
    {
        if (string.IsNullOrWhiteSpace(acctCode)) throw new ArgumentException("acctCode must not be empty", nameof(acctCode));
        if (string.IsNullOrWhiteSpace(refCode))  throw new ArgumentException("refCode must not be empty",  nameof(refCode));
        if (balance < 0) throw new ArgumentOutOfRangeException(nameof(balance), "balance must not be negative");
        AcctCode = acctCode;
        RefCode  = refCode;
        _balance = balance;
        Status   = AccountStatus.Active;
    }

    /// <summary>Returns true when account is Active.</summary>
    public bool IsActive() => Status == AccountStatus.Active;

    /// <summary>Sets balance to a non-negative amount.</summary>
    public void SetBalance(decimal amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount), "balance must not be negative");
        _balance = amount;
    }

    /// <summary>Marks account as Closed.</summary>
    public void Close() => Status = AccountStatus.Closed;

    /// <inheritdoc/>
    public override string ToString() => $"Account({AcctCode}, {_balance}, {Status})";
}

/// <summary>Account lifecycle states.</summary>
public enum AccountStatus { Active, Closed }

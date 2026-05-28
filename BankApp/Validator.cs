namespace BankApp;

using System.Text.RegularExpressions;

/// <summary>
/// Stateless input-validation utility.
/// Whitebox metrics: entry-point sanitisation, CC &lt;= 3 per method.
/// </summary>
public static class Validator
{
    /// <summary>Maximum permitted length for an account code.</summary>
    public const int MaxCodeLength = 50;

    /// <summary>Maximum permitted length for a reference string.</summary>
    public const int MaxRefLength = 100;

    private static readonly Regex SafeCodePattern = new(@"^[A-Za-z0-9\-]+$", RegexOptions.Compiled);

    /// <summary>Validates an account reference code.</summary>
    public static void ValidateAcctCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("Account code must not be empty", nameof(code));
        if (code.Length > MaxCodeLength) throw new ArgumentException($"Code exceeds max length {MaxCodeLength}", nameof(code));
        if (!SafeCodePattern.IsMatch(code)) throw new ArgumentException("Code contains invalid characters", nameof(code));
    }

    /// <summary>Validates a holder reference.</summary>
    public static void ValidateRef(string refVal)
    {
        if (string.IsNullOrWhiteSpace(refVal)) throw new ArgumentException("Ref must not be empty", nameof(refVal));
        if (refVal.Length > MaxRefLength) throw new ArgumentException($"Ref exceeds max length {MaxRefLength}", nameof(refVal));
    }

    /// <summary>Validates a transaction amount (must be strictly positive).</summary>
    public static void ValidateAmount(decimal amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero");
    }

    /// <summary>Sanitises free-text input by removing non-word characters.</summary>
    public static string Sanitise(string? raw)
    {
        if (raw is null) return string.Empty;
        return Regex.Replace(raw, @"[^\w\s\-]", string.Empty);
    }
}

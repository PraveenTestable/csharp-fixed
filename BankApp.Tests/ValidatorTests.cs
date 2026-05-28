namespace BankApp.Tests;

public class ValidatorTests
{
    [Fact] public void ValidateAcctCode_Valid_Passes() => Validator.ValidateAcctCode("ACC-001");
    [Fact] public void ValidateAcctCode_Empty_Throws() => Assert.Throws<ArgumentException>(() => Validator.ValidateAcctCode(""));
    [Fact] public void ValidateAcctCode_AtMaxLength_Passes() => Validator.ValidateAcctCode(new string('A', Validator.MaxCodeLength));
    [Fact] public void ValidateAcctCode_OverMaxLength_Throws() => Assert.Throws<ArgumentException>(() => Validator.ValidateAcctCode(new string('A', Validator.MaxCodeLength + 1)));
    [Fact] public void ValidateAcctCode_SpecialChars_Throws() => Assert.Throws<ArgumentException>(() => Validator.ValidateAcctCode("ACC 001!"));

    [Fact] public void ValidateRef_Valid_Passes() => Validator.ValidateRef("REF-X");
    [Fact] public void ValidateRef_Empty_Throws() => Assert.Throws<ArgumentException>(() => Validator.ValidateRef(""));

    [Fact] public void ValidateAmount_Positive_Passes() => Validator.ValidateAmount(0.01m);
    [Fact] public void ValidateAmount_Zero_Throws() => Assert.Throws<ArgumentOutOfRangeException>(() => Validator.ValidateAmount(0m));
    [Fact] public void ValidateAmount_Negative_Throws() => Assert.Throws<ArgumentOutOfRangeException>(() => Validator.ValidateAmount(-5m));

    [Fact] public void Sanitise_Clean_Unchanged() => Assert.Equal("Hello World", Validator.Sanitise("Hello World"));
    [Fact] public void Sanitise_Null_ReturnsEmpty() => Assert.Equal(string.Empty, Validator.Sanitise(null));
}

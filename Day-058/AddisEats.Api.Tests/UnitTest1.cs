
using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;
using Xunit;

namespace AddisEats.Api.Tests;

public class ValidationAttributeTests
{
    [Theory]
    [InlineData("0912345678", true)]
    [InlineData("0712345678", true)]
    [InlineData("+251912345678", true)]
    [InlineData("+251712345678", true)]
    [InlineData("0812345678", false)]
    [InlineData("091234567", false)]
    [InlineData("+251812345678", false)]
    [InlineData("1234567890", false)]
    public void EthiopianMobile_ValidatesExpectedNumbers(string phone, bool expected)
    {
        var attribute = new EthiopianMobileAttribute();

        var result = attribute.GetValidationResult(
            phone,
            new ValidationContext(new object()));

        Assert.Equal(expected, result == ValidationResult.Success);
    }

    [Theory]
    [InlineData(480.50, true)]
    [InlineData(480.505, false)]
    [InlineData(0, false)]
    [InlineData(-10, false)]
    [InlineData(1.999, false)]
    public void EtbAmount_ValidatesExpectedAmounts(double value, bool expected)
    {
        var attribute = new EtbAmountAttribute();

        var result = attribute.GetValidationResult(
            (decimal)value,
            new ValidationContext(new object()));

        Assert.Equal(expected, result == ValidationResult.Success);
    }
}

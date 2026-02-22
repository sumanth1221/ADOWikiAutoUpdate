using ADOWikiAutoUpdate.Core.Utilities;
using Xunit;

namespace ADOWikiAutoUpdate.Tests.Utilities;

/// <summary>
/// Unit tests for the Calculator class.
/// </summary>
public class CalculatorTests
{
    #region Add Tests

    [Fact]
    public void Add_TwoPositiveNumbers_ReturnsCorrectSum()
    {
        // Arrange
        double a = 5;
        double b = 3;

        // Act
        var result = Calculator.Add(a, b);

        // Assert
        Assert.Equal(8, result);
    }

    [Fact]
    public void Add_TwoNegativeNumbers_ReturnsCorrectSum()
    {
        // Arrange
        double a = -5;
        double b = -3;

        // Act
        var result = Calculator.Add(a, b);

        // Assert
        Assert.Equal(-8, result);
    }

    [Fact]
    public void Add_PositiveAndNegativeNumber_ReturnsCorrectSum()
    {
        // Arrange
        double a = 10;
        double b = -4;

        // Act
        var result = Calculator.Add(a, b);

        // Assert
        Assert.Equal(6, result);
    }

    [Fact]
    public void Add_WithZero_ReturnsOtherNumber()
    {
        // Arrange & Act
        var result1 = Calculator.Add(5, 0);
        var result2 = Calculator.Add(0, 7);

        // Assert
        Assert.Equal(5, result1);
        Assert.Equal(7, result2);
    }

    [Fact]
    public void Add_MultipleNumbers_ReturnsCorrectSum()
    {
        // Arrange & Act
        var result = Calculator.Add(1, 2, 3, 4, 5);

        // Assert
        Assert.Equal(15, result);
    }

    [Fact]
    public void Add_EmptyArray_ThrowsArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => Calculator.Add(Array.Empty<double>()));
    }

    [Fact]
    public void Add_DecimalNumbers_ReturnsCorrectSum()
    {
        // Arrange
        double a = 3.5;
        double b = 2.5;

        // Act
        var result = Calculator.Add(a, b);

        // Assert
        Assert.Equal(6.0, result);
    }

    #endregion

    #region Subtract Tests

    [Fact]
    public void Subtract_TwoPositiveNumbers_ReturnsCorrectDifference()
    {
        // Arrange
        double a = 10;
        double b = 3;

        // Act
        var result = Calculator.Subtract(a, b);

        // Assert
        Assert.Equal(7, result);
    }

    [Fact]
    public void Subtract_TwoNegativeNumbers_ReturnsCorrectDifference()
    {
        // Arrange
        double a = -5;
        double b = -3;

        // Act
        var result = Calculator.Subtract(a, b);

        // Assert
        Assert.Equal(-2, result);
    }

    [Fact]
    public void Subtract_PositiveFromNegative_ReturnsCorrectDifference()
    {
        // Arrange
        double a = -5;
        double b = 3;

        // Act
        var result = Calculator.Subtract(a, b);

        // Assert
        Assert.Equal(-8, result);
    }

    [Fact]
    public void Subtract_WithZero_ReturnsCorrectResult()
    {
        // Arrange & Act
        var result1 = Calculator.Subtract(5, 0);
        var result2 = Calculator.Subtract(0, 7);

        // Assert
        Assert.Equal(5, result1);
        Assert.Equal(-7, result2);
    }

    [Fact]
    public void Subtract_MultipleNumbers_ReturnsCorrectDifference()
    {
        // Arrange & Act
        var result = Calculator.Subtract(20, 5, 3, 2);

        // Assert
        Assert.Equal(10, result); // 20 - 5 - 3 - 2 = 10
    }

    [Fact]
    public void Subtract_SingleNumber_ThrowsArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => Calculator.Subtract(new double[] { 5 }));
    }

    [Fact]
    public void Subtract_DecimalNumbers_ReturnsCorrectDifference()
    {
        // Arrange
        double a = 10.5;
        double b = 3.3;

        // Act
        var result = Calculator.Subtract(a, b);

        // Assert
        Assert.Equal(7.2, result, 10); // Using precision for floating point
    }

    #endregion

    #region Multiply Tests

    [Fact]
    public void Multiply_TwoPositiveNumbers_ReturnsCorrectProduct()
    {
        // Arrange
        double a = 5;
        double b = 3;

        // Act
        var result = Calculator.Multiply(a, b);

        // Assert
        Assert.Equal(15, result);
    }

    [Fact]
    public void Multiply_TwoNegativeNumbers_ReturnsPositiveProduct()
    {
        // Arrange
        double a = -5;
        double b = -3;

        // Act
        var result = Calculator.Multiply(a, b);

        // Assert
        Assert.Equal(15, result);
    }

    [Fact]
    public void Multiply_PositiveAndNegativeNumber_ReturnsNegativeProduct()
    {
        // Arrange
        double a = 5;
        double b = -3;

        // Act
        var result = Calculator.Multiply(a, b);

        // Assert
        Assert.Equal(-15, result);
    }

    [Fact]
    public void Multiply_WithZero_ReturnsZero()
    {
        // Arrange & Act
        var result1 = Calculator.Multiply(5, 0);
        var result2 = Calculator.Multiply(0, 7);

        // Assert
        Assert.Equal(0, result1);
        Assert.Equal(0, result2);
    }

    [Fact]
    public void Multiply_MultipleNumbers_ReturnsCorrectProduct()
    {
        // Arrange & Act
        var result = Calculator.Multiply(2, 3, 4);

        // Assert
        Assert.Equal(24, result);
    }

    [Fact]
    public void Multiply_EmptyArray_ThrowsArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => Calculator.Multiply(Array.Empty<double>()));
    }

    [Fact]
    public void Multiply_DecimalNumbers_ReturnsCorrectProduct()
    {
        // Arrange
        double a = 2.5;
        double b = 4.0;

        // Act
        var result = Calculator.Multiply(a, b);

        // Assert
        Assert.Equal(10.0, result);
    }

    #endregion

    #region Square Tests

    [Fact]
    public void Square_PositiveNumber_ReturnsCorrectSquare()
    {
        // Arrange & Act
        var result = Calculator.Square(5);

        // Assert
        Assert.Equal(25, result);
    }

    [Fact]
    public void Square_NegativeNumber_ReturnsPositiveSquare()
    {
        // Arrange & Act
        var result = Calculator.Square(-4);

        // Assert
        Assert.Equal(16, result);
    }

    [Fact]
    public void Square_Zero_ReturnsZero()
    {
        // Arrange & Act
        var result = Calculator.Square(0);

        // Assert
        Assert.Equal(0, result);
    }

    #endregion

    #region Power Tests

    [Fact]
    public void Power_PositiveBaseAndExponent_ReturnsCorrectResult()
    {
        // Arrange & Act
        var result = Calculator.Power(2, 3);

        // Assert
        Assert.Equal(8, result);
    }

    [Fact]
    public void Power_ExponentZero_ReturnsOne()
    {
        // Arrange & Act
        var result = Calculator.Power(5, 0);

        // Assert
        Assert.Equal(1, result);
    }

    [Fact]
    public void Power_BaseZero_ReturnsZero()
    {
        // Arrange & Act
        var result = Calculator.Power(0, 5);

        // Assert
        Assert.Equal(0, result);
    }

    [Fact]
    public void Power_NegativeExponent_ReturnsCorrectResult()
    {
        // Arrange & Act
        var result = Calculator.Power(2, -2);

        // Assert
        Assert.Equal(0.25, result);
    }

    [Fact]
    public void Power_NegativeBase_EvenExponent_ReturnsPositive()
    {
        // Arrange & Act
        var result = Calculator.Power(-3, 2);

        // Assert
        Assert.Equal(9, result);
    }

    [Fact]
    public void Power_NegativeBase_OddExponent_ReturnsNegative()
    {
        // Arrange & Act
        var result = Calculator.Power(-2, 3);

        // Assert
        Assert.Equal(-8, result);
    }

    [Fact]
    public void Power_FractionalExponent_ReturnsCorrectResult()
    {
        // Arrange & Act
        var result = Calculator.Power(9, 0.5);

        // Assert
        Assert.Equal(3, result, 10);
    }

    [Fact]
    public void Power_BaseOne_ReturnsOne()
    {
        // Arrange & Act
        var result = Calculator.Power(1, 100);

        // Assert
        Assert.Equal(1, result);
    }

    #endregion

    #region Negate Tests

    [Fact]
    public void Negate_PositiveNumber_ReturnsNegative()
    {
        // Arrange & Act
        var result = Calculator.Negate(5);

        // Assert
        Assert.Equal(-5, result);
    }

    [Fact]
    public void Negate_NegativeNumber_ReturnsPositive()
    {
        // Arrange & Act
        var result = Calculator.Negate(-3);

        // Assert
        Assert.Equal(3, result);
    }

    [Fact]
    public void Negate_Zero_ReturnsZero()
    {
        // Arrange & Act
        var result = Calculator.Negate(0);

        // Assert
        Assert.Equal(0, result);
    }

    #endregion
}

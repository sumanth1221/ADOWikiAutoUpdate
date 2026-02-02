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
        double b = 4;

        // Act
        var result = Calculator.Subtract(a, b);

        // Assert
        Assert.Equal(6, result);
    }

    [Fact]
    public void Subtract_NegativeFromPositive_ReturnsCorrectDifference()
    {
        // Arrange
        double a = 5;
        double b = -3;

        // Act
        var result = Calculator.Subtract(a, b);

        // Assert
        Assert.Equal(8, result);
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
    public void Subtract_WithZero_ReturnsOriginalNumber()
    {
        // Arrange & Act
        var result = Calculator.Subtract(10, 0);

        // Assert
        Assert.Equal(10, result);
    }

    [Fact]
    public void Subtract_MultipleNumbers_ReturnsCorrectDifference()
    {
        // Arrange & Act
        var result = Calculator.Subtract(100, 20, 30, 10);

        // Assert
        Assert.Equal(40, result);
    }

    [Fact]
    public void Subtract_SingleNumber_ThrowsArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => Calculator.Subtract(5));
    }

    [Fact]
    public void Subtract_DecimalNumbers_ReturnsCorrectDifference()
    {
        // Arrange
        double a = 10.5;
        double b = 4.3;

        // Act
        var result = Calculator.Subtract(a, b);

        // Assert
        Assert.Equal(6.2, result, 10); // Use precision for floating point comparison
    }

    [Fact]
    public void Subtract_LargerFromSmaller_ReturnsNegativeResult()
    {
        // Arrange
        double a = 5;
        double b = 10;

        // Act
        var result = Calculator.Subtract(a, b);

        // Assert
        Assert.Equal(-5, result);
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
    public void Multiply_WithOne_ReturnsOtherNumber()
    {
        // Arrange & Act
        var result1 = Calculator.Multiply(5, 1);
        var result2 = Calculator.Multiply(1, 7);

        // Assert
        Assert.Equal(5, result1);
        Assert.Equal(7, result2);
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

    #region Divide Tests

    [Fact]
    public void Divide_TwoPositiveNumbers_ReturnsCorrectQuotient()
    {
        // Arrange
        double a = 20;
        double b = 4;

        // Act
        var result = Calculator.Divide(a, b);

        // Assert
        Assert.Equal(5, result);
    }

    [Fact]
    public void Divide_TwoNegativeNumbers_ReturnsPositiveQuotient()
    {
        // Arrange
        double a = -20;
        double b = -4;

        // Act
        var result = Calculator.Divide(a, b);

        // Assert
        Assert.Equal(5, result);
    }

    [Fact]
    public void Divide_PositiveByNegative_ReturnsNegativeQuotient()
    {
        // Arrange
        double a = 20;
        double b = -4;

        // Act
        var result = Calculator.Divide(a, b);

        // Assert
        Assert.Equal(-5, result);
    }

    [Fact]
    public void Divide_ByZero_ThrowsDivideByZeroException()
    {
        // Arrange & Act & Assert
        Assert.Throws<DivideByZeroException>(() => Calculator.Divide(10, 0));
    }

    [Fact]
    public void Divide_ZeroByNumber_ReturnsZero()
    {
        // Arrange & Act
        var result = Calculator.Divide(0, 5);

        // Assert
        Assert.Equal(0, result);
    }

    [Fact]
    public void Divide_ByOne_ReturnsDividend()
    {
        // Arrange & Act
        var result = Calculator.Divide(42, 1);

        // Assert
        Assert.Equal(42, result);
    }

    [Fact]
    public void Divide_MultipleNumbers_ReturnsCorrectQuotient()
    {
        // Arrange & Act
        var result = Calculator.Divide(100, 2, 5);

        // Assert
        Assert.Equal(10, result);
    }

    [Fact]
    public void Divide_MultipleNumbers_WithZeroInMiddle_ThrowsDivideByZeroException()
    {
        // Arrange & Act & Assert
        Assert.Throws<DivideByZeroException>(() => Calculator.Divide(100, 0, 5));
    }

    [Fact]
    public void Divide_SingleNumber_ThrowsArgumentException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => Calculator.Divide(5));
    }

    [Fact]
    public void Divide_DecimalNumbers_ReturnsCorrectQuotient()
    {
        // Arrange
        double a = 7.5;
        double b = 2.5;

        // Act
        var result = Calculator.Divide(a, b);

        // Assert
        Assert.Equal(3.0, result);
    }

    [Fact]
    public void Divide_ResultWithDecimal_ReturnsCorrectQuotient()
    {
        // Arrange
        double a = 10;
        double b = 4;

        // Act
        var result = Calculator.Divide(a, b);

        // Assert
        Assert.Equal(2.5, result);
    }

    #endregion
}

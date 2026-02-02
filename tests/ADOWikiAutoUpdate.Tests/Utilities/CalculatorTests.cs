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
}

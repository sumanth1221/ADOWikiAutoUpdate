namespace ADOWikiAutoUpdate.Core.Utilities;

/// <summary>
/// A simple calculator utility class that provides basic arithmetic operations.
/// This calculator supports addition, subtraction, and multiplication of numbers.
/// </summary>
public static class Calculator
{
    /// <summary>
    /// Adds two numbers together.
    /// </summary>
    /// <param name="a">The first number.</param>
    /// <param name="b">The second number.</param>
    /// <returns>The sum of a and b.</returns>
    /// <example>
    /// <code>
    /// var result = Calculator.Add(5, 3); // Returns 8
    /// </code>
    /// </example>
    public static double Add(double a, double b)
    {
        return a + b;
    }

    /// <summary>
    /// Adds multiple numbers together.
    /// </summary>
    /// <param name="numbers">An array of numbers to add.</param>
    /// <returns>The sum of all numbers.</returns>
    /// <exception cref="ArgumentException">Thrown when the numbers array is empty.</exception>
    public static double Add(params double[] numbers)
    {
        if (numbers == null || numbers.Length == 0)
        {
            throw new ArgumentException("At least one number must be provided.", nameof(numbers));
        }

        double sum = 0;
        foreach (var number in numbers)
        {
            sum += number;
        }
        return sum;
    }

    /// <summary>
    /// Subtracts the second number from the first.
    /// </summary>
    /// <param name="a">The number to subtract from.</param>
    /// <param name="b">The number to subtract.</param>
    /// <returns>The difference of a minus b.</returns>
    /// <example>
    /// <code>
    /// var result = Calculator.Subtract(10, 3); // Returns 7
    /// </code>
    /// </example>
    public static double Subtract(double a, double b)
    {
        return a - b;
    }

    /// <summary>
    /// Subtracts multiple numbers from the first number sequentially.
    /// </summary>
    /// <param name="numbers">An array of numbers where the first is the minuend and the rest are subtrahends.</param>
    /// <returns>The result of sequential subtraction.</returns>
    /// <exception cref="ArgumentException">Thrown when the numbers array has fewer than 2 elements.</exception>
    /// <example>
    /// <code>
    /// var result = Calculator.Subtract(20, 5, 3); // Returns 12 (20 - 5 - 3)
    /// </code>
    /// </example>
    public static double Subtract(params double[] numbers)
    {
        if (numbers == null || numbers.Length < 2)
        {
            throw new ArgumentException("At least two numbers must be provided.", nameof(numbers));
        }

        double result = numbers[0];
        for (int i = 1; i < numbers.Length; i++)
        {
            result -= numbers[i];
        }
        return result;
    }

    /// <summary>
    /// Multiplies two numbers together.
    /// </summary>
    /// <param name="a">The first number.</param>
    /// <param name="b">The second number.</param>
    /// <returns>The product of a and b.</returns>
    /// <example>
    /// <code>
    /// var result = Calculator.Multiply(5, 3); // Returns 15
    /// </code>
    /// </example>
    public static double Multiply(double a, double b)
    {
        return a * b;
    }

    /// <summary>
    /// Multiplies multiple numbers together.
    /// </summary>
    /// <param name="numbers">An array of numbers to multiply.</param>
    /// <returns>The product of all numbers.</returns>
    /// <exception cref="ArgumentException">Thrown when the numbers array is empty.</exception>
    /// <example>
    /// <code>
    /// var result = Calculator.Multiply(2, 3, 4); // Returns 24 (2 * 3 * 4)
    /// </code>
    /// </example>
    public static double Multiply(params double[] numbers)
    {
        if (numbers == null || numbers.Length == 0)
        {
            throw new ArgumentException("At least one number must be provided.", nameof(numbers));
        }

        double result = 1;
        foreach (var number in numbers)
        {
            result *= number;
        }
        return result;
    }

    /// <summary>
    /// Squares a number (multiplies it by itself).
    /// </summary>
    /// <param name="value">The number to square.</param>
    /// <returns>The square of the value.</returns>
    /// <example>
    /// <code>
    /// var result = Calculator.Square(5); // Returns 25
    /// </code>
    /// </example>
    public static double Square(double value)
    {
        return value * value;
    }

    /// <summary>
    /// Raises a base number to the specified exponent.
    /// </summary>
    /// <param name="baseValue">The base number.</param>
    /// <param name="exponent">The exponent to raise the base to.</param>
    /// <returns>The result of baseValue raised to the power of exponent.</returns>
    /// <example>
    /// <code>
    /// var result = Calculator.Power(2, 3); // Returns 8
    /// var result2 = Calculator.Power(5, 0); // Returns 1
    /// </code>
    /// </example>
    public static double Power(double baseValue, double exponent)
    {
        return Math.Pow(baseValue, exponent);
    }

    /// <summary>
    /// Negates a number (returns its additive inverse).
    /// </summary>
    /// <param name="value">The number to negate.</param>
    /// <returns>The negated value.</returns>
    /// <example>
    /// <code>
    /// var result = Calculator.Negate(5); // Returns -5
    /// var result2 = Calculator.Negate(-3); // Returns 3
    /// </code>
    /// </example>
    public static double Negate(double value)
    {
        return -value;
    }
}

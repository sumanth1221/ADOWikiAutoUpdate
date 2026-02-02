namespace ADOWikiAutoUpdate.Core.Utilities;

/// <summary>
/// A simple calculator utility class that provides basic arithmetic operations.
/// This calculator supports addition, subtraction, multiplication, and division of numbers.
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
    /// <param name="a">The number to subtract from (minuend).</param>
    /// <param name="b">The number to subtract (subtrahend).</param>
    /// <returns>The difference of a minus b.</returns>
    /// <example>
    /// <code>
    /// var result = Calculator.Subtract(10, 4); // Returns 6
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
    /// <returns>The result after sequential subtraction.</returns>
    /// <exception cref="ArgumentException">Thrown when the numbers array has fewer than 2 elements.</exception>
    /// <example>
    /// <code>
    /// var result = Calculator.Subtract(100, 20, 30, 10); // Returns 40 (100 - 20 - 30 - 10)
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
    /// <param name="a">The first number (multiplicand).</param>
    /// <param name="b">The second number (multiplier).</param>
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

        double product = 1;
        foreach (var number in numbers)
        {
            product *= number;
        }
        return product;
    }

    /// <summary>
    /// Divides the first number by the second.
    /// </summary>
    /// <param name="dividend">The number to be divided.</param>
    /// <param name="divisor">The number to divide by.</param>
    /// <returns>The quotient of dividend divided by divisor.</returns>
    /// <exception cref="DivideByZeroException">Thrown when divisor is zero.</exception>
    /// <example>
    /// <code>
    /// var result = Calculator.Divide(20, 4); // Returns 5
    /// </code>
    /// </example>
    public static double Divide(double dividend, double divisor)
    {
        if (divisor == 0)
        {
            throw new DivideByZeroException("Cannot divide by zero.");
        }
        return dividend / divisor;
    }

    /// <summary>
    /// Divides multiple numbers sequentially (first divided by second, result divided by third, etc.).
    /// </summary>
    /// <param name="numbers">An array of numbers where the first is the dividend and the rest are divisors.</param>
    /// <returns>The result after sequential division.</returns>
    /// <exception cref="ArgumentException">Thrown when the numbers array has fewer than 2 elements.</exception>
    /// <exception cref="DivideByZeroException">Thrown when any divisor is zero.</exception>
    /// <example>
    /// <code>
    /// var result = Calculator.Divide(100, 2, 5); // Returns 10 (100 / 2 / 5)
    /// </code>
    /// </example>
    public static double Divide(params double[] numbers)
    {
        if (numbers == null || numbers.Length < 2)
        {
            throw new ArgumentException("At least two numbers must be provided.", nameof(numbers));
        }

        double result = numbers[0];
        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero.");
            }
            result /= numbers[i];
        }
        return result;
    }
}

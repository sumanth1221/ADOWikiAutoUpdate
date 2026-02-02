namespace ADOWikiAutoUpdate.Core.Utilities;

/// <summary>
/// A simple calculator utility class that provides basic arithmetic operations.
/// This calculator supports addition of numbers.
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
}

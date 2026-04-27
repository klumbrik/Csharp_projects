using AbilityScore;
AbilityScoreCalculator calculator = new AbilityScoreCalculator();
while (true)
{
    calculator.RollResult = ReadInt(calculator.RollResult, "Starting 4d6 roll");
    calculator.DivideBy = ReadDouble(calculator.DivideBy, "Divide by");
    calculator.AddAmount = ReadInt(calculator.AddAmount, "Add amount");
    calculator.Minimum = ReadInt(calculator.Minimum, "Minimum");
    calculator.CalculateAbilityScore();
    Console.WriteLine("Calculated ability score: " + calculator.Score);
    Console.WriteLine("Press Q to quit or any other key to continue");
    char keyChar = Console.ReadKey().KeyChar;
    if (keyChar == 'Q' || keyChar == 'q') return;
}




/// <summary>
/// Reads an integer value from the console, with a default fallback.
/// </summary>
/// <param name="defaultValue">The default value to use if input is invalid.</param>
/// <param name="prompt">The message displayed to the user.</param>
/// <returns>The parsed integer, or the default value if parsing fails.</returns>
static int ReadInt(int defaultValue, string prompt)
{
    Console.WriteLine(prompt + "[ " + defaultValue + " ]");
    string? line = Console.ReadLine();
    if (int.TryParse(line, out int value))
    {
        return value;
    }
    else
    {
        return defaultValue;
    }
}

/// <summary>
/// Reads a double value from the console, with a default fallback.
/// </summary>
/// <param name="defaultValue">The default value to use if input is invalid.</param>
/// <param name="prompt">The message displayed to the user.</param>
/// <returns>The parsed double, or the default value if parsing fails.</returns>
static double ReadDouble(double defaultValue, string prompt)
{
    Console.WriteLine(prompt + "[ " + defaultValue + " ]");
    string? line = Console.ReadLine();
    if (double.TryParse(line, out double value))
    {
        return value;
    }
    else
    {
        return defaultValue;
    }
}

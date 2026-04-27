// !!! Predefined class name 'Solution' and method names !!!
//                  !!! DO NOT CHANGE !!!

public static class Solution
{
    /// <summary>
    /// Generates a sequence of characters using the specified count, previous character, and current character.
    /// This method will call the `CharSequenceGenerator` to generate the sequence.
    /// </summary>
    /// <param name="count">The number of characters to generate in the sequence.</param>t
    /// <param name="previous">The previous character in the sequence.</param>
    /// <param name="current">The current character in the sequence.</param>
    /// <returns>A list of characters representing the generated sequence.</returns>
    public static IList<char> HowToUseCharSequenceGenerator(int count, char previous, char current)
    {
        ISequenceGenerator<char> generator = new CharSequenceGenerator(previous, current);

        var sequence = new List<char> { generator.Previous, generator.Current };

        for (int i = 1; i <= count; i++)
        {
            sequence.Add(generator.Next);
        }

        return sequence;
    }

    /// <summary>
    /// Generates a sequence of integers using the specified count, previous integer, and current integer.
    /// This method will call the `IntegerSequenceGenerator` to generate the sequence.
    /// </summary>
    /// <param name="count">The number of integers to generate in the sequence.</param>
    /// <param name="previous">The previous integer in the sequence.</param>
    /// <param name="current">The current integer in the sequence.</param>
    /// <returns>A list of integers representing the generated sequence.</returns>
    public static IList<int> HowToUseIntegerSequenceGenerator(int count, int previous, int current)
    {
        ISequenceGenerator<int> generator = new IntegerSequenceGenerator(previous, current);

        var sequence = new List<int> { generator.Previous, generator.Current };

        for (int i = 1; i <= count; i++)
        {
            sequence.Add(generator.Next);
        }

        return sequence;
    }

    /// <summary>
    /// Generates a sequence of integers using the specified count, previous integer, and current integer.
    /// This method will call the `FibonacciSequenceGenerator` to generate the sequence.
    /// </summary>
    /// <param name="count">The number of integers to generate in the sequence.</param>
    /// <param name="previous">The previous integer in the sequence.</param>
    /// <param name="current">The current integer in the sequence.</param>
    /// <returns>A list of integers representing the generated sequence.</returns>
    public static IList<int> HowToUseFibonacciSequenceGenerator(int count, int previous, int current)
    {
        // Add your code here similar to the `HowToUseCharSequenceGenerator` method.

        ISequenceGenerator<int> generator = new IntegerSequenceGenerator(previous, current);

        var sequence = new List<int> { generator.Previous, generator.Current };

        for (int i = 1; i <= count; i++)
        {
            sequence.Add(generator.Next);
        }

        return sequence;
    }

    /// <summary>
    /// Generates a sequence of doubles using the specified count, previous double, and current double.
    /// This method will call the `DoubleSequenceGenerator` to generate the sequence.
    /// </summary>
    /// <param name="count">The number of doubles to generate in the sequence.</param>
    /// <param name="previous">The previous double in the sequence.</param>
    /// <param name="current">The current double in the sequence.</param>
    /// <returns>A list of doubles representing the generated sequence.</returns>
    public static IList<double> HowToUseDoubleSequenceGenerator(int count, double previous, double current)
    {
        // Add your code here similar to the `HowToUseCharSequenceGenerator` method.

        ISequenceGenerator<double> generator = new DoubleSequenceGenerator(previous, current);

        var sequence = new List<double> { generator.Previous, generator.Current };

        for (int i = 1; i <= count; i++)
        {
            sequence.Add(generator.Next);
        }

        return sequence;
    }


    /// <summary>
    /// Generates a sequence of elements using the specified count, previous element, current element, and a delegate function.
    /// This method will call the `DelegateSequenceGenerator` to generate the sequence.
    /// </summary>
    /// <typeparam name="T">The type of elements in the sequence.</typeparam>
    /// <param name="count">The number of elements to generate in the sequence.</param>
    /// <param name="previous">The previous element in the sequence.</param>
    /// <param name="current">The current element in the sequence.</param>
    /// <param name="nextFunc">The delegate function to calculate the next element in the sequence.</param>
    /// <returns>A list of elements representing the generated sequence.</returns>
    public static IList<T> HowToUseDelegateSequenceGenerator<T>(int count, T previous, T current,
        Func<T, T, T> nextFunc)
    {
        // Add your code here similar to the `HowToUseCharSequenceGenerator` method.

        ISequenceGenerator<T> generator = new DelegateSequenceGenerator<T>(previous, current, nextFunc);

        var sequence = new List<T> { generator.Previous, generator.Current };

        for (int i = 1; i <= count; i++)
        {
            sequence.Add(generator.Next);
        }

        return sequence;
    }
}





// TODO: Implement the ISequenceGenerator interface.
public interface ISequenceGenerator<T>
{
    T Previous { get; }
    T Current { get; }
    T Next { get; }
}
// TODO: Implement the SequenceGenerator class.
public abstract class SequenceGenerator<T> : ISequenceGenerator<T>
{
    protected SequenceGenerator(T previous, T current)
    {
        Previous = previous;
        Current = current;
        Count = 2; 
    }

    public T Previous { get; protected set; }
    public T Current { get; protected set; }
    public abstract T Next { get; }

    public int Count { get; protected set; }

    protected abstract T GetNext();
}
// TODO: Implement the CharSequenceGenerator class.
public class CharSequenceGenerator : SequenceGenerator<char>
{
    public CharSequenceGenerator(char previous, char current) : base(previous, current) { }
    public override char Next { get { return GetNext(); } }
    protected override char GetNext()
    {
        var next = (char)(Current + Previous);

        if (char.IsUpper(Current) && char.IsUpper(Previous))
        {
            int prevIndex = Previous - 'A';
            int currIndex = Current - 'A';
            
            next = (char)((prevIndex + currIndex) % 26 + 'A');
        }
        else if (char.IsLower(Current) && char.IsLower(Previous))
        {
            int prevIndex = Previous - 'a';
            int currIndex = Current - 'a';

            next = (char)((prevIndex + currIndex) % 26 + 'a');
        }
        else
        {
            throw new InvalidOperationException("Both characters must be either uppercase or lowercase.");
        }

        Previous = Current;
        Current = next;

        Count++;

        return next;
    }
}
// TODO: Implement the IntegerSequenceGenerator class.
public class IntegerSequenceGenerator : SequenceGenerator<int>
{
    public IntegerSequenceGenerator(int previous, int current) : base(previous, current) { }
    public override int Next { get { return GetNext(); } }
    protected override int GetNext()
    {
        var next = 6 * Current - 8 * Previous;

        Previous = Current;
        Current = next;

        Count++;

        return next;
    }
}
// TODO: Implement the DelegateSequenceGenerator class.
public class DelegateSequenceGenerator<T> : SequenceGenerator<T>
{
    private readonly Func<T, T, T> _nextFunc;
    public DelegateSequenceGenerator(T previous, T current, Func<T, T, T> nextFunc) : base(previous, current)
    {
        _nextFunc = nextFunc;
    }
    public override T Next { get { return GetNext(); } }
    protected override T GetNext()
    {
        var next = _nextFunc(Current, Previous);

        Previous = Current;
        Current = next;

        Count++;

        return next;
    }
}

// TODO: Implement the DoubleSequenceGeneratorD class.
public class DoubleSequenceGenerator : SequenceGenerator<double>
{
    public DoubleSequenceGenerator(double previous, double current) : base(previous, current) { }
    public override double Next { get { return GetNext(); } }
    protected override double GetNext()
    {
        var next = Current + Previous / Current;

        Previous = Current;
        Current = next;

        Count++;

        return next;
    }
}
// TODO: Implement the FibonacciSequenceGenerator class.
public class FibonacciSequenceGenerator : SequenceGenerator<int>
{
    public FibonacciSequenceGenerator(int previous, int current) : base(previous, current) { }

    public override int Next { get { return GetNext(); } }
    protected override int GetNext()
    {
        var next = Previous + Current;

        Previous = Current;
        Current = next;

        Count++;

        return next;
    }
}
class Program
{
    static void Main(string[] args)
    {
        int x, y, s;
        char op, yn;
        Console.Write("Calculation - y, End - n: ");
        yn = Convert.ToChar(Console.ReadLine());
        while (yn == 'y' || yn == 'Y')
        {
            Console.Write("Input \n");
            Console.Write("First number: ");
            x = Convert.ToInt32(Console.ReadLine());
            Console.Write("Second number: ");
            y = Convert.ToInt32(Console.ReadLine());
            Console.Write("Operacia: ");
            op = Convert.ToChar(Console.ReadLine());
            switch (op)
            {
                case '+':
                    s = x + y;
                    Console.Write("Результат: ");
                    Console.WriteLine("Sum = " + s);
                    break;
                case '-':
                    s = x - y;
                    Console.Write("Результат: ");
                    Console.WriteLine("Dif = " + s);
                    break;
                case '*':
                    s = x * y;
                    Console.Write("Результат: ");
                    Console.WriteLine("Prod = " + s);
                    break;
                case '/':
                    s = x / y;
                    Console.Write("Результат: ");
                    Console.WriteLine("Div = " + s);
                    break;
                case '%':
                    s = x % y;
                    Console.Write("Результат: ");
                    Console.WriteLine("Rest = " + s);
                    break;
                default:
                    Console.Write("operation not Correct !");
                    break;
            }
            Console.Write("\nCalculation - y, End - n: ");
            yn = Convert.ToChar(Console.ReadLine());
        }
        Console.Write("End the process !");
    }
}

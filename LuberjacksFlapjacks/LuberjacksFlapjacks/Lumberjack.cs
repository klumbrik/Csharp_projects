class Lumberjack(string name)
{
    public string Name { get { return name; } }
    private Stack<Flapjack> flapjackStack = new Stack<Flapjack>();

    public void TakeFlapjack(Flapjack flapjack)
    {
        flapjackStack.Push(flapjack);
    }

    public void EatFlapjacks()
    {
        Console.WriteLine($"{Name} is eating flapjacks:");
        while (flapjackStack.Count > 0)
        {
            Flapjack flapjack = flapjackStack.Pop();
            Console.WriteLine($"{Name} ate a {flapjack.ToString().ToLower()} flapjack");
        }
    }
}
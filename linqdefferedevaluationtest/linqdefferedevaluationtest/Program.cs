var listOfObects = new List<PrintWhenGetting>();

for (int i = 1; i < 5; i++)
{
    listOfObects.Add(new PrintWhenGetting(i));
}

Console.WriteLine("Set up the query");
var result =
    from o in listOfObects
             select o.Number;

var immediatelyEvaluatedResult = result.ToList();

Console.WriteLine("Run the foreach");
foreach (var number in immediatelyEvaluatedResult)
{
    Console.WriteLine($"Got number {number}");
}


class PrintWhenGetting
{
    private int number;
    public PrintWhenGetting(int number)
    {
        this.number = number;
    }
    public int Number
    {
        get
        {
            Console.WriteLine($"Getting number #{number}");
            return number;
        }
    }
}
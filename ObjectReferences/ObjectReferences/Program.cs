using ObjectReferences;
using System.Reflection.Emit;

Elephant lucinda = new Elephant() { Name = "Lucinda", EarSize = 33 };
Elephant lloyd = new Elephant() { Name = "Lloyd", EarSize = 40 };

StartApp();

void StartApp()
{
    while (true)
    {
        Console.WriteLine("Press 1 for Lloyd, 2 for Lucinda, 3 to swap");

        if (int.TryParse(Console.ReadKey(true).KeyChar.ToString(), out int choice))
        {
            Console.WriteLine("You pressed " + choice);
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Calling" + " lloyd.WhoAmI()");
                    lloyd.WhoAmI();
                    break;
                case 2:
                    Console.WriteLine("Calling" + " lucinda.WhoAmI()");
                    lucinda.WhoAmI();
                    break;
                case 3:
                    ExchangeReferences(ref lloyd, ref lucinda);
                    break;
                case 4:
                    lucinda.SpeakTo(lloyd, "Hi, lloyd!");
                    break;
            }
        }
        else
        {
            Console.WriteLine("Invalid choice");
        }
    }
   
}

void ExchangeReferences(ref Elephant object1, ref Elephant object2)
{
    Elephant thirdCup = object1;

    object1 = object2;

    object2 = thirdCup;

    Console.WriteLine("References have been swapped");
}

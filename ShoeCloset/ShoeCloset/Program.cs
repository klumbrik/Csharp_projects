using ShoeCloset;

Closet shoeCloset = new Closet();

while (true)
{
    shoeCloset.PrintShoe();
    Console.WriteLine("\nPress A to add a shoe, R to remove a shoe");
    var key = Console.ReadKey().KeyChar;
    switch (key)
    {
        case 'A':
        case 'a':
            shoeCloset.AddShoe();
            break;
        case 'R':
        case 'r':
            shoeCloset.RemoveShoe();
            break;
        default:
            return;
    }
}


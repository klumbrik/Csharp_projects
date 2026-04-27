
while (true)
{
    Bird bird;
    Console.WriteLine("\nPress P for pigeon, O for ostrich: ");
    char key = Char.ToUpper(Console.ReadKey().KeyChar);
    if (key == 'P') bird = new Pigeon();
    else if (key == 'O') bird = new Ostrich();
    else return;
    Console.Write("\nHow many eggs should it lay? ");
    if (!(int.TryParse(Console.ReadLine(), out int numberOfEggs))) return;
    Egg[] eggs = bird.LayEggs(numberOfEggs);
    foreach(Egg egg in eggs)
    {
        Console.WriteLine(egg.Description);
    }
}

class Pigeon : Bird
{
    public override Egg[] LayEggs(int numberOfEggs)
    {
        Egg[] eggs = new Egg[numberOfEggs];
        for (int i = 0; i < numberOfEggs; i++)
        {
            if (Random.Shared.Next(4) == 0)
                eggs[i] = new BrokenEgg("white");
            else 
                eggs[i] = new Egg(Random.Shared.NextDouble() * 2 + 1, "white");
        }
        return eggs;
    }
}


class Ostrich : Bird
{
    public override Egg[] LayEggs(int numberOfEggs)
    {
        Egg[] eggs = new Egg[numberOfEggs];
        for (int i = 0; i < numberOfEggs; i++)
        {
            eggs[i] = new Egg(Random.Shared.NextDouble() + 12, "speckled");
        }
        return eggs;
    }
}

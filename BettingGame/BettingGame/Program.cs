/*using Guys;

double odds = .75;
Guy player = new Guy() { Cash = 100, Name = "Player" };

while (player.Cash > 0)
{
    player.WriteMyInfo();

    Console.WriteLine("How much money would you like to bet? ");
    string? howMuch = Console.ReadLine();

    if (int.TryParse(howMuch, out int amount))
    {
        int pot = player.GiveCash(amount);
        if (pot > 0)
        {
            pot *= 2;
            double randomValue = Random.Shared.NextDouble();

            if (randomValue > odds)
            {
                player.ReceiveCash(pot);
                Console.WriteLine("You win " + pot + " bucks!");
            }
            else
            {
                Console.WriteLine("Bad luck, you lose");
            }
        }
        else
        {
            Console.WriteLine("Please enter a valid number");
        }


    }
}
*/
float f1 = 185.26F;
double d2 = .0000316D;
decimal m3 = 37.26M;
Console.WriteLine((int)f1);
Console.WriteLine((int)d2);
Console.WriteLine((int)m3);
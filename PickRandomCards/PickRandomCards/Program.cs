namespace PickRandomCards
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number of cards to pick:");
            string? line = Console.ReadLine();


            if (int.TryParse(line, out int numberOfCards))
            {
                string[] pickedCards = CardPicker.PickSomeCards(numberOfCards);
                foreach (string Card in pickedCards)
                {
                    Console.WriteLine(Card);
                }
            }
            else
            {
                Console.WriteLine("Your input could not be converted");
            }
        }
    }
}

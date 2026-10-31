using GoFish;

string? name;


GameController controller;

Console.WriteLine("Enter your name: ");

while (string.IsNullOrWhiteSpace(name = Console.ReadLine()))
{
    Console.WriteLine("Name cannot be empty. Please enter your name: ");
}


int numberOfOpponents;

Console.WriteLine("Enter the number of opponents (1-4): ");
while (!int.TryParse(Console.ReadLine(), out numberOfOpponents) || numberOfOpponents < 1 || numberOfOpponents > 4)
{
    Console.WriteLine("Invalid input. Please enter a number between 1 and 4.");
}

Console.WriteLine($"Welcome to the game, {name}!");


Initialize(name, 
    Enumerable.Range(1, numberOfOpponents).Select(i => $"Computer #{i}"));


while (!controller.GameOver)
{
    Console.WriteLine($"Your hand:");
    foreach (var card in controller.HumanPlayer.Hand
        .OrderBy(card => card.Suit)
        .OrderBy(card => card.Value))
        Console.WriteLine(card);

    var value = PromptForAValue(controller);

    var player = PromptForAnOpponent(controller);


    controller.NextRound(player, value);

    Console.WriteLine(controller.Status);
}

Console.WriteLine("Press Q to quit, or any other key for a new game.");
if (Console.ReadKey(true).KeyChar.ToString().ToUpper() != "Q")
{
    controller.NewGame();
}


void Initialize(string humanPlayerName, IEnumerable<string> computerPlayerNames)
{
    controller = new GameController(humanPlayerName, computerPlayerNames); 
    Console.WriteLine(controller.Status);
}

/// <summary>
/// Asks the player for a card value currently in their hand
/// </summary>
/// <param name="gameController">The game controller</param>
/// <returns>The value to ask for</returns>
Values PromptForAValue(GameController gameController)
{
    var handValues = gameController.HumanPlayer.Hand.Select(card => card.Value).ToList();
    Console.Write("What card value do you want to ask for? ");
    while (true)
    {
        if (Enum.TryParse(typeof(Values), Console.ReadLine(), out var value) &&
            handValues.Contains((Values)value))
            return (Values)value;
        else
            Console.WriteLine("Please enter a value in your hand.");
    }
}
/// <summary>
/// Asks the player to select an opponent to ask for a card
/// </summary>
/// <param name="gameController">The game controller</param>
/// <returns>The opponent to ask</returns>
Player PromptForAnOpponent(GameController gameController)
{
    var opponents = gameController.Opponents.ToList();
    for (int i = 1; i <= opponents.Count(); i++)
        Console.WriteLine($"{i}. {opponents[i - 1]}");
    Console.Write("Who do you want to ask for a card? ");
    while (true)
    {
        if (int.TryParse(Console.ReadLine(), out int selection)
            && selection >= 1 && selection <= opponents.Count())
            return opponents[selection - 1];
        else
            Console.Write($"Please enter a number from 1 to {opponents.Count()}: ");
    }
}
using DamageCalculator;

SwordDamage sword = new SwordDamage();

while (true)
{
    Console.Write("0 for no magic/flaming, 1 for magic, 2 for flaming, " +
                  "3 for both, anything else to quit: ");
    char key = Console.ReadKey(false).KeyChar;
    if ((key != '0') && (key != '1') && (key != '2') && (key != '3')) return;
    int rollResult = 0;
    for (int i = 0; i < 3; i++)
    {
        int roll = Random.Shared.Next(1, 7);
        rollResult += roll;
    }
    sword.Roll = rollResult;
    sword.SetMagic(key == '1' || key == '3');
    sword.SetFlaming(key == '2' || key == '3');

    Console.WriteLine("\nRolled " + rollResult + " for " + sword.Damage + " HP\n");

}
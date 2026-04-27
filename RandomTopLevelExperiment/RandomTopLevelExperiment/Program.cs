// See https://aka.ms/new-console-template for more information

/*
Console.WriteLine("Hello, World!");

double[] randomDoubles = new double[20];

for (int i = 0; i < 20;  i++)
{
    double value = Random.Shared.NextDouble();
    randomDoubles[i] = value;  
}
*/
using RandomTopLevelExperiment;

Clown oneClown = new Clown();
oneClown.Name = "Boffo";
oneClown.Height = 14;
oneClown.WhoAreYou();

Clown anotherClown = new Clown();
anotherClown.Name = "Biff";
anotherClown.Height = 16;
anotherClown.WhoAreYou();

Clown clown3 = new Clown();
clown3.Name = anotherClown.Name;
clown3.Height = oneClown.Height - 3;
clown3.WhoAreYou();        




anotherClown.Height *= 2;
anotherClown.WhoAreYou();

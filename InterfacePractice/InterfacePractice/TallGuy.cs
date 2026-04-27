using InterfacePractice;

IClown fingersTheClown = new ScaryClown("a big red nose", 14);
fingersTheClown.Honk();

if (fingersTheClown is IScaryClown iScaryClownReference)
{
    iScaryClownReference.ScareAdults();
}

class TallGuy : IClown
{
    private string? name;  
    private int height;

    public string FunnyThingIHave => "Big shoes";

    public TallGuy(string? name, int height)
    {
        this.name = name;
        this.height = height;
    }

    public void TalkAboutYourself()
    {
        Console.WriteLine($"Hi, my name is {name} and I am {height} inches tall.");
    }

    public void Honk()
    {
        Console.WriteLine("Honk! Honk!");
    }

}
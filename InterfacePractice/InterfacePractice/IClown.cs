using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfacePractice;

interface IClown
{
    public string FunnyThingIHave { get; }

    private static int carCapacity = 12;

    public static int CarCapacity
    {
        get { return carCapacity; }
        set
        {
            if (value > 10)
            {
                carCapacity = value;
            }
            else
            {
                Console.Error.WriteLine($"Warning: Car capacity {value} is too small");
            }
        }
    }

    public static string ClownCarDescription()
    {
        return $"A clown car that can hold up to {Random.Shared.Next(CarCapacity /2 , CarCapacity)} clowns.";
    }
    void Honk();


}

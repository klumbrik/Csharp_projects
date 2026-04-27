using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfacePractice;

class FunnyClown(string funnyThingIHave) : IClown
{
    public string FunnyThingIHave { get { return funnyThingIHave; } }


    public void Honk()
    {
        Console.WriteLine("Hi kids! I have " + funnyThingIHave + ".");
    }
}

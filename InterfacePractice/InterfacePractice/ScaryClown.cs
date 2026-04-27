using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfacePractice;

class ScaryClown : FunnyClown , IScaryClown
{
    private int scaryThingCount;
    private string funnyThingIHave;

    public string ScaryThingIHave { get { return $"{scaryThingCount} spiders"; } }
    public string FunnyThingIHave { get; }

    public ScaryClown(string funnyThingIHave, int scaryThingCount) : base(funnyThingIHave)
    {
        this.scaryThingCount = scaryThingCount;
    }

    public void ScareLittleChildren()
    {
        Console.WriteLine("Boo! Gotcha! Look at my " + ScaryThingIHave);
    }
}

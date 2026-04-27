using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
internal class ConstructorTest
{
    public int i = Random.Shared.Next();


    public ConstructorTest(int newIntValue)
    {
        i = newIntValue;
    }



}

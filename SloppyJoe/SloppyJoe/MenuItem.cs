using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SloppyJoe;
 
class MenuItem
{ 

    public string[] Proteins = ["Roast beef", "Salami", "Turkey",
                "Ham", "Pastrami", "Tofu" ];
    public string[] Condiments = [
                "yellow mustard", "brown mustard",
                "honey mustard", "mayo", "relish", "French dressing"
    ];
    public string[] Breads = ["rye", "white", "wheat", "pumpernickel", "a roll"];

    public string Description = "";
    public string Price = "";


    public void Generate()
    {
        string protein = Proteins[Random.Shared.Next(Proteins.Length)];
        string condiment = Condiments[Random.Shared.Next(Condiments.Length)];
        string bread = Breads[Random.Shared.Next(Breads.Length)];

        Description = protein + " with " + condiment + " on " + bread;


        int randInt = Random.Shared.Next(5, 15);
        decimal floatingPart = .1M * Random.Shared.Next(100);
        decimal price = randInt + floatingPart;

        Price = price.ToString("c");
    }



}

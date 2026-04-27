using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoeCloset
{
    class Closet
    {
        private readonly List<Shoe> shoes = new List<Shoe>();


        public void PrintShoe()
        {
            if (shoes.Count == 0)
            {
                Console.WriteLine("\nThe shoe closet is empty.");
                return;
            }
            else
            {
                Console.WriteLine("\nThe shoe closet contains:");
                int i = 1;
                foreach (var shoe in shoes)
                {
                    Console.WriteLine($"Shoe #{i++}: {shoe.Description}");
                }
            }
        }

        public void AddShoe()
        {
            Console.WriteLine($"\nAdd a shoe");
            for (int i = 0; i < 6; i++)
            {
                Console.WriteLine($"Press {i} to add a {(Style)i}");
            }
            Console.WriteLine("Enter a style of the shoe:");
            if (int.TryParse(Console.ReadKey().KeyChar.ToString(), out int styleInt) && styleInt >= 0 && styleInt <= 5)
            {
                Console.WriteLine("\nEnter the color of the shoe:");
                string? color = Console.ReadLine();
                Shoe newShoe = new Shoe((Style)styleInt, color);
                shoes.Add(newShoe);
            }
            else
            {
                Console.WriteLine("Invalid style selection.");
                return;
            }
        }

        public void RemoveShoe()
        {
            Console.WriteLine("\nEnter the number of the shoe to remove:");
            if (int.TryParse(Console.ReadKey().KeyChar.ToString(), out int shoeNumber) && shoeNumber > 0 && shoeNumber <= shoes.Count)
            {
                shoes.RemoveAt(shoeNumber - 1);
                Console.WriteLine($"\nShoe {shoes[shoeNumber - 1].Description} removed.");
            }
            else
            {
                Console.WriteLine("\nInvalid shoe number.");
                return;
            }
        }
    }
}

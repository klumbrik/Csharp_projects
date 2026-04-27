using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoeCloset
{
    class Shoe(Style style, string? color)
    {
        public Style Style { get { return style; } }
        public string? Color { get { return color; } }

        public string Description
        {
            get { return $"A {Color} {Style}"; }
        }   
    }
}

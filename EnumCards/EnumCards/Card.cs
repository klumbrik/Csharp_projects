using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnumCards
{
    class Card(Suit suit, Value value)
    {
        public Suit Suit { get { return suit; } }
        public Value Value { get { return value; } }
        public string Name { get { return Value.ToString() + " of " + Suit.ToString(); } }
    }
}

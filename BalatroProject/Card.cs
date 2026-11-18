using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace BalatroProject
{
    class Card
    {
        Rank rank;
        Suit suit;

        public Card(Rank rank, Suit suit)
        {
            this.rank = rank;
            this.suit = suit;
        }

        public void printMe()
        {
            Console.WriteLine(this.suit + " " + this.rank);
        }
    }
}

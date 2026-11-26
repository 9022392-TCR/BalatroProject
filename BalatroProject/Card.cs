using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace BalatroProject
{
    public class Card
    {
        Rank rank;
        Suit suit;
        string name;
        int rankNum;
        bool isface;
        int value;

        public Card(Rank rank, Suit suit)
        {
            this.rank = rank;
            this.suit = suit;
            this.name = this.rank + " OF " + this.suit;

            this.rankNum = (int)this.rank;
            if (this.rankNum > 10)
            {
                if (this.rankNum != 14)
                {
                    this.isface = true;
                }
            }
            else
            {
                this.isface = false;
            }

            if (this.rankNum == 14)
            {
                this.value = 11;
            }
            else if (this.isface == true)
            {
                this.value = 10;
            }
            else
            {
                this.value = this.rankNum;
            }
        }

        public void printMe()
        {
            Console.WriteLine(this.name + " isfase:" + this.isface + " value:" + this.value);
        }
    }
}

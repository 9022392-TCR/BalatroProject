using System;
using System.Collections.Generic;
using System.Text;

namespace BalatroProject
{
    public class Deck
    {
        public List<Card> cards, cardsUsed;

        public Deck() 
        {
            this.cards = new List<Card>();
            this.cardsUsed = new List<Card>();
        }
        
        public void createDeck()
        {
            foreach (Suit i in Enum.GetValues(typeof(Suit)))
            {
                foreach (Rank j in Enum.GetValues(typeof(Rank)))
                {
                    this.cards.Add(new Card(j, i));

                    //Console.Write(i);
                    //Console.WriteLine(j);
                }
            }

            foreach (Card i in cards)
            {
                i.printMe();
            }
        }
    }
}

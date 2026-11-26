using BalatroProject;
namespace TestProject1
{
    public class DeckTest
    {
        [Fact]
        public void Test52Cards()
        {
            Deck testDeck = new Deck();
            testDeck.createDeck();
            Assert.Equal(52, testDeck.cards.Count);
        }

        [Fact]
        public void TestUniqueCards()
        {
            Deck testDeck = new Deck();
            testDeck.createDeck();
            Assert.Distinct(testDeck.cards);
        }
    }
}
